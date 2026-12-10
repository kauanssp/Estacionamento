using EstacionamentoDomain;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstacionamentoTest
{
    [TestClass]
    public class TestEstadiaService
    {
        [TestMethod]
        public void TestSaidaComPagamento()
        {
            using var provider = BancoTeste.Configurar();
            var (veiculoId, funcionarioId) = BancoTeste.CriarCadastros(provider);
            using var escopo = provider.CreateScope();
            var servicos = escopo.ServiceProvider;
            var servico = servicos.GetRequiredService<IBaseService<Estadia>>();

            var saida = DateTime.Now;
            var estadia = BancoTeste.Entrada(servicos, veiculoId, funcionarioId, saida.AddMinutes(-65));
            Assert.ThrowsExactly<DbUpdateException>(() =>
                BancoTeste.Entrada(servicos, veiculoId, funcionarioId, saida));
            estadia.DataHoraSaida = saida;
            estadia.ValorTotal = EstadiaValidator.CalcularTotal(saida - estadia.DataHoraEntrada, estadia.Veiculo.TipoVeiculo);
            estadia.Pagamentos.Add(new Pagamento
                { Estadia = estadia, Valor = 20m, FormaPagamento = "Pix", DataPagamento = saida });
            Assert.ThrowsExactly<ValidationException>(() =>
                servico.Update<Estadia, Estadia, EstadiaValidator>(estadia));
            estadia.Pagamentos.Add(new Pagamento
                { Estadia = estadia, Valor = 17m, FormaPagamento = "Débito", DataPagamento = saida });
            servico.Update<Estadia, Estadia, EstadiaValidator>(estadia);

            using var consulta = provider.GetRequiredService<IDbContextFactory<MyDBContext>>().CreateDbContext();
            var salva = consulta.Estadia.Include(x => x.Pagamentos).Single(x => x.Id == estadia.Id);
            Assert.AreEqual(37m, salva.ValorTotal);
            Assert.HasCount(2, salva.Pagamentos);
            Assert.IsGreaterThan(0, BancoTeste.Entrada(servicos, veiculoId, funcionarioId, saida).Id);
        }

        [TestMethod]
        public void TestCobrancaDeEstadiaCurta()
        {
            using var provider = BancoTeste.Configurar();
            var (veiculoId, funcionarioId) = BancoTeste.CriarCadastros(provider);
            using var escopo = provider.CreateScope();
            var servicos = escopo.ServiceProvider;
            var servico = servicos.GetRequiredService<IBaseService<Estadia>>();
            var saida = DateTime.Now;
            var estadia = BancoTeste.Entrada(servicos, veiculoId, funcionarioId, saida.AddMinutes(-10));

            estadia.DataHoraSaida = saida;
            estadia.ValorTotal = EstadiaValidator.CalcularTotal(saida - estadia.DataHoraEntrada, estadia.Veiculo.TipoVeiculo);
            estadia.Pagamentos.Add(new Pagamento
                { Estadia = estadia, Valor = 18.50m, FormaPagamento = "Pix", DataPagamento = saida });
            servico.Update<Estadia, Estadia, EstadiaValidator>(estadia);

            Assert.AreEqual(18.50m, estadia.ValorTotal);
            Assert.HasCount(1, estadia.Pagamentos);
        }

        [TestMethod]
        [DataRow(0, 0)]
        [DataRow(1, 1)]
        [DataRow(600, 1)]
        [DataRow(601, 1)]
        [DataRow(3600, 1)]
        [DataRow(3601, 2)]
        public void TestCobranca(int segundos, int horas)
        {
            var tipo = new TipoVeiculo { ValorHora = 18.50m };
            var total = EstadiaValidator.CalcularTotal(TimeSpan.FromSeconds(segundos), tipo);
            Assert.AreEqual(horas * tipo.ValorHora, total);
        }
    }
}
