using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend.Servicos;

public class PacoteTuristicoServico
{
    private ContextoDados _contextoDados;
    private DestinoServico _destinoServico;
    public static readonly DateTime DataMinimaDeInicio = new DateTime(2024, 1, 1);
    public PacoteTuristicoServico(ContextoDados contextoDados, DestinoServico destinoServico)
    {
        _contextoDados = contextoDados;
        _destinoServico = destinoServico;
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

    public void DescontarValorDePacote(PacoteTuristico pacoteTuristico, CalculateDelegate calculadorDesconto)
    {
        pacoteTuristico.Preco = calculadorDesconto(pacoteTuristico.Preco);
    }

    public void SalvarPacotePorPedido(PedidoDeSalvarPacoteTuristico pedido)
    {
        PacoteTuristico pacoteTuristico;
        var pacoteTuristicoDoPedido = new PacoteTuristico
        {
            Id = pedido.Id,
            Titulo = pedido.Titulo,
            CapacidadeMaxima = pedido.CapacidadeMaxima,
            DataInicio = pedido.DataInicio,
            Preco = pedido.Preco,
            Destinos = pedido.DestinosIds.Select(destinoId => _destinoServico.PegarPorId(destinoId)).ToList(),
        };
        if (pedido.Id != 0)
        {
            pacoteTuristico = PegarPorId(pedido.Id);
            
            AtualizarPacote(pacoteTuristico, pacoteTuristicoDoPedido);
            
            GarantirCamposValidosDoPacote(pacoteTuristico);
            
            _contextoDados.PacotesTuristicos.Update(pacoteTuristico);
        }
        else
        {
            GarantirCamposValidosDoPacote(pacoteTuristicoDoPedido);
            
            _contextoDados.PacotesTuristicos.Add(pacoteTuristicoDoPedido);
        }
        
        _contextoDados.SaveChanges();
    }

    public void AtualizarPacote(PacoteTuristico pacoteTuristico, PacoteTuristico atualizador)
    {
        pacoteTuristico.CapacidadeMaxima = atualizador.CapacidadeMaxima;
        pacoteTuristico.DataInicio = atualizador.DataInicio;
        pacoteTuristico.Destinos = atualizador.Destinos;
        pacoteTuristico.Preco = atualizador.Preco;
        pacoteTuristico.Titulo = atualizador.Titulo;
    }

    private void GarantirCamposValidosDoPacote(PacoteTuristico pacoteTuristico)
    {
        if (pacoteTuristico.CapacidadeMaxima < 1)
            throw new Exception("A capacidade mínima deve ser maior que zero.");
        if (pacoteTuristico.DataInicio < DataMinimaDeInicio)
            throw new Exception($"A data de inicio deve ser maior que a data" +
                                $" mínima de início {DataMinimaDeInicio.ToShortDateString()}.");
        if (pacoteTuristico.Preco < 1)
            throw new Exception("O preço deve ser maior que zero.");
    }
}