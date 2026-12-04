using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Base visual padronizada para todos os modais e diálogos (moldura externa contínua de 1px #505081).
public class FormModalBase : Form
{
    public Panel Corpo { get; } = new Panel();
    public FlowLayoutPanel Rodape { get; } = new FlowLayoutPanel();

    private Point dragStart;
    private bool dragging;

    public FormModalBase(string titulo, string subtitulo, IconType icone, int largura = 490, int altura = 420)
    {
        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Size = new Size(largura, altura);
        BackColor = Theme.PurpleBlue; // Contorno externo contínuo de 1px sem falhas nos cantos
        ForeColor = Theme.TextPrimary;
        Padding = new Padding(1);
        KeyPreview = true;
        DoubleBuffered = true;

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        };

        // Cabeçalho do Modal (68px)
        Panel topo = new Panel
        {
            Dock = DockStyle.Top,
            Height = 68,
            BackColor = Theme.DeepestNavy,
            Padding = new Padding(22, 12, 16, 12)
        };
        topo.Paint += (_, e) =>
        {
            using Pen sep = new Pen(Theme.PurpleBlue, 1f);
            e.Graphics.DrawLine(sep, 0, topo.Height - 1, topo.Width, topo.Height - 1);
        };

        RoundedPanel badge = new RoundedPanel
        {
            Size = new Size(42, 42),
            Location = new Point(22, 13),
            BorderRadius = Theme.RadiusBadge,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue
        };
        badge.Paint += (_, e) =>
            VectorIcons.Draw(e.Graphics, icone, new Rectangle(10, 10, 22, 22), Theme.Lavender, 1.85f, Theme.DeepBlue);

        Label lblTit = new Label
        {
            Text = titulo,
            Font = Theme.FontCardTitle,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Location = new Point(76, 12),
            BackColor = Color.Transparent
        };

        Label lblSub = new Label
        {
            Text = subtitulo,
            Font = Theme.FontCardSubtitle,
            ForeColor = Theme.Lavender,
            AutoSize = true,
            Location = new Point(77, 36),
            BackColor = Color.Transparent
        };

        Panel btnFechar = new Panel
        {
            Size = new Size(32, 32),
            Location = new Point(largura - 52, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            Cursor = Cursors.Hand,
            BackColor = Color.Transparent
        };
        bool hoverFechar = false;
        btnFechar.MouseEnter += (_, _) => { hoverFechar = true; btnFechar.Invalidate(); };
        btnFechar.MouseLeave += (_, _) => { hoverFechar = false; btnFechar.Invalidate(); };
        btnFechar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        btnFechar.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (hoverFechar)
            {
                using GraphicsPath bgPath = RoundedPanel.CriarCaminhoArredondadoF(new RectangleF(0.5f, 0.5f, 30f, 30f), 8f);
                using SolidBrush bg = new SolidBrush(Theme.PurpleBlue);
                g.FillPath(bg, bgPath);
            }
            using Pen pen = new Pen(hoverFechar ? Color.White : Theme.TextSecondary, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawLine(pen, 11, 11, 20, 20);
            g.DrawLine(pen, 20, 11, 11, 20);
        };

        topo.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { dragging = true; dragStart = Cursor.Position; Tag = Location; } };
        topo.MouseMove += (_, _) =>
        {
            if (!dragging) return;
            Point baseLoc = (Point)(Tag ?? Location);
            Location = Point.Add(baseLoc, new Size(Point.Subtract(Cursor.Position, new Size(dragStart))));
        };
        topo.MouseUp += (_, _) => dragging = false;

        topo.Controls.AddRange(new Control[] { badge, lblTit, lblSub, btnFechar });

        // Rodapé de ações (62px = 13px topo + 36px botão + 13px base -> centralização exata)
        Rodape.Dock = DockStyle.Bottom;
        Rodape.Height = 62;
        Rodape.FlowDirection = FlowDirection.RightToLeft;
        Rodape.WrapContents = false;
        Rodape.Padding = new Padding(22, 13, 22, 13);
        Rodape.BackColor = Theme.DeepestNavy;
        Rodape.Paint += (_, e) =>
        {
            using Pen sep = new Pen(Theme.PurpleBlue, 1f);
            e.Graphics.DrawLine(sep, 0, 0, Rodape.Width, 0);
        };

        Corpo.Dock = DockStyle.Fill;
        Corpo.Padding = new Padding(22, 16, 22, 16);
        Corpo.BackColor = Theme.DeepBlue;

        Controls.Add(Corpo);
        Controls.Add(Rodape);
        Controls.Add(topo);
    }

    protected static Label CriarLabelCampo(string texto, int x, int y)
    {
        return new Label
        {
            Text = texto,
            Font = Theme.FontLabel,
            ForeColor = Theme.TextSecondary,
            AutoSize = true,
            Location = new Point(x, y),
            BackColor = Color.Transparent
        };
    }
}

// Diálogos padronizados de Sucesso, Aviso, Erro, Confirmação e Painel de Informações/Detalhes.
public static class DialogoSistema
{
    public static void Sucesso(IWin32Window? owner, string titulo, string mensagem) =>
        MostrarMensagem(owner, titulo, "Operação concluída com sucesso", mensagem, IconType.Check);

