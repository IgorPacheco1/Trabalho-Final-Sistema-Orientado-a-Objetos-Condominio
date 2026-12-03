using System;

public class Quadra : AreaComum
{
    // Regra: no máximo 2 horas por reserva
    public static readonly TimeSpan DuracaoMaxima = TimeSpan.FromHours(2);

    public Quadra(string nome, int capacidade)
        : base(nome, capacidade)
    {
    }

    public override void ValidarReserva(DateTime inicio, DateTime fim)
    {
        if (fim - inicio > DuracaoMaxima)
            throw new InvalidOperationException(
                $"A quadra pode ser reservada por no máximo {DuracaoMaxima.TotalHours} horas.");
    }

    public override string DescreverRegra()
    {
        return $"no máximo {DuracaoMaxima.TotalHours} horas por reserva";
    }

    public override string ToString()
    {
        return "Quadra - " + base.ToString();
    }
}
