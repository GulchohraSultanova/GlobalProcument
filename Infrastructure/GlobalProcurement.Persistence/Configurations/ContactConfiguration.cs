using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using GlobalProcurement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GlobalProcurement.Persistence.Configurations
{
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            // Specify table name if you want to override the default convention:
            builder.ToTable("Contacts");

            // Define the primary key:
            builder.HasKey(contact => contact.Id);

            // Configure each property as needed:
            builder.Property(contact => contact.Name)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(contact => contact.Surname)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(contact => contact.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(contact => contact.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(contact => contact.Description)
                   .IsRequired();
               ;// Example max length, adjust as needed



        }
    }
}
