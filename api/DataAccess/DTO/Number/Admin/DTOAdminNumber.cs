using System.Collections.Generic;

namespace DataAccess.DTO.Number.Admin
{
    /// <summary>Yönetim panelindeki "Sayılar" ekranının okuduğu ve gönderdiği kayıt.</summary>
    public class DTOAdminNumber
    {
        public int Id { get; set; }
        public string Lang { get; set; }
        public string Title { get; set; }
        public int Count { get; set; }
        public int Order { get; set; }
        public string Body { get; set; }
    }

    public class DTOAdminNumberCreate
    {
        public string Domain { get; set; }
        public string Lang { get; set; }
        public string Title { get; set; }
        public int Count { get; set; }
        public int Order { get; set; }
        public string Body { get; set; }
    }

    public class DTOAdminNumberUpdate
    {
        public int Id { get; set; }
        public string Lang { get; set; }
        public string Title { get; set; }
        public int Count { get; set; }
        public int Order { get; set; }
        public string Body { get; set; }
    }

    public class DTOAdminNumberUpdateOrder
    {
        public int Id { get; set; }
        public int Order { get; set; }
    }
}
