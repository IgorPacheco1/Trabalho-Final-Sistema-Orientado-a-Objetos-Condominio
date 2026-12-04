using System;
using System.Collections.Generic;

// Camada de interface com o usuário (console).
// Responsável apenas por exibir opções, ler entradas via Leitura e chamar os métodos do domínio,
// tratando retornos null e exceções para o programa não encerrar inesperadamente.
public class Menu
{
    private readonly Condominio condominio;

    // Recebe o Condominio por injeção no construtor para operar sobre os dados do sistema
    public Menu(Condominio condominio)
    {
        this.condominio = condominio;
    }

    // Loop principal do menu: continua rodando até o usuário escolher 0 (Sair)
    public void Exibir()
    {
        int opcao;
        do
        {
            Console.Clear();
            Console.WriteLine($"=== CONDOMÍNIO {condominio.Nome.ToUpper()} ===");
            Console.WriteLine("1 - Cadastrar Unidade");
            Console.WriteLine("2 - Listar Unidades");
            Console.WriteLine("3 - Cadastrar Morador na Unidade");
            Console.WriteLine("4 - Buscar Morador por CPF");
            Console.WriteLine("5 - Gerar Taxas do Mês");
            Console.WriteLine("6 - Pagar Taxa");
            Console.WriteLine("7 - Consultar Taxa / Situação da Unidade");
            Console.WriteLine("8 - Listar Unidades Inadimplentes");
            Console.WriteLine("9 - Registrar Ocorrência");
            Console.WriteLine("10 - Listar / Atualizar Ocorrências");
            Console.WriteLine("11 - Reservar Área Comum");
            Console.WriteLine("12 - Listar Reservas");
            Console.WriteLine("0 - Sair");

            opcao = Leitura.LerInt("Escolha uma opção: ");
            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    CadastrarUnidade();
                    break;
                case 2:
                    ListarUnidades();
                    break;
                case 3:
                    CadastrarMorador();
                    break;
                case 4:
                    BuscarMorador();
                    break;
                case 5:
                    GerarTaxasDoMes();
                    break;
                case 6:
                    PagarTaxa();
                    break;
                case 7:
                    ConsultarSituacaoUnidade();
                    break;
                case 8:
                    ListarInadimplentes();
                    break;
                case 9:
                    RegistrarOcorrencia();
                    break;
                case 10:
                    GerenciarOcorrencias();
                    break;
                case 11:
                    ReservarAreaComum();
                    break;
                case 12:
                    ListarReservas();
                    break;
                case 0:
                    Console.WriteLine("Encerrando o sistema...");
                    break;
                default:
                    Console.WriteLine("Opção inválida!");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            }

        } while (opcao != 0);
    }

    // Instancia a subclasse escolhida (Apartamento, Cobertura ou SalaComercial)
    // usando switch expression e polimorfismo na variável Unidade.
    private void CadastrarUnidade()
    {
        Console.WriteLine("Tipo de unidade:");
        Console.WriteLine("1 - Apartamento");
        Console.WriteLine("2 - Cobertura");
        Console.WriteLine("3 - Sala Comercial");
        int tipo = Leitura.LerInt("Escolha o tipo: ");

        string numero = Leitura.LerString("Número da unidade: ");
        decimal area = Leitura.LerDecimal("Área (m²): ");

        try
        {
            Unidade novaUnidade = tipo switch
            {
                1 => new Apartamento(numero, area, Leitura.LerInt("Quantidade de vagas: ")),
                2 => new Cobertura(numero, area, Leitura.LerDecimal("Área do terraço (m²): "), Leitura.LerBool("Possui piscina?")),
                3 => new SalaComercial(numero, area, Leitura.LerString("Ramo de atividade: ")),
                _ => throw new ArgumentException("Tipo de unidade inválido.")
            };

            condominio.AdicionarUnidade(novaUnidade);
            Console.WriteLine($"Unidade cadastrada com sucesso! Taxa mensal estimada: R$ {novaUnidade.CalcularTaxa():F2}");
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Erro ao cadastrar unidade: {ex.Message}");
        }
    }

    private void ListarUnidades()
    {
        if (condominio.Unidades.Count == 0)
        {
            Console.WriteLine("Nenhuma unidade cadastrada.");
            return;
        }

        Console.WriteLine("=== UNIDADES CADASTRADAS ===");
        foreach (Unidade unidade in condominio.Unidades)
        {
            // Chama automaticamente o ToString() sobrescrito de cada subclasse
            Console.WriteLine(unidade);
        }
    }

    private void CadastrarMorador()
    {
        string numero = Leitura.LerString("Número da unidade: ");
        Unidade? unidade = condominio.BuscarUnidade(numero);

        // Checagem obrigatória de null antes de acessar a unidade
        if (unidade == null)
        {
            Console.WriteLine("Unidade não encontrada.");
            return;
        }

        string nome = Leitura.LerString("Nome do morador: ");
        string cpf = Leitura.LerString("CPF (11 dígitos numéricos): ");
        string telefone = Leitura.LerString("Telefone com DDD (10 ou 11 dígitos): ");

        try
        {
            // O construtor de Morador valida nome, CPF (11 dígitos) e telefone (10-11 dígitos)
            Morador morador = new Morador(nome, cpf, telefone);
            // Condominio confere se o CPF já existe em qualquer unidade antes de adicionar
            condominio.AdicionarMorador(unidade, morador);
            Console.WriteLine($"Morador {morador.Nome} adicionado à unidade {unidade.Numero}!");
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Erro ao cadastrar morador: {ex.Message}");
        }
    }

    private void BuscarMorador()
    {
        string cpf = Leitura.LerString("CPF do morador (11 dígitos): ");
        Morador? morador = condominio.BuscarMoradorPorCpf(cpf);

        // BuscarMorador pode retornar null se o CPF não existir em nenhuma unidade
        if (morador == null)
        {
            Console.WriteLine("Morador não encontrado.");
            return;
        }

        Console.WriteLine($"Morador encontrado: {morador.Nome} | CPF: {morador.Cpf} | Tel: {morador.Telefone}");
    }

    private void GerarTaxasDoMes()
    {
        int mes = Leitura.LerInt("Mês (1-12): ");
        int ano = Leitura.LerInt("Ano: ");

        try
        {
            var (geradas, ignoradas) = condominio.GerarTaxasDoMes(mes, ano);
            Console.WriteLine($"Taxas de {mes:00}/{ano} processadas (vencimento dia 10/{mes:00}/{ano}).");
            Console.WriteLine($"Geradas: {geradas} | Já existentes (ignoradas): {ignoradas}");
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Erro ao gerar taxas: {ex.Message}");
        }
    }

    private void PagarTaxa()
    {
        string numero = Leitura.LerString("Número da unidade: ");
        Unidade? unidade = condominio.BuscarUnidade(numero);

        if (unidade == null)
        {
            Console.WriteLine("Unidade não encontrada.");
            return;
        }

        int mes = Leitura.LerInt("Mês da taxa: ");
        int ano = Leitura.LerInt("Ano da taxa: ");

        try
        {
            // Unidade.PagarTaxa() busca a taxa e lança InvalidOperationException se não existir ou já estiver paga
            unidade.PagarTaxa(mes, ano);
            Console.WriteLine($"Taxa de {mes:00}/{ano} da unidade {unidade.Numero} paga com sucesso!");
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Não foi possível pagar: {ex.Message}");
        }
    }

    private void ConsultarSituacaoUnidade()
    {
        string numero = Leitura.LerString("Número da unidade: ");
        Unidade? unidade = condominio.BuscarUnidade(numero);

        if (unidade == null)
        {
            Console.WriteLine("Unidade não encontrada.");
            return;
        }

        Console.WriteLine(unidade);
        Console.WriteLine($"Total em aberto: R$ {unidade.TotalEmAberto():F2}");
        Console.WriteLine($"Inadimplente: {(unidade.EstaInadimplente() ? "SIM" : "NÃO")}");

        if (Leitura.LerBool("\nDeseja consultar uma taxa específica?"))
        {
            int mes = Leitura.LerInt("Mês: ");
            int ano = Leitura.LerInt("Ano: ");

            // BuscarTaxa pode retornar null se não houver taxa gerada para aquele mês/ano
            Taxa? taxa = unidade.BuscarTaxa(mes, ano);
            if (taxa == null)
            {
                Console.WriteLine("Nenhuma taxa encontrada para esse mês/ano.");
            }
            else
            {
                Console.WriteLine(taxa);
            }
        }
    }

    private void ListarInadimplentes()
    {
        IReadOnlyList<Unidade> inadimplentes = condominio.ListarInadimplentes();

        if (inadimplentes.Count == 0)
        {
            Console.WriteLine("Nenhuma unidade inadimplente no momento.");
            return;
        }

        Console.WriteLine("=== UNIDADES INADIMPLENTES ===");
        foreach (Unidade unidade in inadimplentes)
        {
            Console.WriteLine($"{unidade} | Total em aberto: R$ {unidade.TotalEmAberto():F2}");
        }
    }

    private void RegistrarOcorrencia()
    {
        string cpf = Leitura.LerString("CPF do morador autor (11 dígitos): ");
        Morador? autor = condominio.BuscarMoradorPorCpf(cpf);

        // Garante que existe um autor válido antes de criar a Ocorrencia
        if (autor == null)
        {
            Console.WriteLine("Morador não encontrado. Apenas moradores cadastrados podem registrar ocorrências.");
            return;
        }

        string descricao = Leitura.LerString("Descrição da ocorrência: ");

        try
        {
            Ocorrencia ocorrencia = new Ocorrencia(descricao, autor);
            condominio.AdicionarOcorrencia(ocorrencia);
            Console.WriteLine("Ocorrência registrada com sucesso!");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Erro ao registrar ocorrência: {ex.Message}");
        }
    }

    private void GerenciarOcorrencias()
    {
        if (condominio.Ocorrencias.Count == 0)
        {
            Console.WriteLine("Nenhuma ocorrência registrada.");
            return;
        }

        Console.WriteLine("=== OCORRÊNCIAS ===");
        for (int i = 0; i < condominio.Ocorrencias.Count; i++)
        {
            Ocorrencia o = condominio.Ocorrencias[i];
            Console.WriteLine($"{i + 1} - [{o.Situacao}] {o.Descricao} (Autor: {o.Autor.Nome}, Data: {o.Data:dd/MM/yyyy HH:mm})");
        }

        if (!Leitura.LerBool("\nDeseja alterar a situação de alguma ocorrência?"))
            return;

        int indice = Leitura.LerInt("Número da ocorrência: ") - 1;
        if (indice < 0 || indice >= condominio.Ocorrencias.Count)
        {
            Console.WriteLine("Ocorrência inválida.");
            return;
        }

        Console.WriteLine("Nova situação: 1 - Aberta | 2 - EmAndamento | 3 - Resolvida");
        int situacaoNum = Leitura.LerInt("Escolha: ");

        try
        {
            // AlterarSituacao valida se a transição entre estados é permitida pelo domínio
            condominio.Ocorrencias[indice].AlterarSituacao((SituacaoOcorrencia)situacaoNum);
            Console.WriteLine("Situação atualizada com sucesso!");
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            Console.WriteLine($"Não foi possível alterar: {ex.Message}");
        }
    }

    // Mostra as áreas com a regra de cada uma, lê unidade e horário e chama AreaComum.Reservar(),
    // tratando cada exceção personalizada com uma mensagem específica.
    private void ReservarAreaComum()
    {
        Console.WriteLine("=== ÁREAS COMUNS ===");
        for (int i = 0; i < condominio.AreasComuns.Count; i++)
        {
            // ToString() de cada área já mostra a regra (polimorfismo via DescreverRegra)
            Console.WriteLine($"{i + 1} - {condominio.AreasComuns[i]}");
        }

        int indice = Leitura.LerInt("Escolha a área: ") - 1;
        if (indice < 0 || indice >= condominio.AreasComuns.Count)
        {
            Console.WriteLine("Área inválida.");
            return;
        }
        AreaComum area = condominio.AreasComuns[indice];

        string numero = Leitura.LerString("Número da unidade: ");
        Unidade? unidade = condominio.BuscarUnidade(numero);
        if (unidade == null)
        {
            Console.WriteLine("Unidade não encontrada.");
            return;
        }

        DateTime inicio = Leitura.LerDataHora("Início (dd/MM/aaaa HH:mm): ");
        DateTime fim = Leitura.LerDataHora("Fim (dd/MM/aaaa HH:mm): ");

        try
        {
            Reserva reserva = area.Reservar(unidade, inicio, fim);
            Console.WriteLine($"Reserva confirmada: {reserva}");
        }
        catch (UnidadeInadimplenteException ex)
        {
            Console.WriteLine($"Reserva negada: {ex.Message}");
            Console.WriteLine("Regularize as taxas em aberto (opção 6) para poder reservar.");
        }
        catch (HorarioIndisponivelException ex)
        {
            Console.WriteLine($"Horário indisponível: {ex.Message}");
        }
        catch (RegraDaAreaException ex)
        {
            Console.WriteLine($"Reserva fora da regra: {ex.Message}");
            Console.WriteLine($"Regra da {ex.Area.Nome}: {ex.Area.DescreverRegra()}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Dados inválidos: {ex.Message}");
        }
    }

    private void ListarReservas()
    {
        IReadOnlyList<Reserva> reservas = condominio.ListarProximasReservas();

        if (reservas.Count == 0)
        {
            Console.WriteLine("Nenhuma reserva futura.");
            return;
        }

        Console.WriteLine("=== PRÓXIMAS RESERVAS ===");
        foreach (Reserva reserva in reservas)
        {
            Console.WriteLine(reserva);
        }
    }
}
