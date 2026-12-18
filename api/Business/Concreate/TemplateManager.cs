using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Template;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class TemplateManager : ITemplateService
    {
        private readonly ITemplateDal _templateDal;
        private readonly IMapper _mapper;

        public TemplateManager(ITemplateDal templateDal, IMapper mapper)
        {
            _templateDal = templateDal;
            _mapper = mapper;
        }
        public IDataResult<List<DTOTemplate>> GetAll()
        {
            var result = new List<DTOTemplate>();
            var template = _templateDal.GetAll();

            if (template.Count > 0)
            {
                foreach (var templateItems in template)
                {
                    var dtoTemplateList = new DTOTemplate()
                    {
                        Id = templateItems.Id,
                        Name = templateItems.Name
                    };
                    result.Add(dtoTemplateList);
                }
            }
            else
            {
                return new ErrorDataResult<List<DTOTemplate>>(result, Messages.TemplateNoRecord);
            }
            return new SuccessDataResult<List<DTOTemplate>>(result);
        }

        public IResult TemplateCreate(DTOTemplateCreate model)
        {
            if (model != null)
            {
                var data = _mapper.Map<Template>(model);
                _templateDal.Add(data);
            }
            return new SuccessResult(Messages.TemplateSuccessAdded);

        }

        public IResult TemplateUpdate(DTOTemplateUpdate model)
        {
            if (model.Id != null)
            {
                var data = _templateDal.Get(x => x.Id == model.Id);

                if (data != null)
                {
                    data.Name = model.Name;
                    data.UpdateDate = DateTime.Now;
                    _templateDal.Update(data);
                }
            }
            else
            {
                return new ErrorResult(Messages.ForSiteNotFound);
            }

            return new SuccessResult(Messages.TemplateUpdateMessage);
        }
    }
}
