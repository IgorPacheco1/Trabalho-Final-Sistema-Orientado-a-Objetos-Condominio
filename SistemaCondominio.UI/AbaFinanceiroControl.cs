using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Área 2: Financeiro (Taxas) — KPIs padronizados, botões sem ícones duplicados e tabela contida no card.
public class AbaFinanceiroControl : UserControl
{
    private readonly Condominio condominio;
    private readonly Action aoAlterarDados;

    private Label lblKpiEmAberto = null!;
    private Label lblKpiInadimplentes = null!;
    private Label lblKpiQuitadas = null!;

    private readonly ModernComboBox cmbUnidade = new ModernComboBox { LeadingIcon = IconType.Home, Dock = DockStyle.Fill };
    private readonly ModernComboBox cmbSituacao = new ModernComboBox { LeadingIcon = IconType.Coin, Dock = DockStyle.Fill };
    private readonly ModernTextBox txtCompetencia = new ModernTextBox { PlaceholderText = "Ex: 12/2026 ou 2026", Dock = DockStyle.Fill };

    private readonly DataGridView gridTaxas = new DataGridView();
    private readonly Panel hostEmpty = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyTaxas = new EmptyStatePanel(
        IconType.CoinEmpty,
        "Nenhuma taxa gerada",
        "Clique em \"Gerar Taxas do Mês\" para emitir as cobranças das unidades.");

    public AbaFinanceiroControl(Condominio condominio, Action aoAlterarDados)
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

        // 1. Linha de 3 Cards KPI com espaçamento simétrico de 16px entre colunas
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

        kpis.Controls.Add(CriarCardKpi(IconType.Coin, "Total em Aberto", "R$ 0,00", out lblKpiEmAberto, new Padding(0, 0, 10, 0)), 0, 0);
        kpis.Controls.Add(CriarCardKpi(IconType.Warning, "Unidades Inadimplentes", "0 unidade(s)", out lblKpiInadimplentes, new Padding(5, 0, 5, 0)), 1, 0);
        kpis.Controls.Add(CriarCardKpi(IconType.Check, "Taxas Pagas / Emitidas", "0 / 0", out lblKpiQuitadas, new Padding(10, 0, 0, 0)), 2, 0);

