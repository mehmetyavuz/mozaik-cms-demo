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
    public class EfPersonalDal : EFEntityRepositoryBase<Personal>, IPersonalDal
    {
        public Context Context => _context as Context;
        public EfPersonalDal(Context context) : base(context)
        {
            context = Context;
        }
    }
}
