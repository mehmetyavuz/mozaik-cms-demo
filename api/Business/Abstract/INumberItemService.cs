using Core.Utilities.Result;
using DataAccess.DTO.NumberItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface INumberItemService
    {
        public IDataResult<List<DTONumberItem>> GetAll();
        public IResult NumberItemCreate(DTONumberItemCreate model);
        public IResult NumberItemUpdate(DTONumberItemUpdate model);
        public IResult NumberItemRemove(DTONumberItemRemove model);
    }
}
