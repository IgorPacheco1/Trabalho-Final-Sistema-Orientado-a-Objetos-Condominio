using System;
using System.Globalization;

// Classe estática auxiliar: não precisa ser instanciada (new Leitura()) para ser usada.
// Centraliza a leitura do teclado para evitar repetir TryParse e validações por todo o Menu.
public static class Leitura
{
    // Lê um texto obrigatório em loop até o usuário digitar algo que não seja vazio ou só espaços
    public static string LerString(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(entrada))
            {
                return entrada.Trim();
            }

            Console.WriteLine("Entrada inválida. O texto não pode ser vazio.");
        }
    }

    // Usa int.TryParse para converter sem lançar exceção caso o usuário digite letras
    public static int LerInt(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (int.TryParse(Console.ReadLine(), out int valor))
            {
                return valor;
            }

            Console.WriteLine("Valor inválido. Digite um número inteiro.");
        }
    }

    // Usa decimal.TryParse para ler valores monetários ou áreas com segurança
    public static decimal LerDecimal(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
            {
                return valor;
            }

            Console.WriteLine("Valor inválido. Digite um número decimal.");
        }
    }

    // Converte respostas 's'/'sim' ou 'n'/'não' em booleano (true/false)
    public static bool LerBool(string mensagem)
    {
        while (true)
        {
            Console.Write($"{mensagem} (s/n): ");
            string entrada = (Console.ReadLine() ?? "").Trim().ToLower();

            if (entrada == "s" || entrada == "sim")
                return true;
            if (entrada == "n" || entrada == "nao" || entrada == "não")
                return false;

            Console.WriteLine("Resposta inválida. Digite 's' para sim ou 'n' para não.");
        }
    }

    // Usa DateTime.TryParseExact para aceitar somente o formato dd/MM/aaaa HH:mm (ex.: 20/12/2026 18:00)
    public static DateTime LerDataHora(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            string entrada = (Console.ReadLine() ?? "").Trim();

            if (DateTime.TryParseExact(entrada, "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture,
                                       DateTimeStyles.None, out DateTime valor))
            {
                return valor;
            }

            Console.WriteLine("Data inválida. Use o formato dd/MM/aaaa HH:mm (ex.: 20/12/2026 18:00).");
        }
    }
}
