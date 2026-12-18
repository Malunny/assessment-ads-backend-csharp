using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AtAdsBackend.Pages;

public class ControleDePacoteTuristico(PacoteTuristicoServico pacoteTuristicoServico,
    DestinoServico destinoServico) : PageModel
{
    [BindProperty] public PedidoDeSalvarPacoteTuristico PedidoDeSalvarPacoteTuristico { get; set; } = new();
    public List<SelectListItem> OpcoesDeDestino { get; set; } = new();
    public void OnGet(int pacoteId)
    {
        try
        {
            if (pacoteId != 0)
                PedidoDeSalvarPacoteTuristico = new PedidoDeSalvarPacoteTuristico
                    (pacoteTuristicoServico.PegarPorId(pacoteId));
            
            CarregarOpcoesDeDestinos();
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message + " (Considere recarregar a página)";
        }
    }

    public void OnPost(int pacoteId)
    {
        if (!ModelState.IsValid)
            return;
        try
        {
            CarregarOpcoesDeDestinos();
            PedidoDeSalvarPacoteTuristico.Id = pacoteId;
            pacoteTuristicoServico.SalvarPacotePorPedido(PedidoDeSalvarPacoteTuristico);
            TempData["Sucesso"] = "Pacote Turístico salvo com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
    }

    private void CarregarOpcoesDeDestinos()
    {
        var destinos = destinoServico.PegarTodos();

        OpcoesDeDestino = destinos.Select(destino => new SelectListItem
        {
            Value = destino.Id.ToString(),
            Text = destino.Nome
        }).ToList();
    }
}