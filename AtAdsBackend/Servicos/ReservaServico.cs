using AtAdsBackend.Modelos;
using AtAdsBackend.Servicos.Pedidos;

namespace AtAdsBackend.Servicos;

public class ReservaServico
{
    private ContextoDados _contextoDados;
    private ClienteServico _clienteServico;
    private PacoteTuristicoServico _pacoteTuristicoServico;
    public ReservaServico(ContextoDados contextoDados, ClienteServico clienteServico, PacoteTuristicoServico pacoteTuristicoServico)
    {
        _contextoDados = contextoDados;
        _clienteServico = clienteServico;
        _pacoteTuristicoServico = pacoteTuristicoServico;
    }

    public List<Reserva> PegarReservasDePacoteTuristico(PacoteTuristico pacoteTuristico)
    {
        var reservas = _contextoDados.Reservas.Where(reserva => reserva.PacoteTuristicoId == pacoteTuristico.Id).ToList();
        
        return reservas;
    }
    
    public void ReservarPacoteParaCliente(PedidoReserva pedidoReserva, Action aoUltrapassarMaximoDeReservas)
    {
        var cliente = _clienteServico.PegarPorId(pedidoReserva.ClienteId);
        
        GarantirPacoteNaoReservadoNaData(cliente.Reservas, pedidoReserva);
        
        var pacoteTuristico = _pacoteTuristicoServico.PegarPorId(pedidoReserva.PacoteTuristicoId);
        
        GarantirReservaDePacoteDisponivel(pacoteTuristico);
        GarantirDataDeReservaValida(pedidoReserva);
        
        var reserva = new Reserva
        {
            ClienteId = pedidoReserva.ClienteId,
            DataReserva = pedidoReserva.DataDesejada,
            PacoteTuristicoId = pedidoReserva.PacoteTuristicoId
        };
        
        reserva.CapacityReached += aoUltrapassarMaximoDeReservas;

        if (pacoteTuristico.CapacidadeMaxima == pacoteTuristico.Reservas.Count)
        {
            reserva.EmitirCapacidadeMaximaAlcancada();
            return;
        }
        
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
        var reservasDoPacote = this.PegarReservasDePacoteTuristico(pacoteTuristico);
        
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