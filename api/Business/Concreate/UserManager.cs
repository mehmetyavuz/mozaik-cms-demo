
using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO;
using DataAccess.DTO.User;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class UserManager : IUserService
    {
        private readonly IUserDal _userDal;
        private readonly IMapper _mapper;
        
        public UserManager(IUserDal userDal, IMapper mapper)
        {
            _userDal = userDal;
            _mapper = mapper;
        }

        public IDataResult<List<DTOUser>> GetAllUsers()
        {
            var UserList = new List<DTOUser>();
            var data = _userDal.GetAll().ToList();

            var result = _mapper.Map<List<DTOUser>>(data);
            foreach (var item in result)
            {
                var siteList = new List<string>();
                var GetSites = _userDal.GetUsersSites(item.Id);
                foreach (var item2 in GetSites)
                {
                    siteList.Add(item2.Domain.ToString());
                }
                UserList.Add(new DTOUser
                {
                    Id = item.Id,
                    UserName = item.UserName,
                    Status = item.Status,
                    Email = item.Email,
                    Role = item.Role,
                    SiteList = siteList
                }) ;         
            }

            return new SuccessDataResult<List<DTOUser>>(UserList);
        }

        public IDataResult<User> GetUser(string user)
        {
            var result = _userDal.Get(x => x.UserName == user);
            if (result!=null)
            {
                return new SuccessDataResult<User>(result);
            }
            return new ErrorDataResult<User>(null,Messages.UserIdNotFound);
        }

        public IResult UpdateUser(DTOUserUpdate model)
        {
            if (model.Id != null)
            {
                var user = _userDal.Get(x => x.Id == model.Id);
                if (user != null)
                {
                    user.Status = model.Status;
                    user.Role = model.Role;
                    if (user.Email==null)
                    {
                        user.Email = _userDal.DataControl(user.UserName) + Messages.DefaultEmailDomain;
                    }
                    else
                    {
                        user.Email =user.UserName + Messages.DefaultEmailDomain;
                    }
                    user.UpdateDate = DateTime.Now;
                    // TODO: UPdateUser Atamasını yap..
                    _userDal.Update(user);
                }
                else
                {
                    return new ErrorResult(Messages.UserUpdateErrorMessage);
                }

            }
            else
            {
                return new ErrorResult(Messages.UserSiteNotFound);
            }
            return new SuccessResult(Messages.UserUpdateMessage);
        }
    }
}
