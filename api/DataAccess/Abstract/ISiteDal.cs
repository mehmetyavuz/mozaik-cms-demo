using Core.DataAccess;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface ISiteDal:IEntityRepository<Site>
    {
        //List<DTO.Site.DTOGetMainPage> GetMainPage(string domain, string lang);
    }
}
