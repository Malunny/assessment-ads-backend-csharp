using AtAdsBackend.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend.Pages;

public class IndexModel(ContextoDados contextoDados) : PageModel
{
    public List<PacoteTuristico> PacoteTuristicos { get; set; } = new();
    public void OnGet()
    {
        PacoteTuristicos = contextoDados.PacotesTuristicos.Include(pc => pc.Destinos).ToList();
    }
}