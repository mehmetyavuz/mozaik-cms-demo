using AutoMapper;
using Core.Enums;
using Business.Abstract;
using Business.GeneralFunctions;
using Core.Utilities.Business;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Block;
using DataAccess.DTO.Content;
using DataAccess.DTO.Content.Admin;
using DataAccess.DTO.Media;
using Entity.Concreate;
using Entity.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using IResult = Core.Utilities.Result.IResult;

namespace Business.Concreate
{
    public class ContentManager : IContentService
    {
        private readonly IContentDal _contentDal;
        private readonly ISiteDal _siteDal;
        private readonly IUserDal _userDal;
        private readonly IMediaDal _mediaDal;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly IBlockDal _blockDal;
        private readonly IPersonalDal _personalDal;
        private readonly IMenuItemDal _menuItemDal;

        public ContentManager(IContentDal contentDal, IFileService fileService, ISiteDal siteDal, IUserDal userDal, IMapper mapper, IMediaDal mediaDal, IBlockDal blockDal, IPersonalDal personalDal, IMenuItemDal menuItemDal)
        {
            _menuItemDal = menuItemDal;
            _blockDal = blockDal;
            _personalDal = personalDal;
            _contentDal = contentDal;
            _siteDal = siteDal;
            _fileService = fileService;
            _mapper = mapper;
            _userDal = userDal;
            _mediaDal = mediaDal;
        }

        public IResult ContentAdminCreate(DTOAdminContentCreate model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
            {
                return new ErrorResult(Messages.ContentTitleRequired);
            }
            var siteCheck = _siteDal.Get(x => x.Domain == model.Domain);
            if (siteCheck == null)
            {
                return new ErrorResult(Messages.ForSiteNotFound);
            }
            var fileCheck = CheckUploads(model.Image, model.Medias?.Select(x => x?.File));
            if (!fileCheck.Success)
            {
                return fileCheck;
            }

            string fileN = _fileService.FileSave(model.Image, _fileService.ImagePath(siteCheck.Domain), "content");
            var data = _mapper.Map<Content>(model);
            // Ekler aşağıda tek tek kaydedilir.
            data.Medias = null;
            data.SiteId = siteCheck.Id;
            data.UserId = 1;
            data.Title = model.Title.Trim();
            data.Body = model.Body;
            data.Category = NormalizeCategory(model.Category);
            data.PublishDateTime = DateTime.Now;
            data.IsPublished = model.IsPublished;
            data.LangCode = model.LangCode;
            data.Order = model.Order;
            data.AtTop = model.AtTop;
            data.PageType = model.PageType;
            data.ImageUrl = fileN;
            ApplyLink(data, model.ExternalLink, true);
            _contentDal.Add(data);

            if (model.Medias != null)
            {
                foreach (var item in model.Medias.Where(x => x?.File != null))
                {
                    _mediaDal.Add(new Media
                    {
                        ContentId = data.Id,
                        Description = item.Description,
                        Order = item.Order,
                        Status = item.Status,
                        URL = _fileService.FileSave(item.File, _fileService.ImagePath(siteCheck.Domain), "media"),
                        MediaType = CheckFileExtension(item.File.FileName)
                    });
                }
            }
            return new SuccessResult(Messages.ContentSuccessAdded);
        }

        public IResult ContentAdminRemove(DTOAdminContentRemove model)
        {
            var result = _contentDal.GetAll(x => x.Id == model.Id).ToList();
            foreach (var item in result)
            {
                if (item != null)
                {
                    item.IsDeleted = true;
                    item.UpdateDate = DateTime.Now;
                    //TODO:Tokendan gelen kullanıcı bilgisini al ( result.UpdateUserName = model.UpdateUserName;)
                }
                else
                {
                    return new ErrorResult(Messages.DeleteAllError);
                }
                _contentDal.Update(item);
            }

            return new SuccessResult(Messages.DeleteAll);
        }

