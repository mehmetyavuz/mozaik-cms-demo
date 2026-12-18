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
    public class UserSiteConfiguration : IEntityTypeConfiguration<UserSite>
    {
        public void Configure(EntityTypeBuilder<UserSite> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship


            builder.HasOne(x => x.Site).WithMany(q => q.UserSites).HasForeignKey(f => f.SiteId);
            builder.HasOne(x => x.User).WithMany(q => q.UserSites).HasForeignKey(f => f.UserId);


            #endregion

            #region TableName
            builder.ToTable("UserSites");
            #endregion
        }
    }
}
