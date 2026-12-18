using Entity.Concreate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Configurations
{
    public class MenuItemConfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            #region Properties
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Id).ValueGeneratedOnAdd();
            builder.Property(t => t.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship


            //builder.HasOne(x => x.Content).WithOne(q => q.MenuItem).HasForeignKey<Content>(a => a.Id);
            builder.HasOne(x => x.Site).WithMany(q => q.MenuItem).HasForeignKey(f => f.SiteId);
            builder.HasOne(x => x.Content).WithMany(q => q.MenuItems).HasForeignKey(f => f.ContentId);
            #endregion

            #region TableName
            builder.ToTable("MenuItems");
            #endregion
        }
    }
}
