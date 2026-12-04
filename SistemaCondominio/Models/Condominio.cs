using System;
using System.Collections.Generic;
using System.Linq;

// Classe central do domínio: agrega unidades, áreas comuns e ocorrências e concentra as regras do condomínio.
public class Condominio
{
    public string Nome { get; private set; }

    // Listas privadas para garantir encapsulamento (ninguém de fora altera diretamente com Add/Remove)
    private List<Unidade> unidades = new List<Unidade>();
    private List<AreaComum> areasComuns = new List<AreaComum>();
    private List<Ocorrencia> ocorrencias = new List<Ocorrencia>();

    // Exposição somente leitura para consulta no Menu, UI e relatórios
    public IReadOnlyList<Unidade> Unidades => unidades;
    public IReadOnlyList<AreaComum> AreasComuns => areasComuns;
    public IReadOnlyList<Ocorrencia> Ocorrencias => ocorrencias;

    public Condominio(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do condomínio não pode ser vazio.");

        Nome = nome.Trim();

        // Áreas comuns padrão do condomínio (cada uma com a sua regra de reserva)
        AdicionarAreaComum(new SalaoDeFestas("Salão de Festas", 80));
        AdicionarAreaComum(new Churrasqueira("Churrasqueira", 20));
        AdicionarAreaComum(new Quadra("Quadra", 10));
    }

    // Valida nulidade e duplicidade pelo número da unidade (ignorando maiúsculas/minúsculas)
    public void AdicionarUnidade(Unidade unidade)
    {
        if (unidade == null)
            throw new ArgumentException("Unidade inválida.");

        if (unidades.Any(u => u.Numero.Equals(unidade.Numero, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Já existe uma unidade com o número {unidade.Numero}.");

        unidades.Add(unidade);
    }

    // Retorna Unidade? porque a unidade pode não existir (quem chamar deve checar null)
    public Unidade? BuscarUnidade(string numero)
    {
        if (string.IsNullOrWhiteSpace(numero))
            return null;

        string numeroLimpo = numero.Trim();
        return unidades.FirstOrDefault(u => u.Numero.Equals(numeroLimpo, StringComparison.OrdinalIgnoreCase));
    }

    // Percorre todas as unidades delegando a busca de CPF para cada Unidade.BuscarMorador()
    public Morador? BuscarMoradorPorCpf(string cpf)
    {
        if (string.IsNullOrWhiteSpace(cpf))
            return null;

        string cpfLimpo = cpf.Trim();
        foreach (Unidade unidade in unidades)
        {
            Morador? morador = unidade.BuscarMorador(cpfLimpo);
            if (morador != null)
                return morador;
        }

        return null;
    }

    // Adiciona o morador na unidade garantindo que o CPF seja único no condomínio inteiro
    // (a Unidade só confere CPF repetido dentro dela mesma)
    public void AdicionarMorador(Unidade unidade, Morador morador)
    {
        if (unidade == null)
            throw new ArgumentException("Unidade inválida.");
        if (morador == null)
            throw new ArgumentException("Morador inválido.");

        foreach (Unidade u in unidades)
        {
            if (u.BuscarMorador(morador.Cpf) != null)
                throw new InvalidOperationException(
                    $"O CPF {morador.Cpf} já está cadastrado na unidade {u.Numero}.");
        }

        unidade.AdicionarMorador(morador);
    }

    // Adiciona uma nova área comum validando duplicidade de nome
    public void AdicionarAreaComum(AreaComum area)
    {
        if (area == null)
            throw new ArgumentException("Área comum inválida.");

        if (areasComuns.Any(a => a.Nome.Equals(area.Nome, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException($"Já existe uma área comum cadastrada com o nome '{area.Nome}'.");

        areasComuns.Add(area);
    }

    public AreaComum? BuscarAreaComum(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return null;

        string nomeLimpo = nome.Trim();
        return areasComuns.FirstOrDefault(a => a.Nome.Equals(nomeLimpo, StringComparison.OrdinalIgnoreCase));
    }

    // Gera as taxas de todas as unidades para um mês/ano com vencimento fixo no dia 10.
    // Retorna uma tupla (Geradas, Ignoradas) para informar quantas foram criadas e quantas já existiam.
    public (int Geradas, int Ignoradas) GerarTaxasDoMes(int mes, int ano)
    {
        if (mes < 1 || mes > 12)
            throw new ArgumentException("O mês deve estar entre 1 e 12.");
        if (ano < 2000)
            throw new ArgumentException("Ano inválido.");
        if (unidades.Count == 0)
            throw new InvalidOperationException("Não há unidades cadastradas no condomínio.");

        // Regra de negócio: vencimento padrão sempre no dia 10 do mês/ano de referência
        DateTime vencimento = new DateTime(ano, mes, 10);
        int geradas = 0;
        int ignoradas = 0;

        foreach (Unidade unidade in unidades)
        {
            try
            {
                // Polimorfismo: cada subclasse (Apartamento, Cobertura, SalaComercial) calcula seu próprio valor
                decimal valor = unidade.CalcularTaxa();
                Taxa novaTaxa = new Taxa(mes, ano, valor, vencimento);
                unidade.AdicionarTaxa(novaTaxa);
                geradas++;
            }
            catch (InvalidOperationException)
            {
                // Unidade.AdicionarTaxa() lança InvalidOperationException se a taxa já existir;
                // tratamos aqui dentro para não interromper a geração das demais unidades.
                ignoradas++;
            }
        }

        return (geradas, ignoradas);
    }

    // Filtra apenas unidades que possuem ao menos uma taxa vencida e não paga
    public IReadOnlyList<Unidade> ListarInadimplentes()
    {
        return unidades.Where(u => u.EstaInadimplente()).ToList();
    }

    public void AdicionarOcorrencia(Ocorrencia ocorrencia)
    {
        if (ocorrencia == null)
            throw new ArgumentException("Ocorrência inválida.");

        ocorrencias.Add(ocorrencia);
    }

    // Junta as próximas reservas de todas as áreas, em ordem de data
    public IReadOnlyList<Reserva> ListarProximasReservas()
    {
        return areasComuns.SelectMany(a => a.ListarProximasReservas())
                          .OrderBy(r => r.Inicio)
                          .ToList();
    }
}
