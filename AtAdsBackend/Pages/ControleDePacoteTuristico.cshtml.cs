using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AtAdsBackend.Pages;
[Authorize]
public class ControleDePacoteTuristico(PacoteTuristicoServico pacoteTuristicoServico,
    DestinoServico destinoServico,
    DescontoServico descontoServico) : PageModel
{
    [BindProperty] public PedidoDeSalvarPacoteTuristico PedidoDeSalvarPacoteTuristico { get; set; } = new();
    public Dictionary<string, CalculateDelegate> CalculadoresDeDesconto { get; set; } = new();
    public string NomeDoCalculadorDeDescontoEscolhido { get; set; }
    public List<SelectListItem> OpcoesDeDestino { get; set; } = new();
    public void OnGet(int pacoteId)
    {
        CalculadoresDeDesconto = descontoServico.GerarDescontadores();
        try
        {
            if (!string.IsNullOrEmpty(NomeDoCalculadorDeDescontoEscolhido))
                PedidoDeSalvarPacoteTuristico.Preco = CalculadoresDeDesconto
                        [NomeDoCalculadorDeDescontoEscolhido](PedidoDeSalvarPacoteTuristico.Preco);
            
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

    public IActionResult OnPost(int pacoteId)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Erro"] = "Houve um erro de validação dos itens";
            return Page();
        }
        
        CalculadoresDeDesconto = descontoServico.GerarDescontadores();
        try
        {
            if (!string.IsNullOrEmpty(NomeDoCalculadorDeDescontoEscolhido))
                PedidoDeSalvarPacoteTuristico.Preco = CalculadoresDeDesconto
                    [NomeDoCalculadorDeDescontoEscolhido](PedidoDeSalvarPacoteTuristico.Preco);
            
            CarregarOpcoesDeDestinos();
            PedidoDeSalvarPacoteTuristico.Id = pacoteId;
            pacoteTuristicoServico.SalvarPacotePorPedido(PedidoDeSalvarPacoteTuristico);
            TempData["Sucesso"] = "Pacote Turístico salvo com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }

        return Page();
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