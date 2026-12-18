using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Number;
using DataAccess.DTO.Number.Admin;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class NumberManager : INumberService
    {
        private readonly INumberDal _numberDal;
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        public NumberManager(INumberDal numberDal, IMapper mapper, ISiteDal siteDal)
        {
            _numberDal = numberDal;
            _mapper = mapper;
            _siteDal = siteDal;
        }
        public IDataResult<List<DTONumber>> GetAll(string domain)
        {
            try
            {
                var result = _numberDal.GetAll(x => x.Site.Domain == domain && x.Status).OrderBy(x => x.Order).ThenBy(x => x.CreateDate).Select(x => new DTONumber()
                {
                    Id = x.Id,
                    LangCode = x.LangCode,
                    Title = x.Title,
                    TitlePlural = x.TitlePlural,
                    Count = x.Count
                }).ToList();
                return new SuccessDataResult<List<DTONumber>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTONumber>>(null, e.Message);
            }

        }

        public IResult NumberCreate(DTONumberCreate model)
        {
            if (model != null)
            {
                var data = _mapper.Map<Number>(model);
                _numberDal.Add(data);
            }
            return new SuccessResult(Messages.NumberSuccessAdded);
        }

        public IResult NumberRemove(DTONumberRemove model)
        {
            var result = _numberDal.GetAll(x => x.Id == model.Id).ToList();
            foreach (var item in result)
            {
                if (item != null)
                {
                    item.Status = false;
                    item.UpdateDate = DateTime.Now;
                    //TODO:Tokendan gelen kullanıcı bilgisini al ( result.UpdateUserName = model.UpdateUserName;)
                }
                else
                {
                    return new ErrorResult(Messages.DeleteAllError);
                }
                _numberDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult NumberUpdate(DTONumberUpdate model)
        {
            if (model.Id != null)
            {
                var sitecheck = _siteDal.Get(x => x.Id == model.SiteId);
                if (sitecheck != null)
                {
                    var data = _numberDal.Get(x => x.Id == model.Id);

                    if (data != null)
                    {

                        data.LangCode = model.LangCode;
                        data.Title = model.Title;
                        data.Count = model.Count;
                        data.TitlePlural = model.TitlePlural;
                        //data.NumberItemList = model.NumberItemList; TODO : BAK
                        data.Status = model.Status;
                        data.Order = model.Order;
                        data.LangCode = model.LangCode;
                        data.UpdateDate = DateTime.Now;
                        _numberDal.Update(data);
                    }
                    else
                    {
                        return new ErrorResult(Messages.NumberNotFound);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.ForMenuNotFound);
                }
            }
            return new SuccessResult(Messages.NumberUpdateMessage);
        }

        // ---- Yönetim paneli: sayılar başlık, sayı ve açıklama metniyle (Body) tek kayıt olarak düzenlenir.

        public IDataResult<List<DTOAdminNumber>> AdminGetAll(string domain, string lang)
        {
            var result = _numberDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && x.Status)
                .OrderBy(x => x.Order).ThenBy(x => x.CreateDate)
                .Select(x => new DTOAdminNumber()
                {
                    Id = x.Id,
                    Lang = x.LangCode,
                    Title = x.Title,
                    Count = x.Count,
                    Order = x.Order,
                    Body = x.Body ?? ""
                }).ToList();
            return new SuccessDataResult<List<DTOAdminNumber>>(result);
        }

        public IResult NumberAdminCreate(DTOAdminNumberCreate model)
        {
            var site = model == null ? null : _siteDal.Get(x => x.Domain == model.Domain);
            if (site == null)
            {
                return new ErrorResult(Messages.ForSiteNotFound);
            }
            if (string.IsNullOrWhiteSpace(model.Title))
            {
                return new ErrorResult(Messages.NumberFailedCreate);
            }
            _numberDal.Add(new Number
            {
                SiteId = site.Id,
                LangCode = model.Lang,
                Title = model.Title.Trim(),
                TitlePlural = model.Title.Trim(),
                Count = model.Count,
                Order = model.Order,
                Body = model.Body,
                Status = true
            });
            return new SuccessResult(Messages.NumberSuccessAdded);
        }

        public IResult NumberAdminUpdate(DTOAdminNumberUpdate model)
        {
            var data = model == null ? null : _numberDal.Get(x => x.Id == model.Id && x.Status);
            if (data == null)
            {
                return new ErrorResult(Messages.NumberNotFound);
            }
            if (!string.IsNullOrWhiteSpace(model.Title))
            {
                // Çoğul başlık panelde ayrıca düzenlenmez; başlıkla aynıysa birlikte güncellenir.
                if (data.TitlePlural == null || data.TitlePlural == data.Title)
                {
                    data.TitlePlural = model.Title.Trim();
                }
                data.Title = model.Title.Trim();
            }
            if (model.Lang != null)
            {
                data.LangCode = model.Lang;
            }
            data.Count = model.Count;
            data.Order = model.Order;
            data.Body = model.Body;
            data.UpdateDate = DateTime.Now;
            _numberDal.Update(data);
            return new SuccessResult(Messages.NumberUpdateMessage);
        }

        public IResult NumberAdminRemove(DTONumberRemove model)
        {
            var data = model == null ? null : _numberDal.Get(x => x.Id == model.Id && x.Status);
            if (data == null)
            {
                return new ErrorResult(Messages.NumberNotFound);
            }
            data.Status = false;
            data.UpdateDate = DateTime.Now;
            _numberDal.Update(data);
            return new SuccessResult(Messages.NumberDeleted);
        }

        public IResult NumberAdminUpdateOrder(List<DTOAdminNumberUpdateOrder> model)
        {
            if (model != null)
            {
                foreach (var item in model)
                {
                    var data = _numberDal.Get(x => x.Id == item.Id);
                    if (data != null)
                    {
                        data.Order = item.Order;
                        _numberDal.Update(data);
                    }
                }
            }
            return new SuccessResult(Messages.SuccessList);
        }
    }
}