        public IResult ContentAdminUpdate(DTOAdminContentUpdate model)
        {
            var data = model == null ? null : _contentDal.Get(x => x.Id == model.Id && !x.IsDeleted);
            if (data == null)
            {
                return new ErrorResult(Messages.ContentNotFound);
            }
            var sitecheck = _siteDal.Get(x => x.Id == data.SiteId);
            var fileCheck = CheckUploads(model.Image, model.Medias?.Select(x => x?.File));
            if (!fileCheck.Success)
            {
                return fileCheck;
            }

            string fileN = _fileService.FileSave(model.Image, _fileService.ImagePath(sitecheck.Domain), "content");
            bool titleChanged = !string.IsNullOrWhiteSpace(model.Title) && model.Title.Trim() != data.Title;

            if (model.PageType != null)
                data.PageType = model.PageType;
            data.ImageUrl = fileN != null ? fileN : data.ImageUrl;
            if (model.IsPublished != null)
                data.IsPublished = (bool)model.IsPublished;
            if (model.LangCode != null)
                data.LangCode = model.LangCode;
            if (!string.IsNullOrWhiteSpace(model.Title))
                data.Title = model.Title.Trim();
            if (model.Body != null)
                data.Body = model.Body;
            if (model.Order != null)
                data.Order = (int)model.Order;
            if (model.AtTop != null)
                data.AtTop = (bool)model.AtTop;
            if (model.Category != null)
                data.Category = NormalizeCategory(model.Category);
            ApplyLink(data, model.ExternalLink, titleChanged);
            data.UserId = 1; // TODO : Tokendan gelen UserId gönderilecek
            data.UpdateDate = DateTime.Now;

            // Formda kalmayan ekler silinmiş sayılır; kalanlar güncellenir, yeni dosyalar eklenir.
            var getmedias = _mediaDal.GetAll(x => x.ContentId == data.Id && !x.IsDeleted);
            foreach (var item in getmedias)
            {
                item.IsDeleted = true;
            }

            if (model.Medias != null)
            {
                foreach (var item in model.Medias.Where(x => x != null))
                {
                    var mediaModel = getmedias.FirstOrDefault(x => x.Id == item.Id);
                    if (mediaModel != null)
                    {
                        mediaModel.IsDeleted = false;
                        mediaModel.Description = item.Description;
                        mediaModel.Order = item.Order;
                        mediaModel.Status = item.Status;
                        if (item.File != null)
                        {
                            mediaModel.URL = _fileService.FileSave(item.File, _fileService.ImagePath(sitecheck.Domain), "media");
                            mediaModel.MediaType = CheckFileExtension(item.File.FileName);
                        }
                    }
                    else if (item.File != null)
                    {
                        _mediaDal.Add(new Media
                        {
                            ContentId = data.Id,
                            Description = item.Description,
                            Order = item.Order,
                            Status = item.Status,
                            IsDeleted = false,
                            URL = _fileService.FileSave(item.File, _fileService.ImagePath(sitecheck.Domain), "media"),
                            MediaType = CheckFileExtension(item.File.FileName)
                        });
                    }
                }
            }

            _contentDal.Update(data);
            return new SuccessResult(Messages.ContentSuccessUpdated);
        }

        public IDataResult<DTOAdminContentPage> AdminGet(string domain, string lang, int take, int pageIndex)
        {
            var site = _siteDal.Get(x => x.Domain == domain);
            if (site == null)
            {
                return new ErrorDataResult<DTOAdminContentPage>(null, Messages.ForSiteNotFound);
            }
            var contents = _contentDal.GetAll(x => x.SiteId == site.Id && x.LangCode == lang && !x.IsDeleted)
                .OrderBy(x => x.Order).ThenByDescending(x => x.Id).ToList();

            //TODO : ATTOP işlemi nasıl yapılacak ? Araştır. 
            var page = take > 0 ? contents.Skip(Math.Max(pageIndex, 0) * take).Take(take) : contents;
            var result = new DTOAdminContentPage
            {
                TotalCount = contents.Count,
                DtoAdminContentList = page.Select(content => new DTOAdminContent()
                {
                    Id = content.Id,
                    CreateUser = content.CreateUserName,
                    UpdateUser = content.UpdateUserName,
                    Lang = content.LangCode,
                    Title = content.Title,
                    PublishDateTime = content.PublishDateTime,
                    Category = content.Category,
                    IsPublished = content.IsPublished,
                    PageType = content.PageType ?? EnumsPageType.Page,
                    Link = content.Link,
                    Order = content.Order,
                    AtTop = content.AtTop,
                    ImageUrl = content.ImageUrl
                }).ToList()
            };
            return new SuccessDataResult<DTOAdminContentPage>(result);
        }

