using ATDR4_Parte3e4.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ATDR4_Parte3e4.Data.Configurations;

public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.Property(e => e.Id).HasColumnName("Id")
            .IsRequired();
        
        builder.Property(e => e.DataReserva).HasColumnName("DataReserva")
            .IsRequired();

        builder.HasQueryFilter(r => r.DeletedAt == null);
    }
}