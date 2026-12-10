using EstacionamentoApp.Infra;

namespace EstacionamentoApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            ConfigureDI.Configure();
            ApplicationConfiguration.Initialize();
            using var servicos = ConfigureDI.ServiceProvider;
            Application.Run(new FormPrincipal());
        }
    }
}