        public IDataResult<DTOAdminContentDetail> AdminGetContent(int contentId)
        {
            var content = _contentDal.Get(x => x.Id == contentId && !x.IsDeleted);
            if (content == null)
            {
                return new ErrorDataResult<DTOAdminContentDetail>(null, Messages.ContentNotFound);
            }

            var result = new DTOAdminContentDetail
            {
                Id = content.Id,
                Lang = content.LangCode,
                Title = content.Title,
                Body = content.Body ?? "",
                ImageUrl = content.ImageUrl,
                PageType = content.PageType ?? EnumsPageType.Page,
                Category = content.Category,
                IsPublished = content.IsPublished,
                AtTop = content.AtTop,
                Order = content.Order,
                Link = content.Link ?? "",
                ExternalLink = IsExternalLink(content.Link) ? content.Link : null,
                Medias = _mediaDal.GetAll(x => x.ContentId == content.Id && !x.IsDeleted)
                    .OrderBy(x => x.Order)
                    .Select(item => new DTOGetContentMedia
                    {
                        Id = item.Id,
                        Description = item.Description,
                        MediaType = item.MediaType,
                        Status = item.Status,
                        File = item.URL,
                        Order = item.Order
                    }).ToList(),
                BlockList = _blockDal.GetAll(x => x.ContentId == content.Id && !x.IsDeleted)
                    .OrderBy(x => x.Order)
                    .Select(item => new DTOAdminContentBlock
                    {
                        Id = item.Id,
                        Username = item.UserName,
                        Subtitle = item.SubTitle,
                        Order = item.Order
                    }).ToList()
            };
            return new SuccessDataResult<DTOAdminContentDetail>(result);
        }

        public IDataResult<DTOGetContent> GetContent(int id)
        {
            var result = new DTOGetContent();
            var content = _contentDal.Get(x => x.Id == id && x.IsPublished && !x.IsDeleted);
            var medias = _mediaDal.GetAll().Where(x => x.ContentId == content.Id).ToList();
            if (content == null)
            {
                return new ErrorDataResult<DTOGetContent>(null, Messages.ContentNotFound);
            }
            else
            {
                result.Body = content.Body;
                result.Category = content.Category;
                result.Title = content.Title;
                result.PageType = content.PageType;
                result.PublishDateTime = content.PublishDateTime;
                foreach (var item in medias)
                {
                    result.Medias = new Medias
                    {
                        MediaType = item.MediaType,
                        MediaUrl = item.URL
                    };
                }
            }
            return new SuccessDataResult<DTOGetContent>(result);


        }

        public EnumsMediaType CheckFileExtension(string filename)
        {
            var extension = (Path.GetExtension(filename) ?? "").ToLowerInvariant();
            List<string> ImageExtensions = new List<string> { ".jpeg", ".jpg", ".png", ".gif" };
            List<string> FileExtensions = new List<string> { ".pdf", ".xlsx", ".xls", ".docx", ".doc", ".zip" };
            if (ImageExtensions.Contains(extension))
            {
                return EnumsMediaType.Image;
            }
            if (FileExtensions.Contains(extension))
            {
                return EnumsMediaType.File;
            }
            return EnumsMediaType.NotSupported;
        }

        // Liste görseli yalnızca resim olabilir; ekler resim ya da panelin kabul ettiği belge türlerinden olmalıdır.
        private IResult CheckUploads(IFormFile image, IEnumerable<IFormFile> mediaFiles)
        {
            if (image != null)
            {
                var result = BusinessRules.Run(GeneralFunctions.GeneralFunctions.CheckIfImageExtensionsAllow(image.FileName),
                    GeneralFunctions.GeneralFunctions.checkFileSize(image.Length));
                if (!result.Success)
                {
                    return result;
                }
            }
            foreach (var file in (mediaFiles ?? Enumerable.Empty<IFormFile>()).Where(x => x != null))
            {
                if (CheckFileExtension(file.FileName) == EnumsMediaType.NotSupported)
                {
                    return new ErrorResult(Messages.MediaTypeNotAllowed);
                }
                var size = GeneralFunctions.GeneralFunctions.checkFileSize(file.Length);
                if (!size.Success)
                {
                    return size;
                }
            }
            return new SuccessResult();
        }

        // Panel kategorisiz içerik için 0 gönderir.
        private static EnumsCategory? NormalizeCategory(EnumsCategory? category)
        {
            return category == null || (int)category == 0 ? null : category;
        }

