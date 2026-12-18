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
    public class NumberItemConfiguration : IEntityTypeConfiguration<NumberItem>
    {
        public void Configure(EntityTypeBuilder<NumberItem> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship


            builder.HasOne(x => x.Number).WithMany(q => q.NumberItems).HasForeignKey(f => f.NumberId);

            #endregion

            #region TableName
            builder.ToTable("NumberItems");
            #endregion
        }
    }
}
