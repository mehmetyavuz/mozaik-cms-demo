using Core.Utilities.Result;
using DataAccess.DTO.Publication.Admin;
using DataAccess.DTO.Publication;
using System.Collections.Generic;


namespace Business.Abstract
{
    public interface IPublicationService
    {
        
        public IDataResult<List<DTOPublication>> Get(string domain,string lang);
        public IDataResult<List<DTOAdminPublication>> AdminGet(string domain);
        public IResult PublicationAdminCreate(DTOAdminPublicationCreate model);
        public IResult PublicationAdminUpdate(DTOAdminPublicationUpdate model);
        public IResult PublicationAdminRemove(DTOAdminPublicationRemove model);
    }
}
