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
    public class SiteConfiguration : IEntityTypeConfiguration<Site>
    {
        public void Configure(EntityTypeBuilder<Site> builder)
        {
            #region Properties
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Id).ValueGeneratedOnAdd();
            builder.Property(s => s.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship

            //builder.HasOne(x => x.Contact).WithOne(q => q.Site).HasForeignKey<Contact>(a => a.SiteId).OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(x => x.Template).WithMany(q => q.Sites).HasForeignKey(g => g.TemplateId);

            #endregion

            #region TableName
            builder.ToTable("Sites");
            #endregion
        }
    }
}
