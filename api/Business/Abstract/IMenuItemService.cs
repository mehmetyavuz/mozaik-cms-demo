using Core.Utilities.Result;
using DataAccess.DTO.MenuItem;
using DataAccess.DTO.MenuItem.Admin;
using System;
using System.Collections.Generic;


namespace Business.Abstract
{
    public interface IMenuItemService
    {
        public IDataResult<List<DTOAdminMenuItem>> AdminGet2(string domain, string lang);
        public IResult MenuItemAdminCreate(DTOAdminMenuItemCreate model);
        public IResult MenuItemAdminUpdate(DTOAdminMenuItemUpdate model);
        public IResult MenuItemAdminRemove(DTOAdminMenuItemRemove model);

        public IDataResult<List<DTOGetMenuItems>> GetMenuItems(string domain, string langCode);
        public IDataResult<List<DTOAdminGetMenuItems>> AdminGet(string domain, string langCode);
        
        

        public IResult AdminMenuItemUpdateOrder(List<DTOAdminMenuItemUpdateOrder> model);



    }
}
