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
    public class ContentConfiguration : IEntityTypeConfiguration<Content>
    {
        public void Configure(EntityTypeBuilder<Content> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship

            builder.HasOne(x => x.User).WithMany(q => q.Contents).HasForeignKey(f => f.UserId);
            builder.HasOne(x => x.Site).WithMany(q => q.Contents).HasForeignKey(f => f.SiteId);
            // builder.HasOne(x => x.MenuItem).WithOne(q => q.Content).HasForeignKey<MenuItem>(a => a.ContentId);
            #endregion

            #region TableName
            builder.ToTable("Contents");
            #endregion
        }
    }
}
