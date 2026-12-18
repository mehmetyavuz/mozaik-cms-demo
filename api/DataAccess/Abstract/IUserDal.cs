using Core.DataAccess;
using DataAccess.DTO;
using Entity.Concreate;
using System.Collections.Generic;


namespace DataAccess.Abstract
{
    public interface IUserDal:IEntityRepository<User>
    {
        public List<Site> GetUsersSites(int Id);
    }
}
