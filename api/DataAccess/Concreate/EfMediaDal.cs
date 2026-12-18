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
    public class EfMediaDal: EFEntityRepositoryBase<Media>,IMediaDal
    {
        public Context Context => _context as Context;
        public EfMediaDal(Context context) : base(context)
        {
            context = Context;
        }
    }
}
