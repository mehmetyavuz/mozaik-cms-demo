using Core.Utilities.Result;
using DataAccess.DTO.Media;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IMediaService
    {
        public IDataResult<List<DTOMedia>> GetAll();
        public IResult MediaCreate(DTOMediaCreate model);
        public IResult MediaUpdate(DTOMediaUpdate model);
        public IResult MediaRemove(DTOMediaRemove model);
    }
}
