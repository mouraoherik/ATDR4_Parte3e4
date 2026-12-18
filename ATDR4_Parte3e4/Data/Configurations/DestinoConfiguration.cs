using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATDR4_Parte3e4.Data.Configurations;

public class DestinoConfiguration : IEntityTypeConfiguration<Destino>
{
    public void Configure(EntityTypeBuilder<Destino> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("Id").
            IsRequired();
        
        builder.Property(x => x.Nome)
            .HasMaxLength(100)
            .HasColumnName("Nome")
            .IsRequired();
        
        builder.Property(c => c.Pais)
            .HasMaxLength(100)
            .HasColumnName("Pais")
            .IsRequired();
    }
}