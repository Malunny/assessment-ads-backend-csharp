using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;
[Authorize]
public class CadastrarCliente(ClienteServico clienteServico) : PageModel
{
    [BindProperty] public PedidoDeCasdastroDeCliente PedidoDeCadastro { get; set; }
    
    public void OnGet()
    {
        
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        
        clienteServico.CadastrarCliente(PedidoDeCadastro);

        TempData["Sucesso"] = "Cliente cadastrado com sucesso!";
        
        return Page();
    }
}