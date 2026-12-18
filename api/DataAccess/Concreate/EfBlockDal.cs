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
    public class EfBlockDal: EFEntityRepositoryBase<Block>, IBlockDal
    {
        public Context Context => _context as Context;
        public EfBlockDal(Context context) : base(context)
        {
            context = Context;
        }

     
    }
}
