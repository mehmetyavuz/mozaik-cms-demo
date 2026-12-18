using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Contact;
using DataAccess.DTO.Contact.Admin;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class ContactManager : IContactService
    {
        private readonly IContactDal _contactDal;
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        public ContactManager(IContactDal contactDal, IMapper mapper, ISiteDal siteDal)
        {
            _contactDal = contactDal;
            _mapper = mapper;
            _siteDal = siteDal;
        }
      
        // Eğer ki canlıda hata veriyorsa Vt git Indexws / Keys alanından siteId is unique false yap
        public IResult AdminContactCreate(DTOAdminContactCreate model)
        {
            if (model != null)
            {
                var ischeckcontact = _contactDal.Get(x => x.Site.Domain == model.Domain && x.LangCode == model.LangCode);
                if (ischeckcontact != null)
                {
                    return new ErrorResult(Messages.CurrentContactMessage);
                }

                var data = _mapper.Map<Contact>(model);
                var site = _siteDal.Get(x => x.Domain==model.Domain);
                data.SiteId = site.Id;

                _contactDal.Add(data);
            }
            return new SuccessResult(Messages.ContactSuccessAdded);

        }


        public IResult ContactUpdate(DTOAdminContactUpdate model)
        {

            if (model.Id != null)
            {

                var data = _contactDal.Get(x => x.Id == model.Id);

                if (data != null)
                {
                    data.Name = model.Name;
                    data.Phone1 = model.Phone1;
                    data.Phone2 = model.Phone2;
                    data.Instagram = model.Instagram;
                    data.Twitter = model.Twitter;
                    data.Kep = model.Kep;
                    data.Linkedin = model.Linkedin;
                    data.Facebook = model.Facebook;
                    data.Address = model.Address;
                    data.Youtube = model.Youtube;
                    data.Email = model.Email;
                    data.Map = model.Map;
                    data.UpdateDate = DateTime.Now;
                    _contactDal.Update(data);

                }
                else
                {
                    return new ErrorResult(Messages.SiteIdNotFound);
                }
            }
            return new SuccessResult(Messages.ContactUpdateMessage);
        }

        public IDataResult<DTOContact> Get(string domain, string lang)
        {
            try
            {

                var contact = _contactDal.Get(x => x.Site.Domain == domain && x.LangCode == lang);
                var result = new DTOContact()
                {

                    Name = contact.Name,
                    Address = contact.Address,
                    Email = contact.Email,
                    Facebook = contact.Facebook,
                    Instagram = contact.Instagram,
                    Linkedin = contact.Linkedin,
                    Youtube=contact.Youtube,
                    Kep=contact.Kep,
                    Map = contact.Map,
                    Phone1 = contact.Phone1,
                    Phone2 = contact.Phone2,
                    Twitter = contact.Twitter
                };

                return new SuccessDataResult<DTOContact>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<DTOContact>(null, e.Message);
            }
        }

        public IDataResult<DTOAdminContact> GetAdmin(string domain, string lang)
        {
            try
            {

                var contact = _contactDal.Get(x => x.Site.Domain == domain && x.LangCode == lang);
                if (contact == null)
                {
                    // Bu dilde henüz kayıt yok: panel -1 yanıtını "yeni kayıt" olarak yorumlar.
                    return new SuccessDataResult<DTOAdminContact>(null);
                }
                var result = new DTOAdminContact()
                {
                    Id = contact.Id,
                    Name = contact.Name,
                    Address = contact.Address,
                    Email = contact.Email,
                    Facebook = contact.Facebook,
                    Instagram = contact.Instagram,
                    Linkedin = contact.Linkedin,
                    Youtube = contact.Youtube,
                    Map = contact.Map,
                    Kep = contact.Kep,
                    Phone1 = contact.Phone1,
                    Phone2 = contact.Phone2,
                    Twitter = contact.Twitter
                };

                return new SuccessDataResult<DTOAdminContact>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<DTOAdminContact>(null, e.Message);
            }
        }
    }
}
