using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.NumberItem;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class NumberItemManager : INumberItemService
    {
        private readonly INumberItemDal _numberItemDal;
        private readonly IMapper _mapper;
        private readonly INumberDal _numberDal;
        public NumberItemManager(INumberItemDal numberItemDal, IMapper mapper, INumberDal numberDal)
        {
            _numberItemDal = numberItemDal;
            _mapper = mapper;
            _numberDal = numberDal;
        }
        public IDataResult<List<DTONumberItem>> GetAll()
        {
            var result = new List<DTONumberItem>();
            var numberitem = _numberItemDal.GetAll().ToList();
            if (numberitem.Count > 0)
            {

                foreach (var item in numberitem)
                {
                    var dtonumberlist = new DTONumberItem()
                    {
                        NumberId=item.NumberId,
                        Description=item.Description,
                        Status=item.Status,
                        Count=item.Count,
                        Gender=item.Gender,
                        IsExist=item.IsExist,
                        Order = item.Order
                    };
                    result.Add(dtonumberlist);
                }
            }
            else
            {
                return new ErrorDataResult<List<DTONumberItem>>(result, Messages.NumberItemFailedCreate);
            }
            return new SuccessDataResult<List<DTONumberItem>>(result);
        }
        public IResult NumberItemCreate(DTONumberItemCreate model)
        {
            if (model != null)
            {
                var data = _mapper.Map<NumberItem>(model);
                _numberItemDal.Add(data);
            }
            return new SuccessResult(Messages.NumberItemSuccessAdded);
        }
        public IResult NumberItemRemove(DTONumberItemRemove model)
        {
            var result = _numberItemDal.GetAll(x => x.Id == model.Id).ToList();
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
                _numberItemDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult NumberItemUpdate(DTONumberItemUpdate model)
        {

            if (model.Id != null)
            {
                var numbercheck = _numberDal.Get(x => x.Id == model.NumberId);
                if (numbercheck != null)
                {
                    var data = _numberItemDal.Get(x => x.Id == model.Id);

                    if (data != null)
                    {
                        data.NumberId = model.NumberId;
                        data.Description = model.Description;
                        data.Status = model.Status;
                        data.Count = model.Count;
                        data.Gender = model.Gender;
                        data.IsExist = model.IsExist;
                        data.Order = model.Order;
                        data.UpdateDate = DateTime.Now;
                        _numberItemDal.Update(data);
                    }
                    else
                    {
                        return new ErrorResult(Messages.NumberItemNotFound);
                    }
                }
                else
                {
                    return new ErrorResult(Messages.NumberItemNotFound);
                }
            }
            return new SuccessResult(Messages.NumberItemUpdateMessage);
        }
    }
}
