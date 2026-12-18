using DataAccess.Configurations;
using Entity.Concreate;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concreate.EntityFramework
{
    public class Context:DbContext
    {

        public Context(DbContextOptions<Context> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder mbuilder)
        {
            
            mbuilder.ApplyConfiguration(new ContactConfiguration());
            mbuilder.ApplyConfiguration(new ContentConfiguration());
            mbuilder.ApplyConfiguration(new MediaConfiguration());
            mbuilder.ApplyConfiguration(new MenuItemConfiguration());
            mbuilder.ApplyConfiguration(new SiteConfiguration());
            mbuilder.ApplyConfiguration(new BlockConfiguration());
            mbuilder.ApplyConfiguration(new UserConfiguration());
            mbuilder.ApplyConfiguration(new SliderItemConfiguration());
            mbuilder.ApplyConfiguration(new CampaignConfiguration());
            mbuilder.ApplyConfiguration(new ServiceConfiguration());
            mbuilder.ApplyConfiguration(new UserSiteConfiguration());
            mbuilder.ApplyConfiguration(new TemplateConfiguration());
            mbuilder.ApplyConfiguration(new NumberConfiguration());
            mbuilder.ApplyConfiguration(new NumberItemConfiguration());
            mbuilder.ApplyConfiguration(new PublicationConfiguration());
            mbuilder.ApplyConfiguration(new EditorImageConfiguration());
            

            foreach (var relationship in mbuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            {
                relationship.DeleteBehavior = DeleteBehavior.Restrict;
            }

            base.OnModelCreating(mbuilder);
        }

        public virtual DbSet<User> Users { get; set; }
        
        public virtual DbSet<Contact> Contacts { get; set; }
        public virtual DbSet<Content> Contents { get; set; }
        public virtual DbSet<Media> Medias { get; set; }
        public virtual DbSet<MenuItem> MenuItems { get; set; }
        public virtual DbSet<Block> Blocks { get; set; }
        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Site> Sites { get; set; }
        public virtual DbSet<SliderItem> SliderItems { get; set; }
        public virtual DbSet<Campaign> Campaigns { get; set; }
        public virtual DbSet<UserSite> UserSites { get; set; }
        public virtual DbSet<Template> Templates { get; set; }
        public virtual DbSet<Number> Numbers{ get; set; }
        public virtual DbSet<NumberItem> NumberItems { get; set; }
        public virtual DbSet<Publication> Publications{ get; set; }
        public virtual DbSet<EditorImage> EditorImages { get; set; }
        public virtual DbSet<Personal> Personals { get; set; }



    }
}
