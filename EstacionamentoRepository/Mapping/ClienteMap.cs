using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class ClienteMap : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Cliente");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired(true).HasMaxLength(100);
            builder.Property(x => x.Cpf).IsRequired(true).HasMaxLength(11);
            builder.Property(x => x.Telefone).IsRequired(false).HasMaxLength(15);
            builder.Property(x => x.Email).IsRequired(false).HasMaxLength(100);
        }
    }
}
