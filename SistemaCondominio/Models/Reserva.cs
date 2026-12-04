using System;

public class Reserva
{
    public AreaComum Area { get; private set; }
    public Unidade Unidade { get; private set; }
    public DateTime Inicio { get; private set; }
    public DateTime Fim { get; private set; }

    public Reserva(AreaComum area, Unidade unidade, DateTime inicio, DateTime fim)
    {
        if (area == null)
            throw new ArgumentException("Área comum inválida.");
        if (unidade == null)
            throw new ArgumentException("Unidade inválida.");
        if (fim <= inicio)
            throw new ArgumentException("O fim da reserva deve ser depois do início.");
        if (inicio < DateTime.Now)
            throw new ArgumentException("Não é possível fazer reserva em data ou horário que já passou.");

        Area = area;
        Unidade = unidade;
        Inicio = inicio;
        Fim = fim;
    }

    // Dois horários se chocam quando um começa antes do outro terminar
    public bool ConflitaCom(DateTime inicio, DateTime fim)
    {
        return inicio < Fim && fim > Inicio;
    }

    public override string ToString()
    {
        return $"{Area.Nome} - unidade {Unidade.Numero} - {Inicio:dd/MM/yyyy HH:mm} até {Fim:dd/MM/yyyy HH:mm}";
    }
}
