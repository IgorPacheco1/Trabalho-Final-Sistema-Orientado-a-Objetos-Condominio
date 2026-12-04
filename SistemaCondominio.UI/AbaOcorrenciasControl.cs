using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Área 4: Ocorrências — KPIs simétricos, botões sem duplicação de '+', filtros alinhados e tabela recortada.
public class AbaOcorrenciasControl : UserControl
{
    private readonly Condominio condominio;
    private readonly Action aoAlterarDados;

    private Label lblKpiAbertas = null!;
    private Label lblKpiAndamento = null!;
    private Label lblKpiResolvidas = null!;

    private readonly ModernComboBox cmbFiltroSituacao = new ModernComboBox { LeadingIcon = IconType.Warning, Dock = DockStyle.Fill };
    private readonly ModernTextBox txtBusca = new ModernTextBox
    {
        LeadingIcon = IconType.Search,
        PlaceholderText = "Buscar por descrição, nome ou CPF do autor...",
        Dock = DockStyle.Fill
    };

    private readonly DataGridView gridOcorrencias = new DataGridView();
    private readonly Panel hostEmpty = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyOcorrencias = new EmptyStatePanel(
        IconType.WarningEmpty,
        "Nenhuma ocorrência registrada",
        "Clique em \"Nova Ocorrência\" para registrar uma solicitação.");

    private readonly List<Ocorrencia> ocorrenciasExibidas = new List<Ocorrencia>();

    public AbaOcorrenciasControl(Condominio condominio, Action aoAlterarDados)
    {
        this.condominio = condominio;
        this.aoAlterarDados = aoAlterarDados;

        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.DeepestNavy;
        DoubleBuffered = true;

        MontarLayout();
        AtualizarDados();
    }

