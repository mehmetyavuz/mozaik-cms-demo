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
    public class EfTemplateDal:EFEntityRepositoryBase<Template>, ITemplateDal
    {
        public Context Context => _context as Context;
        public EfTemplateDal(Context context) : base(context)
        {
            context = Context;
        }
    }
}
