using EstacionamentoDomain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EstacionamentoRepository.Mapping
{
    public class FuncionarioMap : IEntityTypeConfiguration<Funcionario>
    {
        public void Configure(EntityTypeBuilder<Funcionario> builder)
        {
            builder.ToTable("Funcionario");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Nome).IsRequired(true).HasMaxLength(100);
            builder.Property(x => x.Cpf).IsRequired(true).HasMaxLength(11);
            builder.Property(x => x.Telefone).IsRequired(false).HasMaxLength(15);
            builder.Property(x => x.Cargo).IsRequired(true).HasMaxLength(50);
            builder.Property(x => x.Salario).HasPrecision(10, 2);
        }
    }
}