        // Dış bağlantılar adres, site içi bağlantılar kısa addır (slug).
        private static bool IsExternalLink(string link)
        {
            return !string.IsNullOrEmpty(link) && (link.Contains('.') || link.Contains('/'));
        }

        /// <summary>
        /// İçeriğin bağlantısını belirler. Dış bağlantı verilmişse o kullanılır; aksi halde kısa ad
        /// yalnızca başlık değiştiğinde yeniden üretilir ki mevcut adresler bozulmasın. Kısa ad
        /// değişirse içeriğe bağlı menü öğeleri de yeni adrese taşınır.
        /// </summary>
        private void ApplyLink(Content data, string externalLink, bool titleChanged)
        {
            if (!string.IsNullOrWhiteSpace(externalLink))
            {
                data.ExternalLink = externalLink.Trim();
                data.Link = data.ExternalLink;
                return;
            }

            data.ExternalLink = null;
            if (!titleChanged && !string.IsNullOrEmpty(data.Link) && !IsExternalLink(data.Link))
            {
                return;
            }

            string slug = GeneralFunctions.GeneralFunctions.SlugLink(data.Title);
            string candidate = slug;
            int suffix = 2;
            while (_contentDal.Any(x => x.SiteId == data.SiteId && x.Link == candidate && x.Id != data.Id && !x.IsDeleted))
            {
                candidate = slug + "-" + suffix++;
            }
            data.Link = candidate;

            if (data.Id > 0)
            {
                foreach (var menu in _menuItemDal.GetAll(x => x.ContentId == data.Id && !x.IsDeleted))
                {
                    menu.URL = candidate;
                    _menuItemDal.Update(menu);
                }
            }
        }

        public IDataResult<DTOContentGet> ContentGet(string domain, string slug)
        {
            var content = _contentDal.Get(x => x.Site.Domain == domain && x.Link == slug && x.IsPublished && !x.IsDeleted);
            if (content == null)
            {
                return new ErrorDataResult<DTOContentGet>(null, Messages.ContentNotFound);
            }

            var result = new DTOContentGet
            {
                Title = content.Title,
                Body = content.Body,
                ImageUrl = content.ImageUrl,
                // Kategorisi olmayan içerikler düz sayfadır.
                Category = content.Category ?? 0,
                PageType = content.PageType ?? EnumsPageType.Page
            };

            result.Medias = _mediaDal.GetAll(x => x.ContentId == content.Id && x.Status && !x.IsDeleted)
                .OrderBy(x => x.Order)
                .Select(item => new DTOContentMedia
                {
                    MediaType = item.MediaType,
                    Description = item.Description,
                    Order = item.Order,
                    Path = item.URL
                }).ToList();

            if (result.PageType == EnumsPageType.Block)
            {
                // Kartlardaki ad ve fotoğraf sitenin kişi dizininden gelir; blok yalnızca kullanıcı adını tutar.
                var people = _personalDal.GetAll(x => x.SiteId == content.SiteId).ToDictionary(x => x.UserName ?? "", x => x);
                result.Blocks = _blockDal.GetAll(x => x.ContentId == content.Id && !x.IsDeleted)
                    .OrderBy(x => x.Order)
                    .Select(block =>
                    {
                        people.TryGetValue(block.UserName ?? "", out var person);
                        return new DTOContentBlockCard
                        {
                            FullName = person == null ? block.UserName : $"{person.Title} {person.Name} {person.SurName}".Trim(),
                            SubTitle = block.SubTitle,
                            PhotoUrl = person?.PhotoUrl,
                            Link = null
                        };
                    }).ToList();
            }
            return new SuccessDataResult<DTOContentGet>(result);
        }

        public IResult BlockContentCreate(DTOBLockContentCreate model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
            {
                return new ErrorResult(Messages.ContentTitleRequired);
            }
            var siteCheck = _siteDal.Get(x => x.Domain == model.Domain);
            if (siteCheck == null)
            {
                return new ErrorResult(Messages.ForSiteNotFound);
            }

            var data = _mapper.Map<Content>(model);
            data.SiteId = siteCheck.Id;
            data.UserId = 1;
            data.Title = model.Title.Trim();
            data.PublishDateTime = DateTime.Now;
            data.IsPublished = model.IsPublished;
            data.LangCode = model.LangCode;
            data.PageType = EnumsPageType.Block;
            ApplyLink(data, null, true);

            _contentDal.Add(data);

            if (model.BlockList != null)
            {
                foreach (var item in model.BlockList.Where(x => !string.IsNullOrWhiteSpace(x?.UserName)))
                {
                    _blockDal.Add(new Block
                    {
                        ContentId = data.Id,
                        SubTitle = item.SubTitle,
                        UserName = item.UserName,
                        Order = item.Order
                    });
                }
            }

            return new SuccessResult(Messages.ContentSuccessAdded);
        }

