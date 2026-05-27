using CadastroEventos.Models;

namespace CadastroEventos;

public partial class MainPage : ContentPage
{
    private Evento _evento;

    public MainPage()
    {
        InitializeComponent();

        // Cria a instância da model e define como BindingContext
        _evento = new Evento();
        BindingContext = _evento;
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        // Validação básica
        if (string.IsNullOrWhiteSpace(_evento.Nome))
        {
            await DisplayAlert("Atenção",
                "Informe o nome do evento.", "OK");
            return;
        }

        if (_evento.DataTermino < _evento.DataInicio)
        {
            await DisplayAlert("Atenção",
                "A data de término não pode ser anterior à de início.",
                "OK");
            return;
        }

        if (_evento.NumeroParticipantes <= 0)
        {
            await DisplayAlert("Atenção",
                "Informe o número de participantes.", "OK");
            return;
        }

        // Navega para a página de resumo passando o evento
        await Navigation.PushAsync(
            new ResumePage(_evento));
    }
}