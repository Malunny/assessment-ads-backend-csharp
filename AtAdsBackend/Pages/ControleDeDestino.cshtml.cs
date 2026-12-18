using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class ControleDeDestino : PageModel
{
    [BindProperty] public PedidoDeSalvarDestino PedidoDeSalvarDestino { get; set; } = new();
    public void OnGet()
    {
        
    }
}