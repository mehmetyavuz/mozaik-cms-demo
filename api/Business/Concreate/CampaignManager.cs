using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Campaign;
using DataAccess.DTO.Campaign.Admin;
using Entity.Concreate;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IResult = Core.Utilities.Result.IResult;

namespace Business.Concreate
{
    public class CampaignManager : ICampaignService
    {
        private readonly ICampaignDal _campaignDal;
        private readonly ISiteDal _siteDal;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        public CampaignManager(ICampaignDal campaignDal, ISiteDal siteDal, IMapper mapper, IFileService fileService)
        {
            _campaignDal = campaignDal;
            _siteDal = siteDal;
            _mapper = mapper;
            _fileService = fileService;
        }
        public IDataResult<List<DTOCampaign>> Get(string domain, string lang)
        {
            try
            {
                var result = _campaignDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && !x.IsDeleted).OrderBy(x => x.FinishDate).ThenBy(x => x.StartDate).Select(x => new DTOCampaign()
                {
                    Title = x.Title,
                    StartDate = x.StartDate,
                    FinishDate = x.FinishDate,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link,


                }).ToList();
                return new SuccessDataResult<List<DTOCampaign>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOCampaign>>(null, e.Message);
            }

        }

        public IDataResult<List<DTOAdminCampaign>> AdminGet(string domain)
        {
            try
            {
                var result = _campaignDal.GetAll(x => x.Site.Domain == domain && !x.IsDeleted).OrderByDescending(x => x.UpdateDate).Select(x => new DTOAdminCampaign()
                {
                    Id = x.Id,
                    LangCode = x.LangCode,
                    Title = x.Title,
                    StartDate = x.StartDate,
                    FinishDate = x.FinishDate,
                    IsPublished = x.IsPublished,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link,


                }).ToList();
                return new SuccessDataResult<List<DTOAdminCampaign>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminCampaign>>(null, e.Message);
            }

        }

        public IResult CampaignAdminCreate([FromForm] DTOAdminCampaignCreate model)
        {
            // Yeni kayıtta görsel zorunludur.
            IResult result = new ErrorResult(Messages.ImageRequired);
            Campaign veri = new Campaign();
            if (model.ImageUrl != null)
            {
                result = BusinessRules.Run(GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
                                GeneralFunctions.GeneralFunctions.checkFileSize(model.ImageUrl.Length));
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
                    string fileN = model.ImageUrl != null
                   ? _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(siteCheck.Domain), "campaign")
                   : null;
                    var data = _mapper.Map<Campaign>(model);
                    if (data != null)
                    {
                        if (fileN != null)
                        {
                            veri.ImageUrl = fileN;
                        }
                        veri.Title = data.Title;
                        veri.LangCode = data.LangCode;
                        veri.SiteId = siteCheck.Id;
                        veri.Link = data.Link;
                        veri.StartDate = data.StartDate;
                        veri.FinishDate = data.FinishDate;
                        veri.IsPublished = data.IsPublished;
                        _campaignDal.Add(veri);

                    }
                    else
                    {
                        return new ErrorResult(Messages.ForSiteNotFound);
                    }
                }
            }
            return new SuccessResult(Messages.CampaignCreateMessage);
        }

        public IResult CampaignRemove(DTOCampaignRemove model)
        {
            var result = _campaignDal.GetAll(x => x.Id == model.Id).ToList();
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
                _campaignDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult CampaignAdminUpdate([FromForm] DTOAdminCampaignUpdate model)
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
                var data = _campaignDal.Get(x => x.Id == model.Id && !x.IsDeleted);
                var sitecheck = _siteDal.Get(x => x.Id == data.SiteId);
                string fileN = model.ImageUrl != null
                      ? _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(sitecheck.Domain), "campaign")
                      : null;


                if (data != null)
                {
                    data.Link = model.Link;
                    if (fileN != null)
                    {
                        data.ImageUrl = fileN;
                    }
                    data.IsPublished = model.IsPublished;
                    data.Title = model.Title;
                    data.StartDate = model.StartDate;
                    data.FinishDate = model.FinishDate;
                    data.LangCode = model.LangCode;
                    data.SiteId = sitecheck.Id;
                    data.UpdateDate = DateTime.Now;
                    _campaignDal.Update(data);

                }
                else
                {
                    return new ErrorResult(Messages.SiteIdNotFound);
                }

            }
            return new SuccessResult(Messages.CampaignUpdateMessage);
        }
    }

}