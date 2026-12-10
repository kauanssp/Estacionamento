using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class PagamentoMap : IEntityTypeConfiguration<Pagamento>
    {
        public void Configure(EntityTypeBuilder<Pagamento> builder)
        {
            builder.ToTable("Pagamento");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Valor).HasPrecision(10, 2);
            builder.Property(x => x.DataPagamento).HasColumnType("timestamp");
            builder.Property(x => x.FormaPagamento).IsRequired(true).HasMaxLength(20);
        }
    }
}
