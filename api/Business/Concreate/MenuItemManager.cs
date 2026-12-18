using AutoMapper;
using Business.Abstract;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.MenuItem;
using DataAccess.DTO.MenuItem.Admin;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concreate
{
    public class MenuItemManager : IMenuItemService
    {
        private readonly IMenuItemDal _menuItemDal;
        private readonly IMapper _mapper;
        private readonly ISiteDal _siteDal;
        public MenuItemManager(IMenuItemDal menuItemDal, IMapper mapper, ISiteDal siteDal)
        {
            _menuItemDal = menuItemDal;
            _mapper = mapper;
            _siteDal = siteDal;
        }
        public IDataResult<List<DTOAdminMenuItem>> AdminGet2(string domain, string lang)
        {
            try
            {
                var result = _menuItemDal.GetAll(x => x.Site.Domain == domain && x.LangCode == lang && !x.IsDeleted).OrderBy(x => x.Order).ThenBy(x => x.Title).Select(x => new DTOAdminMenuItem()
                {
                    Id = x.Id,
                    ParentId = x.ParentId,
                    LangCode = x.LangCode,
                    Title = x.Title,
                    Url = x.URL,
                    IsPublished = x.IsPublished,
                    Order = x.Order,
                    IsPassive = x.IsPassive
                }).ToList();
                return new SuccessDataResult<List<DTOAdminMenuItem>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminMenuItem>>(null, e.Message);
            }
        }

        public IDataResult<List<DTOGetMenuItems>> GetMenuItems(string domain, string langCode)
        {
            try
            {
                var siteId = _siteDal.Get(x => x.Domain == domain).Id;
                var menulist = _menuItemDal.GetAll().Where(x => x.SiteId == siteId && x.LangCode == langCode && !x.IsDeleted && x.IsPublished).OrderBy(x => x.Order).ToList();
                var result = CreateMenu(menulist, 0);
                return new SuccessDataResult<List<DTOGetMenuItems>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOGetMenuItems>>(null, e.Message);
            }
        }
        private List<DTOGetMenuItems> CreateMenu(List<MenuItem> list, int parentId)
        {
            //var menuItems = list.Where(c => c.ParentId == parentId);
            //var resultList = new List<DTOMenuItem>();
            //foreach (var c in menuItems)
            //{
            //    var newItem = new DTOMenuItem
            //    {
            //        Title = c.Title,
            //        Link = c.URL,
            //        IsPassive = c.IsPassive,
            //    };
            //    newItem.Children = CreateMenu(list, c.ParentId);
            //    resultList.Add(newItem);
            //}
            //return resultList;
            return list.Where(c => c.ParentId == parentId).Select(c => new DTOGetMenuItems
            {
                Title = c.Title,
                Link = c.URL,
                IsPassive = c.IsPassive,
                Children = CreateMenu(list, c.Id)
            }).ToList();
        }
        public IResult MenuItemAdminCreate(DTOAdminMenuItemCreate model)
        {
            if (model != null)
            {
                var siteCheck = _siteDal.Get(x => x.Domain == model.Domain);
                if (siteCheck == null)
                {
                    return new ErrorResult(Messages.ForSiteNotFound);
                }
                var data = _mapper.Map<MenuItem>(model);
                data.SiteId = siteCheck.Id;
                data.Title = model.Title;
                data.ParentId = model.ParentId;
                data.LangCode = model.LangCode;
                data.IsPublished = model.IsPublished;
                data.LangCode = model.LangCode;
                data.Order = model.Order;
                data.IsPassive = model.IsPassive;
                // Panel "içeriğe bağlama" seçimini -1 olarak gönderir.
                data.ContentId = model.ContentId > 0 ? model.ContentId : null;
                data.URL = model.Link;

                _menuItemDal.Add(data);
            }
            return new SuccessResult(Messages.MenuItemSuccessAdded);
        }
        public IResult MenuItemAdminRemove(DTOAdminMenuItemRemove model)
        {
            var list = _menuItemDal.GetAll().ToList();


            RemoveMenus(list, model.Id);

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult MenuItemAdminUpdate(DTOAdminMenuItemUpdate model)
        {

            if (model.Id != null)
            {

                var data = _menuItemDal.Get(x => x.Id == model.Id && !x.IsDeleted);

                if (data != null)
                {
                    data.ParentId = model.ParentId;
                    data.LangCode = model.LangCode;
                    data.Title = model.Title;
                    data.URL = model.Link;
                    if (model.ContentId != null)
                        data.ContentId = model.ContentId > 0 ? model.ContentId : null;
                    data.IsPublished = model.IsPublished;
                    data.Order = model.Order;
                    data.IsPassive = model.IsPassive;
                    data.UpdateDate = DateTime.Now;
                    _menuItemDal.Update(data);
                }
                else
                {
                    return new ErrorResult(Messages.MenuItemNotFound);
                }

            }
            return new SuccessResult(Messages.MenuItemUpdateMessage);
        }

        public IDataResult<List<DTOAdminGetMenuItems>> AdminGet(string domain, string langCode)
        {
            try
            {
                var siteId = _siteDal.Get(x => x.Domain == domain).Id;
                var menulist = _menuItemDal.GetAll().Where(x => x.SiteId == siteId && x.LangCode == langCode && !x.IsDeleted).OrderBy(x => x.Order).ToList();
                var result = CreateAdminMenu(menulist, 0);
                return new SuccessDataResult<List<DTOAdminGetMenuItems>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminGetMenuItems>>(null, e.Message);
            }
        }
        private List<DTOAdminGetMenuItems> CreateAdminMenu(List<MenuItem> list, int parentId)
        {
            var veri = list.Where(c => c.ParentId == parentId).Select(c => new DTOAdminGetMenuItems
            {
                ContentId = c.ContentId ?? -1,
                Id = c.Id,
                IsPublished = c.IsPublished,
                Order = c.Order,
                LangCode = c.LangCode,
                ParentId = c.ParentId,
                Title = c.Title,
                Link = c.URL,
                IsPassive = c.IsPassive,
                Children = CreateAdminMenu(list, c.Id)
            }).ToList();
            return veri;
        }

        private void RemoveMenus(List<MenuItem> list, int parentId)
        {

            var deger = list.Where(x => x.Id == parentId).SingleOrDefault();
            if (deger == null)
            {
                return;
            }
            deger.IsDeleted = true;
            deger.UpdateDate = DateTime.Now;
            _menuItemDal.Update(deger);

            var veri = list.Where(c => c.ParentId == parentId).ToList();
            foreach (var item in veri)
            {
                item.IsDeleted = true;
                item.UpdateDate = DateTime.Now;

                _menuItemDal.Update(item);

                RemoveMenus(list, item.Id);
            }

        }



        public IResult AdminMenuItemUpdateOrder(List<DTOAdminMenuItemUpdateOrder> model)
        {
            var result = new List<DTOAdminMenuItemUpdateOrder>();
            var veri = new DTOAdminMenuItemUpdateOrder();

            if (model != null)
            {
                foreach (var item in model)
                {
                    var data = _menuItemDal.Get(x => x.Id == item.Id);
                    if (data == null)
                    {
                        continue;
                    }
                    data.Order = item.Order;
                    data.ParentId = item.ParentId;
                    _menuItemDal.Update(data);
                }
            }
            return new SuccessResult(Messages.SuccessList);
        }
    }
}
