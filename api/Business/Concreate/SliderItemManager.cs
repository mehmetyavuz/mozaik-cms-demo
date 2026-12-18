using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.SliderItem;
using DataAccess.DTO.SliderItem.Admin;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class SliderItemManager : ISliderItemService
    {
        private readonly ISliderItemDal _sliderItemDal;
        private readonly ISiteDal _siteDal;
        private readonly IMapper _mapper;
        private readonly IFileService _fileService;
        public SliderItemManager(ISliderItemDal sliderItemDal, ISiteDal siteDal, IMapper mapper, IFileService fileService)
        {
            _sliderItemDal = sliderItemDal;
            _siteDal = siteDal;
            _mapper = mapper;
            _fileService = fileService;
        }
        public IDataResult<List<DTOSliderItem>> Get(string domain, string lang)
        {
            try
            {
                var result = _sliderItemDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && !x.IsDeleted && x.IsPublished).OrderBy(x => x.Order).ThenBy(x => x.CreateDate).Select(x => new DTOSliderItem()
                {

                    Title = x.Title,
                    Caption = x.Caption,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link,
                }).ToList();
                return new SuccessDataResult<List<DTOSliderItem>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOSliderItem>>(null, e.Message);
            }

        }

        public IDataResult<List<DTOAdminSliderItem>> AdminGet(string domain)
        {
            try
            {
                var result = _sliderItemDal.GetAll(x => x.Site.Domain == domain && !x.IsDeleted).OrderBy(x => x.Order).ThenBy(x => x.UpdateDate).Select(x => new DTOAdminSliderItem()
                {
                    Id = x.Id,
                    LangCode = x.LangCode,
                    Title = x.Title,
                    Caption = x.Caption,
                    ImageUrl = x.ImageUrl,
                    Link = x.Link,
                    Order=x.Order,
                    IsPublished = x.IsPublished,
                }).ToList();
                return new SuccessDataResult<List<DTOAdminSliderItem>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminSliderItem>>(null, e.Message);
            }

        }

        public IDataResult<List<DTOSliderItemList>> GetSliderItems(string domain, string langcode, int limit)
        {
            var data = new List<DTOSliderItemList>();
            if (domain == "" || langcode == "")
            {
                //Gönderilen parametreler eksik hatasını ffırlat
            }
            var site = _siteDal.Get(x => x.Domain == domain);
            var result = _sliderItemDal.GetAll().Where(x => x.SiteId == site.Id && x.LangCode == langcode && x.IsDeleted == false).OrderBy(x => x.Order).ToList();
            if (result.Count > 0)
            {
                if (result.Count > limit)
                {
                    for (int i = 0; i < limit; i++)
                    {
                        var dlist = new DTOSliderItemList()
                        {
                            Title = result[i].Title,
                            Caption = result[i].Caption,
                            ImageUrl = result[i].ImageUrl,
                            Link = result[i].Link
                        };
                        data.Add(dlist);
                    }
                }
                else
                {
                    for (int i = 0; i < result.Count; i++)
                    {
                        var dlist = new DTOSliderItemList()
                        {
                            Title = result[i].Title,
                            Caption = result[i].Caption,
                            ImageUrl = result[i].ImageUrl,
                            Link = result[i].Link
                        };
                        data.Add(dlist);
                    }
                }
            }
            else
            {
                //İlgili Slider bulunamadıgına dair hata fırlat
            }

            return new SuccessDataResult<List<DTOSliderItemList>>(data);
        }

        public IResult SliderItemAdminCreate(DTOAdminSliderItemCreate model)
        {
            // Yeni kayıtta görsel zorunludur.
            IResult result = new ErrorResult(Messages.ImageRequired);
            SliderItem slider = new SliderItem();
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
                    string fileN = _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(siteCheck.Domain), "slider");
                    if (siteCheck != null)
                    {
                        var data = _mapper.Map<SliderItem>(model);
                        slider.SiteId = siteCheck.Id;
                        slider.LangCode = data.LangCode;
                        slider.Title = data.Title;
                        slider.Caption = data.Caption;
                        slider.ImageUrl = fileN;
                        slider.Link = data.Link;
                        slider.Order = data.Order;
                        slider.IsPublished = data.IsPublished;
                        _sliderItemDal.Add(slider);
                    }
                    else
                    {
                        return new ErrorResult(Messages.ForSiteNotFound);
                    }
                }
            }

            return new SuccessResult(Messages.SliderItemSuccessAdded);

        }

        public IResult SliderItemAdminRemove(DTOAdminSliderItemRemove model)
        {
            var result = _sliderItemDal.GetAll(x => x.Id == model.Id).ToList();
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
                _sliderItemDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult SliderItemAdminUpdate(DTOAdminSliderItemUpdate model)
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
                var data = _sliderItemDal.Get(x => x.Id == model.Id && !x.IsDeleted);
                var sitecheck = _siteDal.Get(x => x.Id == data.SiteId);
                string fileN = model.ImageUrl != null
                  ? _fileService.FileSave(model.ImageUrl, _fileService.ImagePath(sitecheck.Domain), "slideritem")
                  : null;

                if (sitecheck != null)
                {
                    if (data != null)
                    {
                        data.LangCode = model.LangCode;
                        data.Title = model.Title;
                        if (model.Caption != null)
                        {
                            data.Caption = model.Caption;
                        }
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
                        data.UpdateDate = DateTime.Now;
                        _sliderItemDal.Update(data);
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
            return new SuccessResult(Messages.SliderItemUpdateMessage);
        }

        public IResult SliderItemAdminUpdateOrder(List<DTOAdminSliderItemUpdateOrder> model)
        {
            var result = new List<DTOAdminSliderItemUpdateOrder>();
            var veri = new DTOAdminSliderItemUpdate();
            
            if (model!=null)
            {
                foreach (var item in model)
                {
                    var data = _sliderItemDal.Get(x => x.Id == item.Id);
                    data.Order = item.Order;
                    _sliderItemDal.Update(data);
                }
            }
            return new SuccessResult(Messages.SuccessList);
        }
    }
}
