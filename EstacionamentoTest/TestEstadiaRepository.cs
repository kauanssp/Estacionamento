using EstacionamentoDomain;
using EstacionamentoRepository.Base;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstacionamentoTest
{
    [TestClass]
    public class TestEstadiaRepository
    {
        [TestMethod]
        public void TestFalhaNaSaida()
        {
            using var provider = BancoTeste.Configurar();
            var (veiculoId, funcionarioId) = BancoTeste.CriarCadastros(provider);
            using var escopo = provider.CreateScope();
            var servicos = escopo.ServiceProvider;
            var servico = servicos.GetRequiredService<IBaseService<Estadia>>();
            var factory = provider.GetRequiredService<IDbContextFactory<MyDBContext>>();

            var horaSaida = DateTime.Now;
            var entrada = BancoTeste.Entrada(servicos, veiculoId, funcionarioId, horaSaida.AddMinutes(-30));
            using var primeiroContexto = factory.CreateDbContext();
            using var segundoContexto = factory.CreateDbContext();
            var primeiroRepo = new BaseRepository<Estadia>(primeiroContexto);
            var segundoRepo = new BaseRepository<Estadia>(segundoContexto);
            var primeiraLeitura = primeiroRepo.ReadById(entrada.Id)!;
            var segundaLeitura = segundoRepo.ReadById(entrada.Id)!;
            primeiraLeitura.DataHoraSaida = horaSaida;
            primeiraLeitura.ValorTotal = 18.50m;
            primeiraLeitura.Pagamentos.Add(new Pagamento
            {
                Estadia = primeiraLeitura,
                Valor = 18.50m,
                FormaPagamento = new string('X', 21),
                DataPagamento = primeiraLeitura.DataHoraSaida.Value
            });

            Assert.ThrowsExactly<DbUpdateException>(() => primeiroRepo.Update(primeiraLeitura));
            Assert.IsNull(segundoContexto.Entry(segundaLeitura).GetDatabaseValues()!
                .GetValue<DateTime?>(nameof(Estadia.DataHoraSaida)));

            entrada.DataHoraSaida = horaSaida;
            entrada.ValorTotal = 18.50m;
            entrada.Pagamentos.Add(new Pagamento
                { Estadia = entrada, Valor = 18.50m, FormaPagamento = "Pix", DataPagamento = horaSaida });
            var saida = servico.Update<Estadia, Estadia, EstadiaValidator>(entrada);
            segundaLeitura.DataHoraSaida = saida.DataHoraSaida;
            segundaLeitura.ValorTotal = saida.ValorTotal;
            Assert.ThrowsExactly<DbUpdateConcurrencyException>(() => segundoRepo.Update(segundaLeitura));
            using var consulta = factory.CreateDbContext();
            Assert.HasCount(1, consulta.Estadia.Include(x => x.Pagamentos)
                .Single(x => x.Id == entrada.Id).Pagamentos);
        }
    }
}