        public IResult BlockContentUpdate(DTOBLockContentUpdate model)
        {
            var data = model == null ? null : _contentDal.Get(x => x.Id == model.ContentId && !x.IsDeleted);
            if (data == null)
            {
                return new ErrorResult(Messages.ContentNotFound);
            }

            bool titleChanged = !string.IsNullOrWhiteSpace(model.Title) && model.Title.Trim() != data.Title;
            if (model.LangCode != null)
                data.LangCode = model.LangCode;
            if (!string.IsNullOrWhiteSpace(model.Title))
                data.Title = model.Title.Trim();
            ApplyLink(data, null, titleChanged);
            data.IsPublished = model.IsPublished;

            data.UserId = 1; // TODO : Tokendan gelen UserId gönderilecek
            data.UpdateDate = DateTime.Now;

            // Formda kalmayan bloklar silinmiş sayılır.
            var getBlocks = _blockDal.GetAll(x => x.ContentId == data.Id && !x.IsDeleted);
            foreach (var item in getBlocks)
            {
                item.IsDeleted = true;
            }

            if (model.BlockList != null)
            {
                foreach (var item in model.BlockList.Where(x => !string.IsNullOrWhiteSpace(x?.UserName)))
                {
                    var blockModel = getBlocks.FirstOrDefault(x => x.Id == item.Id);
                    if (blockModel != null)
                    {
                        blockModel.IsDeleted = false;
                        blockModel.Order = item.Order;
                        blockModel.UserName = item.UserName;
                        blockModel.SubTitle = item.SubTitle;
                    }
                    else
                    {
                        _blockDal.Add(new Block
                        {
                            ContentId = data.Id,
                            UserName = item.UserName,
                            Order = item.Order,
                            SubTitle = item.SubTitle,
                            IsDeleted = false
                        });
                    }
                }
            }

            _contentDal.Update(data);
            return new SuccessResult(Messages.ContentSuccessUpdated);
        }

        public IDataResult<DTOBlockContentGetAll> BlockContentGetAll(int Contentid)
        {
            var result = new DTOBlockContentGetAll();
            var blockList = new List<DTOBlockListUpdate>();

            var content = _contentDal.Get(x => x.Id == Contentid && !x.IsDeleted);
            var blocks = _blockDal.GetAll().Where(x => x.ContentId == content.Id && !x.IsDeleted).ToList();


            result.Title = content.Title;
            result.LangCode = content.LangCode;
            if (blocks.Count > 0)
            {
                foreach (var item in blocks)
                {
                    var veri = new DTOBlockListUpdate
                    {
                        Id = item.Id,
                        SubTitle = item.SubTitle,
                        Order = item.Order,
                        UserName = item.UserName
                    };
                    blockList.Add(veri);
                }
                result.BlockList = blockList;
            }
            else
            {
                return new ErrorDataResult<DTOBlockContentGetAll>(null, Messages.ErrorGet);
            }
            return new SuccessDataResult<DTOBlockContentGetAll>(result);
        }

        public IDataResult<List<DTOAdminMenuItemGetContentList>> AdminGetContentList(string domain, string langCode)
        {
            var result = new List<DTOAdminMenuItemGetContentList>();
            try
            {

                var site = _siteDal.Get(x => x.Domain == domain);

                var contentlist = _contentDal.GetAll().Where(x => x.SiteId == site.Id && x.LangCode == langCode && !x.IsDeleted && x.IsPublished).OrderBy(x => x.Order).ToList();
                if (contentlist != null)
                {
                    foreach (var item in contentlist)
                    {
                        var dtolist = new DTOAdminMenuItemGetContentList()
                        {
                            ContentId = item.Id,
                            Slug = item.Link,
                            Title = item.Title
                        };
                        result.Add(dtolist);

                    }
                }
                return new SuccessDataResult<List<DTOAdminMenuItemGetContentList>>(result);
            }
            catch (Exception e)
            {
                return new ErrorDataResult<List<DTOAdminMenuItemGetContentList>>(null, e.Message);
            }
        }

    }
}
