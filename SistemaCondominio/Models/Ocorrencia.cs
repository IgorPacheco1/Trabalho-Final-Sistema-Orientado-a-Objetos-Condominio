public class Ocorrencia
{
    public string Descricao { get; private set; }
    public DateTime Data { get; private set; }
    public SituacaoOcorrencia Situacao { get; private set; }
    public Morador Autor { get; private set; }

    public Ocorrencia(string descricao, Morador autor)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ArgumentException("Descrição não pode ser nula ou vazia nem conter apenas espaços em branco.");
        }

        if (autor == null)
        {
            throw new ArgumentException("Autor não pode ser nulo.");
        }

        Data = DateTime.Now;
        Situacao = SituacaoOcorrencia.Aberta;
        Descricao = descricao.Trim();
        Autor = autor;
    }

    public void AlterarSituacao(SituacaoOcorrencia novaSituacao)
    {
        if (!Enum.IsDefined(typeof(SituacaoOcorrencia), novaSituacao))
        {
            throw new ArgumentException("Situação inválida.");
        }

        if (Situacao == novaSituacao)
        {
            throw new InvalidOperationException("A situação da ocorrência já está definida como a situação desejada.");
        }

        if (Situacao == SituacaoOcorrencia.Resolvida)
        {
            throw new InvalidOperationException("Não é possível alterar a situação de uma ocorrência que já foi resolvida.");
        }

        if (Situacao == SituacaoOcorrencia.EmAndamento && novaSituacao == SituacaoOcorrencia.Aberta)
        {
            throw new InvalidOperationException("Não é possível alterar a situação de uma ocorrência de 'Em Andamento' para 'Aberta'.");
        }

        if (Situacao == SituacaoOcorrencia.Aberta && novaSituacao == SituacaoOcorrencia.Resolvida)
        {
            throw new InvalidOperationException("Não é possível alterar a situação de uma ocorrência de 'Aberta' para 'Resolvida' diretamente. Primeiro, altere para 'Em Andamento'.");
        }

        Situacao = novaSituacao;
    }

    public override string ToString()
    {
        return $"[{Situacao}] {Descricao} - autor: {Autor.Nome} - {Data:dd/MM/yyyy HH:mm}";
    }
}