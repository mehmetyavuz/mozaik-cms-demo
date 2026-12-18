using System;
using System.Collections.Generic;
using Core.Utilities.Result;
using DataAccess.DTO.Content;
using DataAccess.DTO.Content.Admin;


namespace Business.Abstract
{
    public interface IContentService
    {
        //Content-admin-get
        public IDataResult<DTOAdminContentPage> AdminGet(string domain, string lang, int take, int pageIndex);
        public IDataResult<DTOAdminContentDetail> AdminGetContent(int contentId);
        public IResult ContentAdminCreate(DTOAdminContentCreate model);
        public IResult ContentAdminUpdate(DTOAdminContentUpdate model);
        public IResult ContentAdminRemove(DTOAdminContentRemove model);
        public IDataResult<DTOGetContent> GetContent(int id);
        public IDataResult<DTOContentGet> ContentGet(string domain, string slug);

        public IResult BlockContentCreate(DTOBLockContentCreate model);
        public IResult BlockContentUpdate(DTOBLockContentUpdate model);

        public IDataResult<DTOBlockContentGetAll> BlockContentGetAll(int Contentid);
        public IDataResult<List<DTOAdminMenuItemGetContentList>> AdminGetContentList(string domain, string langCode);

    }
}
