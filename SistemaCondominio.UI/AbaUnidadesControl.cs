using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Área 1: Unidades e Moradores — alinhamento simétrico entre colunas, sem duplicação de ícones e com recorte limpo nos cards.
public class AbaUnidadesControl : UserControl
{
    private readonly Condominio condominio;
    private readonly Action aoAlterarDados;

    // Filtros de Unidades
    private readonly ModernComboBox cmbFiltroTipo = new ModernComboBox { LeadingIcon = IconType.Home, Dock = DockStyle.Fill };
    private readonly ModernTextBox txtFiltroNumero = new ModernTextBox { PlaceholderText = "Ex: 101", Dock = DockStyle.Fill };
    private readonly ModernTextBox txtFiltroArea = new ModernTextBox { PlaceholderText = "Ex: 65,00", Dock = DockStyle.Fill };

    // Tabela e Empty State de Unidades
    private readonly DataGridView gridUnidades = new DataGridView();
    private readonly Panel hostEmptyUnidades = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyUnidades = new EmptyStatePanel(
        IconType.BuildingEmpty,
        "Nenhuma unidade cadastrada",
        "Cadastre uma unidade para começar.");

    // Controles de Moradores
    private Label lblSubtituloMoradores = null!;
    private readonly ModernTextBox txtBuscaMorador = new ModernTextBox
    {
        LeadingIcon = IconType.Search,
        PlaceholderText = "Buscar morador por nome ou CPF...",
        Dock = DockStyle.Fill
    };
    private readonly DataGridView gridMoradores = new DataGridView();
    private readonly Panel hostEmptyMoradores = new Panel { Dock = DockStyle.Fill };
    private readonly EmptyStatePanel emptyMoradores = new EmptyStatePanel(
        IconType.UsersEmpty,
        "Nenhum morador cadastrado",
        "Adicione um morador para esta unidade.");

