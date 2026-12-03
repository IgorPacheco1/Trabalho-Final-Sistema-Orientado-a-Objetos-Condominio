using System;

public class Churrasqueira : AreaComum
{
    // Regra: uso até as 22h, no mesmo dia
    public static readonly TimeSpan HorarioLimite = new TimeSpan(22, 0, 0);

    public Churrasqueira(string nome, int capacidade)
        : base(nome, capacidade)
    {
    }

    public override void ValidarReserva(DateTime inicio, DateTime fim)
    {
        if (fim.Date != inicio.Date)
            throw new RegraDaAreaException(this,
                "A reserva da churrasqueira deve começar e terminar no mesmo dia.");
        if (fim.TimeOfDay > HorarioLimite)
            throw new RegraDaAreaException(this,
                $"A churrasqueira só pode ser usada até as {HorarioLimite:hh\\:mm}.");
    }

    public override string DescreverRegra()
    {
        return $"uso até as {HorarioLimite:hh\\:mm}, no mesmo dia";
    }

    public override string ToString()
    {
        return "Churrasqueira - " + base.ToString();
    }
}
