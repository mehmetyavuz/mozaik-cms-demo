using Core.Utilities.Result;
using DataAccess.DTO.Block;
using System.Collections.Generic;

namespace Business.Abstract
{
    public interface IBlockService
    {
        public IDataResult<List<DTOBlock>> GetAll();
        public IResult BlockCreate(DTOBlockCreate model, string domain);
        public IResult BlockUpdate(DTOBlockUpdate model, string domain);
        public IResult BlockRemove(DTOBlockRemove model);
    }
}
