using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IFileService
    {
        public string FileSave(IFormFile file, string filePath,string entityName);
        public string ImagePath(string domain);
        public string EditorImagePath(string domain);
    }
}
