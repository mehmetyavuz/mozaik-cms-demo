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
    public class EfMenuItemDal: EFEntityRepositoryBase<MenuItem>,IMenuItemDal
    {
        public Context Context => _context as Context;
        public EfMenuItemDal(Context context) : base(context)
        {
            context = Context;
        }
    }
}
