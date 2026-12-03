using System;

public class SalaoDeFestas : AreaComum
{
    // Regra: reservar com no mínimo 7 dias de antecedência
    public const int DiasAntecedencia = 7;

    public SalaoDeFestas(string nome, int capacidade)
        : base(nome, capacidade)
    {
    }

    public override void ValidarReserva(DateTime inicio, DateTime fim)
    {
        if (inicio.Date < DateTime.Today.AddDays(DiasAntecedencia))
            throw new InvalidOperationException(
                $"O salão de festas precisa ser reservado com pelo menos {DiasAntecedencia} dias de antecedência.");
    }

    public override string DescreverRegra()
    {
        return $"reservar com pelo menos {DiasAntecedencia} dias de antecedência";
    }

    public override string ToString()
    {
        return "Salão de festas - " + base.ToString();
    }
}