    public static void Aviso(IWin32Window? owner, string titulo, string mensagem) =>
        MostrarMensagem(owner, titulo, "Verifique os dados informados", mensagem, IconType.Warning);

    public static void Erro(IWin32Window? owner, string titulo, string mensagem) =>
        MostrarMensagem(owner, titulo, "Regra de negócio impediu a ação", mensagem, IconType.Warning);

    private static void MostrarMensagem(IWin32Window? owner, string titulo, string subtitulo, string mensagem, IconType icone)
    {
        using FormModalBase modal = new FormModalBase(titulo, subtitulo, icone, 460, 244);
        Label lbl = new Label
        {
            Text = mensagem,
            Font = Theme.FontInput,
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
        modal.Corpo.Controls.Add(lbl);

        ModernButton btnOk = new ModernButton
        {
            Text = "Entendi",
            Variant = ButtonVariant.Primary,
            Size = new Size(124, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnOk.Click += (_, _) => { modal.DialogResult = DialogResult.OK; modal.Close(); };
        modal.Rodape.Controls.Add(btnOk);
        modal.Shown += (_, _) => modal.ActiveControl = null;

        if (owner != null) modal.ShowDialog(owner);
        else modal.ShowDialog();
    }

    public static bool Confirmar(IWin32Window? owner, string titulo, string mensagem, string textoConfirmar = "Confirmar")
    {
        using FormModalBase modal = new FormModalBase(titulo, "Confirmação de ação", IconType.Warning, 470, 254);
        Label lbl = new Label
        {
            Text = mensagem,
            Font = Theme.FontInput,
            ForeColor = Theme.TextPrimary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };
        modal.Corpo.Controls.Add(lbl);

        ModernButton btnConfirmar = new ModernButton
        {
            Text = textoConfirmar,
            Icon = IconType.Check,
            Variant = ButtonVariant.Primary,
            Size = new Size(144, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnConfirmar.Click += (_, _) => { modal.DialogResult = DialogResult.Yes; modal.Close(); };

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { modal.DialogResult = DialogResult.No; modal.Close(); };

        modal.Rodape.Controls.Add(btnConfirmar);
        modal.Rodape.Controls.Add(btnCancelar);

        return (owner != null ? modal.ShowDialog(owner) : modal.ShowDialog()) == DialogResult.Yes;
    }

    public static FormModalBase CriarModalDetalhes(string titulo, string subtitulo, IconType icone, IEnumerable<(string Campo, string Valor)> campos)
    {
        var lista = campos.ToList();
        const int alturaLinha = 40;
        const int espacoEntreLinhas = 8;

        // 68 (topo) + 62 (rodapé) + 2 (borda externa) + 32 (padding corpo) + N * 48 - 8
        int conteudoAltura = lista.Count * (alturaLinha + espacoEntreLinhas) - espacoEntreLinhas;
        int alturaTotal = Math.Clamp(166 + conteudoAltura, 270, 620);

        FormModalBase modal = new FormModalBase(titulo, subtitulo, icone, 530, alturaTotal);

        Panel scroll = new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = alturaTotal >= 620,
            BackColor = Color.Transparent
        };

        TableLayoutPanel grade = new TableLayoutPanel
        {
            Dock = alturaTotal >= 620 ? DockStyle.Top : DockStyle.Fill,
            AutoSize = alturaTotal >= 620,
            ColumnCount = 1,
            RowCount = lista.Count,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
        grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

        for (int i = 0; i < lista.Count; i++)
        {
            var (campo, valor) = lista[i];
            bool ultima = i == lista.Count - 1;
            int margemBase = ultima ? 0 : espacoEntreLinhas;

            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, alturaLinha + margemBase));

            RoundedPanel itemCard = new RoundedPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, margemBase),
                BorderRadius = Theme.RadiusControl,
                FillColor = Theme.InputSurface,
                BorderColor = Theme.PurpleBlue,
                Padding = new Padding(14, 2, 14, 2) // Preserva 100% da borda de 1px do card
            };

            TableLayoutPanel linhaInterna = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };
            linhaInterna.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            linhaInterna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
            linhaInterna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));

            Label lblC = new Label
            {
                Text = campo,
                Font = Theme.FontLabel,
                ForeColor = Theme.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            Label lblV = new Label
            {
                Text = valor,
                Font = Theme.FontButton,
                ForeColor = Theme.TextPrimary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Margin = Padding.Empty
            };

            linhaInterna.Controls.Add(lblC, 0, 0);
            linhaInterna.Controls.Add(lblV, 1, 0);
            itemCard.Controls.Add(linhaInterna);
            grade.Controls.Add(itemCard, 0, i);
        }

        scroll.Controls.Add(grade);
        modal.Corpo.Controls.Add(scroll);

