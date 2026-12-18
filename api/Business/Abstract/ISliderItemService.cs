using Core.Utilities.Result;
using DataAccess.DTO.SliderItem;
using DataAccess.DTO.SliderItem.Admin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface ISliderItemService
    {
        
        public IDataResult<List<DTOSliderItem>> Get(string domain, string lang);
        public IDataResult<List<DTOAdminSliderItem>> AdminGet(string domain);
        public IResult SliderItemAdminCreate(DTOAdminSliderItemCreate model);
        public IResult SliderItemAdminUpdate(DTOAdminSliderItemUpdate model);
        public IResult SliderItemAdminRemove(DTOAdminSliderItemRemove model);

        public IResult SliderItemAdminUpdateOrder(List<DTOAdminSliderItemUpdateOrder> model);
        public IDataResult<List<DTOSliderItemList>> GetSliderItems(string domain, string langcode,int limit);
    }
}
