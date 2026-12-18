using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;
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

    public void SalvarDestino(PedidoDeSalvarDestino pedidoDeSalvarDestino)
    {
        var destino = ConverterPedidoDeSalvarDestinoParaModelo(pedidoDeSalvarDestino);
        
        RastrearDestinoParaSalvar(destino);
        
        _contextoDados.SaveChanges();
    }

    private void RastrearDestinoParaSalvar(Destino destino)
    {
        if (destino.Id == 0)
            _contextoDados.Destinos.Entry(destino).State = EntityState.Added;
        else
            _contextoDados.Destinos.Entry(destino).State = EntityState.Modified;
    }

    private Destino ConverterPedidoDeSalvarDestinoParaModelo(PedidoDeSalvarDestino pedidoDeSalvarDestino)
    {
        var destino = new Destino
        {
            Id = pedidoDeSalvarDestino.Id,
            Nome = pedidoDeSalvarDestino.Nome,
            Pais = pedidoDeSalvarDestino.Pais,
        };

        return destino;
    }
}