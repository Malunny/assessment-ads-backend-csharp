using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend.Servicos;

public class PacoteTuristicoServico
{
    private ContextoDados _contextoDados;
    public PacoteTuristicoServico(ContextoDados contextoDados)
    {
        _contextoDados = contextoDados;
    }

    public List<PacoteTuristico> PegarTodos()
    {
        return _contextoDados.PacotesTuristicos.Include(pc => pc.Destinos).ToList();
    }

    public PacoteTuristico PegarPorId(int id)
    {
        var pacote = _contextoDados.PacotesTuristicos
            .Include(pc => pc.Destinos)
            .FirstOrDefault(pacote => pacote.Id == id);

        if (pacote == null)
            throw new Exception($"Pacote Turístico de Id {id} não encontrado.");
        
        return pacote;
    }
}