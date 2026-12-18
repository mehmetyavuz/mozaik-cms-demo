using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Publication;
using DataAccess.DTO.Publication.Admin;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class PublicationManager : IPublicationService
    {
        private readonly IPublicationDal _publicationDal;
        private readonly ISiteDal _siteDal;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        public PublicationManager(IPublicationDal publicationDal, IMapper mapper, ISiteDal siteDal, IFileService fileService)
        {
            _publicationDal = publicationDal;
            _mapper = mapper;
            _siteDal = siteDal;
            _fileService = fileService;
        }

        public IDataResult<List<DTOPublication>> Get(string domain, string lang)
        {
            try
            {
                var result = _publicationDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && !x.IsDeleted).OrderBy(x => x.UpdateDate).Select(x => new DTOPublication()
                {
                    Title = x.Title,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link
                }).ToList();
                return new SuccessDataResult<List<DTOPublication>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOPublication>>(null, e.Message);
            }
        }

        public IDataResult<List<DTOAdminPublication>> AdminGet(string domain)
        {
            try
            {
                var result = _publicationDal.GetAll(x => x.Site.Domain == domain && !x.IsDeleted).OrderByDescending(x => x.UpdateDate).Select(x => new DTOAdminPublication()
                {
                    Id = x.Id,
                    LangCode = x.LangCode,
                    IsPublished = x.IsPublished,
                    Title = x.Title,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link
                }).ToList();
                return new SuccessDataResult<List<DTOAdminPublication>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminPublication>>(null, e.Message);
            }
        }

        public IResult PublicationAdminCreate(DTOAdminPublicationCreate model)
        {
            // Yeni kayıtta görsel zorunludur.
            IResult result = new ErrorResult(Messages.ImageRequired);
            Publication veri = new Publication();
            if (model.ImageUrl != null)
            {
                result = BusinessRules.Run(

     GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
     GeneralFunctions.GeneralFunctions.checkFileSize(model.ImageUrl.Length)
     );
            }

            if (!result.Success)
            {
                return result;
            }
            if (model != null)
            {
                if (result.Success)
                {
                    var siteCheck = _siteDal.Get(x => x.Domain == model.Domain);
                    string fileN = _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(siteCheck.Domain), "publication");
                    if (siteCheck != null)
                    {
                        var data = _mapper.Map<Publication>(model);
                        veri.LangCode = data.LangCode;
                        veri.Title = data.Title;
                        veri.IsPublished = data.IsPublished;
                        veri.ImageUrl = fileN;
                        veri.Link = data.Link;
                        veri.SiteId = siteCheck.Id;
                        _publicationDal.Add(veri);

                    }
                    else
                    {
                        return new ErrorResult(Messages.ForSiteNotFound);
                    }
                }

            }
            return new SuccessResult(Messages.PublicationSuccessAdded);

        }

        public IResult PublicationAdminRemove(DTOAdminPublicationRemove model)
        {
            var result = _publicationDal.GetAll(x => x.Id == model.Id).ToList();
            foreach (var item in result)
            {
                if (item != null)
                {
                    item.IsDeleted = true;
                    item.UpdateDate = DateTime.Now;
                    //TODO:Tokendan gelen kullanıcı bilgisini al ( result.UpdateUserName = model.UpdateUserName;)
                }
                else
                {
                    return new ErrorResult(Messages.DeleteAllError);
                }
                _publicationDal.Update(item);
            }
            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult PublicationAdminUpdate(DTOAdminPublicationUpdate model)
        {
            if (model.ImageUrl != null)
            {
                IResult result = BusinessRules.Run(
                    GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
                    GeneralFunctions.GeneralFunctions.checkFileSize(model.ImageUrl.Length)
                );
                if (!result.Success)
                {
                    return result;
                }
            }

            if (model.Id != null)
            {
                var data = _publicationDal.Get(x => x.Id == model.Id && !x.IsDeleted);
                var sitecheck = _siteDal.Get(x => x.Id == data.SiteId);

                string fileN = model.ImageUrl != null
                    ? _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(sitecheck.Domain), "publication")
                    : null;

                if (data != null)
                {
                    data.LangCode = model.LangCode;
                    data.Title = model.Title;
                    data.IsPublished = model.IsPublished;

                    if (fileN != null)
                    {
                        data.ImageUrl = fileN;
                    }

                    data.Link = model.Link;
                    data.UpdateDate = DateTime.Now;
                    _publicationDal.Update(data);
                }
                else
                {
                    return new ErrorResult(Messages.SiteIdNotFound);
                }
            }
            return new SuccessResult(Messages.PublicationUpdateMessage);
        }
    }
}
