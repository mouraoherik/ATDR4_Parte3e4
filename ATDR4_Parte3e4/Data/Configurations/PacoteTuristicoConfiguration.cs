using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATDR4_Parte3e4.Data.Configurations;

public class PacoteTuristicoConfiguration : IEntityTypeConfiguration<PacoteTuristico>
{
    public void Configure(EntityTypeBuilder<PacoteTuristico> builder)
    {
        builder.Property(x => x.Id)
            .HasColumnName("Id")
            .IsRequired();
        
        builder.Property(x => x.Titulo)
            .HasColumnName("Titulo")
            .HasMaxLength(100)
            .IsRequired();
        
        builder.Property(x => x.DataInicio)
            .HasColumnName("DataInicio")
            .IsRequired();
        
        builder.Property(x => x.CapacidadeMaxima)
            .HasColumnName("CapacidadeMaxima")
            .IsRequired();
        
        builder.Property(x => x.Preco)
            .HasColumnName("Preco")
            .HasPrecision(10, 2)
            .IsRequired();
        
    }
}