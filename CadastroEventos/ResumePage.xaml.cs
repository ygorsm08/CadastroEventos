using CadastroEventos.Models;

namespace CadastroEventos;

public partial class ResumePage : ContentPage
{
    public ResumePage(Evento evento)
    {
        InitializeComponent();

        // Preenche os Labels com os dados do evento
        LblNome.Text = $"{evento.Nome}";
        LblLocal.Text = $"Local: {evento.Local}";

        LblDataInicio.Text =
            $"Início: {evento.DataInicio:dd/MM/yyyy}";

        LblDataTermino.Text =
            $"Término: {evento.DataTermino:dd/MM/yyyy}";

        // Usa TimeSpan para exibir a duração
        LblDuracao.Text =
            $"Duração: {evento.DuracaoEmDias} dia(s) " +
            $"({evento.DuracaoTimeSpan.TotalHours:F0}h)";

        LblParticipantes.Text =
            $"Participantes: {evento.NumeroParticipantes}";

        LblCustoPorParticipante.Text =
            $"Custo/Participante: {evento.CustoPorParticipante:C2}";

        // Custo total em destaque
        LblCustoTotal.Text =
            $"Custo Total: {evento.CustoTotal:C2}";
    }

    private async void OnVoltarClicked(
        object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}