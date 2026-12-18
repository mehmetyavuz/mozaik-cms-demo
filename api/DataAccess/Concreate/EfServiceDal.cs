using Core.DataAccess.EF;
using DataAccess.Abstract;
using DataAccess.Concreate.EntityFramework;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concreate
{
    public class EfServiceDal: EFEntityRepositoryBase<Service>,IServiceDal
    {
        public Context Context => _context as Context;
        public EfServiceDal(Context context) : base(context)
        {
            context = Context;
        }
    }
}
