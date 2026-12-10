using EstacionamentoDomain;
using EstacionamentoRepository.Mapping;
using Microsoft.EntityFrameworkCore;

namespace EstacionamentoRepository.Context
{
    public class MyDBContext : DbContext
    {
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<TipoVeiculo> TipoVeiculo { get; set; }
        public DbSet<Veiculo> Veiculo { get; set; }
        public DbSet<Funcionario> Funcionario { get; set; }
        public DbSet<Estadia> Estadia { get; set; }
        public DbSet<Pagamento> Pagamento { get; set; }

        public MyDBContext(DbContextOptions<MyDBContext> options) : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            Database.EnsureCreated();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cliente>(new ClienteMap().Configure);
            modelBuilder.Entity<TipoVeiculo>(new TipoVeiculoMap().Configure);
            modelBuilder.Entity<Veiculo>(new VeiculoMap().Configure);
            modelBuilder.Entity<Funcionario>(new FuncionarioMap().Configure);
            modelBuilder.Entity<Estadia>(new EstadiaMap().Configure);
            modelBuilder.Entity<Pagamento>(new PagamentoMap().Configure);
        }
    }
}
