using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Janela principal sem borda nativa (FormBorderStyle.None) com moldura contínua de 1px (#505081).
public class FormPrincipal : Form
{
    private readonly Condominio condominio;

    private readonly PillTabButton tabBtnUnidades = new PillTabButton { Text = "Unidades e Moradores", Icon = IconType.Home, IsActive = true };
    private readonly PillTabButton tabBtnFinanceiro = new PillTabButton { Text = "Financeiro (Taxas)", Icon = IconType.Coin };
    private readonly PillTabButton tabBtnReservas = new PillTabButton { Text = "Áreas Comuns e Reservas", Icon = IconType.Calendar };
    private readonly PillTabButton tabBtnOcorrencias = new PillTabButton { Text = "Ocorrências", Icon = IconType.Warning };

    private readonly Panel hostConteudo = new Panel();
    private readonly Label lblSubtituloHero = new Label();

    private readonly AbaUnidadesControl abaUnidades;
    private readonly AbaFinanceiroControl abaFinanceiro;
    private readonly AbaReservasControl abaReservas;
    private readonly AbaOcorrenciasControl abaOcorrencias;

    private Point dragOffset;
    private bool dragging;

    public FormPrincipal(Condominio condominio)
    {
        this.condominio = condominio;

        AutoScaleMode = AutoScaleMode.Dpi;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(1220, 780);
        MinimumSize = new Size(1020, 660);
        BackColor = Theme.PurpleBlue; // Forma o contorno externo contínuo de 1px junto com Padding(1)
        ForeColor = Theme.TextPrimary;
        Padding = new Padding(1);
        DoubleBuffered = true;
        Text = "Sistema de Condomínio";

        MaximizedBounds = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1920, 1040);

        Panel barraTitulo = CriarBarraTitulo();
        Panel painelHero = CriarPainelHero();
        Panel wrapperAbas = CriarBarraNavegacao();

        hostConteudo.Dock = DockStyle.Fill;
        hostConteudo.BackColor = Theme.DeepestNavy;
        hostConteudo.Padding = new Padding(24, 12, 24, 22);

        abaUnidades = new AbaUnidadesControl(condominio, NotificarAlteracaoGlobal) { Dock = DockStyle.Fill };
        abaFinanceiro = new AbaFinanceiroControl(condominio, NotificarAlteracaoGlobal) { Dock = DockStyle.Fill, Visible = false };
        abaReservas = new AbaReservasControl(condominio, NotificarAlteracaoGlobal) { Dock = DockStyle.Fill, Visible = false };
        abaOcorrencias = new AbaOcorrenciasControl(condominio, NotificarAlteracaoGlobal) { Dock = DockStyle.Fill, Visible = false };

        hostConteudo.Controls.Add(abaUnidades);
        hostConteudo.Controls.Add(abaFinanceiro);
        hostConteudo.Controls.Add(abaReservas);
        hostConteudo.Controls.Add(abaOcorrencias);

        Controls.Add(hostConteudo);
        Controls.Add(wrapperAbas);
        Controls.Add(painelHero);
        Controls.Add(barraTitulo);

        SelecionarAba(0);
    }

    private Panel CriarBarraTitulo()
    {
        Panel barra = new Panel
        {
            Dock = DockStyle.Top,
            Height = 38,
            BackColor = Theme.DeepBlue
        };

        barra.Paint += (_, e) =>
        {
            VectorIcons.Draw(e.Graphics, IconType.Building, new Rectangle(18, 9, 19, 19), Theme.Lavender, 1.6f, Theme.DeepBlue);
            using Pen sepPen = new Pen(Theme.PurpleBlue, 1f);
            e.Graphics.DrawLine(sepPen, 48, 10, 48, 27);
            e.Graphics.DrawLine(sepPen, 0, barra.Height - 1, barra.Width, barra.Height - 1);
        };

        Label lblApp = new Label
        {
            Text = "Sistema de Condomínio",
            Font = Theme.FontWindowTitle,
            ForeColor = Theme.TextPrimary,
            AutoSize = false,
            Size = new Size(260, 37),
            Location = new Point(60, 0),
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent
        };

        FlowLayoutPanel botoesJanela = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Width = 138,
            Height = 37,
            BackColor = Color.Transparent,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };

        Control btnMin = CriarBotaoControleJanela(0, false, (_, _) => WindowState = FormWindowState.Minimized);
        Control btnMax = CriarBotaoControleJanela(1, false, (_, _) => AlternarMaximizar());
        Control btnFechar = CriarBotaoControleJanela(2, true, (_, _) => Close());

        botoesJanela.Controls.AddRange(new[] { btnMin, btnMax, btnFechar });

        void IniciarArraste(object? s, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (e.Clicks == 2) { AlternarMaximizar(); return; }
                dragging = true;
                dragOffset = Cursor.Position;
                Tag = Location;
            }
        }
        void MoverArraste(object? s, MouseEventArgs e)
        {
            if (!dragging) return;
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
                Tag = new Point(Cursor.Position.X - Width / 2, Cursor.Position.Y - 18);
                dragOffset = Cursor.Position;
            }
            Point startLoc = (Point)(Tag ?? Location);
            Point diff = Point.Subtract(Cursor.Position, new Size(dragOffset));
            Location = Point.Add(startLoc, new Size(diff));
        }
        void FimArraste(object? s, MouseEventArgs e) => dragging = false;

        barra.MouseDown += IniciarArraste;
        barra.MouseMove += MoverArraste;
        barra.MouseUp += FimArraste;
        lblApp.MouseDown += IniciarArraste;
        lblApp.MouseMove += MoverArraste;
        lblApp.MouseUp += FimArraste;

        barra.Controls.Add(botoesJanela);
        barra.Controls.Add(lblApp);
        return barra;
    }

    // Desenha os ícones de janela (minimizar, maximizar e fechar) vetorialmente sem depender de fontes Unicode
    private static Control CriarBotaoControleJanela(int tipo, bool ehFechar, EventHandler onClick)
    {
        Panel btn = new Panel
        {
            Size = new Size(46, 37),
            Margin = Padding.Empty,
            Cursor = Cursors.Hand,
            BackColor = Color.Transparent
        };
        bool hover = false;
        btn.MouseEnter += (_, _) => { hover = true; btn.Invalidate(); };
        btn.MouseLeave += (_, _) => { hover = false; btn.Invalidate(); };
        btn.Click += onClick;
        btn.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            if (hover)
            {
                using SolidBrush bg = new SolidBrush(ehFechar ? Color.FromArgb(185, 48, 62) : Theme.PurpleBlue);
                g.FillRectangle(bg, 0, 0, btn.Width, btn.Height);
            }

            Color fg = hover ? Color.White : Theme.TextSecondary;
            using Pen pen = new Pen(fg, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            int cx = btn.Width / 2;
            int cy = btn.Height / 2;

            if (tipo == 0) // Minimizar
            {
                g.DrawLine(pen, cx - 5, cy, cx + 5, cy);
            }
            else if (tipo == 1) // Maximizar
            {
                g.SmoothingMode = SmoothingMode.None;
                g.DrawRectangle(pen, cx - 5, cy - 5, 9, 9);
            }
            else // Fechar
            {
                g.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy + 5);
                g.DrawLine(pen, cx + 5, cy - 5, cx - 5, cy + 5);
            }
        };
        return btn;
    }

    private Panel CriarPainelHero()
    {
        Panel hero = new Panel
        {
            Dock = DockStyle.Top,
            Height = 84,
            BackColor = Theme.DeepestNavy,
            Padding = new Padding(24, 14, 24, 12)
        };

        // Emblema predial enquadrado em badge arredondado + divisória vertical alinhada ao centro (58px úteis)
        RoundedPanel emblema = new RoundedPanel
        {
            Size = new Size(50, 50),
            Location = new Point(24, 17),
            BorderRadius = 13,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue
        };
        emblema.Paint += (_, e) =>
            VectorIcons.Draw(e.Graphics, IconType.Building, new Rectangle(10, 10, 30, 30), Theme.Lavender, 1.9f, Theme.DeepBlue);

        hero.Paint += (_, e) =>
        {
            using Pen sep = new Pen(Theme.PurpleBlue, 1f);
            e.Graphics.DrawLine(sep, 90, 21, 90, 63);
        };

        Label lblTitulo = new Label
        {
            Text = $"Condomínio {condominio.Nome}",
            Font = Theme.FontHeroTitle,
            ForeColor = Theme.TextPrimary,
            AutoSize = true,
            Location = new Point(106, 15),
            BackColor = Color.Transparent
        };

        lblSubtituloHero.Text = "Gestão simples e eficiente";
        lblSubtituloHero.Font = Theme.FontHeroSubtitle;
        lblSubtituloHero.ForeColor = Theme.Lavender;
        lblSubtituloHero.AutoSize = true;
        lblSubtituloHero.Location = new Point(108, 45);
        lblSubtituloHero.BackColor = Color.Transparent;

        // Bloco direito: Indicador de conexão + Botão de resumo do condomínio perfeitamente alinhados (Y central = 42)
        FlowLayoutPanel direita = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 10, 0, 0),
            Margin = Padding.Empty,
            BackColor = Color.Transparent
        };

        RoundedPanel badgeConectado = new RoundedPanel
        {
            Size = new Size(126, 36),
            Margin = new Padding(0, 0, 10, 0),
            BorderRadius = 18,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue
        };
        badgeConectado.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using SolidBrush halo = new SolidBrush(Color.FromArgb(45, Theme.StatusOnline));
            using SolidBrush dot = new SolidBrush(Theme.StatusOnline);
            g.FillEllipse(halo, 13, 10, 15, 15);
            g.FillEllipse(dot, 16, 13, 9, 9);

            TextRenderer.DrawText(g, "Conectado", Theme.FontButton,
                new Rectangle(32, 0, 86, 36), Theme.TextPrimary,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
        };

        Panel btnResumo = new Panel
        {
            Size = new Size(56, 36),
            Margin = Padding.Empty,
            Cursor = Cursors.Hand,
            BackColor = Color.Transparent
        };
        bool hoverResumo = false;
        btnResumo.MouseEnter += (_, _) => { hoverResumo = true; btnResumo.Invalidate(); };
        btnResumo.MouseLeave += (_, _) => { hoverResumo = false; btnResumo.Invalidate(); };
        ToolTip tip = new ToolTip();
        tip.SetToolTip(btnResumo, "Informações gerais do condomínio");
        btnResumo.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF pillRect = new RectangleF(0.5f, 0.5f, btnResumo.Width - 2f, btnResumo.Height - 2f);
            using GraphicsPath pillPath = RoundedPanel.CriarCaminhoArredondadoF(pillRect, 18f);
            using SolidBrush bgBrush = new SolidBrush(hoverResumo ? Theme.SubtleHover : Theme.DeepBlue);
            using Pen borderPen = new Pen(hoverResumo ? Theme.Lavender : Theme.PurpleBlue, 1f);
            g.FillPath(bgBrush, pillPath);
            g.DrawPath(borderPen, pillPath);

            // Recorta o avatar circularmente para evitar ombros ultrapassando o contorno
            using GraphicsPath avatarClip = new GraphicsPath();
            avatarClip.AddEllipse(6, 5, 25, 25);
            Region oldClip = g.Clip;
            g.SetClip(avatarClip, CombineMode.Intersect);
            using SolidBrush avatarBg = new SolidBrush(Theme.PurpleBlue);
            g.FillEllipse(avatarBg, 6, 5, 25, 25);
            VectorIcons.Draw(g, IconType.UserAvatar, new Rectangle(8, 8, 21, 21), Theme.TextPrimary, 1.6f, Theme.PurpleBlue);
            g.Clip = oldClip;

            using Pen chevPen = new Pen(Theme.Lavender, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(chevPen, new[] { new Point(38, 16), new Point(42, 20), new Point(46, 16) });
        };
        btnResumo.Click += (_, _) => ExibirResumoCondominio();

        direita.Controls.Add(badgeConectado);
        direita.Controls.Add(btnResumo);

        hero.Controls.Add(direita);
        hero.Controls.Add(emblema);
        hero.Controls.Add(lblTitulo);
        hero.Controls.Add(lblSubtituloHero);
        return hero;
    }

    private Panel CriarBarraNavegacao()
    {
        Panel wrapper = new Panel
        {
            Dock = DockStyle.Top,
            Height = 56,
            Padding = new Padding(24, 0, 24, 6),
            BackColor = Theme.DeepestNavy
        };

        // Altura útil = 50px, Raio externo = 25px, Padding = 4px -> Abas internas com altura 42px e Raio 21px
        RoundedPanel containerPilula = new RoundedPanel
        {
            Dock = DockStyle.Fill,
            BorderRadius = 25,
            FillColor = Theme.DeepBlue,
            BorderColor = Theme.PurpleBlue,
            Padding = new Padding(4)
        };

        TableLayoutPanel gradeAbas = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty
        };
        gradeAbas.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        for (int i = 0; i < 4; i++)
            gradeAbas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        tabBtnUnidades.Click += (_, _) => SelecionarAba(0);
        tabBtnFinanceiro.Click += (_, _) => SelecionarAba(1);
        tabBtnReservas.Click += (_, _) => SelecionarAba(2);
        tabBtnOcorrencias.Click += (_, _) => SelecionarAba(3);

        gradeAbas.Controls.Add(tabBtnUnidades, 0, 0);
        gradeAbas.Controls.Add(tabBtnFinanceiro, 1, 0);
        gradeAbas.Controls.Add(tabBtnReservas, 2, 0);
        gradeAbas.Controls.Add(tabBtnOcorrencias, 3, 0);

        containerPilula.Controls.Add(gradeAbas);
        wrapper.Controls.Add(containerPilula);
        return wrapper;
    }

    public void SelecionarAba(int indice)
    {
        tabBtnUnidades.IsActive = indice == 0;
        tabBtnFinanceiro.IsActive = indice == 1;
        tabBtnReservas.IsActive = indice == 2;
        tabBtnOcorrencias.IsActive = indice == 3;

        // Separadores sutis apenas entre abas inativas adjacentes
        tabBtnUnidades.ShowRightDivider = indice != 0 && indice != 1;
        tabBtnFinanceiro.ShowRightDivider = indice != 1 && indice != 2;
        tabBtnReservas.ShowRightDivider = indice != 2 && indice != 3;
        tabBtnOcorrencias.ShowRightDivider = false;

        abaUnidades.Visible = indice == 0;
        abaFinanceiro.Visible = indice == 1;
        abaReservas.Visible = indice == 2;
        abaOcorrencias.Visible = indice == 3;

        if (indice == 0) abaUnidades.AtualizarDados();
        else if (indice == 1) abaFinanceiro.AtualizarDados();
        else if (indice == 2) abaReservas.AtualizarDados();
        else if (indice == 3) abaOcorrencias.AtualizarDados();

        AtualizarSubtituloResumo();
    }

    private void NotificarAlteracaoGlobal()
    {
        AtualizarSubtituloResumo();
    }

    private void AtualizarSubtituloResumo()
    {
        int unidades = condominio.Unidades.Count;
        int moradores = condominio.Unidades.Sum(u => u.Moradores.Count);
        int inadimplentes = condominio.ListarInadimplentes().Count;

        if (unidades == 0)
        {
            lblSubtituloHero.Text = "Gestão simples e eficiente";
        }
        else
        {
            lblSubtituloHero.Text = $"Gestão simples e eficiente   •   {unidades} unidade(s)   •   {moradores} morador(es)   •   {inadimplentes} inadimplente(s)";
        }
    }

    public void ExibirResumoCondominio()
    {
        int totalMoradores = condominio.Unidades.Sum(u => u.Moradores.Count);
        decimal totalEmAberto = condominio.Unidades.Sum(u => u.TotalEmAberto());
        int totalReservasAtivas = condominio.AreasComuns.Sum(a => a.ListarProximasReservas().Count);
        int ocorrenciasPendentes = condominio.Ocorrencias.Count(o => o.Situacao != SituacaoOcorrencia.Resolvida);

        DialogoSistema.MostrarDetalhes(this,
            $"Condomínio {condominio.Nome}",
            "Painel de informações consolidadas do condomínio",
            IconType.Building,
            new (string, string)[]
            {
                ("Unidades cadastradas", condominio.Unidades.Count.ToString()),
                ("Total de moradores", totalMoradores.ToString()),
                ("Unidades inadimplentes", condominio.ListarInadimplentes().Count.ToString()),
                ("Total financeiro em aberto", $"R$ {totalEmAberto:F2}"),
                ("Áreas comuns cadastradas", condominio.AreasComuns.Count.ToString()),
                ("Próximas reservas agendadas", totalReservasAtivas.ToString()),
                ("Ocorrências pendentes", ocorrenciasPendentes.ToString())
            });
    }

    private void AlternarMaximizar()
    {
        if (WindowState == FormWindowState.Normal)
        {
            MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
            WindowState = FormWindowState.Maximized;
        }
        else
        {
            WindowState = FormWindowState.Normal;
        }
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84;
        const int HTLEFT = 10, HTRIGHT = 11, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14, HTBOTTOM = 15, HTBOTTOMLEFT = 16, HTBOTTOMRIGHT = 17;

        base.WndProc(ref m);

        if (m.Msg == WM_NCHITTEST && WindowState == FormWindowState.Normal)
        {
            Point pos = PointToClient(Cursor.Position);
            int grip = 6;

            if (pos.X <= grip && pos.Y <= grip) m.Result = (IntPtr)HTTOPLEFT;
            else if (pos.X >= Width - grip && pos.Y <= grip) m.Result = (IntPtr)HTTOPRIGHT;
            else if (pos.X <= grip && pos.Y >= Height - grip) m.Result = (IntPtr)HTBOTTOMLEFT;
            else if (pos.X >= Width - grip && pos.Y >= Height - grip) m.Result = (IntPtr)HTBOTTOMRIGHT;
            else if (pos.X <= grip) m.Result = (IntPtr)HTLEFT;
            else if (pos.X >= Width - grip) m.Result = (IntPtr)HTRIGHT;
            else if (pos.Y <= grip) m.Result = (IntPtr)HTTOP;
            else if (pos.Y >= Height - grip) m.Result = (IntPtr)HTBOTTOM;
        }
    }
}
