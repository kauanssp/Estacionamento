using EstacionamentoDomain;
using EstacionamentoService.Base;
using EstacionamentoService.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace EstacionamentoTest
{
    [TestClass]
    public class TestEstacionamentoService
    {
        [TestMethod]
        public void TestTipoInvalido()
        {
            var validator = new TipoVeiculoValidator();
            var resultado = validator.Validate(new TipoVeiculo
            {
                Descricao = " ",
                ValorHora = 0.001m
            });

            Assert.HasCount(2, resultado.Errors);
        }

        [TestMethod]
        public void TestTipoVeiculo()
        {
            using var provider = BancoTeste.Configurar();
            using var scope = provider.CreateScope();
            var service = scope.ServiceProvider.GetRequiredService<IBaseService<TipoVeiculo>>();
            Assert.ThrowsExactly<ValidationException>(() =>
                service.Create<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(new TipoVeiculo()));

            var tipo = service.Create<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(
                new TipoVeiculo { Descricao = $"Carro {Guid.NewGuid():N}"[..21], ValorHora = 18.50m });

            Assert.IsGreaterThan(0, tipo.Id);
            Assert.AreEqual(18.50m, service.ReadById<TipoVeiculo>(tipo.Id)?.ValorHora);
            tipo.ValorHora = 20m;
            service.Update<TipoVeiculo, TipoVeiculo, TipoVeiculoValidator>(tipo);
            Assert.AreEqual(20m, service.ReadById<TipoVeiculo>(tipo.Id)?.ValorHora);
            Assert.IsTrue(service.ReadAll<TipoVeiculo>().Any(x => x.Id == tipo.Id));
            service.Delete(tipo.Id);
            Assert.IsNull(service.ReadById<TipoVeiculo>(tipo.Id));
        }
    }
}
