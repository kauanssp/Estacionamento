using AutoMapper;
using EstacionamentoDomain;
using EstacionamentoRepository.Base;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

[assembly: DoNotParallelize]

namespace EstacionamentoTest
{
    internal static class BancoTeste
    {
        public static ServiceProvider Configurar()
        {
            var conexao = Environment.GetEnvironmentVariable("ESTACIONAMENTO_TEST_CONNECTION");
            if (string.IsNullOrWhiteSpace(conexao))
                Assert.Inconclusive("Configure ESTACIONAMENTO_TEST_CONNECTION para rodar os testes no PostgreSQL.");

            var services = new ServiceCollection();
            services.AddDbContextFactory<MyDBContext>(options => options.UseNpgsql(conexao));
            services.AddScoped<IBaseRepository<TipoVeiculo>, BaseRepository<TipoVeiculo>>();
            services.AddScoped<IBaseService<TipoVeiculo>, BaseService<TipoVeiculo>>();
            services.AddScoped<IBaseRepository<Veiculo>, BaseRepository<Veiculo>>();
            services.AddScoped<IBaseService<Veiculo>, BaseService<Veiculo>>();
            services.AddScoped<IBaseRepository<Estadia>, BaseRepository<Estadia>>();
            services.AddScoped<IBaseService<Estadia>, BaseService<Estadia>>();
            services.AddSingleton(new MapperConfiguration(config =>
            {
                config.CreateMap<TipoVeiculo, TipoVeiculo>();
                config.CreateMap<Veiculo, Veiculo>();
                config.CreateMap<Estadia, Estadia>().ConvertUsing(estadia => estadia);
            }, NullLoggerFactory.Instance).CreateMapper());
            return services.BuildServiceProvider();
        }

        public static (int VeiculoId, int FuncionarioId) CriarCadastros(ServiceProvider provider)
        {
            var factory = provider.GetRequiredService<IDbContextFactory<MyDBContext>>();
            using var context = factory.CreateDbContext();
            var sufixo = Guid.NewGuid().ToString("N");
            var veiculo = new Veiculo
            {
                Placa = string.Concat(sufixo[..3].Select(x => (char)('A' + Convert.ToInt32(x.ToString(), 16))))
                    + Random.Shared.Next(1000, 10000),
                Modelo = "Veículo de teste",
                TipoVeiculo = new TipoVeiculo { Descricao = $"Carro {sufixo}"[..21], ValorHora = 18.50m },
                Cliente = new Cliente { Nome = "Cliente de teste", Cpf = CpfDeTeste() }
            };
            var funcionario = new Funcionario
            {
                Nome = "Funcionário de teste",
                Cpf = CpfDeTeste(),
                Cargo = "Caixa",
                Salario = 2000m
            };
            context.AddRange(veiculo, funcionario);
            context.SaveChanges();
            return (veiculo.Id, funcionario.Id);
        }

        private static string CpfDeTeste()
        {
            return Random.Shared.NextInt64(10000000000L, 100000000000L).ToString();
        }

        public static Estadia Entrada(IServiceProvider servicos, int veiculoId, int funcionarioId, DateTime hora)
        {
            var contexto = servicos.GetRequiredService<MyDBContext>();
            var estadia = new Estadia
            {
                Veiculo = contexto.Veiculo.Include(x => x.TipoVeiculo).Single(x => x.Id == veiculoId),
                Funcionario = contexto.Funcionario.Find(funcionarioId)!,
                DataHoraEntrada = hora
            };
            var servico = servicos.GetRequiredService<IBaseService<Estadia>>();
            return servico.Create<Estadia, Estadia, EstadiaValidator>(estadia);
        }
    }

}
