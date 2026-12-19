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
    private Action<string> _escreverMensagem;
    public List<PacoteTuristico> PacoteTuristicos { get; set; } = new();
    public List<Cliente> Clientes { get; set; } = new();
    public int PacotePreSelecionado { get; set; } = 0;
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
            AlimentarDados();
            reservaServico.ReservarPacoteParaCliente(PedidoReserva);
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

    private void AlimentarDados(int pacoteId = 0)
    {
        PacoteTuristicos = pacoteTuristicoServico.PegarTodos();
        Clientes = clienteServico.PegarTodos();
        if (pacoteId != 0)
            PacotePreSelecionado = pacoteId;
    }
}