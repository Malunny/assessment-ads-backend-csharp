using AtAdsBackend.Modelos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend.Servicos;

public class DestinoServico
{
    private ContextoDados _contextoDados;
    
    public DestinoServico(ContextoDados contextoDados)
    {
        _contextoDados = contextoDados;
    }

    public List<Destino> PegarTodos()
    {
        return _contextoDados
            .Destinos
            .ToList();
    }
}