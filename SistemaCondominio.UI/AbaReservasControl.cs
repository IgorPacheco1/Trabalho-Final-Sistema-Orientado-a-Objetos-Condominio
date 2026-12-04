using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Área 3: Áreas Comuns e Reservas — duas colunas simétricas, sem duplicação de ícones e com recorte interno de tabela.
public class AbaReservasControl : UserControl
{
    private readonly Condominio condominio;
    private readonly Action aoAlterarDados;

    private readonly ModernComboBox cmbCategoriaArea = new ModernComboBox { LeadingIcon = IconType.Building, Dock = DockStyle.Fill };
    private readonly ModernTextBox txtBuscaArea = new ModernTextBox { LeadingIcon = IconType.Search, PlaceholderText = "Buscar área comum...", Dock = DockStyle.Fill };
    private readonly DataGridView gridAreas = new DataGridView();
    private readonly Panel hostEmptyAreas = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyAreas = new EmptyStatePanel(
        IconType.BuildingEmpty,
        "Nenhuma área comum cadastrada",
        "Cadastre salão de festas, churrasqueira ou quadra.");

    private Label lblSubtituloReservas = null!;
    private readonly ModernComboBox cmbEscopoReservas = new ModernComboBox { LeadingIcon = IconType.Calendar, Dock = DockStyle.Fill };
    private readonly ModernTextBox txtBuscaReserva = new ModernTextBox { LeadingIcon = IconType.Search, PlaceholderText = "Filtrar por área ou unidade...", Dock = DockStyle.Fill };
    private readonly DataGridView gridReservas = new DataGridView();
    private readonly Panel hostEmptyReservas = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyReservas = new EmptyStatePanel(
        IconType.CalendarEmpty,
        "Nenhuma reserva agendada",
        "Clique em \"Nova Reserva\" para agendar o uso de uma área.");

