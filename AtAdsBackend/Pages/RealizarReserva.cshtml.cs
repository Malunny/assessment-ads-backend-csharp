using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class RealizarReserva(ReservaServico reservaServico, 
    PacoteTuristicoServico pacoteTuristicoServico,
    ClienteServico clienteServico,
    EscritoresDeMensagemServico escritoresDeMensagemServico) : PageModel
{
    [BindProperty] public PedidoReserva PedidoReserva { get; set; } = new();
    [BindProperty] public int QuantidadeDias { get; set; } = 1;
    private Action<string> _escreverMensagem;
    public List<PacoteTuristico> PacoteTuristicos { get; set; } = new();
    public List<Cliente> Clientes { get; set; } = new();
    public int PacotePreSelecionado { get; set; } = 0;
    public PacoteTuristico? PacoteSelecionado { get; private set; }
    public Func<int, int, decimal> CalcularValorTotal { get; private set; } =
        (_, _) => 0;

    public void OnGet(int pacoteId)
    {
       AlimentarDados(pacoteId);
    }

    public void OnPost()
    {
        try
        {
            _escreverMensagem = escritoresDeMensagemServico.LogToFile;
            _escreverMensagem += escritoresDeMensagemServico.LogToConsole;
            AlimentarDados(PedidoReserva.PacoteTuristicoId);
            var aoUltrapassarMaximoDeReservas = () =>
            {
                TempData["Aviso"] = "O pacote ultrapassou a capacidade de reservas.";
            };
            reservaServico.ReservarPacoteParaCliente(PedidoReserva, aoUltrapassarMaximoDeReservas);
            _escreverMensagem(
                $"Reserva de cliente {PedidoReserva.ClienteId} realizada para pacote {PedidoReserva.PacoteTuristicoId}.");
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
        finally
        {
            _escreverMensagem -= escritoresDeMensagemServico.LogToFile;
            _escreverMensagem -= escritoresDeMensagemServico.LogToConsole;
        }
    }

    public void OnPostCalcularValor()
    {
        AlimentarDados(PedidoReserva.PacoteTuristicoId);
    }

    private void AlimentarDados(int pacoteId = 0)
    {
        PacoteTuristicos = pacoteTuristicoServico.PegarTodos();
        Clientes = clienteServico.PegarTodos();

        PacotePreSelecionado = pacoteId != 0
            ? pacoteId
            : PacoteTuristicos.FirstOrDefault()?.Id ?? 0;

        PacoteSelecionado = PacoteTuristicos.FirstOrDefault(pacote => pacote.Id == PacotePreSelecionado);
        if (PacoteSelecionado is null)
            return;

        var pacoteSelecionado = PacoteSelecionado;
        CalcularValorTotal = (vagas, quantidadeDias) =>
            vagas * quantidadeDias * pacoteSelecionado.Preco;

        PedidoReserva.PacoteTuristicoId = pacoteSelecionado.Id;
    }
}