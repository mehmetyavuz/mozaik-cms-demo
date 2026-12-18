using Core.Utilities.Result;
using DataAccess.DTO;
using DataAccess.DTO.User;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IUserService
    {
       
        public IDataResult<List<DTOUser>> GetAllUsers();
        public IResult UpdateUser(DTOUserUpdate model);

        public IDataResult<User> GetUser(string user);

        
    }
}
