namespace CadastroEventos;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Registra a rota da página de resumo
        Routing.RegisterRoute(
            "ResumePage",
            typeof(ResumePage));
    }
}
