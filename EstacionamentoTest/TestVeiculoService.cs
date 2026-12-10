using EstacionamentoDomain;
using EstacionamentoRepository.Context;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EstacionamentoTest
{
    [TestClass]
    public class TestVeiculoService
    {
        [TestMethod]
        public void TestVinculosVeiculo()
        {
            using var provider = BancoTeste.Configurar();
            var (veiculoId, _) = BancoTeste.CriarCadastros(provider);
            var (outroId, _) = BancoTeste.CriarCadastros(provider);

            using var scope = provider.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IBaseService<Veiculo>>();
            var original = service.ReadById<Veiculo>(veiculoId)!;
            var outro = service.ReadById<Veiculo>(outroId)!;

            var veiculo = new Veiculo
            {
                Id = original.Id,
                Placa = outro.Placa,
                Modelo = original.Modelo,
                ClienteId = outro.ClienteId,
                TipoVeiculoId = outro.TipoVeiculoId
            };

            Assert.ThrowsExactly<DbUpdateException>(() =>
                service.Update<Veiculo, Veiculo, VeiculoValidator>(veiculo));
            Assert.AreEqual(original.ClienteId, service.ReadById<Veiculo>(veiculoId)?.ClienteId);

            veiculo.Placa = original.Placa;
            service.Update<Veiculo, Veiculo, VeiculoValidator>(veiculo);

            var factory = provider.GetRequiredService<IDbContextFactory<MyDBContext>>();
            using var context = factory.CreateDbContext();
            var salvo = context.Veiculo.Find(veiculoId)!;
            Assert.AreEqual(outro.ClienteId, salvo.ClienteId);
            Assert.AreEqual(outro.TipoVeiculoId, salvo.TipoVeiculoId);

            using var escopoTipos = provider.CreateScope();
            var tipos = escopoTipos.ServiceProvider.GetRequiredService<IBaseService<TipoVeiculo>>();
            var tipo = tipos.ReadById<TipoVeiculo>(salvo.TipoVeiculoId)!;
            var erro = Assert.ThrowsExactly<InvalidOperationException>(() => tipos.Delete(tipo.Id));
            Assert.IsInstanceOfType<DbUpdateException>(erro.InnerException);
            tipo.ValorHora += 1;
            tipos.Update<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(tipo);
            Assert.AreEqual(tipo.ValorHora, context.TipoVeiculo.AsNoTracking().Single(x => x.Id == tipo.Id).ValorHora);
        }
    }
}