        ModernButton btnFechar = new ModernButton
        {
            Text = "Fechar",
            Variant = ButtonVariant.Primary,
            Size = new Size(124, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnFechar.Click += (_, _) => modal.Close();
        modal.Rodape.Controls.Add(btnFechar);
        modal.Shown += (_, _) => modal.ActiveControl = null;

        return modal;
    }

    public static void MostrarDetalhes(IWin32Window? owner, string titulo, string subtitulo, IconType icone, IEnumerable<(string Campo, string Valor)> campos)
    {
        using FormModalBase modal = CriarModalDetalhes(titulo, subtitulo, icone, campos);
        if (owner != null) modal.ShowDialog(owner);
        else modal.ShowDialog();
    }
}

// Modal de Cadastro de Unidade (Apartamento, Cobertura ou Sala Comercial)
public class ModalNovaUnidade : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernComboBox cmbTipo = new ModernComboBox { LeadingIcon = IconType.Home };
    private readonly ModernTextBox txtNumero = new ModernTextBox { PlaceholderText = "Ex: 101" };
    private readonly ModernTextBox txtArea = new ModernTextBox { PlaceholderText = "Ex: 65,00" };
    private readonly Label lblExtra = new Label();
    private readonly ModernTextBox txtExtra = new ModernTextBox();
    private readonly ModernCheckBox chkPiscina = new ModernCheckBox { Text = "Piscina privativa (+R$ 150)" };
    private readonly Label lblPreviaTaxa = new Label();

    public ModalNovaUnidade(Condominio condominio)
        : base("Nova Unidade", "Cadastre apartamento, cobertura ou sala comercial", IconType.Building, 490, 424)
    {
        this.condominio = condominio;

        Corpo.Controls.Add(CriarLabelCampo("Tipo de Unidade", 22, 14));
        cmbTipo.Location = new Point(22, 35);
        cmbTipo.Size = new Size(444, Theme.ControlHeight);
        cmbTipo.SetItems(new[] { "Apartamento", "Cobertura", "Sala Comercial" }, 0);
        cmbTipo.SelectedIndexChanged += (_, _) => { AtualizarCamposPorTipo(); AtualizarPrevia(); };
        Corpo.Controls.Add(cmbTipo);

        Corpo.Controls.Add(CriarLabelCampo("Número da Unidade", 22, 86));
        txtNumero.Location = new Point(22, 107);
        txtNumero.Size = new Size(214, Theme.ControlHeight);
        Corpo.Controls.Add(txtNumero);

        Corpo.Controls.Add(CriarLabelCampo("Área Privativa (m²)", 252, 86));
        txtArea.Location = new Point(252, 107);
        txtArea.Size = new Size(214, Theme.ControlHeight);
        txtArea.TextValueChanged += (_, _) => AtualizarPrevia();
        Corpo.Controls.Add(txtArea);

        lblExtra.Font = Theme.FontLabel;
        lblExtra.ForeColor = Theme.TextSecondary;
        lblExtra.AutoSize = true;
        lblExtra.Location = new Point(22, 158);
        lblExtra.BackColor = Color.Transparent;
        Corpo.Controls.Add(lblExtra);

        txtExtra.Location = new Point(22, 179);
        txtExtra.Size = new Size(444, Theme.ControlHeight);
        txtExtra.TextValueChanged += (_, _) => AtualizarPrevia();
        Corpo.Controls.Add(txtExtra);

        chkPiscina.Location = new Point(244, 179);
        chkPiscina.Size = new Size(222, Theme.ControlHeight);
        chkPiscina.CheckedChanged += (_, _) => AtualizarPrevia();
        Corpo.Controls.Add(chkPiscina);

        RoundedPanel boxPrevia = new RoundedPanel
        {
            Location = new Point(22, 231),
            Size = new Size(444, 42),
            BorderRadius = Theme.RadiusControl,
            FillColor = Theme.InputSurface,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(12, 2, 12, 2)
        };
        lblPreviaTaxa.Dock = DockStyle.Fill;
        lblPreviaTaxa.Font = Theme.FontButton;
        lblPreviaTaxa.ForeColor = Theme.Lavender;
        lblPreviaTaxa.TextAlign = ContentAlignment.MiddleCenter;
        lblPreviaTaxa.BackColor = Color.Transparent;
        boxPrevia.Controls.Add(lblPreviaTaxa);
        Corpo.Controls.Add(boxPrevia);

        ModernButton btnSalvar = new ModernButton
        {
            Text = "Cadastrar Unidade",
            Icon = IconType.Plus,
            Variant = ButtonVariant.Primary,
            Size = new Size(176, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnSalvar.Click += BtnSalvar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnSalvar);
        Rodape.Controls.Add(btnCancelar);

        AtualizarCamposPorTipo();
        AtualizarPrevia();
    }

    private void AtualizarCamposPorTipo()
    {
        txtExtra.Clear();
        chkPiscina.Checked = false;

        switch (cmbTipo.SelectedIndex)
        {
            case 0:
                lblExtra.Text = "Quantidade de Vagas de Garagem";
                txtExtra.PlaceholderText = "Ex: 1";
                txtExtra.Width = 444;
                chkPiscina.Visible = false;
                break;
            case 1:
                lblExtra.Text = "Área do Terraço (m²)";
                txtExtra.PlaceholderText = "Ex: 30,00";
                txtExtra.Width = 208;
                chkPiscina.Visible = true;
                break;
            case 2:
                lblExtra.Text = "Ramo de Atividade Comercial";
                txtExtra.PlaceholderText = "Ex: Consultório Odontológico";
                txtExtra.Width = 444;
                chkPiscina.Visible = false;
                break;
        }
    }

    private void AtualizarPrevia()
    {
        if (!decimal.TryParse(txtArea.Text, out decimal area) || area <= 0)
        {
            lblPreviaTaxa.Text = "Taxa mensal estimada: preencha a área para simular";
            return;
        }

        try
        {
            Unidade simulacao = cmbTipo.SelectedIndex switch
            {
                0 => new Apartamento("SIM", area, int.TryParse(txtExtra.Text, out int v) && v >= 0 ? v : 0),
                1 => new Cobertura("SIM", area, decimal.TryParse(txtExtra.Text, out decimal t) && t >= 0 ? t : 0m, chkPiscina.Checked),
                _ => new SalaComercial("SIM", area, string.IsNullOrWhiteSpace(txtExtra.Text) ? "Comércio" : txtExtra.Text)
            };
            lblPreviaTaxa.Text = $"Taxa mensal calculada automaticamente: R$ {simulacao.CalcularTaxa():F2}";
        }
        catch
        {
            lblPreviaTaxa.Text = "Taxa mensal estimada: verifique os valores informados";
        }
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (!decimal.TryParse(txtArea.Text, out decimal area))
        {
            DialogoSistema.Aviso(this, "Área inválida", "Informe um valor numérico válido para a área em m².");
            return;
        }

        try
        {
            Unidade nova = cmbTipo.SelectedIndex switch
            {
                0 => int.TryParse(txtExtra.Text, out int vagas)
                    ? new Apartamento(txtNumero.Text, area, vagas)
                    : throw new ArgumentException("Informe um número inteiro válido para a quantidade de vagas."),
                1 => decimal.TryParse(txtExtra.Text, out decimal terraco)
                    ? new Cobertura(txtNumero.Text, area, terraco, chkPiscina.Checked)
                    : throw new ArgumentException("Informe um valor numérico válido para a área do terraço."),
                _ => new SalaComercial(txtNumero.Text, area, txtExtra.Text)
            };

            condominio.AdicionarUnidade(nova);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            DialogoSistema.Erro(this, "Não foi possível cadastrar", ex.Message);
        }
    }
}

// Modal de Cadastro de Morador em uma Unidade
public class ModalNovoMorador : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernComboBox cmbUnidade = new ModernComboBox { LeadingIcon = IconType.Home };
    private readonly ModernTextBox txtNome = new ModernTextBox { PlaceholderText = "Ex: Ana Beatriz Souza" };
    private readonly ModernTextBox txtCpf = new ModernTextBox { PlaceholderText = "Somente 11 dígitos", MaxLength = 11 };
    private readonly ModernTextBox txtTelefone = new ModernTextBox { PlaceholderText = "DDD + número (10-11 díg.)", MaxLength = 11 };

