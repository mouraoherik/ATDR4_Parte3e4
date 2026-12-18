using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATDR4_Parte3e4.Data.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.Property(c => c.Id)
            .HasColumnName("Id");
        
        builder.Property(c => c.Nome)
            .HasMaxLength(100)
            .IsRequired()
            .HasColumnName("Nome");
        
        builder.Property(c => c.Email)
            .HasMaxLength(100)
            .IsRequired()
            .HasColumnName("Email");
        
    }
}