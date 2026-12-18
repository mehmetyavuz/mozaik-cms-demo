using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Utilities.Security.JWT
{
    public interface ITokenHelper
    {
        //AccessToken CreateToken(User user, List<Role> Role);
        AccessToken CreateToken(string username,string domain,string role);
    }
}
