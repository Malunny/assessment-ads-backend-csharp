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
            .Include(destino => destino.PacoteTuristicos)
            .ToList();
    }

    public Destino PegarPorId(int id)
    {
        var destino = _contextoDados.Destinos.FirstOrDefault(x => x.Id == id);

        if (destino == null)
        {
            throw new Exception($"Destino de id {id} não encontrado.");
        }
        
        return destino;
    }

    public void SalvarDestino(PedidoDeSalvarDestino pedidoDeSalvarDestino)
    {
        Destino destino;
        
        if (pedidoDeSalvarDestino.Id != 0)
        {
            destino = PegarPorId(pedidoDeSalvarDestino.Id);
            var destinoAtualizador = new Destino
            {
                Id = pedidoDeSalvarDestino.Id,
                Nome = pedidoDeSalvarDestino.Nome,
                Pais = pedidoDeSalvarDestino.Pais,
            };
            
            AtualizarDestino(destino, destinoAtualizador);
            _contextoDados.Destinos.Update(destino);
        }
        else
        {
            destino = new Destino
            {
                Id = pedidoDeSalvarDestino.Id,
                Nome = pedidoDeSalvarDestino.Nome,
                Pais = pedidoDeSalvarDestino.Pais,
            };
            _contextoDados.Destinos.Add(destino);
        }
        
        _contextoDados.SaveChanges();
    }

    private void AtualizarDestino(Destino destinoParaAtualizar, Destino atualizador)
    {
        destinoParaAtualizar.Nome = atualizador.Nome;
        destinoParaAtualizar.Pais = atualizador.Pais;
    }

    private Destino TransformarPedidoDeSalvarEmEntidade(PedidoDeSalvarDestino pedidoDeSalvarDestino)
    {
        if (pedidoDeSalvarDestino.Id != 0)
        {
            return PegarPorId(pedidoDeSalvarDestino.Id);
        }
        
        var destino = new Destino
        {
            Id = pedidoDeSalvarDestino.Id,
            Nome = pedidoDeSalvarDestino.Nome,
            Pais = pedidoDeSalvarDestino.Pais,
        };

        return destino;
    }
}