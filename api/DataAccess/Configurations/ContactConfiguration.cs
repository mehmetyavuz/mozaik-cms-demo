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
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            #region Properties
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).ValueGeneratedOnAdd();
            builder.Property(x => x.CreateDate).HasDefaultValue(DateTime.Now);
            

            #endregion

            #region Relationship


            //builder.HasOne(x => x.Site).WithOne(q => q.Contact).HasForeignKey<Site>(a => a.Id).OnDelete(DeleteBehavior.SetNull);
            builder.HasOne(x => x.Site).WithMany(q => q.Contacts).HasForeignKey(x =>x.SiteId);
                                   
            #endregion

            #region TableName
            builder.ToTable("Contacts");
            #endregion
        }
    }
}