    public AbaUnidadesControl(Condominio condominio, Action aoAlterarDados)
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
        colunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54.5f));
        colunas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45.5f));

        colunas.Controls.Add(CriarCardUnidades(), 0, 0);
        colunas.Controls.Add(CriarCardMoradores(), 1, 0);

        Controls.Add(colunas);
    }

    private Control CriarCardUnidades()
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

        // 1. Cabeçalho do Card ("Unidades" + botão "Nova Unidade" com ícone único Plus)
        Control header = CriarCabecalhoCard(
            IconType.Building,
            "Unidades",
            "Gerencie as unidades do condomínio",
            out _,
            new ModernButton
            {
                Text = "Nova Unidade",
                Icon = IconType.Plus,
                Variant = ButtonVariant.Secondary,
                Size = new Size(156, Theme.ControlHeight),
                Margin = new Padding(12, 5, 0, 0)
            },
            BtnNovaUnidade_Click);

        // 2. Barra de filtros padronizada: Height 78 = Padding(12 + 10) + Row0(20) + Row1(36) -> 0px de corte!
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
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 39f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.5f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30.5f));
        filtros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        filtros.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        filtros.Controls.Add(CriarLabelFiltro("Tipo"), 0, 0);
        filtros.Controls.Add(CriarLabelFiltro("Número"), 1, 0);
        filtros.Controls.Add(CriarLabelFiltro("Área (m²)"), 2, 0);

        cmbFiltroTipo.Margin = new Padding(0, 0, 10, 0);
        cmbFiltroTipo.SetItems(new[] { "Todos", "Apartamento", "Cobertura", "Sala Comercial" }, 0);
        cmbFiltroTipo.SelectedIndexChanged += async (_, _) => { await Task.Yield(); AplicarFiltroUnidades(); };

        txtFiltroNumero.Margin = new Padding(0, 0, 10, 0);
        txtFiltroNumero.EnterPressed += (_, _) => AplicarFiltroUnidades();

        txtFiltroArea.Margin = new Padding(0, 0, 10, 0);
        txtFiltroArea.EnterPressed += (_, _) => AplicarFiltroUnidades();

        ModernButton btnBuscar = new ModernButton
        {
            Text = "Buscar",
            Icon = IconType.Search,
            Variant = ButtonVariant.Primary,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        btnBuscar.Click += async (_, _) => { await Task.Yield(); AplicarFiltroUnidades(); };

        filtros.Controls.Add(cmbFiltroTipo, 0, 1);
        filtros.Controls.Add(txtFiltroNumero, 1, 1);
        filtros.Controls.Add(txtFiltroArea, 2, 1);
        filtros.Controls.Add(btnBuscar, 3, 1);

        // 3. Container arredondado da Tabela com recorte interno (sem vazar nos cantos)
        string[] colunasHeader = { "Número", "Tipo", "Área (m²)", "Taxa Base (R$)", "Moradores" };
        float[] pesos = { 15f, 23f, 17f, 25f, 20f };
        Control containerTabela = CriarContainerTabelaComEmptyState(
            gridUnidades, hostEmptyUnidades, emptyUnidades, colunasHeader, pesos);

        gridUnidades.Columns.Add("Numero", "Número");
        gridUnidades.Columns.Add("Tipo", "Tipo");
        gridUnidades.Columns.Add("Area", "Área (m²)");
        gridUnidades.Columns.Add("Taxa", "Taxa Base (R$)");
        gridUnidades.Columns.Add("Moradores", "Moradores");
        for (int i = 0; i < pesos.Length; i++)
            gridUnidades.Columns[i].FillWeight = pesos[i];

        gridUnidades.SelectionChanged += (_, _) => AtualizarMoradoresDaUnidadeSelecionada();
        gridUnidades.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesUnidadeSelecionada();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(filtros);
        card.Controls.Add(header);
        return card;
    }

    private Control CriarCardMoradores()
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

        // 1. Cabeçalho idêntico em altura (48px) ao card Unidades
        Control header = CriarCabecalhoCard(
            IconType.Users,
            "Moradores",
            "Gerencie os moradores da unidade",
            out lblSubtituloMoradores,
            null,
            null);

        // 2. Barra de busca com a MESMA geometria vertical (78px = 12 + 20 + 36 + 10) do card Unidades,
        // garantindo que campos, botões e o topo das duas tabelas fiquem 100% alinhados lado a lado!
        TableLayoutPanel barraBusca = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 78,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 12, 0, 10),
            Margin = Padding.Empty
        };
        barraBusca.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        barraBusca.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132f));
        barraBusca.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
        barraBusca.RowStyles.Add(new RowStyle(SizeType.Absolute, Theme.ControlHeight));

        barraBusca.Controls.Add(CriarLabelFiltro("Pesquisar Morador"), 0, 0);

        txtBuscaMorador.Margin = new Padding(0, 0, 10, 0);
        txtBuscaMorador.TextValueChanged += async (_, _) => { await Task.Yield(); AtualizarMoradoresDaUnidadeSelecionada(); };
        txtBuscaMorador.EnterPressed += (_, _) => BuscarCpfGlobalSeInformado();

        ModernButton btnAdicionar = new ModernButton
        {
            Text = "Adicionar",
            Icon = IconType.UserPlus,
            Variant = ButtonVariant.Primary,
            Dock = DockStyle.Fill,
            Margin = Padding.Empty
        };
        btnAdicionar.Click += BtnAdicionarMorador_Click;

        barraBusca.Controls.Add(txtBuscaMorador, 0, 1);
        barraBusca.Controls.Add(btnAdicionar, 1, 1);

        // 3. Container arredondado da Tabela de Moradores + Empty State
        string[] colunasHeader = { "Nome", "CPF", "Telefone" };
        float[] pesos = { 42f, 30f, 28f };
        Control containerTabela = CriarContainerTabelaComEmptyState(
            gridMoradores, hostEmptyMoradores, emptyMoradores, colunasHeader, pesos);

        gridMoradores.Columns.Add("Nome", "Nome");
        gridMoradores.Columns.Add("Cpf", "CPF");
        gridMoradores.Columns.Add("Telefone", "Telefone");
        for (int i = 0; i < pesos.Length; i++)
            gridMoradores.Columns[i].FillWeight = pesos[i];

        gridMoradores.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0) ExibirDetalhesMoradorSelecionado();
        };

        card.Controls.Add(containerTabela);
        card.Controls.Add(barraBusca);
        card.Controls.Add(header);
        return card;
    }

    private void BtnNovaUnidade_Click(object? sender, EventArgs e)
    {
        using ModalNovaUnidade modal = new ModalNovaUnidade(condominio);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Unidade Cadastrada", "A nova unidade foi registrada com sucesso no condomínio.");
        }
    }

    private void BtnAdicionarMorador_Click(object? sender, EventArgs e)
    {
        if (condominio.Unidades.Count == 0)
        {
            DialogoSistema.Aviso(FindForm(), "Nenhuma unidade disponível", "Cadastre pelo menos uma unidade antes de adicionar moradores.");
            return;
        }

        string? selecionada = ObterUnidadeSelecionada()?.Numero;
        using ModalNovoMorador modal = new ModalNovoMorador(condominio, selecionada);
        if (modal.ShowDialog(FindForm()) == DialogResult.OK)
        {
            AtualizarDados();
            aoAlterarDados();
            DialogoSistema.Sucesso(FindForm(), "Morador Adicionado", "Morador vinculado à unidade com sucesso.");
        }
    }

    private void BuscarCpfGlobalSeInformado()
    {
        string termo = txtBuscaMorador.Text.Trim();
        if (termo.Length == 11 && termo.All(char.IsDigit))
        {
            Morador? encontrado = condominio.BuscarMoradorPorCpf(termo);
            if (encontrado == null)
            {
                DialogoSistema.Aviso(FindForm(), "CPF não encontrado", "Nenhum morador com este CPF está cadastrado no condomínio.");
                return;
            }

            Unidade? uniDoMorador = condominio.Unidades.FirstOrDefault(u => u.BuscarMorador(termo) != null);
            DialogoSistema.MostrarDetalhes(FindForm(),
                encontrado.Nome,
                "Resultado da busca global por CPF",
                IconType.Users,
                new (string, string)[]
                {
                    ("Nome Completo", encontrado.Nome),
                    ("CPF", encontrado.Cpf),
                    ("Telefone", encontrado.Telefone),
                    ("Unidade", uniDoMorador?.Numero ?? "-")
                });
        }
    }

    private void ExibirDetalhesUnidadeSelecionada()
    {
        Unidade? u = ObterUnidadeSelecionada();
        if (u == null) return;

        var detalhes = new List<(string, string)>
        {
            ("Número da Unidade", u.Numero),
            ("Categoria", FormatarTipoUnidade(u)),
            ("Área Privativa", $"{u.AreaM2:F2} m²"),
            ("Taxa Base Mensal", $"R$ {u.CalcularTaxa():F2}"),
            ("Moradores Cadastrados", u.Moradores.Count.ToString()),
            ("Total Financeiro em Aberto", $"R$ {u.TotalEmAberto():F2}"),
            ("Situação de Adimplência", u.EstaInadimplente() ? "Inadimplente" : "Adimplente")
        };

        if (u is Apartamento ap)
            detalhes.Insert(3, ("Vagas de Garagem", ap.QuantidadeVagas.ToString()));
        else if (u is Cobertura cob)
        {
            detalhes.Insert(3, ("Área do Terraço", $"{cob.AreaTerraco:F2} m²"));
            detalhes.Insert(4, ("Piscina Privativa", cob.PossuiPiscina ? "Sim" : "Não"));
        }
        else if (u is SalaComercial sala)
            detalhes.Insert(3, ("Ramo de Atividade", sala.RamoAtividade));

        DialogoSistema.MostrarDetalhes(FindForm(), $"Unidade {u.Numero}", "Ficha detalhada da unidade", IconType.Building, detalhes);
    }

    private void ExibirDetalhesMoradorSelecionado()
    {
        Unidade? u = ObterUnidadeSelecionada();
        if (u == null || gridMoradores.SelectedRows.Count == 0) return;

        string? cpf = gridMoradores.SelectedRows[0].Cells["Cpf"].Value?.ToString();
        Morador? m = cpf != null ? u.BuscarMorador(cpf) : null;
        if (m == null) return;

        DialogoSistema.MostrarDetalhes(FindForm(), m.Nome, $"Morador da Unidade {u.Numero}", IconType.Users,
            new (string, string)[]
            {
                ("Nome Completo", m.Nome),
                ("CPF", m.Cpf),
                ("Telefone", m.Telefone),
                ("Unidade Vinculada", u.Numero)
            });
    }

    public void AtualizarDados() => AplicarFiltroUnidades();

    private void AplicarFiltroUnidades()
    {
        string? selecionadaAntes = ObterUnidadeSelecionada()?.Numero;

        IEnumerable<Unidade> consulta = condominio.Unidades;

        if (cmbFiltroTipo.SelectedIndex == 1) consulta = consulta.OfType<Apartamento>();
        else if (cmbFiltroTipo.SelectedIndex == 2) consulta = consulta.OfType<Cobertura>();
        else if (cmbFiltroTipo.SelectedIndex == 3) consulta = consulta.OfType<SalaComercial>();

        string filtroNum = txtFiltroNumero.Text.Trim();
        if (!string.IsNullOrEmpty(filtroNum))
            consulta = consulta.Where(u => u.Numero.Contains(filtroNum, StringComparison.OrdinalIgnoreCase));

        string filtroArea = txtFiltroArea.Text.Trim();
        if (decimal.TryParse(filtroArea, out decimal areaBusca))
            consulta = consulta.Where(u => u.AreaM2 >= areaBusca);

        var resultado = consulta.ToList();
        gridUnidades.Rows.Clear();

        foreach (Unidade u in resultado)
        {
            int idx = gridUnidades.Rows.Add(
                u.Numero,
                FormatarTipoUnidade(u),
                $"{u.AreaM2:F2}",
                $"R$ {u.CalcularTaxa():F2}",
                u.Moradores.Count);

            if (u.Numero == selecionadaAntes)
                gridUnidades.Rows[idx].Selected = true;
        }

        if (condominio.Unidades.Count == 0)
            emptyUnidades.AtualizarMensagem("Nenhuma unidade cadastrada", "Cadastre uma unidade para começar.");
        else if (resultado.Count == 0)
            emptyUnidades.AtualizarMensagem("Nenhuma unidade encontrada", "Ajuste os filtros de tipo, número ou área.");

        bool semLinhas = gridUnidades.Rows.Count == 0;
        gridUnidades.Visible = !semLinhas;
        hostEmptyUnidades.Visible = semLinhas;

        AtualizarMoradoresDaUnidadeSelecionada();
    }

    private void AtualizarMoradoresDaUnidadeSelecionada()
    {
        gridMoradores.Rows.Clear();
        Unidade? unidade = ObterUnidadeSelecionada();

        if (unidade == null)
        {
            lblSubtituloMoradores.Text = "Gerencie os moradores da unidade";
            emptyMoradores.AtualizarMensagem("Nenhum morador cadastrado", "Adicione um morador para esta unidade.");
            gridMoradores.Visible = false;
            hostEmptyMoradores.Visible = true;
            return;
        }

        lblSubtituloMoradores.Text = $"Unidade {unidade.Numero} selecionada ({unidade.Moradores.Count} morador(es))";

        string termo = txtBuscaMorador.Text.Trim();
        IEnumerable<Morador> lista = unidade.Moradores;
        if (!string.IsNullOrEmpty(termo))
        {
            lista = lista.Where(m =>
                m.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                m.Cpf.Contains(termo, StringComparison.OrdinalIgnoreCase));
        }

        foreach (Morador m in lista)
        {
            gridMoradores.Rows.Add(m.Nome, m.Cpf, m.Telefone);
        }

        if (unidade.Moradores.Count == 0)
            emptyMoradores.AtualizarMensagem("Nenhum morador cadastrado", $"Adicione um morador para a unidade {unidade.Numero}.");
        else if (gridMoradores.Rows.Count == 0)
            emptyMoradores.AtualizarMensagem("Nenhum morador correspondente", "Pressione ENTER com 11 dígitos para buscar em todo o condomínio.");

        bool vazio = gridMoradores.Rows.Count == 0;
        gridMoradores.Visible = !vazio;
        hostEmptyMoradores.Visible = vazio;
    }

    private Unidade? ObterUnidadeSelecionada()
    {
        if (gridUnidades.SelectedRows.Count == 0) return null;
        string? numero = gridUnidades.SelectedRows[0].Cells["Numero"].Value?.ToString();
        return numero == null ? null : condominio.BuscarUnidade(numero);
    }

    private static string FormatarTipoUnidade(Unidade u) => u switch
    {
        Apartamento => "Apartamento",
        Cobertura => "Cobertura",
        SalaComercial => "Sala Comercial",
        _ => u.GetType().Name
    };

    // Cabeçalho de Card responsivo via TableLayoutPanel (elimina sobreposição de texto e drift de Anchor em alto DPI)
    internal static Control CriarCabecalhoCard(
        IconType icone,
        string titulo,
        string subtitulo,
        out Label lblSubtituloCriado,
        ModernButton? botaoDireita,
        EventHandler? acaoBotao,
        ModernButton? segundoBotaoDireita = null,
        EventHandler? acaoSegundoBotao = null)
    {
        TableLayoutPanel header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 48,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Panel esquerda = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = Padding.Empty };

        RoundedPanel badge = new RoundedPanel
        {
            Size = new Size(44, 44),
            Location = new Point(0, 2),
            BorderRadius = Theme.RadiusBadge,
            FillColor = Theme.PurpleBlue,
            BorderColor = Theme.SecondaryBorder
        };
        badge.Paint += (_, e) =>
            VectorIcons.Draw(e.Graphics, icone, new Rectangle(10, 10, 24, 24), Theme.TextPrimary, 1.85f, Theme.PurpleBlue);

        Label lblTit = new Label
        {
            Text = titulo,
            Font = Theme.FontCardTitle,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Location = new Point(56, 2),
            BackColor = Color.Transparent
        };

        lblSubtituloCriado = new Label
        {
            Text = subtitulo,
            Font = Theme.FontCardSubtitle,
            ForeColor = Theme.Lavender,
            AutoSize = false,
            AutoEllipsis = true,
            Location = new Point(57, 25),
            Size = new Size(400, 20),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            BackColor = Color.Transparent
        };
        Label subLocal = lblSubtituloCriado;
        esquerda.Resize += (_, _) => subLocal.Width = Math.Max(60, esquerda.Width - 62);

        esquerda.Controls.AddRange(new Control[] { badge, lblTit, lblSubtituloCriado });

        FlowLayoutPanel direita = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            BackColor = Color.Transparent
        };

        if (segundoBotaoDireita != null)
        {
            if (acaoSegundoBotao != null) segundoBotaoDireita.Click += acaoSegundoBotao;
            direita.Controls.Add(segundoBotaoDireita);
        }

        if (botaoDireita != null)
        {
            if (acaoBotao != null) botaoDireita.Click += acaoBotao;
            direita.Controls.Add(botaoDireita);
        }

        header.Controls.Add(esquerda, 0, 0);
        header.Controls.Add(direita, 1, 0);
        return header;
    }

    internal static Label CriarLabelFiltro(string texto)
    {
        return new Label
        {
            Text = texto,
            Font = Theme.FontLabel,
            ForeColor = Theme.TextSecondary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.TopLeft,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
    }

    // Container de tabela com pintura AntiAlias sem serrilhado nem vazamento de cantos
    internal static Control CriarContainerTabelaComEmptyState(
        DataGridView grid,
        Panel hostEmpty,
        EmptyStatePanel emptyPanel,
        string[] colunasCabecalho,
        float[]? pesosColunas = null)
    {
        TableContainerPanel container = new TableContainerPanel
        {
            Dock = DockStyle.Fill,
            HeaderBandHeight = 42
        };

        Theme.EstilizarGrid(grid);

        TableLayoutPanel headerFixo = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            ColumnCount = colunasCabecalho.Length,
            RowCount = 1,
            BackColor = Theme.DeepBlue,
            Margin = Padding.Empty
        };
        headerFixo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        float somaPesos = pesosColunas != null && pesosColunas.Length == colunasCabecalho.Length
            ? pesosColunas.Sum()
            : colunasCabecalho.Length;

        for (int i = 0; i < colunasCabecalho.Length; i++)
        {
            float pct = pesosColunas != null && pesosColunas.Length == colunasCabecalho.Length
                ? (pesosColunas[i] / somaPesos) * 100f
                : 100f / colunasCabecalho.Length;

            headerFixo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pct));
            headerFixo.Controls.Add(new Label
            {
                Text = colunasCabecalho[i],
                Font = Theme.FontGridHeader,
                ForeColor = Theme.TextSecondary,
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 0, 6, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                Margin = Padding.Empty
            }, i, 0);
        }
        headerFixo.Paint += (_, e) =>
        {
            using Pen sep = new Pen(Theme.PurpleBlue, 1f);
            e.Graphics.DrawLine(sep, 0, headerFixo.Height - 1, headerFixo.Width, headerFixo.Height - 1);
        };

        hostEmpty.BackColor = Theme.TableSurface;
        hostEmpty.Controls.Add(emptyPanel);
        hostEmpty.Controls.Add(headerFixo);

        container.Controls.Add(grid);
        container.Controls.Add(hostEmpty);
        return container;
    }
}
