using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;
using Microsoft.EntityFrameworkCore;

namespace AtAdsBackend.Servicos;

public class PacoteTuristicoServico
{
    private ContextoDados _contextoDados;
    private ClienteServico _clienteServico;
    private ReservaServico _reservaServico;
    public PacoteTuristicoServico(ContextoDados contextoDados, ClienteServico clienteServico, ReservaServico reservaServico)
    {
        _contextoDados = contextoDados;
        _clienteServico = clienteServico;
        _reservaServico = reservaServico;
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

    public void ReservarPacoteParaCliente(PedidoReserva pedidoReserva)
    {
        var cliente = _clienteServico.PegarPorId(pedidoReserva.ClienteId);
        
        GarantirPacoteNaoReservadoNaData(cliente.Reservas, pedidoReserva);
        
        var pacoteTuristico = PegarPorId(pedidoReserva.PacoteTuristicoId);
        
        GarantirReservaDePacoteDisponivel(pacoteTuristico);
        GarantirDataDeReservaValida(pedidoReserva);
        
        RealizarReserva(pedidoReserva);
    }

    private void RealizarReserva(PedidoReserva pedidoReserva)
    {
        var reserva = new Reserva
        {
            ClienteId = pedidoReserva.ClienteId,
            DataReserva = pedidoReserva.DataDesejada,
            PacoteTuristicoId = pedidoReserva.PacoteTuristicoId
        };
        
        _contextoDados.Reservas.Add(reserva);
        _contextoDados.SaveChanges();
    }

    private void GarantirPacoteNaoReservadoNaData(IEnumerable<Reserva> reservasDoCliente, PedidoReserva pedidoReserva)
    {
        foreach (var reserva in reservasDoCliente)
        {
            if (reserva.DataReserva == pedidoReserva.DataDesejada && 
                reserva.PacoteTuristicoId == pedidoReserva.PacoteTuristicoId)
            {
                throw new Exception("O cliente já reservou esse pacote no dia desejado");
            }
        }
    }

    private void GarantirReservaDePacoteDisponivel(PacoteTuristico pacoteTuristico)
    {
        var reservasDoPacote = _reservaServico.PegarReservasDePacoteTuristico(pacoteTuristico);
        
        if (pacoteTuristico.CapacidadeMaxima <= reservasDoPacote.Count)
            throw new Exception("Capacidade máxima do pacote turístico atingida.");
    }

    private void GarantirDataDeReservaValida(PedidoReserva pedidoReserva)
    {
        if (pedidoReserva.DataDesejada <= DateTime.Now)
        {
            throw new Exception("A data desejada da reserva deve ser maior ou igual a atual.");
        }
    }
}