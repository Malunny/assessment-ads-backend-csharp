using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class TabelaDeDestinos(DestinoServico destinoServico) : PageModel
{
    public List<Destino> Destinos { get; set; } = new();
    
    public void OnGet()
    {
        Destinos = destinoServico.PegarTodos();
    }
}