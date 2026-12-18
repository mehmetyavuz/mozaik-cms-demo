using Core.Enums;
using DataAccess.Concreate.EntityFramework;
using Entity.Concreate;
using Entity.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace WebApi.Demo
{
    /// <summary>
    /// Demo şablon veritabanını birbirinden bağımsız dört kiracıyla doldurur: her ana sayfa
    /// şablonundan bir site. Buradaki kurum ve kişi adlarının hepsi uydurmadır.
    /// </summary>
    public static class DemoSeeder
    {
        private static readonly DateTime Today = DateTime.Today;

        public static void Seed(Context db)
        {
            var templates = new[] { "Kurumsal", "Yayın", "Vitrin", "Topluluk" }
                .Select(name => new Template { Name = name }).ToList();
            db.Templates.AddRange(templates);
            db.SaveChanges();

            var nova = new Site { Domain = "nova", Title = "Nova Robotik", ThemeColor = "#ff5a3c", TemplateId = templates[0].Id };
            var pusula = new Site { Domain = "pusula", Title = "Pusula Gazetesi", ThemeColor = "#e11d74", TemplateId = templates[1].Id };
            var defne = new Site { Domain = "defne", Title = "Defne Kahve", ThemeColor = "#0f9d7a", TemplateId = templates[2].Id };
            var kanat = new Site { Domain = "kanat", Title = "Kanat Derneği", ThemeColor = "#e69500", TemplateId = templates[3].Id };
            db.Sites.AddRange(nova, pusula, defne, kanat);

            // "demo" platform yöneticisidir ve her kiracıya girebilir; "editor" yalnızca tek bir kiracının editörüdür.
            var admin = new User { UserName = "demo", Email = "demo@mozaik.example", Role = Role.Admin, Status = true };
            var editor = new User { UserName = "editor", Email = "editor@mozaik.example", Role = Role.Editor, Status = true };
            db.Users.AddRange(admin, editor);
            db.SaveChanges();

            foreach (var site in new[] { nova, pusula, defne, kanat })
            {
                db.UserSites.Add(new UserSite { UserId = admin.Id, SiteId = site.Id, Status = true });
            }
            db.UserSites.Add(new UserSite { UserId = editor.Id, SiteId = defne.Id, Status = true });

            SeedNova(db, nova, admin);
            SeedPusula(db, pusula, admin);
            SeedDefne(db, defne, admin);
            SeedKanat(db, kanat, admin);
            db.SaveChanges();
        }

        // ------------------------------------------------------- Nova Robotik (Kurumsal)

        private static void SeedNova(Context db, Site site, User user)
        {
            AddPeople(db, site, new[]
            {
                ("Elif", "Aydoğan", "eaydogan"), ("Kerem", "Soylu", "ksoylu"),
                ("Derin", "Akça", "dakca"), ("Tolga", "Erim", "terim")
            });

            foreach (var lang in Languages)
            {
                bool tr = lang == "tr";
                string suffix = tr ? "" : "-en";
                var pages = new Dictionary<string, Content>();
                foreach (var (slug, title, intro) in tr ? NovaPagesTr : NovaPagesEn)
                {
                    pages[slug] = AddPage(db, site, user, lang, slug, title, intro, gallery: slug == "hikayemiz" || slug == "our-story");
                }

                var team = AddTeamPage(db, site, user, lang, tr ? "Ekip" : "Team", tr ? "ekip" : "team", tr
                    ? new[] { "Kurucu Ortak, CEO", "Kurucu Ortak, CTO", "Tasarım Direktörü", "Operasyon Direktörü" }
                    : new[] { "Co-founder, CEO", "Co-founder, CTO", "Design Director", "Operations Director" });
                pages[team.Link] = team;

                // Üç seviyeli mega menü
                int order = 0;
                foreach (var top in tr ? NovaMenuTr : NovaMenuEn)
                {
                    var topItem = AddMenu(db, site, lang, 0, top.Title, null, null, ++order);
                    int groupOrder = 0;
                    foreach (var group in top.Groups)
                    {
                        var groupItem = AddMenu(db, site, lang, topItem.Id, group.Title, null, null, ++groupOrder);
                        int leafOrder = 0;
                        foreach (var slug in group.Slugs)
                        {
                            if (slug.StartsWith("http"))
                            {
                                AddMenu(db, site, lang, groupItem.Id, tr ? "Geliştirici Belgeleri" : "Developer Docs", slug, null, ++leafOrder);
                            }
                            else
                            {
                                AddMenu(db, site, lang, groupItem.Id, pages[slug].Title, null, pages[slug].Id, ++leafOrder);
                            }
                        }
                    }
                }

                var slides = tr ? NovaSlidesTr : NovaSlidesEn;
                for (int i = 0; i < slides.Length; i++)
                {
                    var item = AddArticle(db, site, user, lang, EnumsCategory.Haber, slides[i].Title, slides[i].Caption, i * 4 + 1,
                        $"{site.Domain}/seed/news-{i + 1:00}.svg");
                    db.SliderItems.Add(new SliderItem
                    {
                        SiteId = site.Id, LangCode = lang, Title = slides[i].Title, Caption = slides[i].Caption,
                        ImageUrl = $"{site.Domain}/seed/slider-{i + 1}.svg", Link = $"/{lang}/icerik/{item.Link}",
                        IsPublished = true, Order = i + 1
                    });
                }

                AddArticles(db, site, user, lang, EnumsCategory.Haber, tr ? NovaNewsTr : NovaNewsEn, firstImage: slides.Length + 1);
                AddArticles(db, site, user, lang, EnumsCategory.Etkinlik, tr ? NovaEventsTr : NovaEventsEn);
                AddArticles(db, site, user, lang, EnumsCategory.Duyuru, tr ? NovaAnnouncementsTr : NovaAnnouncementsEn);

                // Hızlı erişim, kampanya ve yayın görselleri başlığı kendi üzerinde taşır; her dilin kendi görseli vardır.
                for (int i = 0; i < 8; i++)
                {
                    db.Services.Add(new Service
                    {
                        SiteId = site.Id, LangCode = lang, ImageUrl = $"{site.Domain}/seed/service-{i + 1}{suffix}.svg",
                        Link = "https://example.org/nova/" + (i + 1), IsPublished = true, Order = i + 1
                    });
                }

                var numbers = tr ? NovaNumbersTr : NovaNumbersEn;
                for (int i = 0; i < numbers.Length; i++)
                {
                    db.Numbers.Add(new Number
                    {
                        SiteId = site.Id, LangCode = lang, Count = numbers[i].Count, Title = numbers[i].Title,
                        TitlePlural = numbers[i].Title, Body = numbers[i].Body, Order = i + 1, Status = true
                    });
                }

                var campaigns = tr
                    ? new[] { ("Açık Kapı Günü", 25, 1), ("Robotik Yaz Atölyesi", 48, 5), ("Otomasyon Zirvesi", 80, 2) }
                    : new[] { ("Open House Day", 25, 1), ("Robotics Summer Workshop", 48, 5), ("Automation Summit", 80, 2) };
                for (int i = 0; i < campaigns.Length; i++)
                {
                    db.Campaigns.Add(new Campaign
                    {
                        SiteId = site.Id, LangCode = lang, Title = campaigns[i].Item1, IsPublished = true,
                        StartDate = Today.AddDays(campaigns[i].Item2), FinishDate = Today.AddDays(campaigns[i].Item2 + campaigns[i].Item3),
                        ImageUrl = $"{site.Domain}/seed/campaign-{i + 1}{suffix}.svg",
                        Link = "https://example.org/nova/" + (tr ? "kampanya-" : "campaign-") + (i + 1)
                    });
                }
                var publications = tr
                    ? new[] { "Yıllık Etki Raporu", "Depo Otomasyonu Rehberi", "Güvenlik Teknik Notu" }
                    : new[] { "Annual Impact Report", "Warehouse Automation Guide", "Safety Technical Note" };
                for (int i = 0; i < publications.Length; i++)
                {
                    db.Publications.Add(new Publication
                    {
                        SiteId = site.Id, LangCode = lang, Title = publications[i], IsPublished = true,
                        ImageUrl = $"{site.Domain}/seed/publication-{i + 1}{suffix}.svg",
                        Link = "https://example.org/nova/" + (tr ? "yayin-" : "publication-") + (i + 1)
                    });
                }

                AddContact(db, site, lang, "Nova Robotik A.Ş.", tr ? "Teknoloji Vadisi, B Blok No: 12, Örnekşehir" : "Technology Valley, Block B No. 12, Sampleville");
            }
        }

        // ------------------------------------------------------ Pusula Gazetesi (Yayın)

        private static void SeedPusula(Context db, Site site, User user)
        {
            foreach (var lang in Languages)
            {
                bool tr = lang == "tr";
                var about = tr
                    ? AddPage(db, site, user, lang, "kunye", "Künye", "Pusula Gazetesi, Örnekşehir'de yayımlanan kurgusal bir yerel gazetedir.")
                    : AddPage(db, site, user, lang, "masthead", "Masthead", "Pusula Gazetesi is a fictional local newspaper published in Sampleville.");
                var sections = tr ? new[] { "Gündem", "Eğitim", "Sağlık", "Spor" } : new[] { "Current Affairs", "Education", "Health", "Sport" };
                for (int i = 0; i < sections.Length; i++)
                {
                    AddMenu(db, site, lang, 0, sections[i], $"/{lang}/liste/{i + 4}", null, i + 1);
                }
                AddMenu(db, site, lang, 0, about.Title, null, about.Id, 5);

                int image = 0;
                foreach (var (category, titles) in tr ? PusulaNewsTr : PusulaNewsEn)
                {
                    for (int i = 0; i < titles.Length; i++)
                    {
                        image++;
                        AddArticle(db, site, user, lang, category, titles[i], null, i * 2 + (int)category - 3,
                            $"{site.Domain}/seed/news-{image:00}.svg");
                    }
                }
                AddSlides(db, site, lang, tr
                    ? new[] { "Şehrin yeni sahil parkı açıldı", "Kitap fuarı rekor ziyaretçiyle kapandı", "Yaz konserleri takvimi belli oldu" }
                    : new[] { "The city's new seaside park is open", "Book fair closes with record attendance", "Summer concert dates announced" });
                AddContact(db, site, lang, "Pusula Gazetesi", tr ? "Matbaa Sokağı No: 4, Örnekşehir" : "4 Matbaa Street, Sampleville");
            }
        }

        // --------------------------------------------------------- Defne Kahve (Vitrin)

        private static void SeedDefne(Context db, Site site, User user)
        {
            foreach (var lang in Languages)
            {
                bool tr = lang == "tr";
                var story = tr
                    ? AddPage(db, site, user, lang, "hikayemiz", "Hikâyemiz", "Defne Kahve, tek bir tezgâhla başlayıp altı şubeye ulaşan bir kavurma atölyesidir.", gallery: true)
                    : AddPage(db, site, user, lang, "our-story", "Our Story", "Defne Kahve is a roastery that started with a single counter and grew to six cafés.", gallery: true);
                var menuPage = tr
                    ? AddPage(db, site, user, lang, "menu", "Menü", "Filtre kahveler, espresso bazlı içecekler ve günlük fırın ürünleri.")
                    : AddPage(db, site, user, lang, "our-menu", "Menu", "Filter coffees, espresso drinks and pastries baked every morning.");
                var beans = tr
                    ? AddPage(db, site, user, lang, "cekirdekler", "Çekirdekler", "Her ay üç farklı çiftlikten taze kavrulmuş çekirdek sunuyoruz.")
                    : AddPage(db, site, user, lang, "beans", "Beans", "Each month we offer freshly roasted beans from three different farms.");
                var branches = tr
                    ? AddPage(db, site, user, lang, "subeler", "Şubeler", "Altı şubemiz haftanın her günü 08.00 – 22.00 arasında açıktır.")
                    : AddPage(db, site, user, lang, "locations", "Locations", "Our six cafés are open every day from 8 am to 10 pm.");
                var wholesale = tr
                    ? AddPage(db, site, user, lang, "toptan", "Toptan Satış", "Kafe ve ofisler için kavurma ve ekipman desteği.")
                    : AddPage(db, site, user, lang, "wholesale", "Wholesale", "Roasting and equipment support for cafés and offices.");

                AddMenu(db, site, lang, 0, story.Title, null, story.Id, 1);
                var coffee = AddMenu(db, site, lang, 0, tr ? "Kahve" : "Coffee", null, null, 2);
                AddMenu(db, site, lang, coffee.Id, menuPage.Title, null, menuPage.Id, 1);
                AddMenu(db, site, lang, coffee.Id, beans.Title, null, beans.Id, 2);
                AddMenu(db, site, lang, coffee.Id, wholesale.Title, null, wholesale.Id, 3);
                AddMenu(db, site, lang, 0, branches.Title, null, branches.Id, 3);

                AddSlides(db, site, lang, tr
                    ? new[] { "Yeni hasat geldi: Kolombiya Huila", "Sahil şubemiz açıldı", "Evde demleme atölyeleri başlıyor" }
                    : new[] { "New harvest: Colombia Huila", "Our seaside café is open", "Home brewing workshops are starting" });
                AddArticles(db, site, user, lang, EnumsCategory.Haber, tr
                    ? new[]
                    {
                        "Kavurma atölyemiz ziyarete açıldı", "Kompost programıyla telveler toprağa dönüyor",
                        "Baristalarımız ulusal yarışmada finalde", "Yeniden doldurulabilir bardak indirimi başladı",
                        "Soğuk demleme serimiz raflarda", "Mahalle fırınıyla iş birliği"
                    }
                    : new[]
                    {
                        "Our roastery is open to visitors", "Coffee grounds return to the soil through composting",
                        "Our baristas reach the national final", "Bring your own cup and save",
                        "Our cold brew range is on the shelves", "Teaming up with the neighbourhood bakery"
                    }, firstImage: 1);
                AddArticles(db, site, user, lang, EnumsCategory.Etkinlik, tr
                    ? new[] { "Evde Demleme Atölyesi", "Latte Art Akşamı", "Kahve Tadım Günü", "Üretici Buluşması: Huila" }
                    : new[] { "Home Brewing Workshop", "Latte Art Evening", "Coffee Tasting Day", "Meet the Producer: Huila" });
                AddArticles(db, site, user, lang, EnumsCategory.Duyuru, tr
                    ? new[]
                    {
                        "Bayram çalışma saatleri", "Sadakat kartı uygulamaya taşındı", "Merkez şubede tadilat", "Yeni yaz menüsü",
                        "Çekirdek abonelikleri açıldı"
                    }
                    : new[]
                    {
                        "Holiday opening hours", "The loyalty card has moved to the app", "Renovation at the main café", "New summer menu",
                        "Bean subscriptions are open"
                    });
                AddContact(db, site, lang, "Defne Kahve", tr ? "Çınaraltı Caddesi No: 21, Örnekşehir" : "21 Çınaraltı Avenue, Sampleville");
            }
        }

        // ------------------------------------------------------ Kanat Derneği (Topluluk)

        private static void SeedKanat(Context db, Site site, User user)
        {
            AddPeople(db, site, new[] { ("Sevgi", "Toprak", "stoprak"), ("Bora", "Yalın", "byalin"), ("Nehir", "Uysal", "nuysal") });

            foreach (var lang in Languages)
            {
                bool tr = lang == "tr";
                var about = tr
                    ? AddPage(db, site, user, lang, "hakkimizda", "Hakkımızda", "Kanat Derneği, sulak alanları ve göçmen kuşları korumak için çalışan kurgusal bir gönüllü topluluğudur.")
                    : AddPage(db, site, user, lang, "about", "About Us", "Kanat Derneği is a fictional volunteer association working to protect wetlands and migratory birds.");
                var projects = tr
                    ? AddPage(db, site, user, lang, "projeler", "Projeler", "Sulak alan izleme, yuva kutusu ve doğa atölyeleri projelerimiz sürüyor.", gallery: true)
                    : AddPage(db, site, user, lang, "projects", "Projects", "Our wetland monitoring, nest box and nature workshop projects are under way.", gallery: true);
                var volunteer = tr
                    ? AddPage(db, site, user, lang, "gonullu-ol", "Gönüllü Ol", "Hafta sonu sayımlarına ve saha çalışmalarına katılabilirsiniz.")
                    : AddPage(db, site, user, lang, "volunteer", "Volunteer", "Join our weekend bird counts and field work.");
                var donate = tr
                    ? AddPage(db, site, user, lang, "bagis", "Bağış", "Bağışlar yalnızca saha ekipmanı ve eğitim malzemesi için kullanılır.")
                    : AddPage(db, site, user, lang, "donate", "Donate", "Donations are spent only on field equipment and teaching materials.");
                var faq = tr
                    ? AddPage(db, site, user, lang, "sik-sorulan-sorular", "Sık Sorulan Sorular", "Üyelik, gönüllülük ve bağışlarla ilgili en çok sorulan sorular.")
                    : AddPage(db, site, user, lang, "faq", "FAQ", "The questions we hear most about membership, volunteering and donations.");
                var board = tr
                    ? AddTeamPage(db, site, user, lang, "Yönetim Kurulu", "yonetim-kurulu", new[] { "Başkan", "Sayman", "Saha Koordinatörü" })
                    : AddTeamPage(db, site, user, lang, "Board", "board", new[] { "Chair", "Treasurer", "Field Coordinator" });

                var association = AddMenu(db, site, lang, 0, tr ? "Dernek" : "Association", null, null, 1);
                AddMenu(db, site, lang, association.Id, about.Title, null, about.Id, 1);
                AddMenu(db, site, lang, association.Id, board.Title, null, board.Id, 2);
                AddMenu(db, site, lang, 0, projects.Title, null, projects.Id, 2);
                var join = AddMenu(db, site, lang, 0, tr ? "Katıl" : "Get Involved", null, null, 3);
                AddMenu(db, site, lang, join.Id, volunteer.Title, null, volunteer.Id, 1);
                AddMenu(db, site, lang, join.Id, donate.Title, null, donate.Id, 2);
                AddMenu(db, site, lang, 0, faq.Title, null, faq.Id, 4);

                AddSlides(db, site, lang, tr
                    ? new[] { "Bahar göçü sayımı başlıyor", "Bin yuva kutusu hedefine ulaştık" }
                    : new[] { "The spring migration count is starting", "We reached our goal of a thousand nest boxes" });
                AddArticles(db, site, user, lang, EnumsCategory.Duyuru, tr
                    ? new[]
                    {
                        "Genel kurul toplantısı çağrısı", "Üyelik aidatları hakkında", "Saha ekipmanı bağış listesi", "Gönüllü eğitimi kayıtları",
                        "Yıllık faaliyet raporu yayımlandı", "Fotoğraf yarışması sonuçları"
                    }
                    : new[]
                    {
                        "Notice of the general assembly", "About membership fees", "Field equipment wish list", "Volunteer training sign-up",
                        "Annual activity report published", "Photo contest results"
                    });
                AddArticles(db, site, user, lang, EnumsCategory.Etkinlik, tr
                    ? new[] { "Göl Kıyısı Temizliği", "Kuş Gözlem Yürüyüşü", "Çocuklar için Doğa Atölyesi" }
                    : new[] { "Lakeshore Clean-up", "Birdwatching Walk", "Nature Workshop for Children" });
                AddArticles(db, site, user, lang, EnumsCategory.Haber, tr
                    ? new[] { "Sulak alanda otuz iki tür kaydedildi", "Yuva kutularında ilk yavrular", "Doğa atölyeleri bin çocuğa ulaştı" }
                    : new[] { "Thirty-two species recorded in the wetland", "First chicks in the nest boxes", "Nature workshops reach a thousand children" },
                    firstImage: 1);
                AddContact(db, site, lang, "Kanat Derneği", tr ? "Göl Yolu No: 7, Örnekşehir" : "7 Göl Road, Sampleville");
            }
        }

        // ------------------------------------------------------------------ yardımcılar

        private static void AddPeople(Context db, Site site, (string Name, string SurName, string UserName)[] people)
        {
            for (int i = 0; i < people.Length; i++)
            {
                db.Personals.Add(new Personal
                {
                    SiteId = site.Id, Title = "", Name = people[i].Name, SurName = people[i].SurName, UserName = people[i].UserName,
                    PhotoUrl = $"/dosya/{site.Domain}/seed/person-{i + 1}.svg"
                });
            }
            db.SaveChanges();
        }

        // Ekip sayfası blok tipindedir: sitenin kişi dizinindeki kişilerin kartlarından oluşur.
        private static Content AddTeamPage(Context db, Site site, User user, string lang, string title, string slug, string[] roles)
        {
            var page = new Content
            {
                SiteId = site.Id, UserId = user.Id, LangCode = lang, PageType = EnumsPageType.Block, Title = title, Link = slug,
                PublishDateTime = Today.AddDays(-200), IsPublished = true
            };
            db.Contents.Add(page);
            db.SaveChanges();
            var people = db.Personals.Where(x => x.SiteId == site.Id).OrderBy(x => x.Id).ToList();
            for (int i = 0; i < roles.Length && i < people.Count; i++)
            {
                db.Blocks.Add(new Block { ContentId = page.Id, UserName = people[i].UserName, SubTitle = roles[i], Order = i + 1 });
            }
            return page;
        }

        private static Content AddPage(Context db, Site site, User user, string lang, string slug, string title, string intro, bool gallery = false)
        {
            var content = new Content
            {
                SiteId = site.Id, UserId = user.Id, LangCode = lang, PageType = EnumsPageType.Page, Title = title, Link = UniqueSlug(db, site, slug, lang),
                Body = PageBody(intro, lang), PublishDateTime = Today.AddDays(-180), IsPublished = true
            };
            db.Contents.Add(content);
            db.SaveChanges();

            if (gallery)
            {
                for (int i = 1; i <= 3; i++)
                {
                    db.Medias.Add(new Media
                    {
                        ContentId = content.Id, MediaType = EnumsMediaType.Image, URL = $"{site.Domain}/seed/media-{i}.svg",
                        Description = lang == "tr" ? $"Görsel {i}" : $"Image {i}", Order = i, Status = true
                    });
                }
            }
            return content;
        }

        // firstImage verilirse içeriklere sırayla liste görseli atanır (news-01.svg, news-02.svg, ...).
        private static void AddArticles(Context db, Site site, User user, string lang, EnumsCategory category, string[] titles, int? firstImage = null)
        {
            for (int i = 0; i < titles.Length; i++)
            {
                string image = firstImage == null ? null : $"{site.Domain}/seed/news-{firstImage + i:00}.svg";
                AddArticle(db, site, user, lang, category, titles[i], null, i * 3 + (int)category, image);
            }
        }

        private static Content AddArticle(Context db, Site site, User user, string lang, EnumsCategory category,
            string title, string intro, int daysAgo, string image)
        {
            var content = new Content
            {
                SiteId = site.Id, UserId = user.Id, LangCode = lang, PageType = EnumsPageType.Page, Category = category,
                Title = title, Link = UniqueSlug(db, site, Business.GeneralFunctions.GeneralFunctions.SlugLink(title), lang),
                Body = PageBody(intro ?? title + ".", lang), ImageUrl = image,
                // Etkinlikler ileri tarihlidir; haber ve duyurular geçmişe yayılır.
                PublishDateTime = category == EnumsCategory.Etkinlik ? Today.AddDays(daysAgo * 2) : Today.AddDays(-daysAgo),
                IsPublished = true
            };
            db.Contents.Add(content);
            db.SaveChanges();
            return content;
        }

        // Kısa ad (slug) site içinde dilden bağımsız tekildir; iki dilde aynı başlık çıkarsa dil kodu eklenir.
        private static string UniqueSlug(Context db, Site site, string slug, string lang)
        {
            return db.Contents.Any(x => x.SiteId == site.Id && x.Link == slug) ? slug + "-" + lang : slug;
        }

        private static MenuItem AddMenu(Context db, Site site, string lang, int parentId, string title, string url, int? contentId, int order)
        {
            // Bir içeriğe bağlı menüde bağlantı o içeriğin kısa adıdır (slug).
            if (contentId != null && url == null)
            {
                url = db.Contents.Find(contentId).Link;
            }
            var item = new MenuItem
            {
                SiteId = site.Id, LangCode = lang, ParentId = parentId, Title = title, URL = url, ContentId = contentId,
                Order = order, IsPublished = true
            };
            db.MenuItems.Add(item);
            db.SaveChanges();
            return item;
        }

        private static void AddSlides(Context db, Site site, string lang, string[] titles)
        {
            for (int i = 0; i < titles.Length; i++)
            {
                db.SliderItems.Add(new SliderItem
                {
                    SiteId = site.Id, LangCode = lang, Title = titles[i], Caption = titles[i],
                    ImageUrl = $"{site.Domain}/seed/slider-{i + 1}.svg", Link = $"/{lang}", IsPublished = true, Order = i + 1
                });
            }
        }

        private static void AddContact(Context db, Site site, string lang, string name, string address)
        {
            if (lang == "en")
            {
                address = address.Replace("Örnekşehir", "Sampleville");
            }
            db.Contacts.Add(new Contact
            {
                SiteId = site.Id, LangCode = lang, Name = name, Address = address,
                Email = $"{(lang == "tr" ? "merhaba" : "hello")}@{site.Domain}.example", Kep = null,
                Phone1 = "+90 (000) 000 00 00", Phone2 = "+90 (000) 000 00 01",
                Twitter = "https://example.org/x", Facebook = "https://example.org/facebook",
                Instagram = "https://example.org/instagram", Linkedin = "https://example.org/linkedin",
                Youtube = "https://example.org/youtube",
                Map = "https://www.openstreetmap.org/export/embed.html?bbox=28.95%2C41.00%2C29.01%2C41.03&layer=mapnik"
            });
        }

        private static string PageBody(string intro, string lang)
        {
            return lang == "tr"
                ? $"<p>{intro}</p>" +
                  "<p>Bu sayfa demo için hazırlanmış örnek içeriktir. Yönetim panelinden başlığı, metni ve ekli dosyaları " +
                  "değiştirebilir; değişikliği ziyaretçi sitesinde hemen görebilirsiniz.</p>" +
                  "<h3>Öne çıkanlar</h3><ul><li>Metin zengin metin editörüyle düzenlenir.</li>" +
                  "<li>Sayfaya görsel ve dosya eklenebilir.</li><li>Her içerik Türkçe ve İngilizce ayrı yönetilir.</li></ul>"
                : $"<p>{intro}</p>" +
                  "<p>This page is sample content prepared for the demo. You can change its title, text and attachments " +
                  "from the admin panel and see the result on the visitor site right away.</p>" +
                  "<h3>Highlights</h3><ul><li>Text is edited with a rich text editor.</li>" +
                  "<li>Images and files can be attached to a page.</li><li>Turkish and English content are managed separately.</li></ul>";
        }

        // ------------------------------------------------------------------ içerik

        // Her kiracının içeriği iki dilde de eksiksizdir.
        private static readonly string[] Languages = { "tr", "en" };

        private static readonly (string Slug, string Title, string Intro)[] NovaPagesTr =
        {
            ("hikayemiz", "Hikâyemiz", "Nova Robotik, depo ve üretim hatları için otonom robotlar geliştiren kurgusal bir teknoloji şirketidir."),
            ("degerlerimiz", "Değerlerimiz", "Güvenlik önce gelir; sade tasarlar, ölçerek karar veririz."),
            ("surdurulebilirlik", "Sürdürülebilirlik", "Robotlarımız geri dönüştürülebilir gövdelerle üretilir ve enerji tüketimi açıkça raporlanır."),
            ("basin-kiti", "Basın Kiti", "Logo, ürün görselleri ve şirket bilgileri."),
            ("otonom-tasiyicilar", "Otonom Taşıyıcılar", "Bin kilograma kadar yük taşıyan, kendi rotasını çizen taşıyıcı ailesi."),
            ("robot-kollar", "Robot Kollar", "Paletleme ve toplama işleri için altı eksenli iş birlikçi kollar."),
            ("filo-yazilimi", "Filo Yazılımı", "Yüzlerce robotu tek ekrandan yöneten bulut tabanlı filo yönetimi."),
            ("depo-otomasyonu", "Depo Otomasyonu", "Mal kabulden sevkiyata kadar uçtan uca otomasyon."),
            ("uretim-hatlari", "Üretim Hatları", "Hat besleme ve ara stok taşıma çözümleri."),
            ("acik-pozisyonlar", "Açık Pozisyonlar", "Yazılım, mekanik tasarım ve saha operasyonlarında ekip arkadaşları arıyoruz."),
            ("staj-programi", "Staj Programı", "Yaz döneminde on iki haftalık ücretli staj programı."),
            ("calisma-kulturu", "Çalışma Kültürü", "Esnek çalışma, açık yol haritası ve haftalık demo günleri.")
        };

        private static readonly (string Slug, string Title, string Intro)[] NovaPagesEn =
        {
            ("our-story", "Our Story", "Nova Robotik is a fictional technology company building autonomous robots for warehouses and production lines."),
            ("values", "Values", "Safety comes first; we design simply and decide by measuring."),
            ("sustainability", "Sustainability", "Our robots are built with recyclable bodies and their energy use is reported openly."),
            ("press-kit", "Press Kit", "Logos, product images and company facts."),
            ("autonomous-carriers", "Autonomous Carriers", "A family of carriers that plan their own route and move loads of up to one tonne."),
            ("robot-arms", "Robot Arms", "Six-axis collaborative arms for palletising and picking."),
            ("fleet-software", "Fleet Software", "Cloud fleet management that runs hundreds of robots from one screen."),
            ("warehouse-automation", "Warehouse Automation", "End-to-end automation from goods-in to dispatch."),
            ("production-lines", "Production Lines", "Line feeding and buffer stock transport."),
            ("open-positions", "Open Positions", "We are hiring in software, mechanical design and field operations."),
            ("internships", "Internships", "A twelve-week paid internship programme every summer."),
            ("how-we-work", "How We Work", "Flexible hours, an open roadmap and weekly demo days.")
        };

        private class MenuTop
        {
            public string Title;
            public (string Title, string[] Slugs)[] Groups;
        }

        private static readonly MenuTop[] NovaMenuTr =
        {
            new MenuTop { Title = "Şirket", Groups = new[]
            {
                ("Hakkımızda", new[] { "hikayemiz", "degerlerimiz", "ekip", "surdurulebilirlik" }),
                ("Basın", new[] { "basin-kiti" })
            }},
            new MenuTop { Title = "Ürünler", Groups = new[]
            {
                ("Donanım", new[] { "otonom-tasiyicilar", "robot-kollar" }),
                ("Yazılım", new[] { "filo-yazilimi", "https://example.org/nova/docs" }),
                ("Çözümler", new[] { "depo-otomasyonu", "uretim-hatlari" })
            }},
            new MenuTop { Title = "Kariyer", Groups = new[]
            {
                ("Bize Katıl", new[] { "acik-pozisyonlar", "staj-programi" }),
                ("Kültür", new[] { "calisma-kulturu" })
            }}
        };

        private static readonly MenuTop[] NovaMenuEn =
        {
            new MenuTop { Title = "Company", Groups = new[]
            {
                ("About", new[] { "our-story", "values", "team", "sustainability" }),
                ("Press", new[] { "press-kit" })
            }},
            new MenuTop { Title = "Products", Groups = new[]
            {
                ("Hardware", new[] { "autonomous-carriers", "robot-arms" }),
                ("Software", new[] { "fleet-software", "https://example.org/nova/docs" }),
                ("Solutions", new[] { "warehouse-automation", "production-lines" })
            }},
            new MenuTop { Title = "Careers", Groups = new[]
            {
                ("Join Us", new[] { "open-positions", "internships" }),
                ("Culture", new[] { "how-we-work" })
            }}
        };

        private static readonly (string Title, string Caption)[] NovaSlidesTr =
        {
            ("Yeni nesil taşıyıcı N4 tanıtıldı", "Tek şarjla on altı saat çalışan N4 sahaya çıkıyor."),
            ("Filo yazılımında canlı ısı haritası", "Depo yoğunluğunu anlık izleyin, rotaları otomatik dengeleyin."),
            ("İkinci üretim tesisi açıldı", "Yıllık üretim kapasitesi iki katına çıktı."),
            ("Güvenlik sertifikası yenilendi", "Tüm ürün ailesi bağımsız güvenlik denetiminden geçti.")
        };

        private static readonly (string Title, string Caption)[] NovaSlidesEn =
        {
            ("Meet the N4 carrier", "Sixteen hours on a single charge, now shipping."),
            ("Live heat maps in fleet software", "Watch warehouse traffic in real time and rebalance routes automatically."),
            ("Second production site opened", "Annual capacity has doubled."),
            ("Safety certification renewed", "The whole product family passed an independent safety audit.")
        };

        private static readonly string[] NovaNewsTr =
        {
            "Lojistik devinden beş yüz robotluk sipariş", "Açık kaynak navigasyon kütüphanemiz yayında",
            "Yılın çalışma ortamı ödülü", "Saha destek ekibi yedi gün yirmi dört saat hizmette",
            "Yeni tasarım dili: daha sessiz, daha hafif", "Tedarik zincirinde karbon ölçümü başladı"
        };

        private static readonly string[] NovaNewsEn =
        {
            "Logistics leader orders five hundred robots", "Our navigation library is now open source",
            "Workplace of the year award", "Field support is now available around the clock",
            "A new design language: quieter and lighter", "Carbon tracking begins across the supply chain"
        };

        private static readonly string[] NovaEventsTr =
        {
            "Müşteri Günü", "Canlı Demo: N4 Sahada", "Geliştirici Buluşması", "Kariyer Sohbetleri", "Depo Otomasyonu Semineri",
            "Tasarım Atölyesi", "Yıl Sonu Lansmanı"
        };

        private static readonly string[] NovaEventsEn =
        {
            "Customer Day", "Live Demo: N4 in the Field", "Developer Meetup", "Career Talks", "Warehouse Automation Seminar",
            "Design Workshop", "Year-End Launch"
        };

        private static readonly string[] NovaAnnouncementsTr =
        {
            "Filo yazılımı 5.2 sürüm notları", "Planlı bakım penceresi", "Destek portalı yenilendi", "Yedek parça fiyat listesi güncellendi",
            "Güvenlik güncellemesi yayımlandı", "Eğitim takvimi açıklandı", "İş ortağı programı başvuruları", "API kullanım sınırları değişti",
            "Bayi toplantısı kayıtları", "Staj başvuruları açıldı", "Yeni servis noktaları", "Garanti koşulları güncellendi"
        };

        private static readonly string[] NovaAnnouncementsEn =
        {
            "Fleet software 5.2 release notes", "Planned maintenance window", "Support portal refreshed", "Spare parts price list updated",
            "Security update released", "Training calendar announced", "Partner programme applications", "API rate limits have changed",
            "Dealer meeting registration", "Internship applications open", "New service points", "Warranty terms updated"
        };

        private static readonly (int Count, string Title, string Body)[] NovaNumbersTr =
        {
            (1200, "Sahadaki Robot", "<p>On dört ülkede toplam <b>1.200</b> robot çalışıyor.</p><table><tr><th>Ürün</th><th>Adet</th></tr><tr><td>Otonom taşıyıcı</td><td>860</td></tr><tr><td>Robot kol</td><td>340</td></tr></table>"),
            (86, "Müşteri", "<p>Lojistik, perakende ve üretimden <b>86</b> müşteri.</p>"),
            (14, "Ülke", "<p>Avrupa, Orta Doğu ve Asya'da <b>14</b> ülkede kurulum.</p>"),
            (240, "Çalışan", "<p>Mühendislik, üretim ve saha ekiplerinde <b>240</b> kişi.</p>")
        };

        private static readonly (int Count, string Title, string Body)[] NovaNumbersEn =
        {
            (1200, "Robots in the Field", "<p><b>1,200</b> robots at work in fourteen countries.</p><table><tr><th>Product</th><th>Units</th></tr><tr><td>Autonomous carrier</td><td>860</td></tr><tr><td>Robot arm</td><td>340</td></tr></table>"),
            (86, "Customers", "<p><b>86</b> customers in logistics, retail and manufacturing.</p>"),
            (14, "Countries", "<p>Installations in <b>14</b> countries across Europe, the Middle East and Asia.</p>"),
            (240, "People", "<p><b>240</b> people across engineering, production and field teams.</p>")
        };

        private static readonly (EnumsCategory Category, string[] Titles)[] PusulaNewsTr =
        {
            (EnumsCategory.Gündem, new[]
            {
                "Sahil yolunda yeni bisiklet hattı açıldı", "Belediye bütçesinde ulaşıma büyük pay", "Eski hal binası kültür merkezi oluyor",
                "Hafta sonu pazarı yeni yerine taşındı"
            }),
            (EnumsCategory.Eğitim, new[]
            {
                "Mahalle kütüphaneleri gece de açık", "Kodlama atölyelerine yoğun ilgi", "Ücretsiz dil kursları için kayıtlar başladı",
                "Bilim şenliği on bin ziyaretçi ağırladı"
            }),
            (EnumsCategory.Sağlık, new[]
            {
                "Ücretsiz sağlık taraması haftası", "Yeni aile sağlığı merkezi hizmete girdi", "Kan bağışı kampanyasına yoğun katılım"
            }),
            (EnumsCategory.Spor, new[]
            {
                "Şehir maratonuna rekor başvuru", "Basketbol takımı finale yükseldi", "Yüzme havuzu yeniden açıldı",
                "Amatör lig sezonu başlıyor"
            })
        };

        private static readonly (EnumsCategory Category, string[] Titles)[] PusulaNewsEn =
        {
            (EnumsCategory.Gündem, new[]
            {
                "New cycle lane opens on the coast road", "Transport takes the largest share of the city budget",
                "Old market hall to become an arts centre", "Weekend market moves to its new home"
            }),
            (EnumsCategory.Eğitim, new[]
            {
                "Neighbourhood libraries now open at night", "Coding workshops draw big crowds", "Enrolment opens for free language courses",
                "Science festival welcomes ten thousand visitors"
            }),
            (EnumsCategory.Sağlık, new[]
            {
                "Free health screening week", "New family health centre opens its doors", "Strong turnout for the blood drive"
            }),
            (EnumsCategory.Spor, new[]
            {
                "Record entries for the city marathon", "Basketball team reaches the final", "Swimming pool reopens",
                "Amateur league season kicks off"
            })
        };
    }
}
