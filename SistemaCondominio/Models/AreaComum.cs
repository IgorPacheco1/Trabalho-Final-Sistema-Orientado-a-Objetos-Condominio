using System;
using System.Collections.Generic;
using System.Linq;

public abstract class AreaComum
{
    public string Nome { get; private set; }
    public int Capacidade { get; private set; }

    // Lista privada: reserva só entra pelo método Reservar, que aplica as regras
    private List<Reserva> reservas = new List<Reserva>();

    // Somente leitura: quem está fora não consegue dar Add/Remove direto
    public IReadOnlyList<Reserva> Reservas => reservas;

    protected AreaComum(string nome, int capacidade)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome da área comum não pode ser vazio.");
        if (capacidade <= 0)
            throw new ArgumentException("A capacidade deve ser maior que zero.");

        Nome = nome.Trim();
        Capacidade = capacidade;
    }

    // Cada área tem a sua regra de reserva (lança exceção se não for atendida)
    public abstract void ValidarReserva(DateTime inicio, DateTime fim);

    // Texto da regra, usado no menu antes de reservar
    public abstract string DescreverRegra();

    // Faz a reserva aplicando as regras comuns a todas as áreas
    // e a regra própria de cada uma (ValidarReserva)
    public Reserva Reservar(Unidade unidade, DateTime inicio, DateTime fim)
    {
        // 1. Dados básicos (unidade, fim depois do início, data não passada)
        Reserva nova = new Reserva(this, unidade, inicio, fim);

        // 2. Unidade inadimplente não reserva área comum
        if (unidade.EstaInadimplente())
            throw new InvalidOperationException(
                $"A unidade {unidade.Numero} está inadimplente e não pode reservar áreas comuns.");

        // 3. Regra própria da área (polimorfismo)
        ValidarReserva(inicio, fim);

        // 4. Não pode ter duas reservas no mesmo horário
        Reserva? conflito = reservas.FirstOrDefault(r => r.ConflitaCom(inicio, fim));
        if (conflito != null)
            throw new InvalidOperationException(
                $"{Nome} já está reservado(a) nesse horário ({conflito.Inicio:dd/MM/yyyy HH:mm} até {conflito.Fim:HH:mm}).");

        reservas.Add(nova);
        return nova;
    }

    // Reservas que ainda não terminaram, em ordem de data
    public List<Reserva> ListarProximasReservas()
    {
        return reservas.Where(r => r.Fim > DateTime.Now)
                       .OrderBy(r => r.Inicio)
                       .ToList();
    }

    public override string ToString()
    {
        return $"{Nome} - capacidade {Capacidade} pessoas - regra: {DescreverRegra()}";
    }
}
