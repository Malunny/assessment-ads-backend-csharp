using AtAdsBackend.Servicos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

[Authorize]
public class ControleDeDestino(DestinoServico destinoServico) : PageModel
{
    [BindProperty] public PedidoDeSalvarDestino PedidoDeSalvarDestino { get; set; } = new();
    public void OnGet(int destinoId)
    {
        try
        {
            if (destinoId != 0)
            {
                var destinoPorId = destinoServico.PegarPorId(destinoId);
                PedidoDeSalvarDestino.Id = destinoId;
                PedidoDeSalvarDestino.Nome = destinoPorId.Nome;
                PedidoDeSalvarDestino.Pais = destinoPorId.Pais;
            }
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
    }

    public void OnPost(int destinoId)
    {
        if (!ModelState.IsValid)
            return;
        try
        {
            PedidoDeSalvarDestino.Id = destinoId;
            destinoServico.SalvarDestino(PedidoDeSalvarDestino);
            TempData["Sucesso"] = "Destino salvo com sucesso!";
        }
        catch (Exception ex)
        {
            TempData["Erro"] = ex.Message;
        }
    }
}