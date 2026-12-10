using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class EstadiaMap : IEntityTypeConfiguration<Estadia>
    {
        public void Configure(EntityTypeBuilder<Estadia> builder)
        {
            builder.ToTable("Estadia");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Veiculo)
                .WithMany()
                .HasForeignKey("VeiculoId")
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex("VeiculoId")
                .IsUnique()
                .HasFilter("\"DataHoraSaida\" IS NULL");
            builder.HasOne(x => x.Funcionario)
                .WithMany()
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.DataHoraEntrada)
                .HasColumnType("timestamp");
            builder.Property(x => x.DataHoraSaida)
                .IsConcurrencyToken()
                .IsRequired(false)
                .HasColumnType("timestamp");
            builder.Property(x => x.ValorTotal).HasPrecision(10, 2).HasDefaultValue(0m);
            builder.Property(x => x.Observacao).IsRequired(false).HasMaxLength(200);
            builder.HasMany(x => x.Pagamentos)
                .WithOne(x => x.Estadia)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
