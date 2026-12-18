using Core.Utilities.Result;
using DataAccess.DTO.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface ITemplateService
    {
        public IDataResult<List<DTOTemplate>> GetAll();
        public IResult TemplateCreate(DTOTemplateCreate model);
        public IResult TemplateUpdate(DTOTemplateUpdate model);
    }
}
