using Core.Utilities.Result;
using DataAccess.DTO.EditorImage;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IEditorImageService
    {
        public IDataResult<string> EditorImageCreate(DTOGetImageUrl model);
    }
}
