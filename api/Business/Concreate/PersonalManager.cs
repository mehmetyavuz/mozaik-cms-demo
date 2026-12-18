using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Personal;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class PersonalManager : IPersonalService
    {
        private readonly IPersonalDal _personalDal;
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        public PersonalManager(IPersonalDal personalDal, IMapper mapper, ISiteDal siteDal)
        {
            _personalDal = personalDal;
            _mapper = mapper;
            _siteDal = siteDal;
        }

        public IDataResult<List<DTOPersonal>> GetList(string domain)
        {
            var result = new List<DTOPersonal>();
            var site = _siteDal.Get(x => x.Domain == domain);
            if (site == null)
            {
                return new SuccessDataResult<List<DTOPersonal>>(result);
            }
            var veri = _personalDal.GetAll(x => x.SiteId == site.Id);
            foreach (var item in veri)
            {
                var person = new DTOPersonal
                {
                    UserName = item.UserName,
                    FullName = $"{item.Title} {item.Name} {item.SurName}".Trim(),
                    PhotoUrl = item.PhotoUrl
                };
                result.Add(person);
            }
            return new SuccessDataResult<List<DTOPersonal>>(result);
        }
    }
}
