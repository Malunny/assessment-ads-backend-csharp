using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AtAdsBackend.Pages;

public class TabelaDePacotesTuristicos(PacoteTuristicoServico pacoteTuristicoServico) : PageModel
{
    public List<PacoteTuristico> PacotesTuristicos { get; set; } = new();
    
    public void OnGet()
    {
        PacotesTuristicos = pacoteTuristicoServico.PegarTodos();
    }
}