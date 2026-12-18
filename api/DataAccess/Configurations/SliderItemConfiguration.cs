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
    public class SliderItemConfiguration : IEntityTypeConfiguration<SliderItem>
    {
        public void Configure(EntityTypeBuilder<SliderItem> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship
            builder.HasOne(x => x.Site).WithMany(q => q.SliderItems).HasForeignKey(f => f.SiteId);

            //TODO:BAK
            #endregion

            #region TableName
            builder.ToTable("SliderItems");
            #endregion
        }
    }
}
