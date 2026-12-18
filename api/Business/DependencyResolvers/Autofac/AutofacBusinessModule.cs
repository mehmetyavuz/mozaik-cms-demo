using Autofac;
using Business.Abstract;
using Business.Concreate;
using Core.Utilities.Security.JWT;
using DataAccess.Abstract;
using DataAccess.Concreate;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Business.DependencyResolvers.Autofac
{
    public class AutofacBusinessModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<FileManager>().As<IFileService>();
            builder.RegisterType<PublicContentManager>().As<IPublicContentService>();
            
            //builder.RegisterType<DataTransfer>().As<IPersonalService>().SingleInstance();

            builder.RegisterType<PersonalManager>().As<IPersonalService>();
            builder.RegisterType<EfPersonalDal>().As<IPersonalDal>();

            builder.RegisterType<ContentManager>().As<IContentService>();
            builder.RegisterType<EfContentDal>().As<IContentDal>();

            builder.RegisterType<UserManager>().As<IUserService>();
            builder.RegisterType<EfUserDal>().As<IUserDal>();

            builder.RegisterType<SiteManager>().As<ISiteService>();
            builder.RegisterType<EfSiteDal>().As<ISiteDal>();

            //builder.RegisterType<UserSiteManager>().As<ISiteService>();
            builder.RegisterType<EfUserSiteDal>().As<IUserSiteDal>();

            builder.RegisterType<ServiceManager>().As<IServiceService>();
            builder.RegisterType<EfServiceDal>().As<IServiceDal>();

            builder.RegisterType<TemplateManager>().As<ITemplateService>();
            builder.RegisterType<EfTemplateDal>().As<ITemplateDal>();

            builder.RegisterType<CampaignManager>().As<ICampaignService>();
            builder.RegisterType<EfCampaignDal>().As<ICampaignDal>();

            builder.RegisterType<SliderItemManager>().As<ISliderItemService>();
            builder.RegisterType<EfSliderItemDal>().As<ISliderItemDal>();

            builder.RegisterType<ContactManager>().As<IContactService>();
            builder.RegisterType<EfContactDal>().As<IContactDal>();

            builder.RegisterType<MediaManager>().As<IMediaService>();
            builder.RegisterType<EfMediaDal>().As<IMediaDal>();

            builder.RegisterType<UserSiteManager>().As<IUserSiteService>();
            builder.RegisterType<EfUserSiteDal>().As<IUserSiteDal>();

            builder.RegisterType<MenuItemManager>().As<IMenuItemService>();
            builder.RegisterType<EfMenuItemDal>().As<IMenuItemDal>();

            builder.RegisterType<PublicationManager>().As<IPublicationService>();
            builder.RegisterType<EfPublicationDal>().As<IPublicationDal>();

            builder.RegisterType<NumberManager>().As<INumberService>();
            builder.RegisterType<EfNumberDal>().As<INumberDal>();

            builder.RegisterType<NumberItemManager>().As<INumberItemService>();
            builder.RegisterType<EfNumberItemDal>().As<INumberItemDal>();


            builder.RegisterType<BlockManager>().As<IBlockService>();
            builder.RegisterType<EfBlockDal>().As<IBlockDal>();

            builder.RegisterType<EditorImageManager>().As<IEditorImageService>();
            builder.RegisterType<EfEditorImageDal>().As<IEditorImageDal>();

            builder.RegisterType<AuthManager>().As<IAuthService>();
            builder.RegisterType<JwtHelper>().As<ITokenHelper>();

           
            
        }
    }
}
