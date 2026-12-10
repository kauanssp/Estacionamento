using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class VeiculoMap : IEntityTypeConfiguration<Veiculo>
    {
        public void Configure(EntityTypeBuilder<Veiculo> builder)
        {
            builder.ToTable("Veiculo");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Placa).IsRequired(true).HasMaxLength(7);
            builder.HasIndex(x => x.Placa).IsUnique();
            builder.Property(x => x.Modelo).IsRequired(true).HasMaxLength(50);
            builder.Property(x => x.Cor).IsRequired(false).HasMaxLength(30);
            builder.Navigation(x => x.Cliente).AutoInclude();
            builder.Navigation(x => x.TipoVeiculo).AutoInclude();
            builder.HasOne(x => x.TipoVeiculo)
                .WithMany()
                .HasForeignKey(x => x.TipoVeiculoId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne(x => x.Cliente)
                .WithMany(x => x.Veiculos)
                .HasForeignKey(x => x.ClienteId)
                .IsRequired(true)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
