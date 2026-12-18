using Core.Utilities.Result;
using DataAccess.DTO.Campaign;
using DataAccess.DTO.Campaign.Admin;
using System.Collections.Generic;


namespace Business.Abstract
{
    public interface ICampaignService
    {
        
        public IDataResult<List<DTOCampaign>> Get(string domain, string lang);
        public IDataResult<List<DTOAdminCampaign>> AdminGet(string domain);
        public IResult CampaignAdminCreate(DTOAdminCampaignCreate model);
        public IResult CampaignAdminUpdate(DTOAdminCampaignUpdate model);

        public IResult CampaignRemove(DTOCampaignRemove model);
    }
}
