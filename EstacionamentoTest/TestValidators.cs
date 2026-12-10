using EstacionamentoDomain;
using EstacionamentoService.Validators;

namespace EstacionamentoTest
{
    [TestClass]
    public class TestValidators
    {
        [TestMethod]
        [DataRow("52998224725", true)]
        [DataRow("52998224724", true)]
        [DataRow("11111111111", true)]
        [DataRow("001", true)]
        [DataRow("", true)]
        [DataRow("111111111111", false)]
        [DataRow("123ABC", false)]
        [DataRow("529.982.247-25", false)]
        public void TestCpf(string cpf, bool valido)
        {
            var cliente = new Cliente { Nome = "Cliente Teste", Cpf = cpf };
            var funcionario = new Funcionario { Nome = "Funcionário Teste", Cpf = cpf, Cargo = "Caixa", Salario = 2000 };
            Assert.AreEqual(valido, new ClienteValidator().Validate(cliente).IsValid);
            Assert.AreEqual(valido, new FuncionarioValidator().Validate(funcionario).IsValid);
        }

        [TestMethod]
        [DataRow("ABC1234", true)]
        [DataRow("ABC1D23", true)]
        [DataRow("ABC-1234", false)]
        [DataRow("ABCD123", false)]
        public void TestPlaca(string placa, bool valida)
        {
            var veiculo = new Veiculo { Placa = placa, Modelo = "Gol", ClienteId = 1, TipoVeiculoId = 1 };
            Assert.AreEqual(valida, new VeiculoValidator().Validate(veiculo).IsValid);
        }
    }
}
