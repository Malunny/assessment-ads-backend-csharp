using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class RealizarReserva(ReservaServico reservaServico, 
    PacoteTuristicoServico pacoteTuristicoServico,
    ClienteServico clienteServico) : PageModel
{
    [BindProperty] public PedidoReserva PedidoReserva { get; set; } = new();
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
            AlimentarDados();
            reservaServico.ReservarPacoteParaCliente(PedidoReserva);
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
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