    public AbaReservasControl(Condominio condominio, Action aoAlterarDados)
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
        TableLayoutPanel colunas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Theme.DeepestNavy,
            Margin = Padding.Empty
        };
        colunas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        colunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46.5f));
        colunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 53.5f));

        colunas.Controls.Add(CriarCardAreas(), 0, 0);
        colunas.Controls.Add(CriarCardReservas(), 1, 0);

        Controls.Add(colunas);
    }

    private Control CriarCardAreas()
    {
        RoundedPanel card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 9, 0),
            BorderRadius = Theme.RadiusCard,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(20, 18, 20, 20)
        };

        Control header = AbaUnidadesControl.CriarCabecalhoCard(
            IconType.Building,
            "Áreas Comuns",
            "Espaços compartilhados e regras próprias",
            out _,
            new ModernButton
            {
                Text = "Nova Área",
                Icon = IconType.Plus,
                Variant = ButtonVariant.Secondary,
                Size = new Size(142, Theme.ControlHeight),
                Margin = new Padding(12, 5, 0, 0)
            },
            BtnNovaArea_Click);

        TableLayoutPanel filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 10),
            Margin = Padding.Empty
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Categoria"), 0, 0);
        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Pesquisar"), 1, 0);

        cmbCategoriaArea.Margin = new Padding(0, 0, 10, 0);
        cmbCategoriaArea.SetItems(new[] { "Todas", "Salão de Festas", "Churrasqueira", "Quadra" }, 0);
        cmbCategoriaArea.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AtualizarAreas(); };

        txtBuscaArea.Margin = Padding.Empty;
        txtBuscaArea.TextValueChanged += async (_, _) => { await Task.Yield(); AtualizarAreas(); };

        filtros.Controls.Add(cmbCategoriaArea, 0, 1);
        filtros.Controls.Add(txtBuscaArea, 1, 1);

        string[] cols = { "Nome", "Categoria", "Capacidade", "Regra" };
        float[] pesos = { 23f, 22f, 22f, 33f };
        Control containerTabela = AbaUnidadesControl.CriarContainerTabelaComEmptyState(
            gridAreas, hostEmptyAreas, emptyAreas, cols, pesos);

        gridAreas.Columns.Add("Nome", "Nome");
        gridAreas.Columns.Add("Categoria", "Categoria");
        gridAreas.Columns.Add("Capacidade", "Capacidade");
        gridAreas.Columns.Add("Regra", "Regra");
        for (int i = 0; i < pesos.Length; i++)
            gridAreas.Columns[i].FillWeight = pesos[i];

        gridAreas.SelectionChanged += (_, _) => AtualizarReservas();
        gridAreas.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesAreaSelecionada();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(filtros);
        card.Controls.Add(header);
        return card;
    }

    private Control CriarCardReservas()
    {
        RoundedPanel card = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(9, 0, 0, 0),
            BorderRadius = Theme.RadiusCard,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(20, 18, 20, 20)
        };

        Control header = AbaUnidadesControl.CriarCabecalhoCard(
            IconType.Calendar,
            "Agenda de Reservas",
            "Próximas reservas das áreas comuns",
            out lblSubtituloReservas,
            new ModernButton
            {
                Text = "Nova Reserva",
                Icon = IconType.Calendar,
                Variant = ButtonVariant.Primary,
                Size = new Size(156, Theme.ControlHeight),
                Margin = new Padding(12, 5, 0, 0)
            },
            BtnNovaReserva_Click);

        TableLayoutPanel filtros = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 10),
            Margin = Padding.Empty
        };
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Visualização"), 0, 0);
        filtros.Controls.Add(AbaUnidadesControl.CriarLabelFiltro("Pesquisar"), 1, 0);

        cmbEscopoReservas.Margin = new Padding(0, 0, 10, 0);
        cmbEscopoReservas.SetItems(new[] { "Próximas reservas (todas)", "Apenas da área selecionada", "Histórico completo" }, 0);
        cmbEscopoReservas.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AtualizarReservas(); };

        txtBuscaReserva.Margin = Padding.Empty;
        txtBuscaReserva.TextValueChanged += async (_, _) => { await Task.Yield(); AtualizarReservas(); };

        filtros.Controls.Add(cmbEscopoReservas, 0, 1);
        filtros.Controls.Add(txtBuscaReserva, 1, 1);

        string[] cols = { "Área Comum", "Unidade", "Início", "Término" };
        float[] pesos = { 30f, 20f, 25f, 25f };
        Control containerTabela = AbaUnidadesControl.CriarContainerTabelaComEmptyState(
            gridReservas, hostEmptyReservas, emptyReservas, cols, pesos);

        gridReservas.Columns.Add("Area", "Área Comum");
        gridReservas.Columns.Add("Unidade", "Unidade");
        gridReservas.Columns.Add("Inicio", "Início");
        gridReservas.Columns.Add("Fim", "Término");
        for (int i = 0; i < pesos.Length; i++)
            gridReservas.Columns[i].FillWeight = pesos[i];

        gridReservas.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesReservaSelecionada();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(filtros);
        card.Controls.Add(header);
        return card;
    }

    private void BtnNovaArea_Click(object? sender, EventArgs e)
    {
        using ModalNovaAreaComum modal = new ModalNovaAreaComum(condominio);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Área Comum Cadastrada", "O novo espaço comum já está disponível para reservas.");
        }
    }

    private void BtnNovaReserva_Click(object? sender, EventArgs e)
    {
        if (condominio.AreasComuns.Count == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Nenhuma área comum", "Cadastre pelo menos uma área comum antes de agendar reservas.");
            return;
        }
        if (condominio.Unidades.Count == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Nenhuma unidade", "Cadastre pelo menos uma unidade antes de agendar reservas.");
            return;
        }

        string? areaSel = ObterAreaSelecionada()?.Nome;
        using ModalNovaReserva modal = new ModalNovaReserva(condominio, areaSel);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Reserva Confirmada", "O agendamento atendeu todas as regras e foi registrado.");
        }
    }

    private void ExibirDetalhesAreaSelecionada()
    {
        AreaComum? a = ObterAreaSelecionada();
        if (a == null) return;

        DialogoSistema.MostrarDetalhes(FindForm(), a.Nome, "Ficha da Área Comum", IconType.Building,
            new (string, string)[]
            {
                ("Nome", a.Nome),
                ("Categoria", FormatarCategoria(a)),
                ("Capacidade Máxima", $"{a.Capacidade} pessoas"),
                ("Regra de Reserva", a.DescreverRegra()),
                ("Próximas Reservas Ativas", a.ListarProximasReservas().Count.ToString()),
                ("Total de Reservas Registradas", a.Reservas.Count.ToString())
            });
    }

    private void ExibirDetalhesReservaSelecionada()
    {
        if (gridReservas.SelectedRows.Count == 0) return;
        DataGridViewRow row = gridReservas.SelectedRows[0];
        DialogoSistema.MostrarDetalhes(FindForm(),
            row.Cells["Area"].Value?.ToString() ?? "Reserva",
            "Detalhes do Agendamento",
            IconType.Calendar,
            new (string, string)[]
            {
                ("Área Comum", row.Cells["Area"].Value?.ToString() ?? "-"),
                ("Unidade Solicitante", row.Cells["Unidade"].Value?.ToString() ?? "-"),
                ("Início", row.Cells["Inicio"].Value?.ToString() ?? "-"),
                ("Término", row.Cells["Fim"].Value?.ToString() ?? "-")
            });
    }

    public void AtualizarDados()
    {
        AtualizarAreas();
        AtualizarReservas();
    }

    private void AtualizarAreas()
    {
        string? selAntes = ObterAreaSelecionada()?.Nome;
        IEnumerable<AreaComum> consulta = condominio.AreasComuns;

        if (cmbCategoriaArea.SelectedIndex == 1) consulta = consulta.OfType<SalaoDeFestas>();
        else if (cmbCategoriaArea.SelectedIndex == 2) consulta = consulta.OfType<Churrasqueira>();
        else if (cmbCategoriaArea.SelectedIndex == 3) consulta = consulta.OfType<Quadra>();

        string termo = txtBuscaArea.Text.Trim();
        if (!string.IsNullOrEmpty(termo))
            consulta = consulta.Where(a => a.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase));

        gridAreas.Rows.Clear();
        foreach (AreaComum a in consulta)
        {
            int idx = gridAreas.Rows.Add(a.Nome, FormatarCategoria(a), $"{a.Capacidade} pess.", a.DescreverRegra());
            if (a.Nome == selAntes) gridAreas.Rows[idx].Selected = true;
        }

        bool vazio = gridAreas.Rows.Count == 0;
        gridAreas.Visible = !vazio;
        hostEmptyAreas.Visible = vazio;
    }

    private void AtualizarReservas()
    {
        gridReservas.Rows.Clear();

        IEnumerable<AreaComum> areasFonte = condominio.AreasComuns;
        AreaComum? areaSel = ObterAreaSelecionada();

        if (cmbEscopoReservas.SelectedIndex == 1 && areaSel != null)
        {
            areasFonte = new[] { areaSel };
            lblSubtituloReservas.Text = $"Filtrando por: {areaSel.Nome} ({areaSel.DescreverRegra()})";
        }
        else
        {
            lblSubtituloReservas.Text = "Próximas reservas das áreas comuns";
        }

        bool apenasProximas = cmbEscopoReservas.SelectedIndex != 2;
        IEnumerable<Reserva> todas = areasFonte
            .SelectMany(a => apenasProximas ? a.ListarProximasReservas() : a.Reservas)
            .OrderBy(r => r.Inicio);

        string termo = txtBuscaReserva.Text.Trim();
        if (!string.IsNullOrEmpty(termo))
        {
            todas = todas.Where(r =>
                r.Area.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                r.Unidade.Numero.Contains(termo, StringComparison.OrdinalIgnoreCase));
        }

        foreach (Reserva r in todas)
        {
            gridReservas.Rows.Add(
                r.Area.Nome,
                $"Unidade {r.Unidade.Numero}",
                r.Inicio.ToString("dd/MM/yyyy HH:mm"),
                r.Fim.ToString("dd/MM/yyyy HH:mm"));
        }

        bool vazio = gridReservas.Rows.Count == 0;
        gridReservas.Visible = !vazio;
        hostEmptyReservas.Visible = vazio;
    }

    private AreaComum? ObterAreaSelecionada()
    {
        if (gridAreas.SelectedRows.Count == 0) return null;
        string? nome = gridAreas.SelectedRows[0].Cells["Nome"].Value?.ToString();
        return nome != null ? condominio.BuscarAreaComum(nome) : null;
    }

    private static string FormatarCategoria(AreaComum a) => a switch
    {
        SalaoDeFestas => "Salão de Festas",
        Churrasqueira => "Churrasqueira",
        Quadra => "Quadra",
        _ => a.GetType().Name
    };
}