    private void MontarLayout()
    {
        TableLayoutPanel raiz = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Theme.DeepestNavy,
            Margin = Padding.Empty
        };
        raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 100f));
        raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        // 1. KPIs de status
        TableLayoutPanel kpis = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 14),
            BackColor = Theme.DeepestNavy
        };
        kpis.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        kpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));

        kpis.Controls.Add(AbaFinanceiroControl.CriarCardKpi(IconType.Warning, "Ocorrências Abertas", "0", out lblKpiAbertas, new Padding(0, 0, 10, 0)), 0, 0);
        kpis.Controls.Add(AbaFinanceiroControl.CriarCardKpi(IconType.Refresh, "Em Andamento", "0", out lblKpiAndamento, new Padding(5, 0, 5, 0)), 1, 0);
        kpis.Controls.Add(AbaFinanceiroControl.CriarCardKpi(IconType.Check, "Resolvidas", "0", out lblKpiResolvidas, new Padding(10, 0, 0, 0)), 2, 0);

        // 2. Card principal
        RoundedPanel card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BorderRadius = Theme.RadiusCard,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(20, 18, 20, 20)
        };

        Control header = AbaUnidadesControl.CriarCabecalhoCard(
            IconType.Warning,
            "Livro de Ocorrências",
            "Registre solicitações de moradores e acompanhe a evolução até a resolução",
            out _,
            new ModernButton
            {
                Text = "Atualizar Situação",
                Icon = IconType.Refresh,
                Variant = ButtonVariant.Primary,
                Size = new Size(176, Theme.ControlHeight),
                Margin = new Padding(10, 5, 0, 0)
            },
            BtnAtualizarSituacao_Click,
            new ModernButton
            {
                Text = "Nova Ocorrência",
                Icon = IconType.Plus,
                Variant = ButtonVariant.Secondary,
                Size = new Size(170, Theme.ControlHeight),
                Margin = new Padding(12, 5, 0, 0)
            },
            BtnNovaOcorrencia_Click);

        // Barra de filtros padronizada (78px = 12 + 20 + 36 + 10)
        TableLayoutPanel filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            ColumnCount = 3,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 10),
            Margin = Padding.Empty
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Situação"), 0, 0);
        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Pesquisar Ocorrência"), 1, 0);

        cmbFiltroSituacao.Margin = new Padding(0, 0, 10, 0);
        cmbFiltroSituacao.SetItems(new[] { "Todas as situações", "Aberta", "Em Andamento", "Resolvida" }, 0);
        cmbFiltroSituacao.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AplicarFiltros(); };

        txtBusca.Margin = new Padding(0, 0, 10, 0);
        txtBusca.EnterPressed += (_, _) => AplicarFiltros();

        ModernButton btnBuscar = new ModernButton
        {
            Text = "Buscar",
            Icon = IconType.Search,
            Variant = ButtonVariant.Primary,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        btnBuscar.Click += async (_, _) => { await Task.Yield(); AplicarFiltros(); };

        filtros.Controls.Add(cmbFiltroSituacao, 0, 1);
        filtros.Controls.Add(txtBusca, 1, 1);
        filtros.Controls.Add(btnBuscar, 2, 1);

        string[] colunas = { "Data / Hora", "Morador Autor", "CPF", "Situação", "Descrição" };
        float[] pesos = { 16f, 20f, 14f, 15f, 35f };
        Control containerTabela = AbaUnidadesControl.CriarContainerTabelaComEmptyState(
            gridOcorrencias, hostEmpty, emptyOcorrencias, colunas, pesos);

        gridOcorrencias.Columns.Add("Data", "Data / Hora");
        gridOcorrencias.Columns.Add("Autor", "Morador Autor");
        gridOcorrencias.Columns.Add("Cpf", "CPF");
        gridOcorrencias.Columns.Add("Situacao", "Situação");
        gridOcorrencias.Columns.Add("Descricao", "Descrição");
        for (int i = 0; i < pesos.Length; i++)
            gridOcorrencias.Columns[i].FillWeight = pesos[i];

        gridOcorrencias.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesSelecionada();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(filtros);
        card.Controls.Add(header);

        raiz.Controls.Add(kpis, 0, 0);
        raiz.Controls.Add(card, 0, 1);
        Controls.Add(raiz);
    }

    private void BtnNovaOcorrencia_Click(object? sender, EventArgs e)
    {
        int totalMoradores = condominio.Unidades.Sum(u => u.Moradores.Count);
        if (totalMoradores == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Nenhum morador cadastrado",
                "Cadastre pelo menos uma unidade e um morador antes de abrir uma ocorrência.");
            return;
        }

        using ModalNovaOcorrencia modal = new ModalNovaOcorrencia(condominio);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Ocorrência Registrada", "A ocorrência foi aberta e já aparece na listagem.");
        }
    }

    private void BtnAtualizarSituacao_Click(object? sender, EventArgs e)
    {
        Ocorrencia? selecionada = ObterOcorrenciaSelecionada();
        if (selecionada == null)
        {
            DialogoSistema.Aviso(FindForm(), "Selecione uma ocorrência", "Selecione um registro na tabela para alterar sua situação.");
            return;
        }

        using ModalAlterarSituacaoOcorrencia modal = new ModalAlterarSituacaoOcorrencia(selecionada);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Situação Atualizada", $"A ocorrência agora está como '{FormatarSituacao(selecionada.Situacao)}'.");
        }
    }

    private void ExibirDetalhesSelecionada()
    {
        Ocorrencia? o = ObterOcorrenciaSelecionada();
        if (o == null) return;

        DialogoSistema.MostrarDetalhes(FindForm(),
            "Detalhes da Ocorrência",
            $"Registrada em {o.Data:dd/MM/yyyy HH:mm}",
            IconType.Warning,
            new (string, string)[]
            {
                ("Data e Hora", o.Data.ToString("dd/MM/yyyy HH:mm")),
                ("Morador Autor", o.Autor.Nome),
                ("CPF do Autor", o.Autor.Cpf),
                ("Telefone de Contato", o.Autor.Telefone),
                ("Situação Atual", FormatarSituacao(o.Situacao)),
                ("Descrição", o.Descricao)
            });
    }

    public void AtualizarDados()
    {
        lblKpiAbertas.Text = condominio.Ocorrencias.Count(o => o.Situacao == SituacaoOcorrencia.Aberta).ToString();
        lblKpiAndamento.Text = condominio.Ocorrencias.Count(o => o.Situacao == SituacaoOcorrencia.EmAndamento).ToString();
        lblKpiResolvidas.Text = condominio.Ocorrencias.Count(o => o.Situacao == SituacaoOcorrencia.Resolvida).ToString();

        AplicarFiltros();
    }

    private void AplicarFiltros()
    {
        gridOcorrencias.Rows.Clear();
        ocorrenciasExibidas.Clear();

        IEnumerable<Ocorrencia> consulta = condominio.Ocorrencias.OrderByDescending(o => o.Data);

        if (cmbFiltroSituacao.SelectedIndex == 1) consulta = consulta.Where(o => o.Situacao == SituacaoOcorrencia.Aberta);
        else if (cmbFiltroSituacao.SelectedIndex == 2) consulta = consulta.Where(o => o.Situacao == SituacaoOcorrencia.EmAndamento);
        else if (cmbFiltroSituacao.SelectedIndex == 3) consulta = consulta.Where(o => o.Situacao == SituacaoOcorrencia.Resolvida);

        string termo = txtBusca.Text.Trim();
        if (!string.IsNullOrEmpty(termo))
        {
            consulta = consulta.Where(o =>
                o.Descricao.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                o.Autor.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                o.Autor.Cpf.Contains(termo, StringComparison.OrdinalIgnoreCase));
        }

        foreach (Ocorrencia o in consulta)
        {
            ocorrenciasExibidas.Add(o);
            int idx = gridOcorrencias.Rows.Add(
                o.Data.ToString("dd/MM/yyyy HH:mm"),
                o.Autor.Nome,
                o.Autor.Cpf,
                FormatarSituacao(o.Situacao),
                o.Descricao);

            gridOcorrencias.Rows[idx].Cells["Situacao"].Style.ForeColor = o.Situacao switch
            {
                SituacaoOcorrencia.Aberta => Theme.StatusDanger,
                SituacaoOcorrencia.EmAndamento => Theme.StatusWarning,
                _ => Theme.StatusOnline
            };
        }

        if (condominio.Ocorrencias.Count == 0)
            emptyOcorrencias.AtualizarMensagem("Nenhuma ocorrência registrada", "Clique em \"Nova Ocorrência\" para registrar uma solicitação.");
        else if (gridOcorrencias.Rows.Count == 0)
            emptyOcorrencias.AtualizarMensagem("Nenhuma ocorrência encontrada", "Ajuste os filtros de situação ou termo de busca.");

        bool vazio = gridOcorrencias.Rows.Count == 0;
        gridOcorrencias.Visible = !vazio;
        hostEmpty.Visible = vazio;
    }

    private Ocorrencia? ObterOcorrenciaSelecionada()
    {
        if (gridOcorrencias.SelectedRows.Count == 0) return null;
        int idx = gridOcorrencias.SelectedRows[0].Index;
        return idx >= 0 && idx < ocorrenciasExibidas.Count ? ocorrenciasExibidas[idx] : null;
    }

    private static string FormatarSituacao(SituacaoOcorrencia s) => s switch
    {
        SituacaoOcorrencia.Aberta => "Aberta",
        SituacaoOcorrencia.EmAndamento => "Em Andamento",
        SituacaoOcorrencia.Resolvida => "Resolvida",
        _ => s.ToString()
    };
}
