using Core.Enums;
using DataAccess.DTO.Content.Admin;
using Entity.Enums;
using System;
using System.Collections.Generic;

namespace DataAccess.DTO.Content.Admin
{
    public class DTOAdminContent
    {
        //public int UserId { get; set; }
        public int Id { get; set; }
        public string Lang { get; set; }
        public string CreateUser { get; set; }
        public string UpdateUser { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public string ImageUrl { get; set; }
        public EnumsPageType? PageType { get; set; }
        public EnumsCategory? Category { get; set; }
        public DateTime PublishDateTime { get; set; }
        public bool IsPublished { get; set; }
        public int Order { get; set; }
        public bool AtTop { get; set; }
        public string Link { get; set; }

        public List<DTOGetContentMedia> Medias { get; set; }
    }

  
}
