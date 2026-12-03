// Lançada quando já existe outra reserva da mesma área no horário pedido
public class HorarioIndisponivelException : RegraDeNegocioException
{
    // Reserva que já ocupa o horário (para mostrar com quem bateu)
    public Reserva ReservaExistente { get; private set; }

    public HorarioIndisponivelException(Reserva reservaExistente)
        : base($"{reservaExistente.Area.Nome} já está reservado(a) nesse horário pela unidade {reservaExistente.Unidade.Numero} " +
               $"({reservaExistente.Inicio:dd/MM/yyyy HH:mm} até {reservaExistente.Fim:HH:mm}).")
    {
        ReservaExistente = reservaExistente;
    }
}