    public ModalNovoMorador(Condominio condominio, string? numeroUnidadePreSelecionada)
        : base("Adicionar Morador", "Vincule um morador a uma unidade existente", IconType.UserPlus, 480, 396)
    {
        this.condominio = condominio;

        var numeros = condominio.Unidades.Select(u => u.Numero).ToList();
        int idxInicial = numeroUnidadePreSelecionada != null ? Math.Max(0, numeros.IndexOf(numeroUnidadePreSelecionada)) : 0;

        Corpo.Controls.Add(CriarLabelCampo("Unidade Residencial / Comercial", 22, 14));
        cmbUnidade.Location = new Point(22, 35);
        cmbUnidade.Size = new Size(434, Theme.ControlHeight);
        cmbUnidade.SetItems(numeros, idxInicial);
        Corpo.Controls.Add(cmbUnidade);

        Corpo.Controls.Add(CriarLabelCampo("Nome Completo", 22, 86));
        txtNome.Location = new Point(22, 107);
        txtNome.Size = new Size(434, Theme.ControlHeight);
        Corpo.Controls.Add(txtNome);

        Corpo.Controls.Add(CriarLabelCampo("CPF (11 dígitos)", 22, 158));
        txtCpf.Location = new Point(22, 179);
        txtCpf.Size = new Size(209, Theme.ControlHeight);
        Corpo.Controls.Add(txtCpf);

        Corpo.Controls.Add(CriarLabelCampo("Telefone com DDD", 247, 158));
        txtTelefone.Location = new Point(247, 179);
        txtTelefone.Size = new Size(209, Theme.ControlHeight);
        Corpo.Controls.Add(txtTelefone);

        ModernButton btnSalvar = new ModernButton
        {
            Text = "Salvar Morador",
            Icon = IconType.UserPlus,
            Variant = ButtonVariant.Primary,
            Size = new Size(164, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnSalvar.Click += BtnSalvar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnSalvar);
        Rodape.Controls.Add(btnCancelar);
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        Unidade? unidade = condominio.BuscarUnidade(cmbUnidade.SelectedItem);
        if (unidade == null)
        {
            DialogoSistema.Aviso(this, "Unidade obrigatória", "Selecione uma unidade válida.");
            return;
        }

        try
        {
            Morador novo = new Morador(txtNome.Text.Trim(), txtCpf.Text.Trim(), txtTelefone.Text.Trim());
            // Condominio confere se o CPF já existe em qualquer unidade antes de adicionar
            condominio.AdicionarMorador(unidade, novo);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            DialogoSistema.Erro(this, "Dados inválidos", ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            DialogoSistema.Erro(this, "CPF já cadastrado", ex.Message);
        }
    }
}

// Modal de Geração Mensal de Taxas (vencimento fixo no dia 10)
public class ModalGerarTaxas : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernComboBox cmbMes = new ModernComboBox { LeadingIcon = IconType.Calendar };
    private readonly ModernTextBox txtAno = new ModernTextBox { PlaceholderText = "Ex: 2026", MaxLength = 4 };
    public (int Geradas, int Ignoradas) Resultado { get; private set; }

    public ModalGerarTaxas(Condominio condominio)
        : base("Gerar Taxas do Mês", "Emissão de cobranças para todas as unidades", IconType.Coin, 460, 322)
    {
        this.condominio = condominio;

        string[] meses =
        {
            "01 - Janeiro", "02 - Fevereiro", "03 - Março", "04 - Abril",
            "05 - Maio", "06 - Junho", "07 - Julho", "08 - Agosto",
            "09 - Setembro", "10 - Outubro", "11 - Novembro", "12 - Dezembro"
        };

        Corpo.Controls.Add(CriarLabelCampo("Mês de Competência", 22, 16));
        cmbMes.Location = new Point(22, 37);
        cmbMes.Size = new Size(254, Theme.ControlHeight);
        cmbMes.SetItems(meses, DateTime.Now.Month - 1);
        Corpo.Controls.Add(cmbMes);

        Corpo.Controls.Add(CriarLabelCampo("Ano", 292, 16));
        txtAno.Location = new Point(292, 37);
        txtAno.Size = new Size(144, Theme.ControlHeight);
        txtAno.Text = DateTime.Now.Year.ToString();
        Corpo.Controls.Add(txtAno);

        RoundedPanel aviso = new RoundedPanel
        {
            Location = new Point(22, 91),
            Size = new Size(414, 66),
            BorderRadius = Theme.RadiusControl,
            FillColor = Theme.InputSurface,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(12, 8, 12, 8)
        };
        Label lblInfo = new Label
        {
            Text = $"Serão geradas cobranças para {condominio.Unidades.Count} unidade(s) com vencimento no dia 10.\nUnidades que já possuem taxa no período serão preservadas.",
            Font = Theme.FontCardSubtitle,
            ForeColor = Theme.Lavender,
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        aviso.Controls.Add(lblInfo);
        Corpo.Controls.Add(aviso);

        ModernButton btnGerar = new ModernButton
        {
            Text = "Emitir Cobranças",
            Icon = IconType.Coin,
            Variant = ButtonVariant.Primary,
            Size = new Size(170, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnGerar.Click += BtnGerar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnGerar);
        Rodape.Controls.Add(btnCancelar);
    }

    private void BtnGerar_Click(object? sender, EventArgs e)
    {
        int mes = cmbMes.SelectedIndex + 1;
        if (!int.TryParse(txtAno.Text, out int ano))
        {
            DialogoSistema.Aviso(this, "Ano inválido", "Digite um ano numérico válido (a partir de 2000).");
            return;
        }

        try
        {
            Resultado = condominio.GerarTaxasDoMes(mes, ano);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            DialogoSistema.Erro(this, "Falha ao gerar taxas", ex.Message);
        }
    }
}

// Modal de Cadastro de Área Comum
public class ModalNovaAreaComum : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernComboBox cmbTipo = new ModernComboBox { LeadingIcon = IconType.Calendar };
    private readonly ModernTextBox txtNome = new ModernTextBox { PlaceholderText = "Ex: Salão Gourmet Bloco A" };
    private readonly ModernTextBox txtCapacidade = new ModernTextBox { PlaceholderText = "Ex: 50" };
    private readonly Label lblRegra = new Label();

    public ModalNovaAreaComum(Condominio condominio)
        : base("Nova Área Comum", "Cadastre um espaço compartilhado do condomínio", IconType.Calendar, 480, 386)
    {
        this.condominio = condominio;

        Corpo.Controls.Add(CriarLabelCampo("Categoria da Área Comum", 22, 14));
        cmbTipo.Location = new Point(22, 35);
        cmbTipo.Size = new Size(434, Theme.ControlHeight);
        cmbTipo.SetItems(new[] { "Salão de Festas", "Churrasqueira", "Quadra" }, 0);
        cmbTipo.SelectedIndexChanged += (_, _) => AtualizarTextoRegra();
        Corpo.Controls.Add(cmbTipo);

        Corpo.Controls.Add(CriarLabelCampo("Nome de Identificação", 22, 86));
        txtNome.Location = new Point(22, 107);
        txtNome.Size = new Size(280, Theme.ControlHeight);
        Corpo.Controls.Add(txtNome);

        Corpo.Controls.Add(CriarLabelCampo("Capacidade (pessoas)", 318, 86));
        txtCapacidade.Location = new Point(318, 107);
        txtCapacidade.Size = new Size(138, Theme.ControlHeight);
        Corpo.Controls.Add(txtCapacidade);

        RoundedPanel cardRegra = new RoundedPanel
        {
            Location = new Point(22, 161),
            Size = new Size(434, 56),
            BorderRadius = Theme.RadiusControl,
            FillColor = Theme.InputSurface,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(12, 8, 12, 8)
        };
        lblRegra.Dock = DockStyle.Fill;
        lblRegra.Font = Theme.FontCardSubtitle;
        lblRegra.ForeColor = Theme.Lavender;
        lblRegra.TextAlign = ContentAlignment.MiddleLeft;
        lblRegra.BackColor = Color.Transparent;
        cardRegra.Controls.Add(lblRegra);
        Corpo.Controls.Add(cardRegra);

        ModernButton btnSalvar = new ModernButton
        {
            Text = "Cadastrar Área",
            Icon = IconType.Plus,
            Variant = ButtonVariant.Primary,
            Size = new Size(160, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnSalvar.Click += BtnSalvar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnSalvar);
        Rodape.Controls.Add(btnCancelar);

        AtualizarTextoRegra();
    }

    private void AtualizarTextoRegra()
    {
        lblRegra.Text = cmbTipo.SelectedIndex switch
        {
            0 => $"Regra automática: reservar com pelo menos {SalaoDeFestas.DiasAntecedencia} dias de antecedência.",
            1 => $"Regra automática: uso permitido até as {Churrasqueira.HorarioLimite:hh\\:mm}, iniciando e terminando no mesmo dia.",
            _ => $"Regra automática: duração máxima de {Quadra.DuracaoMaxima.TotalHours} horas por reserva."
        };
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtCapacidade.Text, out int capacidade))
        {
            DialogoSistema.Aviso(this, "Capacidade inválida", "Informe um número inteiro maior que zero para a capacidade.");
            return;
        }

        try
        {
            AreaComum nova = cmbTipo.SelectedIndex switch
            {
                0 => new SalaoDeFestas(txtNome.Text, capacidade),
                1 => new Churrasqueira(txtNome.Text, capacidade),
                _ => new Quadra(txtNome.Text, capacidade)
            };

            condominio.AdicionarAreaComum(nova);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            DialogoSistema.Erro(this, "Erro ao cadastrar área", ex.Message);
        }
    }
}

// Modal de Agendamento de Reserva
public class ModalNovaReserva : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernComboBox cmbArea = new ModernComboBox { LeadingIcon = IconType.Calendar };
    private readonly ModernComboBox cmbUnidade = new ModernComboBox { LeadingIcon = IconType.Home };
    private readonly ModernTextBox txtData = new ModernTextBox { PlaceholderText = "dd/MM/aaaa" };
    private readonly ModernTextBox txtHoraInicio = new ModernTextBox { PlaceholderText = "HH:mm" };
    private readonly ModernTextBox txtHoraFim = new ModernTextBox { PlaceholderText = "HH:mm" };
    private readonly Label lblRegraArea = new Label();

