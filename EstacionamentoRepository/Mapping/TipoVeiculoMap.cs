using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class TipoVeiculoMap : IEntityTypeConfiguration<TipoVeiculo>
    {
        public void Configure(EntityTypeBuilder<TipoVeiculo> builder)
        {
            builder.ToTable("TipoVeiculo");

            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityByDefaultColumn();
            builder.Property(x => x.Descricao).IsRequired().HasMaxLength(30);
            builder.HasIndex(x => x.Descricao).IsUnique();
            builder.Property(x => x.ValorHora).HasPrecision(10, 2);
        }
    }
}