        // 2. Card Principal de Taxas
        RoundedPanel card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BorderRadius = Theme.RadiusCard,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(20, 18, 20, 20)
        };

        Control header = AbaUnidadesControl.CriarCabecalhoCard(
            IconType.Coin,
            "Taxas Condominiais",
            "Emissão mensal com vencimento fixo no dia 10 e controle de inadimplência",
            out _,
            new ModernButton
            {
                Text = "Registrar Pagamento",
                Icon = IconType.Check,
                Variant = ButtonVariant.Primary,
                Size = new Size(182, Theme.ControlHeight),
                Margin = new Padding(10, 5, 0, 0)
            },
            BtnPagar_Click,
            new ModernButton
            {
                Text = "Gerar Taxas do Mês",
                Icon = IconType.Plus,
                Variant = ButtonVariant.Secondary,
                Size = new Size(176, Theme.ControlHeight),
                Margin = new Padding(12, 5, 0, 0)
            },
            BtnGerar_Click);

        // Barra de filtros padronizada (78px = 12 + 20 + 36 + 10)
        TableLayoutPanel filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            ColumnCount = 4,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 10),
            Margin = Padding.Empty
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Unidade"), 0, 0);
        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Situação da Taxa"), 1, 0);
        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Competência (MM/AAAA)"), 2, 0);

        cmbUnidade.Margin = new Padding(0, 0, 10, 0);
        cmbUnidade.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AplicarFiltros(); };

        cmbSituacao.Margin = new Padding(0, 0, 10, 0);
        cmbSituacao.SetItems(new[] { "Todas as situações", "Em aberto", "Vencidas (Inadimplentes)", "Pagas" }, 0);
        cmbSituacao.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AplicarFiltros(); };

        txtCompetencia.Margin = new Padding(0, 0, 10, 0);
        txtCompetencia.EnterPressed += (_, _) => AplicarFiltros();

        ModernButton btnBuscar = new ModernButton
        {
            Text = "Buscar",
            Icon = IconType.Search,
            Variant = ButtonVariant.Primary,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        btnBuscar.Click += async (_, _) => { await Task.Yield(); AplicarFiltros(); };

        filtros.Controls.Add(cmbUnidade, 0, 1);
        filtros.Controls.Add(cmbSituacao, 1, 1);
        filtros.Controls.Add(txtCompetencia, 2, 1);
        filtros.Controls.Add(btnBuscar, 3, 1);

        string[] colunas = { "Unidade", "Competência", "Valor (R$)", "Vencimento", "Situação", "Data Pagamento" };
        float[] pesos = { 14f, 16f, 18f, 18f, 17f, 17f };
        Control containerTabela = AbaUnidadesControl.CriarContainerTabelaComEmptyState(
            gridTaxas, hostEmpty, emptyTaxas, colunas, pesos);

        gridTaxas.Columns.Add("Unidade", "Unidade");
        gridTaxas.Columns.Add("Competencia", "Competência");
        gridTaxas.Columns.Add("Valor", "Valor (R$)");
        gridTaxas.Columns.Add("Vencimento", "Vencimento");
        gridTaxas.Columns.Add("Situacao", "Situação");
        gridTaxas.Columns.Add("Pagamento", "Data Pagamento");
        for (int i = 0; i < pesos.Length; i++)
            gridTaxas.Columns[i].FillWeight = pesos[i];

        gridTaxas.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesTaxaSelecionada();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(filtros);
        card.Controls.Add(header);

        raiz.Controls.Add(kpis, 0, 0);
        raiz.Controls.Add(card, 0, 1);
        Controls.Add(raiz);
    }

    internal static RoundedPanel CriarCardKpi(IconType icone, string titulo, string valorInicial, out Label lblValor, Padding margem)
    {
        RoundedPanel card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = margem,
            BorderRadius = Theme.RadiusCard,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(18, 16, 18, 16)
        };

        RoundedPanel badge = new RoundedPanel
        {
            Size = new Size(44, 44),
            Location = new Point(18, 19),
            BorderRadius = Theme.RadiusBadge,
            FillColor = Theme.PurpleBlue,
            BorderColor = Theme.SecondaryBorder
        };
        badge.Paint += (_, e) =>
            VectorIcons.Draw(e.Graphics, icone, new Rectangle(10, 10, 24, 24), Theme.TextPrimary, 1.85f, Theme.PurpleBlue);

        Label lblTit = new Label
        {
            Text = titulo,
            Font = Theme.FontCardSubtitle,
            ForeColor = Theme.Lavender,
            AutoSize = true,
            Location = new Point(74, 17),
            BackColor = Color.Transparent
        };

        lblValor = new Label
        {
            Text = valorInicial,
            Font = Theme.FontKpiValue,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Location = new Point(73, 39),
            BackColor = Color.Transparent
        };

        card.Controls.AddRange(new Control[] { badge, lblTit, lblValor });
        return card;
    }

    private void BtnGerar_Click(object? sender, EventArgs e)
    {
        if (condominio.Unidades.Count == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Nenhuma unidade cadastrada", "Cadastre ao menos uma unidade antes de emitir as taxas do mês.");
            return;
        }

        using ModalGerarTaxas modal = new ModalGerarTaxas(condominio);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            var (geradas, ignoradas) = modal.Resultado;
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Taxas Processadas",
                $"Cobranças geradas com sucesso: {geradas}\nUnidades que já possuíam taxa no período: {ignoradas}");
        }
    }

    private void BtnPagar_Click(object? sender, EventArgs e)
    {
        if (gridTaxas.SelectedRows.Count == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Selecione uma taxa", "Selecione uma cobrança na tabela para registrar o pagamento.");
            return;
        }

        DataGridViewRow row = gridTaxas.SelectedRows[0];
        string? numUnidade = row.Cells["Unidade"].Value?.ToString();
        string? comp = row.Cells["Competencia"].Value?.ToString();
        string? valor = row.Cells["Valor"].Value?.ToString();

        Unidade? unidade = numUnidade != null ? condominio.BuscarUnidade(numUnidade) : null;
        if (unidade == null || comp == null) return;

        string[] partes = comp.Split('/');
        if (partes.Length != 2 || !int.TryParse(partes[0], out int mes) || !int.TryParse(partes[1], out int ano))
            return;

        Taxa? taxa = unidade.BuscarTaxa(mes, ano);
        if (taxa == null) return;

        if (taxa.Paga)
        {
            DialogoSistema.Aviso(FindForm(), "Taxa já quitada", $"Esta taxa já foi paga em {taxa.DataPagamento:dd/MM/yyyy}.");
            return;
        }

        bool confirmar = DialogoSistema.Confirmar(FindForm(),
            "Confirmar Pagamento",
            $"Deseja registrar o pagamento da taxa {mes:00}/{ano} da Unidade {unidade.Numero} no valor de {valor}?",
            "Pagar Agora");

        if (!confirmar) return;

        try
        {
            unidade.PagarTaxa(mes, ano);
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Pagamento Registrado", $"A taxa {mes:00}/{ano} da unidade {unidade.Numero} foi quitada.");
        }
        catch (InvalidOperationException ex)
        {
            DialogoSistema.Erro(FindForm(), "Erro no pagamento", ex.Message);
        }
    }

    private void ExibirDetalhesTaxaSelecionada()
    {
        if (gridTaxas.SelectedRows.Count == 0) return;
        DataGridViewRow row = gridTaxas.SelectedRows[0];
        string num = row.Cells["Unidade"].Value?.ToString() ?? "-";
        string comp = row.Cells["Competencia"].Value?.ToString() ?? "-";

        Unidade? u = condominio.BuscarUnidade(num);
        string[] partes = comp.Split('/');
        Taxa? t = (u != null && partes.Length == 2 && int.TryParse(partes[0], out int m) && int.TryParse(partes[1], out int a))
            ? u.BuscarTaxa(m, a)
            : null;
        if (u == null || t == null) return;

        DialogoSistema.MostrarDetalhes(FindForm(),
            $"Taxa {t.Mes:00}/{t.Ano} — Unidade {u.Numero}",
            "Detalhes completos da cobrança condominial",
            IconType.Coin,
            new (string, string)[]
            {
                ("Unidade", $"{u.Numero} ({u.GetType().Name})"),
                ("Competência", $"{t.Mes:00}/{t.Ano}"),
                ("Valor da Taxa", $"R$ {t.Valor:F2}"),
                ("Data de Vencimento", t.Vencimento.ToString("dd/MM/yyyy")),
                ("Situação Atual", t.Paga ? "Paga" : t.EstaVencida() ? "Vencida (Inadimplente)" : "Em aberto"),
                ("Data de Pagamento", t.DataPagamento?.ToString("dd/MM/yyyy HH:mm") ?? "Não paga"),
                ("Total em Aberto da Unidade", $"R$ {u.TotalEmAberto():F2}")
            });
    }

    public void AtualizarDados()
    {
        decimal totalAberto = condominio.Unidades.Sum(u => u.TotalEmAberto());
        int inadimplentes = condominio.ListarInadimplentes().Count;
        int totalEmitidas = condominio.Unidades.Sum(u => u.Taxas.Count);
        int totalPagas = condominio.Unidades.Sum(u => u.Taxas.Count(t => t.Paga));

        lblKpiEmAberto.Text = $"R$ {totalAberto:F2}";
        lblKpiInadimplentes.Text = $"{inadimplentes} unidade(s)";
        lblKpiQuitadas.Text = $"{totalPagas} / {totalEmitidas}";

        string anterior = cmbUnidade.SelectedItem;
        var itensUnidade = new List<string> { "Todas as unidades" };
        itensUnidade.AddRange(condominio.Unidades.Select(u => $"Unidade {u.Numero}"));
        int idx = Math.Max(0, itensUnidade.IndexOf(anterior));
        cmbUnidade.SetItems(itensUnidade, idx);

        AplicarFiltros();
    }

    private void AplicarFiltros()
    {
        gridTaxas.Rows.Clear();

        IEnumerable<Unidade> unidades = condominio.Unidades;
        if (cmbUnidade.SelectedIndex > 0)
        {
            string numero = cmbUnidade.SelectedItem.Replace("Unidade ", "");
            Unidade? esp = condominio.BuscarUnidade(numero);
            unidades = esp != null ? new[] { esp } : Array.Empty<Unidade>();
        }

        string filtroComp = txtCompetencia.Text.Trim();

        foreach (Unidade u in unidades)
        {
            foreach (Taxa t in u.Taxas.OrderByDescending(x => x.Ano).ThenByDescending(x => x.Mes))
            {
                string comp = $"{t.Mes:00}/{t.Ano}";
                if (!string.IsNullOrEmpty(filtroComp) && !comp.Contains(filtroComp, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (cmbSituacao.SelectedIndex == 1 && (t.Paga || t.EstaVencida())) continue;
                if (cmbSituacao.SelectedIndex == 2 && !t.EstaVencida()) continue;
                if (cmbSituacao.SelectedIndex == 3 && !t.Paga) continue;

                string situacao = t.Paga ? "Paga" : t.EstaVencida() ? "Vencida" : "Em aberto";
                int rowIdx = gridTaxas.Rows.Add(
                    u.Numero,
                    comp,
                    $"R$ {t.Valor:F2}",
                    t.Vencimento.ToString("dd/MM/yyyy"),
                    situacao,
                    t.DataPagamento?.ToString("dd/MM/yyyy") ?? "—");

                gridTaxas.Rows[rowIdx].Cells["Situacao"].Style.ForeColor =
                    t.Paga ? Theme.StatusOnline : t.EstaVencida() ? Theme.StatusDanger : Theme.Lavender;
            }
        }

        int totalTaxasGlobal = condominio.Unidades.Sum(x => x.Taxas.Count);
        if (totalTaxasGlobal == 0)
            emptyTaxas.AtualizarMensagem("Nenhuma taxa gerada", "Clique em \"Gerar Taxas do Mês\" para emitir as cobranças.");
        else if (gridTaxas.Rows.Count == 0)
            emptyTaxas.AtualizarMensagem("Nenhuma taxa encontrada", "Nenhuma cobrança corresponde aos filtros selecionados.");

        bool vazio = gridTaxas.Rows.Count == 0;
        gridTaxas.Visible = !vazio;
        hostEmpty.Visible = vazio;
    }
}
