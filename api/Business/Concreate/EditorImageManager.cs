using AutoMapper;
using Business.Abstract;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using Core.Utilities.Security;
using DataAccess.Abstract;
using DataAccess.DTO.EditorImage;
using Entity.Concreate;
using Microsoft.Extensions.Configuration;
using System;

namespace Business.Concreate
{
    public class EditorImageManager : IEditorImageService
    {
        private readonly IEditorImageDal _editorImageDal;
        private readonly IContentDal _contentDal;
        private readonly IFileService _fileService;
        private readonly ISiteDal _siteDal;
        private readonly IMapper _mapper;
        private readonly ICurrentUser _currentUser;
        private readonly string _publicBaseUrl;

        public EditorImageManager(IEditorImageDal editorImageDal, IContentDal contentDal, IFileService fileService,
            ISiteDal siteDal, IMapper mapper, ICurrentUser currentUser, IConfiguration configuration)
        {
            _editorImageDal = editorImageDal;
            _contentDal = contentDal;
            _siteDal = siteDal;
            _fileService = fileService;
            _mapper = mapper;
            _currentUser = currentUser;
            _publicBaseUrl = configuration["Files:PublicBaseUrl"] ?? "/dosya/";
        }

        public IDataResult<string> EditorImageCreate(DTOGetImageUrl model)
        {
            if (model == null || model.Upload == null)
            {
                return new ErrorDataResult<string>(null, Messages.ImageNotFound);
            }

            // Görselin hangi siteye ait olduğu token'daki alan adından belirlenir.
            var site = _siteDal.Get(x => x.Domain == _currentUser.Domain);
            if (site == null)
            {
                return new ErrorDataResult<string>(null, Messages.ForSiteNotFound);
            }

            var result = BusinessRules.Run(
                GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(model.Upload.FileName),
                GeneralFunctions.GeneralFunctions.checkFileSize(model.Upload.Length));
            if (result != null && !result.Success)
            {
                return new ErrorDataResult<string>(null, result.Message);
            }

            int? contentId = null;
            if (model.ContentId != null)
            {
                var content = _contentDal.Get(x => x.SiteId == site.Id && x.Id == model.ContentId && !x.IsDeleted);
                contentId = content?.Id;
            }

            string file = _fileService.FileSave(model.Upload, _fileService.EditorImagePath(site.Domain), "editor");

            var data = _mapper.Map<EditorImage>(model);
            data.Domain = site.Domain;
            data.ContentId = contentId;
            data.Image = file;
            data.Url = file;
            data.CreateDate = DateTime.Now;
            _editorImageDal.Add(data);

            return new SuccessDataResult<string>(_publicBaseUrl + file, Messages.SuccessAdded);
        }
    }
}
