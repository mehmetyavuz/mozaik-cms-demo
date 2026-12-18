using Business.Abstract;
using Core.Enums;
using Core.Utilities.Messages;
using Core.Utilities.Result;
using DataAccess.Abstract;
using DataAccess.DTO.Content;
using Entity.Concreate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;

namespace Business.Concreate
{
    public class PublicContentManager : IPublicContentService
    {
        private const int MaxPageSize = 50;

        private static readonly EnumsCategory[] NewsSiteCategories =
        {
            EnumsCategory.Gündem, EnumsCategory.Eğitim, EnumsCategory.Sağlık, EnumsCategory.Spor
        };

        private readonly ISiteDal _siteDal;
        private readonly IContentDal _contentDal;

        public PublicContentManager(ISiteDal siteDal, IContentDal contentDal)
        {
            _siteDal = siteDal;
            _contentDal = contentDal;
        }

        public IDataResult<DTOSiteTemplate> GetTemplate(string domain)
        {
            var site = _siteDal.Get(x => x.Domain == domain && x.Status);
            if (site == null)
            {
                return new ErrorDataResult<DTOSiteTemplate>(null, Messages.ForSiteNotFound);
            }
            return new SuccessDataResult<DTOSiteTemplate>(new DTOSiteTemplate
            {
                SiteId = site.Id,
                TemplateId = site.TemplateId,
                Name = site.Title,
                ThemeColor = SiteManager.NormalizeColor(site.ThemeColor)
            });
        }

        public IDataResult<DTOContentPagedList> GetByCategory(string domain, string lang, int category, int take, int pageIndex)
        {
            var site = _siteDal.Get(x => x.Domain == domain && x.Status);
            if (site == null || !Enum.IsDefined(typeof(EnumsCategory), category))
            {
                return new ErrorDataResult<DTOContentPagedList>(null, Messages.ForSiteNotFound);
            }

            var wanted = (EnumsCategory)category;
            var all = Published(site.Id, lang).Where(x => x.Category == wanted).ToList();
            return new SuccessDataResult<DTOContentPagedList>(new DTOContentPagedList
            {
                Total = all.Count,
                ContentList = Page(Sorted(all), take, pageIndex).Select(x => new DTOContentListItem
                {
                    Title = x.Title,
                    Link = x.Link,
                    PublishDate = x.PublishDateTime
                }).ToList()
            });
        }

        public IDataResult<DTOSearchResult> Search(string domain, string lang, string query, int take, int pageIndex)
        {
            var empty = new DTOSearchResult { SearchItems = new List<DTOSearchItem>(), Total = 0 };
            var site = _siteDal.Get(x => x.Domain == domain && x.Status);
            if (site == null || string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2)
            {
                return new SuccessDataResult<DTOSearchResult>(empty);
            }

            // Türkçe büyük/küçük harf (İ/ı) veritabanında doğru karşılaştırılmadığı için eşleştirme bellekte yapılır.
            var culture = new System.Globalization.CultureInfo("tr-TR");
            string needle = query.Trim().ToLower(culture);
            var matches = Published(site.Id, lang)
                .Select(x => new { Content = x, Text = PlainText(x.Body) })
                .Where(x => (x.Content.Title ?? "").ToLower(culture).Contains(needle) || x.Text.ToLower(culture).Contains(needle))
                .Select(x => x)
                .ToList();

            var ordered = matches.OrderByDescending(x => x.Content.PublishDateTime).ToList();
            return new SuccessDataResult<DTOSearchResult>(new DTOSearchResult
            {
                Total = ordered.Count,
                SearchItems = Page(ordered, take, pageIndex).Select(x => new DTOSearchItem
                {
                    Title = x.Content.Title,
                    Body = x.Text.Length > 180 ? x.Text.Substring(0, 180) + "…" : x.Text,
                    Link = IsExternal(x.Content.Link) ? x.Content.Link : $"/{x.Content.LangCode}/icerik/{x.Content.Link}"
                }).ToList()
            });
        }

        public IDataResult<List<DTONewsItem>> GetNewsList(string domain, string lang, int count)
        {
            var site = _siteDal.Get(x => x.Domain == domain && x.Status);
            if (site == null)
            {
                return new SuccessDataResult<List<DTONewsItem>>(new List<DTONewsItem>());
            }
            var news = Sorted(Published(site.Id, lang).Where(x => x.Category == EnumsCategory.Haber))
                .Take(Clamp(count, 6)).Select(ToNewsItem).ToList();
            return new SuccessDataResult<List<DTONewsItem>>(news);
        }

        public IDataResult<List<DTONewsCategoryRow>> GetNewsMainPage(string domain, string lang, int count)
        {
            var rows = new List<DTONewsCategoryRow>();
            var site = _siteDal.Get(x => x.Domain == domain && x.Status);
            if (site == null)
            {
                return new SuccessDataResult<List<DTONewsCategoryRow>>(rows);
            }

            var published = Published(site.Id, lang).ToList();
            foreach (var category in NewsSiteCategories)
            {
                var news = Sorted(published.Where(x => x.Category == category)).Take(Clamp(count, 3)).Select(ToNewsItem).ToList();
                if (news.Count > 0)
                {
                    rows.Add(new DTONewsCategoryRow { Category = category.ToString(), CategoryId = (int)category, News = news });
                }
            }
            return new SuccessDataResult<List<DTONewsCategoryRow>>(rows);
        }

        private IEnumerable<Content> Published(int siteId, string lang)
        {
            return _contentDal.GetAll(x => x.SiteId == siteId && x.LangCode == lang && x.IsPublished && !x.IsDeleted);
        }

        // Üste sabitlenenler önce, sonra en yeni içerik.
        private static IEnumerable<Content> Sorted(IEnumerable<Content> contents)
        {
            return contents.OrderByDescending(x => x.AtTop).ThenByDescending(x => x.PublishDateTime);
        }

        private static IEnumerable<T> Page<T>(IEnumerable<T> items, int take, int pageIndex)
        {
            int size = Clamp(take, 10);
            return items.Skip(Math.Max(pageIndex, 0) * size).Take(size);
        }

        private static int Clamp(int value, int fallback)
        {
            return value <= 0 ? fallback : Math.Min(value, MaxPageSize);
        }

        private static DTONewsItem ToNewsItem(Content content)
        {
            return new DTONewsItem
            {
                Title = content.Title,
                Image = content.ImageUrl,
                ImageUrl = content.ImageUrl,
                Link = content.Link,
                PublishDate = content.PublishDateTime
            };
        }

        private static bool IsExternal(string link)
        {
            return link != null && link.Contains('.');
        }

        private static string PlainText(string html)
        {
            if (string.IsNullOrEmpty(html))
            {
                return "";
            }
            var text = Regex.Replace(html, "<[^>]+>", " ");
            return Regex.Replace(WebUtility.HtmlDecode(text), @"\s+", " ").Trim();
        }
    }
}
