public class Morador
{
    public string Nome { get; private set; }
    public string Cpf { get; private set; }
    public string Telefone { get; private set; }

    public Morador(string nome, string cpf, string telefone)
    {
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(cpf) || string.IsNullOrWhiteSpace(telefone))
        {
            throw new ArgumentException("Nome, CPF e telefone não podem ser nulos ou vazios nem conter apenas espaços em branco.");
        }

        // Remove espaços no começo e no fim antes de validar
        nome = nome.Trim();
        cpf = cpf.Trim();
        telefone = telefone.Trim();

        if (cpf.Length != 11 || !cpf.All(char.IsDigit))
        {
            throw new ArgumentException("CPF deve conter exatamente 11 dígitos numéricos.");
        }

        if (telefone.Length < 10 || telefone.Length > 11 || !telefone.All(char.IsDigit))
        {
            throw new ArgumentException("Telefone deve conter o DDD seguido do número, com 10 ou 11 dígitos numéricos.");
        }

        Nome = nome;
        Cpf = cpf;
        Telefone = telefone;
    }

    public override string ToString()
    {
        return $"{Nome} - CPF {Cpf} - Tel. {Telefone}";
    }
}
