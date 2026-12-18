using AutoMapper;
using Business.Abstract;
using Core.Enums;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Site;
using Entity.Concreate;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

using IResult = Core.Utilities.Result.IResult;

namespace Business.Concreate
{
    public class SiteManager : ISiteService
    {
        private readonly ISiteDal _siteDal;
        private readonly ISliderItemDal _sliderItemDal;
        private readonly IContentDal _contentDal;
        private readonly IUserSiteDal _userSiteDal;
        private readonly ITemplateDal _templateDal;
        private readonly IUserDal _userDal;
        private readonly ICampaignDal _campaignDal;
        private readonly IPublicationDal _publicationDal;
        private readonly IServiceDal _serviceDal;
        private readonly INumberDal _numberDal;
        private readonly INumberItemDal _numberItemDal;
        private readonly IMapper _mapper;
        public SiteManager(ISiteDal site, IUserSiteDal userSiteDal, IUserDal userDal, IMapper mapper, ITemplateDal templateDal, ISliderItemDal sliderItemDal,
            IContentDal contentDal, ICampaignDal campaignDal, IPublicationDal publicationDal, IServiceDal serviceDal, INumberDal numberDal, INumberItemDal numberItemDal)
        {
            _publicationDal = publicationDal;
            _serviceDal = serviceDal;
            _siteDal = site;
            _userDal = userDal;
            _userSiteDal = userSiteDal;
            _mapper = mapper;
            _templateDal = templateDal;
            _sliderItemDal = sliderItemDal;
            _contentDal = contentDal;
            _campaignDal = campaignDal;
            _numberDal = numberDal;
            _numberItemDal = numberItemDal;
        }
        public IResult SiteCreate(DTOSiteCreate model)
        {   //data.CreateUserName=model.UserName  //TODO : Burası token'dan gelen kullanıcı bilgisi dahil edilecek.

            if (model != null)
            {
                var check = CheckSite(model.Title, model.Domain, model.TemplateId);
                if (!check.Success)
                {
                    return check;
                }
                model.Domain = model.Domain.Trim().ToLowerInvariant();
                model.Users ??= new List<UserModel>();
                var data = _mapper.Map<Site>(model);
                data.ThemeColor = NormalizeColor(model.ThemeColor);

                if (!_siteDal.Any(x => x.Domain == data.Domain))
                {
                    _siteDal.Add(data);

                    foreach (var item in model.Users)
                    {
                        if (item.Username == "" || item == null)
                        {
                            return new ErrorResult(Messages.UserNotNull);
                        }
                        var user = _userDal.Get(x => x.UserName == _siteDal.DataControl(item.Username));
                        if (user == null)
                        {
                            var newUser = new User
                            {
                                Status = true,
                                UserName = _siteDal.DataControl(item.Username.ToLower()),
                                Email = _siteDal.DataControl(item.Username.ToLower()) + Messages.DefaultEmailDomain,
                                Role = Entity.Concreate.Role.Editor
                            };
                            _userDal.Add(newUser);
                            _userSiteDal.AddUserSiteAsSite(newUser.Id, data.Id);
                        }
                        else
                        {
                            if (!_userSiteDal.Any(x => x.UserId == user.Id && x.SiteId == data.Id))
                            {
                                _userSiteDal.AddUserSiteAsSite(user.Id, data.Id);
                            }

                        }
                    }
                }
                else
                {
                    return new ErrorResult(Messages.CurrentSiteMessage);
                }

            }
            return new SuccessResult(Messages.SiteCreateMessage);
        }
        // Site adı ve alan adı zorunludur; şablon tanımlı şablonlardan biri olmalıdır.
        private IResult CheckSite(string title, string domain, int templateId)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(domain))
            {
                return new ErrorResult(Messages.SiteTitleDomainRequired);
            }
            // Alan adı bir alt alan adı olarak kullanılabilmelidir (nova.ornek.com): tek bir DNS etiketi.
            if (!System.Text.RegularExpressions.Regex.IsMatch(domain.Trim().ToLowerInvariant(), "^[a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?$"))
            {
                return new ErrorResult(Messages.SiteDomainInvalid);
            }
            if (!_templateDal.Any(x => x.Id == templateId))
            {
                return new ErrorResult(Messages.TemplateNotFound);
            }
            return new SuccessResult();
        }

        public IResult SiteUpdate(DTOSiteUpdate model)
        {
            if (model.Id != null)
            {
                var check = CheckSite(model.Title, model.Domain, model.TemplateId);
                if (!check.Success)
                {
                    return check;
                }
                model.Domain = model.Domain.Trim().ToLowerInvariant();
                model.Users ??= new List<UserModel>();
                if (_siteDal.Any(x => x.Domain == model.Domain && x.Id != model.Id))
                {
                    return new ErrorResult(Messages.CurrentSiteMessage);
                }
                var data = _siteDal.Get(x => x.Id == model.Id);
                var usersites = _userSiteDal.GetAll(x => x.SiteId == model.Id);

                foreach (var usersite in usersites)
                {
                    usersite.Status = false;
                    _userSiteDal.Update(usersite);
                }
                List<User> finalUsers = new List<User>();
                if (data != null)
                {
                    data.Title = model.Title;
                    data.Domain = model.Domain;
                    data.TemplateId = model.TemplateId;
                    data.ThemeColor = NormalizeColor(model.ThemeColor);
                    data.Status = model.Status;
                    data.UpdateDate = DateTime.Now;
                    //TODO: UpdateUser ata
                    foreach (var username in model.Users)
                    {
                        var user = _userDal.Get(x => x.UserName == _siteDal.DataControl(username.Username));
                        if (user == null)
                        {
                            var newUser = new User
                            {
                                Status = true,
                                UserName = _siteDal.DataControl(username.Username.ToLower()),
                                Email = _siteDal.DataControl(username.Username.ToLower()) + Messages.DefaultEmailDomain,
                                Role = Entity.Concreate.Role.Editor
                            };
                            _userDal.Add(newUser);
                            //_userSiteDal.AddUserSiteAsSite(newUser.Id, data.Id);
                            finalUsers.Add(newUser);
                        }
                        else
                        {
                            finalUsers.Add(user);
                        }

                    }
                    foreach (var finalUser in finalUsers)
                    {

                        var sites = _userSiteDal.Get(x => x.UserId == finalUser.Id && x.SiteId == model.Id);
                        if (sites != null)
                        {
                            sites.Status = true;
                            _userSiteDal.Update(sites);
                        }
                        else
                        {
                            _userSiteDal.Add(new UserSite
                            {
                                SiteId = model.Id,
                                UserId = finalUser.Id
                            });
                        }


                    }

                    _siteDal.Update(data);
                }
                else
                {
                    return new ErrorResult(Messages.CurrentSiteMessage);
                }
            }
            else
            {
                return new ErrorResult(Messages.SiteIdNotFound);
            }
            return new SuccessResult(Messages.SiteUpdateMessage);

        }

        public IDataResult<List<DTOSite>> GetAll()
        {
            var resultList = new List<DTOSite>();
            var site = _siteDal.GetAll();
            foreach (var item in site)
            {
                var dtoSite = new DTOSite()
                {
                    Id = item.Id,
                    Domain = item.Domain,
                    Status = item.Status, // Eğerki  pasif siteler gözüksün istenmiyorsa listelemede bunu da kontrol ettirmek gerekir
                    Title = item.Title,
                    ThemeColor = NormalizeColor(item.ThemeColor),
                    TemplateId = item.TemplateId

                };
                var usersites = _userSiteDal.GetAll(x => x.SiteId == item.Id).ToList();
                if (usersites.Count > 0)
                {
                    var users = new List<UserModel>();
                    foreach (var userSite in usersites)
                    {
                        var user = _userDal.Get(t => t.Id == userSite.UserId);

                        var newUser = new UserModel
                        {
                            Username = user.UserName,
                            Status = userSite.Status
                        };

                        if (!user.Status)
                        {
                            newUser.Status = false;
                        }

                        users.Add(newUser);
                    }

                    dtoSite.Users = users;
                }
                resultList.Add(dtoSite);
            }
            return new SuccessDataResult<List<DTOSite>>(resultList);
        }

        public IDataResult<DTOTemplatesofSite> GetTemplate(string domain)
        {
            if (domain == null)
            {
                //todo : Domain boş olamaz.. Hatası fırlat
            }
            var result = _siteDal.Get(x => x.Domain == domain);
            var template = _templateDal.Get(t => t.Id == result.TemplateId);
            var DtoTempList = new DTOTemplatesofSite();
            DtoTempList.SiteId = result.Id;
            DtoTempList.TemplateId = template.Id;
            DtoTempList.TemplateName = template.Name;
            return new SuccessDataResult<DTOTemplatesofSite>(DtoTempList);

        }

        public IDataResult<DTOGetMainPage> GetMainPage(string domain, string lang, int sliderLimit, int contentLimit)
        {
            var site = _siteDal.Get(x => x.Domain == domain);
            var result = new DTOGetMainPage();
            var Nowdate = DateTime.Now.Year;
            var contentlist = new List<ContentModel>();
            if (domain == null || lang == null)
            {
                return new ErrorDataResult<DTOGetMainPage>(null, Messages.DomainNotFound);
            }
            else
            {
                
                if (site == null)
                {
                    return new ErrorDataResult<DTOGetMainPage>(null, Messages.DomainNotFound);
                }
                else
                {
                    switch (site.TemplateId)
                    {
                        case 1:
                            //Anasayfa için : Slider, Syposium, Publication, Announcement , Activity, News , Number, Service
                            
                            var numbers = _numberDal.GetAll().Where(x => x.SiteId == site.Id && x.LangCode == lang && x.Status)
                                .OrderBy(x => x.Order)
                                .ThenBy(x => x.CreateDate)
                                .Select(x => new NumberModel()
                                {
                                    Id = x.Id,
                                    Count = x.Count,
                                    Title = x.Title,
                                    TitlePlural = x.TitlePlural,
                                    Body = x.Body,
                                    NumberItems = null
                                }).ToList();

                            foreach (var item in numbers)
                            {
                                var numberitems = _numberItemDal.GetAll().Where(x => x.NumberId == item.Id && x.Status)
                         .OrderBy(x => x.Order)
                         .Select(x => new NumberItemModel
                         {
                             Description = x.Description,
                             IsExist = x.IsExist,
                             Count = x.Count,
                             Gender = x.Gender
                         }).ToList();
                                item.NumberItems = numberitems;
                                                }


                            var services = _serviceDal.GetAll()
                                .Where(x => x.SiteId == site.Id && !x.IsDeleted && x.LangCode==lang && x.IsPublished)
                                .OrderBy(t => t.Order)
                                .ThenBy(y => y.CreateDate)
                                .Select(x => new ServiceModel()
                                {
                                    ImageUrl = x.ImageUrl,
                                    Link = x.Link
                                }).ToList();

                            var publications = _publicationDal.GetAll()
                                .Where(x => x.SiteId == site.Id && x.IsPublished && !x.IsDeleted && x.LangCode == lang)
                                .OrderBy(t => t.CreateDate)
                                .Select(x => new PublicationModel()
                                {
                                    Title = x.Title,
                                    ImageUrl = x.ImageUrl,
                                    Link = x.Link
                                }).ToList();

                            var sliders = _sliderItemDal.GetAll()
                      .Where(x => x.SiteId == site.Id && x.IsPublished && !x.IsDeleted && x.LangCode == lang)
                      .OrderBy(t => t.Order)
                      .ThenBy(y => y.CreateDate)
                      .Take(sliderLimit)
                      .Select(x => new SliderModel()
                      {
                          Title = x.Title,
                          Caption = x.Caption,
                          ImageUrl = x.ImageUrl,
                          Link = x.Link
                      }).ToList();

                            var date = new DateTime(Nowdate, 01, 01, 0, 0, 0);
                            var campaigns = _campaignDal.GetAll().Where(x => x.SiteId == site.Id && x.LangCode == lang && x.IsPublished && !x.IsDeleted && (x.StartDate >= date || x.FinishDate >= date)).OrderBy(t => t.StartDate).Select(x => new CampaignModel()
                            {
                                Title = x.Title,
                                StartDate = x.StartDate,
                                FinishDate = x.FinishDate,
                                ImageUrl = x.ImageUrl,
                                Link = x.Link
                            }).ToList();

                            var contents = _contentDal.GetAll().Where(x => x.SiteId == site.Id && !x.IsDeleted && x.LangCode==lang).ToList();
                            List<ContentModel> annotions = GetContentsByCategoryId(contentLimit, contents, EnumsCategory.Duyuru);
                            List<ContentModel> activity = GetContentsByCategoryId(contentLimit, contents, EnumsCategory.Etkinlik);
                            List<ContentModel> news = GetContentsByCategoryId(contentLimit, contents, EnumsCategory.Haber);


                            foreach (var item in annotions)
                            {
                                contentlist.Add(item);
                            }
                            foreach (var item in news)
                            {
                                contentlist.Add(item);
                            }
                            foreach (var item in activity)
                            {
                                contentlist.Add(item);
                            }

                            result.Sliders = sliders;
                            result.Contents = contentlist;
                            result.Campaigns = campaigns;
                            result.Publications = publications;
                            result.Services = services;
                            result.Numbers = numbers;
                            break;
                        case 2:
                        case 3:
                        case 4:

                            var sliders2 = _sliderItemDal.GetAll()
                      .Where(x => x.SiteId == site.Id && x.IsPublished && !x.IsDeleted && x.LangCode == lang)
                      .OrderBy(t => t.Order)
                      .ThenBy(y => y.CreateDate)
                      .Take(sliderLimit)
                      .Select(x => new SliderModel()
                      {
                          Title = x.Title,
                          Caption = x.Caption,
                          ImageUrl = x.ImageUrl,
                          Link = x.Link
                      }).ToList();

                       

                            var contents2 = _contentDal.GetAll().Where(x=>x.SiteId==site.Id && !x.IsDeleted && x.LangCode == lang).ToList();
                            List<ContentModel> annotions2 = GetContentsByCategoryId(contentLimit, contents2, EnumsCategory.Duyuru);
                            List<ContentModel> activity2 = GetContentsByCategoryId(contentLimit, contents2, EnumsCategory.Etkinlik);
                            List<ContentModel> news2 = GetContentsByCategoryId(contentLimit, contents2, EnumsCategory.Haber);


                            foreach (var item in annotions2)
                            {
                                contentlist.Add(item);
                            }
                            foreach (var item in news2)
                            {
                                contentlist.Add(item);
                            }
                            foreach (var item in activity2)
                            {
                                contentlist.Add(item);
                            }

                            result.Sliders = sliders2;
                            result.Contents = contentlist; //TODO : COntentList kontrol et! 
                            break;
                        default:
                            break;
                    }

                }

            }

            return new SuccessDataResult<DTOGetMainPage>(result);
        }

        // Bir kategorinin ana sayfada gösterilecek içerikleri: üste sabitlenenler önce gelir.
        // Etkinlikler en yakın tarihten, haber ve duyurular en yeniden başlar.
        private static List<ContentModel> GetContentsByCategoryId(int contentLimit, List<Content> contents, EnumsCategory category)
        {
            var items = contents.Where(t => t.Category == category && t.IsPublished && !t.IsDeleted)
                .OrderByDescending(t => t.AtTop).ThenBy(t => t.Order);
            var sorted = category == EnumsCategory.Etkinlik
                ? items.ThenBy(t => t.PublishDateTime)
                : items.ThenByDescending(t => t.PublishDateTime);

            return sorted.Take(contentLimit > 0 ? contentLimit : 10)
                .Select(x => new ContentModel()
                {
                    ExternalLink = x.ExternalLink,
                    Link = x.Link,
                    Title = x.Title,
                    ImageUrl = x.ImageUrl,
                    Category = (int)x.Category,
                    PublishDate = x.PublishDateTime,
                    AtTop = x.AtTop
                }).ToList();
        }

        public const string DefaultThemeColor = "#ff5a3c";

        // Renk yalnızca #rrggbb biçiminde kabul edilir; değer doğrudan CSS'e yazıldığı için başka hiçbir şey geçmez.
        public static string NormalizeColor(string color)
        {
            color = color?.Trim();
            return color != null && System.Text.RegularExpressions.Regex.IsMatch(color, "^#[0-9a-fA-F]{6}$")
                ? color.ToLowerInvariant()
                : DefaultThemeColor;
        }
    }
}
