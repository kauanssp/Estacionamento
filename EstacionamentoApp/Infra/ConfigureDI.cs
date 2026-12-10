using AutoMapper;
using EstacionamentoApp.Cadastros;
using EstacionamentoApp.Models;
using EstacionamentoDomain;
using EstacionamentoRepository.Base;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Servicos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace EstacionamentoApp.Infra
{
    public static class ConfigureDI
    {
        public static ServiceCollection Services = null!;
        public static ServiceProvider ServiceProvider = null!;

        public static void Configure()
        {
            Services = new ServiceCollection();

            #region Banco de Dados Injeção de Dependência
            var strCon = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Config", "ConfigDB.txt"));
            Services.AddDbContext<MyDBContext>(options => options.UseNpgsql(strCon));
            #endregion

            #region Repositórios Injeção de Dependência
            Services.AddScoped<IBaseRepository<TipoVeiculo>, BaseRepository<TipoVeiculo>>();
            Services.AddScoped<IBaseRepository<Cliente>, BaseRepository<Cliente>>();
            Services.AddScoped<IBaseRepository<Funcionario>, BaseRepository<Funcionario>>();
            Services.AddScoped<IBaseRepository<Veiculo>, BaseRepository<Veiculo>>();
            Services.AddScoped<IBaseRepository<Estadia>, BaseRepository<Estadia>>();
            #endregion

            #region Serviços Injeção de Dependência
            Services.AddScoped<IBaseService<TipoVeiculo>, BaseService<TipoVeiculo>>();
            Services.AddScoped<IBaseService<Cliente>, BaseService<Cliente>>();
            Services.AddScoped<IBaseService<Funcionario>, BaseService<Funcionario>>();
            Services.AddScoped<IBaseService<Veiculo>, BaseService<Veiculo>>();
            Services.AddScoped<IBaseService<Estadia>, BaseService<Estadia>>();
            Services.AddScoped<EstadiaService>();
            #endregion

            #region AutoMapper Injeção de Dependência
            var mapperConfig = new MapperConfiguration(config =>
            {
                config.CreateMap<TipoVeiculo, TipoVeiculo>();
                config.CreateMap<TipoVeiculo, TipoVeiculoViewModel>().ReverseMap();

                config.CreateMap<Cliente, Cliente>()
                    .ForMember(cliente => cliente.Veiculos, opcoes => opcoes.Ignore());
                config.CreateMap<Cliente, ClienteViewModel>().ReverseMap();

                config.CreateMap<Funcionario, Funcionario>();
                config.CreateMap<Funcionario, FuncionarioViewModel>().ReverseMap();

                config.CreateMap<Veiculo, Veiculo>();
                config.CreateMap<Veiculo, VeiculoViewModel>()
                    .ForMember(dest => dest.Cliente, opt => opt.MapFrom(src => src.Cliente.Nome))
                    .ForMember(dest => dest.TipoVeiculo, opt => opt.MapFrom(src => src.TipoVeiculo.Descricao));

                config.CreateMap<Estadia, Estadia>().ConvertUsing(estadia => estadia);
                config.CreateMap<Estadia, EstadiaViewModel>()
                    .ForMember(dest => dest.Placa, opt => opt.MapFrom(src => src.Veiculo.Placa))
                    .ForMember(dest => dest.Funcionario, opt => opt.MapFrom(src => src.Funcionario.Nome))
                    .ForMember(dest => dest.Entrada, opt => opt.MapFrom(src => src.DataHoraEntrada))
                    .ForMember(dest => dest.Saida, opt => opt.MapFrom(src => src.DataHoraSaida))
                    .ForMember(dest => dest.Situacao, opt => opt.MapFrom(src =>
                        src.DataHoraSaida == null ? "Em aberto" : "Encerrada"));
                config.CreateMap<Estadia, PagamentoViewModel>()
                    .ForMember(dest => dest.Placa, opt => opt.MapFrom(src => src.Veiculo.Placa))
                    .ForMember(dest => dest.Saida, opt => opt.MapFrom(src => src.DataHoraSaida))
                    .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.ValorTotal))
                    .ForMember(dest => dest.FormaPagamento, opt => opt.MapFrom(src =>
                        src.Pagamentos.OrderByDescending(pagamento => pagamento.DataPagamento)
                            .ThenByDescending(pagamento => pagamento.Id)
                            .Select(pagamento => pagamento.FormaPagamento)
                            .FirstOrDefault() ?? string.Empty));
            }, NullLoggerFactory.Instance);

            Services.AddSingleton(mapperConfig.CreateMapper());
            #endregion

            #region Injeção de Dependência de Formulários
            Services.AddTransient<CadastroTipoVeiculo>();
            Services.AddTransient<CadastroCliente>();
            Services.AddTransient<CadastroFuncionario>();
            Services.AddTransient<CadastroVeiculo>();
            Services.AddTransient<CadastroEstadia>();
            Services.AddTransient<CadastroPagamento>();
            #endregion

            ServiceProvider = Services.BuildServiceProvider();
        }
    }
}
