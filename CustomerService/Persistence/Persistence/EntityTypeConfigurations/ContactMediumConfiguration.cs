using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.EntityTypeConfigurations
{
    public class ContactMediumConfiguration : IEntityTypeConfiguration<ContactMedium>
    {
        public void Configure(EntityTypeBuilder<ContactMedium> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CustomerId).IsRequired();
            builder.Property(x => x.Type).IsRequired();
            builder.Property(x => x.Value).IsRequired();
            builder.Property(x => x.IsPrimary).IsRequired();


            builder.HasOne(x => x.Customer);

            builder.HasQueryFilter(x => !x.DeletedTime.HasValue);
            builder.HasBaseType((string)null!);
        }
    }
}
