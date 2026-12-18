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
    public class BlockConfiguration : IEntityTypeConfiguration<Block>
    {
        public void Configure(EntityTypeBuilder<Block> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);

            #endregion

            #region Relationship
            builder.HasOne(x => x.Content).WithMany(q => q.Blocks).HasForeignKey(f => f.ContentId);
            #endregion

            #region TableName
            builder.ToTable("Blocks");
            #endregion
        }
    }
}