    public ModalNovaReserva(Condominio condominio, string? nomeAreaPreSelecionada)
        : base("Agendar Reserva", "Reserve uma área comum para uma unidade adimplente", IconType.Calendar, 500, 412)
    {
        this.condominio = condominio;

        var nomesAreas = condominio.AreasComuns.Select(a => a.Nome).ToList();
        int idxArea = nomeAreaPreSelecionada != null ? Math.Max(0, nomesAreas.IndexOf(nomeAreaPreSelecionada)) : 0;

        Corpo.Controls.Add(CriarLabelCampo("Área Comum", 22, 14));
        cmbArea.Location = new Point(22, 35);
        cmbArea.Size = new Size(235, Theme.ControlHeight);
        cmbArea.SetItems(nomesAreas, idxArea);
        cmbArea.SelectedIndexChanged += (_, _) => AtualizarDicaArea();
        Corpo.Controls.Add(cmbArea);

        Corpo.Controls.Add(CriarLabelCampo("Unidade Solicitante", 273, 14));
        cmbUnidade.Location = new Point(273, 35);
        cmbUnidade.Size = new Size(203, Theme.ControlHeight);
        cmbUnidade.SetItems(condominio.Unidades.Select(u => u.Numero), 0);
        cmbUnidade.SelectedIndexChanged += (_, _) => AtualizarDicaArea();
        Corpo.Controls.Add(cmbUnidade);

        Corpo.Controls.Add(CriarLabelCampo("Data (dd/MM/aaaa)", 22, 86));
        txtData.Location = new Point(22, 107);
        txtData.Size = new Size(165, Theme.ControlHeight);
        txtData.Text = DateTime.Today.AddDays(8).ToString("dd/MM/yyyy");
        Corpo.Controls.Add(txtData);

        Corpo.Controls.Add(CriarLabelCampo("Início (HH:mm)", 203, 86));
        txtHoraInicio.Location = new Point(203, 107);
        txtHoraInicio.Size = new Size(128, Theme.ControlHeight);
        txtHoraInicio.Text = "14:00";
        Corpo.Controls.Add(txtHoraInicio);

        Corpo.Controls.Add(CriarLabelCampo("Término (HH:mm)", 347, 86));
        txtHoraFim.Location = new Point(347, 107);
        txtHoraFim.Size = new Size(129, Theme.ControlHeight);
        txtHoraFim.Text = "16:00";
        Corpo.Controls.Add(txtHoraFim);

        RoundedPanel painelRegra = new RoundedPanel
        {
            Location = new Point(22, 161),
            Size = new Size(454, 72),
            BorderRadius = Theme.RadiusControl,
            FillColor = Theme.InputSurface,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(12, 10, 12, 10)
        };
        lblRegraArea.Dock = DockStyle.Fill;
        lblRegraArea.Font = Theme.FontCardSubtitle;
        lblRegraArea.ForeColor = Theme.Lavender;
        lblRegraArea.BackColor = Color.Transparent;
        painelRegra.Controls.Add(lblRegraArea);
        Corpo.Controls.Add(painelRegra);

        ModernButton btnReservar = new ModernButton
        {
            Text = "Confirmar Reserva",
            Icon = IconType.Check,
            Variant = ButtonVariant.Primary,
            Size = new Size(176, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnReservar.Click += BtnReservar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnReservar);
        Rodape.Controls.Add(btnCancelar);

        AtualizarDicaArea();
    }

    private void AtualizarDicaArea()
    {
        AreaComum? area = condominio.BuscarAreaComum(cmbArea.SelectedItem);
        Unidade? unidade = condominio.BuscarUnidade(cmbUnidade.SelectedItem);

        string txtRegra = area != null ? $"Regra de {area.Nome}: {area.DescreverRegra()}." : "Selecione uma área comum.";
        string txtFin = unidade != null
            ? (unidade.EstaInadimplente() ? $"Atenção: Unidade {unidade.Numero} está INADIMPLENTE (bloqueada para reservas)." : $"Unidade {unidade.Numero} adimplente e apta a reservar.")
            : "";

        lblRegraArea.Text = $"{txtRegra}\n{txtFin}";
    }

    private void BtnReservar_Click(object? sender, EventArgs e)
    {
        AreaComum? area = condominio.BuscarAreaComum(cmbArea.SelectedItem);
        Unidade? unidade = condominio.BuscarUnidade(cmbUnidade.SelectedItem);

        if (area == null || unidade == null)
        {
            DialogoSistema.Aviso(this, "Dados incompletos", "Selecione uma área comum e uma unidade válidas.");
            return;
        }

        if (!DateTime.TryParseExact($"{txtData.Text.Trim()} {txtHoraInicio.Text.Trim()}", "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime inicio) ||
            !DateTime.TryParseExact($"{txtData.Text.Trim()} {txtHoraFim.Text.Trim()}", "dd/MM/yyyy HH:mm",
                System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime fim))
        {
            DialogoSistema.Aviso(this, "Data ou horário inválido", "Use o formato dd/MM/aaaa para data e HH:mm para os horários.");
            return;
        }

        try
        {
            area.Reservar(unidade, inicio, fim);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            DialogoSistema.Erro(this, "Reserva não autorizada", ex.Message);
        }
    }
}

// Modal de Registro de Ocorrência
public class ModalNovaOcorrencia : FormModalBase
{
    private readonly Condominio condominio;
    private readonly ModernTextBox txtCpf = new ModernTextBox { PlaceholderText = "Digite os 11 dígitos do CPF do morador", MaxLength = 11, LeadingIcon = IconType.Search };
    private readonly Label lblMoradorIdentificado = new Label();
    private readonly ModernTextBox txtDescricao = new ModernTextBox { Multiline = true, PlaceholderText = "Descreva detalhadamente a ocorrência..." };

    public ModalNovaOcorrencia(Condominio condominio)
        : base("Registrar Ocorrência", "Apenas moradores cadastrados podem abrir ocorrências", IconType.Warning, 490, 404)
    {
        this.condominio = condominio;

        Corpo.Controls.Add(CriarLabelCampo("CPF do Morador Autor (11 dígitos)", 22, 14));
        txtCpf.Location = new Point(22, 35);
        txtCpf.Size = new Size(444, Theme.ControlHeight);
        txtCpf.TextValueChanged += (_, _) => VerificarCpf();
        Corpo.Controls.Add(txtCpf);

        lblMoradorIdentificado.Location = new Point(24, 77);
        lblMoradorIdentificado.Size = new Size(440, 20);
        lblMoradorIdentificado.Font = Theme.FontCardSubtitle;
        lblMoradorIdentificado.ForeColor = Theme.Lavender;
        lblMoradorIdentificado.BackColor = Color.Transparent;
        lblMoradorIdentificado.Text = "Digite o CPF para localizar o morador automaticamente.";
        Corpo.Controls.Add(lblMoradorIdentificado);

        Corpo.Controls.Add(CriarLabelCampo("Descrição da Ocorrência", 22, 106));
        txtDescricao.Location = new Point(22, 127);
        txtDescricao.Size = new Size(444, 112);
        Corpo.Controls.Add(txtDescricao);

        ModernButton btnSalvar = new ModernButton
        {
            Text = "Registrar Ocorrência",
            Icon = IconType.Plus,
            Variant = ButtonVariant.Primary,
            Size = new Size(184, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnSalvar.Click += BtnSalvar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnSalvar);
        Rodape.Controls.Add(btnCancelar);
    }

    private void VerificarCpf()
    {
        string cpf = txtCpf.Text.Trim();
        if (cpf.Length < 11)
        {
            lblMoradorIdentificado.ForeColor = Theme.Lavender;
            lblMoradorIdentificado.Text = $"Aguardando 11 dígitos ({cpf.Length}/11)...";
            return;
        }

        Morador? m = condominio.BuscarMoradorPorCpf(cpf);
        if (m != null)
        {
            lblMoradorIdentificado.ForeColor = Theme.StatusOnline;
            lblMoradorIdentificado.Text = $"Morador localizado: {m.Nome} (Tel: {m.Telefone})";
        }
        else
        {
            lblMoradorIdentificado.ForeColor = Theme.StatusDanger;
            lblMoradorIdentificado.Text = "Nenhum morador encontrado com este CPF.";
        }
    }

    private void BtnSalvar_Click(object? sender, EventArgs e)
    {
        Morador? autor = condominio.BuscarMoradorPorCpf(txtCpf.Text.Trim());
        if (autor == null)
        {
            DialogoSistema.Aviso(this, "Morador não encontrado", "Informe o CPF de um morador já cadastrado em uma unidade.");
            return;
        }

        try
        {
            Ocorrencia nova = new Ocorrencia(txtDescricao.Text.Trim(), autor);
            condominio.AdicionarOcorrencia(nova);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException ex)
        {
            DialogoSistema.Erro(this, "Descrição inválida", ex.Message);
        }
    }
}

// Modal de Atualização de Situação da Ocorrência
public class ModalAlterarSituacaoOcorrencia : FormModalBase
{
    private readonly Ocorrencia ocorrencia;
    private readonly ModernComboBox cmbSituacao = new ModernComboBox { LeadingIcon = IconType.Refresh };

    public ModalAlterarSituacaoOcorrencia(Ocorrencia ocorrencia)
        : base("Atualizar Situação", $"Autor: {ocorrencia.Autor.Nome}  •  Atual: {ocorrencia.Situacao}", IconType.Refresh, 460, 312)
    {
        this.ocorrencia = ocorrencia;

        Corpo.Controls.Add(CriarLabelCampo("Nova Situação Desejada", 22, 16));
        cmbSituacao.Location = new Point(22, 37);
        cmbSituacao.Size = new Size(414, Theme.ControlHeight);
        cmbSituacao.SetItems(new[] { "Aberta", "Em Andamento", "Resolvida" },
            ocorrencia.Situacao == SituacaoOcorrencia.Aberta ? 1 : 2);
        Corpo.Controls.Add(cmbSituacao);

        RoundedPanel cardFluxo = new RoundedPanel
        {
            Location = new Point(22, 91),
            Size = new Size(414, 60),
            BorderRadius = Theme.RadiusControl,
            FillColor = Theme.InputSurface,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(12, 8, 12, 8)
        };
        Label lblRegra = new Label
        {
            Text = "Fluxo obrigatório do sistema:\nAberta  →  Em Andamento  →  Resolvida (sem pular ou retroceder etapas).",
            Font = Theme.FontCardSubtitle,
            ForeColor = Theme.Lavender,
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent
        };
        cardFluxo.Controls.Add(lblRegra);
        Corpo.Controls.Add(cardFluxo);

        ModernButton btnConfirmar = new ModernButton
        {
            Text = "Salvar Situação",
            Icon = IconType.Check,
            Variant = ButtonVariant.Primary,
            Size = new Size(164, Theme.ControlHeight),
            Margin = Padding.Empty
        };
        btnConfirmar.Click += BtnConfirmar_Click;

        ModernButton btnCancelar = new ModernButton
        {
            Text = "Cancelar",
            Variant = ButtonVariant.Outline,
            Size = new Size(112, Theme.ControlHeight),
            Margin = new Padding(0, 0, 10, 0)
        };
        btnCancelar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Rodape.Controls.Add(btnConfirmar);
        Rodape.Controls.Add(btnCancelar);
    }

    private void BtnConfirmar_Click(object? sender, EventArgs e)
    {
        SituacaoOcorrencia nova = cmbSituacao.SelectedIndex switch
        {
            0 => SituacaoOcorrencia.Aberta,
            1 => SituacaoOcorrencia.EmAndamento,
            _ => SituacaoOcorrencia.Resolvida
        };

        try
        {
            ocorrencia.AlterarSituacao(nova);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
        {
            DialogoSistema.Erro(this, "Transição não permitida", ex.Message);
        }
    }
}
