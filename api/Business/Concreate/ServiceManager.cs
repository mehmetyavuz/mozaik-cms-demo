using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Service;
using Entity.Concreate;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using Business.GeneralFunctions;
using DataAccess.DTO.Site;
using DataAccess.DTO.Service.Admin;

using IResult = Core.Utilities.Result.IResult;

namespace Business.Concreate
{
    public class ServiceManager : IServiceService
    {
        private readonly IServiceDal _serviceDal;
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        private readonly IFileService _fileService;
        public ServiceManager(IServiceDal serviceDal,IFileService fileService, ISiteDal siteDal, IMapper mapper)
        {
            _fileService = fileService;
            _serviceDal = serviceDal;
            _siteDal = siteDal;
            _mapper = mapper;
            
        }

        public IDataResult<List<DTOService>> Get(string domain, string lang)
        {
            try
            {
                var result = _serviceDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && !x.IsDeleted).OrderBy(x => x.Order).Select(x => new DTOService()
                {
                    IsPublished = x.IsPublished,
                    Order=x.Order,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link
                }).ToList();
                return new SuccessDataResult<List<DTOService>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOService>>(null, e.Message);
            }
        }
        public IDataResult<List<DTOAdminService>> AdminGet(string domain)
        {

            try
            {
                var result = _serviceDal.GetAll(x => x.Site.Domain == domain && !x.IsDeleted).OrderBy(x => x.Order).Select(x => new DTOAdminService()
                {
                      Id=x.Id,
                      Link = x.Link,
                      ImageUrl = x.ImageUrl,
                      LangCode=x.LangCode,
                      Order = x.Order,
                      IsPublished=x.IsPublished,

                }).ToList();
                return new SuccessDataResult<List<DTOAdminService>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminService>>(null, e.Message);
            }

        }



        public IResult ServiceAdminCreate([FromForm] DTOAdminServiceCreate model)
        {
            Service veri = new Service();

            // Yeni kayıtta görsel zorunludur.
            IResult result = new ErrorResult(Messages.ImageRequired);
            if (model.ImageUrl != null)
            {
                result = BusinessRules.Run(GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.ImageUrl.FileName),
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
                    string fileN = _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(siteCheck.Domain),"service");
                    if (siteCheck != null)
                    {
                        var data = _mapper.Map<Service>(model);
                        veri.ImageUrl =fileN;
                        veri.Order = data.Order;
                        veri.SiteId = siteCheck.Id;
                        veri.Link = data.Link;
                        veri.LangCode = data.LangCode;
                        veri.IsPublished = data.IsPublished;
                        _serviceDal.Add(veri);

                    }
                    else
                    {
                        return new ErrorResult(Messages.ForSiteNotFound);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.ImageCheckError);
                }
            }
            return new SuccessResult(Messages.ServiceSuccessAdded);

        }

        public IResult ServiceAdminRemove(DTOAdminServiceRemove model)
        {
            var result = _serviceDal.GetAll(x => x.Id == model.Id).ToList();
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
                _serviceDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult ServiceAdminUpdate([FromForm]DTOAdminServiceUpdate model)
        {
            if (model.ImageUrl!=null)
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
                var data = _serviceDal.Get(x => x.Id == model.Id);
                var sitecheck = _siteDal.Get(x => x.Id == data.SiteId);
                string fileN = model.ImageUrl != null
                   ? _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(sitecheck.Domain), "slideritem")
                   : null;
                if (sitecheck!=null)
                {
                    if (data != null)
                    {
                        data.Link = model.Link;
                        if (fileN != null)
                        {
                            data.ImageUrl = fileN;
                        }
                        // Panel düzenleme formunda sıra göndermez; gönderilmediyse mevcut sıra korunur.
                        if (model.Order != null)
                        {
                            data.Order = (int)model.Order;
                        }
                        data.IsPublished = model.IsPublished;
                        data.SiteId = sitecheck.Id;
                        data.LangCode = model.LangCode;
                        data.UpdateDate = DateTime.Now;
                        _serviceDal.Update(data);

                    }
                    else
                    {
                        return new ErrorResult(Messages.SiteIdNotFound);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.ForSiteNotFound);
                }
            }
            return new SuccessResult(Messages.ServiceUpdateMessage);
        }
        public IResult ServiceAdminUpdateOrder(List<DTOAdminServiceUpdateOrder> model)
        {
            var result = new List<DTOAdminServiceUpdateOrder>();
            var veri = new DTOAdminServiceUpdate();

            if (model != null)
            {
                foreach (var item in model)
                {
                    var data = _serviceDal.Get(x => x.Id == item.Id);
                    data.Order = item.Order;
                    _serviceDal.Update(data);
                }
            }
            return new SuccessResult(Messages.SuccessList);
        }
    }
}
