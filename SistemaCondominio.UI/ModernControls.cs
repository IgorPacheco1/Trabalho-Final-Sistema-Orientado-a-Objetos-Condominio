using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

public enum ButtonVariant
{
    Primary,    // Destaque principal: Fundo #8686AC (Lavanda), texto #0F0E47
    Secondary,  // Ação secundária: Fundo #505081 com borda sutil #6C6C9A, texto #FFFFFF
    Outline     // Neutro/Cancelar: Fundo #16154C com borda #505081, texto #B6B6D4
}

// Botão moderno com geometria sub-pixel, ícone único centralizado e 5 estados padronizados.
public class ModernButton : Control
{
    private bool isHovered;
    private bool isPressed;
    private ButtonVariant variant = ButtonVariant.Primary;
    private IconType icon = IconType.None;
    private int borderRadius = Theme.RadiusButton;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ButtonVariant Variant
    {
        get => variant;
        set { variant = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public IconType Icon
    {
        get => icon;
        set { icon = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => borderRadius;
        set { borderRadius = Math.Max(4, value); Invalidate(); }
    }

    public ModernButton()
    {
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        Size = new Size(140, Theme.ControlHeight);
        Font = Theme.FontButton;
        TabStop = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnMouseEnter(EventArgs e) { isHovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { isHovered = false; isPressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left && Enabled) { Focus(); isPressed = true; Invalidate(); }
        base.OnMouseDown(e);
    }
    protected override void OnMouseUp(MouseEventArgs e) { isPressed = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (Enabled && (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space))
        {
            isPressed = true;
            Invalidate();
            OnClick(EventArgs.Empty);
            e.Handled = true;
        }
        base.OnKeyDown(e);
    }
    protected override void OnKeyUp(KeyEventArgs e) { isPressed = false; Invalidate(); base.OnKeyUp(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 2 || Height <= 2) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        float radius = Math.Min(borderRadius, Math.Min(rect.Width, rect.Height) / 2f);

        Color fill;
        Color fg;
        Color border;

        if (!Enabled)
        {
            fill = Theme.DisabledFill;
            fg = Theme.DisabledText;
            border = Theme.DisabledBorder;
        }
        else
        {
            switch (variant)
            {
                case ButtonVariant.Primary:
                    fill = isPressed ? Theme.LavenderPressed : isHovered ? Theme.LavenderHover : Theme.Lavender;
                    fg = Theme.TextOnLavender;
                    border = isHovered ? Color.FromArgb(182, 182, 214) : Color.Empty;
                    break;
                case ButtonVariant.Secondary:
                    fill = isPressed ? Theme.PurplePressed : isHovered ? Theme.PurpleHover : Theme.PurpleBlue;
                    fg = Color.White;
                    border = isHovered ? Theme.Lavender : Theme.SecondaryBorder;
                    break;
                default:
                    fill = isPressed ? Theme.DeepestNavy : isHovered ? Theme.SubtleHover : Theme.InputSurface;
                    fg = isHovered ? Color.White : Theme.TextSecondary;
                    border = isHovered ? Theme.Lavender : Theme.PurpleBlue;
                    break;
            }
        }

        using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(rect, radius);
        using SolidBrush brush = new SolidBrush(fill);
        g.FillPath(brush, path);

        if (border != Color.Empty)
        {
            using Pen borderPen = new Pen(border, 1f);
            g.DrawPath(borderPen, path);
        }

        if (Focused && ShowFocusCues && Enabled)
        {
            RectangleF focusRect = new RectangleF(2.5f, 2.5f, Width - 6f, Height - 6f);
            using GraphicsPath focusPath = RoundedPanel.CriarCaminhoArredondadoF(focusRect, Math.Max(2f, radius - 2f));
            using Pen focusPen = new Pen(variant == ButtonVariant.Primary ? Theme.DeepestNavy : Theme.Lavender, 1.2f);
            g.DrawPath(focusPen, focusPath);
        }

        // Remove eventual '+' redundante no início do texto se IconType.Plus já estiver definido
        string cleanText = Text ?? string.Empty;
        if (icon == IconType.Plus && cleanText.StartsWith("+"))
            cleanText = cleanText.TrimStart('+', ' ');

        Size textSize = string.IsNullOrEmpty(cleanText)
            ? Size.Empty
            : TextRenderer.MeasureText(g, cleanText, Font, Size.Empty, TextFormatFlags.NoPadding);

        int iconSize = icon != IconType.None ? 15 : 0;
        int gap = (icon != IconType.None && !string.IsNullOrEmpty(cleanText)) ? 7 : 0;
        int totalWidth = iconSize + gap + textSize.Width;
        int startX = Math.Max(8, (Width - totalWidth) / 2);

        if (icon != IconType.None)
        {
            Rectangle iconRect = new Rectangle(startX, (Height - iconSize) / 2, iconSize, iconSize);
            VectorIcons.Draw(g, icon, iconRect, fg, 1.85f, fill);
            startX += iconSize + gap;
        }

        if (!string.IsNullOrEmpty(cleanText))
        {
            Rectangle textRect = new Rectangle(startX, 0, Width - startX - 6, Height);
            TextRenderer.DrawText(g, cleanText, Font, textRect, fg,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
        }
    }
}

// Botão de navegação em pílula com raio concêntrico ao container (R_externo 25 - Padding 4 = R_interno 21).
public class PillTabButton : Control
{
    private bool isHovered;
    private bool isActive;
    private IconType icon = IconType.None;
    private bool showRightDivider;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsActive
    {
        get => isActive;
        set { isActive = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public IconType Icon
    {
        get => icon;
        set { icon = value; Invalidate(); }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool ShowRightDivider
    {
        get => showRightDivider;
        set { showRightDivider = value; Invalidate(); }
    }

    public PillTabButton()
    {
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        Font = Theme.FontTab;
        Dock = DockStyle.Fill;
        Margin = new Padding(2, 0, 2, 0);
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { isHovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { isHovered = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 2 || Height <= 2) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        float radius = Math.Min(21f, rect.Height / 2f);

        Color bgCutout = Theme.DeepBlue;

        if (isActive || isHovered)
        {
            Color fill = isActive ? Theme.Lavender : Theme.SubtleHover;
            bgCutout = fill;
            using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(rect, radius);
            using SolidBrush brush = new SolidBrush(fill);
            g.FillPath(brush, path);

            if (!isActive && isHovered)
            {
                using Pen hoverBorder = new Pen(Theme.PurpleBlue, 1f);
                g.DrawPath(hoverBorder, path);
            }
        }
        else if (showRightDivider)
        {
            using Pen sep = new Pen(Theme.BorderSubtle, 1f);
            g.DrawLine(sep, Width - 1, 10, Width - 1, Height - 10);
        }

        Color fgText = isActive ? Theme.TextOnLavender : Theme.TextPrimary;
        Color fgIcon = isActive ? Theme.TextOnLavender : Theme.Lavender;

        Size textSize = TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding);
        int iconSize = 17;
        int gap = 8;
        int totalW = iconSize + gap + textSize.Width;
        int startX = Math.Max(12, (Width - totalW) / 2);

        VectorIcons.Draw(g, icon, new Rectangle(startX, (Height - iconSize) / 2, iconSize, iconSize), fgIcon, 1.85f, bgCutout);

        Rectangle textRect = new Rectangle(startX + iconSize + gap, 0, Width - (startX + iconSize + gap) - 6, Height);
        TextRenderer.DrawText(g, Text, Font, textRect, fgText,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
    }
}

// Campo de texto arredondado com placeholder customizado legível (#8686AC), hover, foco e altura padronizada (36px).
public class ModernTextBox : RoundedPanel
{
    private readonly TextBox innerTextBox = new TextBox();
    private readonly Label lblPlaceholder = new Label();
    private IconType leadingIcon = IconType.None;
    private string placeholderText = string.Empty;
    private bool isHovered;

    public event EventHandler? TextValueChanged;
    public event EventHandler? EnterPressed;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string PlaceholderText
    {
        get => placeholderText;
        set
        {
            placeholderText = value ?? string.Empty;
            lblPlaceholder.Text = placeholderText;
            AtualizarEstadoPlaceholder();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [System.Diagnostics.CodeAnalysis.AllowNull]
    public override string Text
    {
        get => innerTextBox.Text;
        set
        {
            innerTextBox.Text = value ?? string.Empty;
            AtualizarEstadoPlaceholder();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MaxLength
    {
        get => innerTextBox.MaxLength;
        set => innerTextBox.MaxLength = value;
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Multiline
    {
        get => innerTextBox.Multiline;
        set
        {
            innerTextBox.Multiline = value;
            lblPlaceholder.TextAlign = value ? ContentAlignment.TopLeft : ContentAlignment.MiddleLeft;
            ReposicionarInterno();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public IconType LeadingIcon
    {
        get => leadingIcon;
        set
        {
            leadingIcon = value;
            ReposicionarInterno();
            Invalidate();
        }
    }

    public ModernTextBox()
    {
        Size = new Size(180, Theme.ControlHeight);
        BorderRadius = Theme.RadiusControl;
        FillColor = Theme.InputSurface;
        BorderColor = Theme.PurpleBlue;
        Cursor = Cursors.IBeam;

        innerTextBox.BorderStyle = BorderStyle.None;
        innerTextBox.BackColor = Theme.InputSurface;
        innerTextBox.ForeColor = Theme.TextPrimary;
        innerTextBox.Font = Theme.FontInput;

        lblPlaceholder.AutoSize = false;
        lblPlaceholder.BackColor = Theme.InputSurface;
        lblPlaceholder.ForeColor = Theme.TextMuted;
        lblPlaceholder.Font = Theme.FontInput;
        lblPlaceholder.TextAlign = ContentAlignment.MiddleLeft;
        lblPlaceholder.Cursor = Cursors.IBeam;
        lblPlaceholder.Click += (_, _) => innerTextBox.Focus();

        innerTextBox.GotFocus += (_, _) => { AtualizarCoresEstado(); AtualizarEstadoPlaceholder(); };
        innerTextBox.LostFocus += (_, _) => { AtualizarCoresEstado(); AtualizarEstadoPlaceholder(); };
        innerTextBox.TextChanged += (_, e) =>
        {
            AtualizarEstadoPlaceholder();
            TextValueChanged?.Invoke(this, e);
        };
        innerTextBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter && !innerTextBox.Multiline)
            {
                e.SuppressKeyPress = true;
                EnterPressed?.Invoke(this, EventArgs.Empty);
            }
        };

        void OnEnterHover(object? s, EventArgs e) { isHovered = true; AtualizarCoresEstado(); }
        void OnLeaveHover(object? s, EventArgs e) { isHovered = false; AtualizarCoresEstado(); }

        MouseEnter += OnEnterHover;
        MouseLeave += OnLeaveHover;
        innerTextBox.MouseEnter += OnEnterHover;
        innerTextBox.MouseLeave += OnLeaveHover;
        lblPlaceholder.MouseEnter += OnEnterHover;
        lblPlaceholder.MouseLeave += OnLeaveHover;

        Click += (_, _) => innerTextBox.Focus();

        Controls.Add(lblPlaceholder);
        Controls.Add(innerTextBox);
        lblPlaceholder.BringToFront();

        ReposicionarInterno();
        AtualizarEstadoPlaceholder();
    }

    public void Clear()
    {
        innerTextBox.Clear();
        AtualizarEstadoPlaceholder();
    }

    public void FocusInput() => innerTextBox.Focus();

    private void AtualizarCoresEstado()
    {
        if (!Enabled)
        {
            FillColor = Theme.DisabledFill;
            BorderColor = Theme.DisabledBorder;
            BorderSize = 1f;
        }
        else if (innerTextBox.Focused)
        {
            FillColor = Theme.InputSurface;
            BorderColor = Theme.Lavender;
            BorderSize = 1.4f;
        }
        else if (isHovered)
        {
            FillColor = Theme.InputHoverSurface;
            BorderColor = Theme.SecondaryBorder;
            BorderSize = 1f;
        }
        else
        {
            FillColor = Theme.InputSurface;
            BorderColor = Theme.PurpleBlue;
            BorderSize = 1f;
        }

        innerTextBox.BackColor = FillColor;
        lblPlaceholder.BackColor = FillColor;
    }

    private void AtualizarEstadoPlaceholder()
    {
        lblPlaceholder.Visible = !innerTextBox.Focused &&
                                 string.IsNullOrEmpty(innerTextBox.Text) &&
                                 !string.IsNullOrEmpty(placeholderText);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        ReposicionarInterno();
    }

    private void ReposicionarInterno()
    {
        int leftPad = leadingIcon != IconType.None ? 34 : 12;
        int innerW = Math.Max(16, Width - leftPad - 10);

        if (innerTextBox.Multiline)
        {
            int innerH = Math.Max(16, Height - 16);
            innerTextBox.Location = new Point(leftPad, 8);
            innerTextBox.Size = new Size(innerW, innerH);
            lblPlaceholder.Location = new Point(leftPad - 2, 8);
            lblPlaceholder.Size = new Size(innerW, innerH);
        }
        else
        {
            int th = innerTextBox.PreferredHeight;
            int y = Math.Max(3, (Height - th) / 2);
            innerTextBox.Location = new Point(leftPad, y);
            innerTextBox.Width = innerW;

            lblPlaceholder.Location = new Point(leftPad - 2, 3);
            lblPlaceholder.Size = new Size(innerW, Math.Max(16, Height - 6));
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (leadingIcon != IconType.None)
        {
            Rectangle iconRect = new Rectangle(11, (Height - 15) / 2, 15, 15);
            VectorIcons.Draw(e.Graphics, leadingIcon, iconRect, Theme.Lavender, 1.8f, FillColor);
        }
    }
}

// Seletor dropdown customizado em Dark Mode com altura e raio idênticos ao ModernTextBox (36px, raio 10px).
public class ModernComboBox : Control
{
    private readonly List<string> items = new List<string>();
    private int selectedIndex = -1;
    private bool isHovered;
    private IconType leadingIcon = IconType.None;
    private readonly ContextMenuStrip menu = new ContextMenuStrip();

    public event EventHandler? SelectedIndexChanged;

    public IReadOnlyList<string> Items => items;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            if (value >= -1 && value < items.Count && selectedIndex != value)
            {
                selectedIndex = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public string SelectedItem => selectedIndex >= 0 && selectedIndex < items.Count ? items[selectedIndex] : "";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public IconType LeadingIcon
    {
        get => leadingIcon;
        set { leadingIcon = value; Invalidate(); }
    }

    public ModernComboBox()
    {
        DoubleBuffered = true;
        Size = new Size(180, Theme.ControlHeight);
        Cursor = Cursors.Hand;
        Font = Theme.FontInput;
        TabStop = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;

        menu.Renderer = new DarkMenuRenderer();
        menu.BackColor = Theme.DeepBlue;
        menu.ForeColor = Theme.TextPrimary;
        menu.Font = Theme.FontInput;
        menu.ShowImageMargin = false;
        menu.Padding = new Padding(2);
    }

    public void SetItems(IEnumerable<string> novosItens, int indiceInicial = 0)
    {
        items.Clear();
        items.AddRange(novosItens);
        selectedIndex = items.Count == 0 ? -1 : Math.Clamp(indiceInicial, 0, items.Count - 1);
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { isHovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { isHovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!Enabled) return;
        Focus();
        AbrirMenu();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!Enabled) return;
        if (e.KeyCode == Keys.Down && selectedIndex < items.Count - 1) { SelectedIndex++; e.Handled = true; }
        else if (e.KeyCode == Keys.Up && selectedIndex > 0) { SelectedIndex--; e.Handled = true; }
        else if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space) { AbrirMenu(); e.Handled = true; }
        base.OnKeyDown(e);
    }

    private void AbrirMenu()
    {
        if (items.Count == 0) return;
        menu.Items.Clear();
        int itemWidth = Math.Max(140, Width - 4);
        for (int i = 0; i < items.Count; i++)
        {
            int idx = i;
            ToolStripMenuItem item = new ToolStripMenuItem(items[i])
            {
                AutoSize = false,
                Size = new Size(itemWidth, 32),
                ForeColor = idx == selectedIndex ? Theme.Lavender : Theme.TextPrimary,
                Font = idx == selectedIndex ? Theme.FontButton : Theme.FontInput,
                Padding = new Padding(8, 0, 8, 0)
            };
            item.Click += (_, _) => SelectedIndex = idx;
            menu.Items.Add(item);
        }
        menu.Show(this, new Point(0, Height + 2));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width <= 2 || Height <= 2) return;

        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color fill = !Enabled ? Theme.DisabledFill : isHovered ? Theme.InputHoverSurface : Theme.InputSurface;
        Color borderCol = !Enabled ? Theme.DisabledBorder : Focused ? Theme.Lavender : isHovered ? Theme.SecondaryBorder : Theme.PurpleBlue;
        float stroke = Focused ? 1.4f : 1f;

        RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
        using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(rect, Theme.RadiusControl);
        using SolidBrush brush = new SolidBrush(fill);
        g.FillPath(brush, path);

        using Pen pen = new Pen(borderCol, stroke);
        g.DrawPath(pen, path);

        int textX = 12;
        if (leadingIcon != IconType.None)
        {
            VectorIcons.Draw(g, leadingIcon, new Rectangle(11, (Height - 15) / 2, 15, 15), Theme.Lavender, 1.8f, fill);
            textX = 33;
        }

        Rectangle textRect = new Rectangle(textX, 0, Math.Max(10, Width - textX - 28), Height);
        TextRenderer.DrawText(g, SelectedItem, Font, textRect, Enabled ? Theme.TextPrimary : Theme.DisabledText,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

        using Pen chevPen = new Pen(Theme.Lavender, 1.75f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        int cx = Width - 16;
        int cy = Height / 2;
        g.DrawLines(chevPen, new[]
        {
            new Point(cx - 4, cy - 2),
            new Point(cx, cy + 2),
            new Point(cx + 4, cy - 2)
        });
    }

    private sealed class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable()) { }
    }

    private sealed class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Theme.DeepBlue;
        public override Color MenuBorder => Theme.PurpleBlue;
        public override Color MenuItemBorder => Theme.SecondaryBorder;
        public override Color MenuItemSelected => Theme.PurpleBlue;
        public override Color ImageMarginGradientBegin => Theme.DeepBlue;
        public override Color ImageMarginGradientMiddle => Theme.DeepBlue;
        public override Color ImageMarginGradientEnd => Theme.DeepBlue;
    }
}

// CheckBox customizado em Dark Mode para formulários (elimina caixa quadrada branca nativa do Windows).
public class ModernCheckBox : Control
{
    private bool isChecked;
    private bool isHovered;

    public event EventHandler? CheckedChanged;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Checked
    {
        get => isChecked;
        set
        {
            if (isChecked != value)
            {
                isChecked = value;
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    public ModernCheckBox()
    {
        DoubleBuffered = true;
        Cursor = Cursors.Hand;
        Font = Theme.FontInput;
        Size = new Size(210, Theme.ControlHeight);
        TabStop = true;
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.Selectable |
                 ControlStyles.SupportsTransparentBackColor, true);
        BackColor = Color.Transparent;
    }

    protected override void OnMouseEnter(EventArgs e) { isHovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { isHovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (Enabled) { Focus(); Checked = !Checked; }
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (Enabled && e.KeyCode == Keys.Space) { Checked = !Checked; e.Handled = true; }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        int boxSize = 18;
        int boxY = (Height - boxSize) / 2;
        RectangleF boxRect = new RectangleF(0.5f, boxY + 0.5f, boxSize, boxSize);

        Color fill = isChecked ? Theme.Lavender : isHovered ? Theme.InputHoverSurface : Theme.InputSurface;
        Color border = Focused || isChecked ? Theme.Lavender : isHovered ? Theme.SecondaryBorder : Theme.PurpleBlue;

        using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(boxRect, 5f);
        using SolidBrush brush = new SolidBrush(fill);
        using Pen pen = new Pen(border, 1.2f);
        g.FillPath(brush, path);
        g.DrawPath(pen, path);

        if (isChecked)
        {
            VectorIcons.Draw(g, IconType.Check, new Rectangle(3, boxY + 3, 13, 13), Theme.TextOnLavender, 2.0f, fill);
        }

        Rectangle textRect = new Rectangle(boxSize + 9, 0, Math.Max(10, Width - boxSize - 10), Height);
        TextRenderer.DrawText(g, Text, Font, textRect, Theme.TextPrimary,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
}

// Painel centralizado de Estado Vazio (Empty State) com ilustração vetorial em Lavanda (#8686AC).
public class EmptyStatePanel : Panel
{
    private readonly Label lblTitulo = new Label();
    private readonly Label lblInstrucao = new Label();
    private IconType illustration = IconType.BuildingEmpty;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public IconType Illustration
    {
        get => illustration;
        set { illustration = value; Invalidate(); }
    }

    public EmptyStatePanel(IconType icone, string titulo, string instrucao)
    {
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        BackColor = Theme.TableSurface;
        illustration = icone;

        TableLayoutPanel centro = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        centro.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        centro.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        centro.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        Panel box = new Panel { Size = new Size(340, 146), Anchor = AnchorStyles.None, BackColor = Color.Transparent };

        Panel canvasIcone = new Panel { Size = new Size(72, 68), Location = new Point(134, 0), BackColor = Color.Transparent };
        canvasIcone.Paint += (_, e) =>
            VectorIcons.Draw(e.Graphics, illustration, new Rectangle(4, 2, 64, 62), Theme.Lavender, 2.1f, Theme.TableSurface);

        lblTitulo.Text = titulo;
        lblTitulo.Font = Theme.FontEmptyTitle;
        lblTitulo.ForeColor = Theme.TextPrimary;
        lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
        lblTitulo.Size = new Size(340, 24);
        lblTitulo.Location = new Point(0, 74);

        lblInstrucao.Text = instrucao;
        lblInstrucao.Font = Theme.FontEmptySubtitle;
        lblInstrucao.ForeColor = Theme.Lavender;
        lblInstrucao.TextAlign = ContentAlignment.MiddleCenter;
        lblInstrucao.Size = new Size(340, 38);
        lblInstrucao.Location = new Point(0, 100);

        box.Controls.AddRange(new Control[] { canvasIcone, lblTitulo, lblInstrucao });
        centro.Controls.Add(box, 0, 1);
        Controls.Add(centro);
    }

    public void AtualizarMensagem(string titulo, string instrucao)
    {
        lblTitulo.Text = titulo;
        lblInstrucao.Text = instrucao;
    }
}
