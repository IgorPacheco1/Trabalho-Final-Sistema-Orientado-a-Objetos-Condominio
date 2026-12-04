using System.Drawing;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Sistema de Design centralizado com a paleta obrigatória:
// #0F0E47 (Azul quase preto), #272757 (Azul profundo), #505081 (Azul arroxeado), #8686AC (Lavanda)
public static class Theme
{
    // Paleta base obrigatória
    public static readonly Color DeepestNavy = Color.FromArgb(15, 14, 71);   // #0F0E47 - Fundo principal (Canvas)
    public static readonly Color DeepBlue = Color.FromArgb(39, 39, 87);      // #272757 - Cards, barra superior e containers
    public static readonly Color PurpleBlue = Color.FromArgb(80, 80, 129);   // #505081 - Bordas, badges e botões secundários
    public static readonly Color Lavender = Color.FromArgb(134, 134, 172);   // #8686AC - Destaque primário, abas ativas e ícones

    // Superfícies e estados derivados estritamente da paleta base
    public static readonly Color InputSurface = Color.FromArgb(22, 21, 76);       // Contraste nítido dentro dos cards #272757
    public static readonly Color InputHoverSurface = Color.FromArgb(28, 27, 82);  // Hover sutil nos campos
    public static readonly Color TableSurface = Color.FromArgb(18, 17, 72);       // Fundo interno das tabelas e empty states
    public static readonly Color TableRowAlt = Color.FromArgb(25, 24, 79);        // Linha alternada discreta
    public static readonly Color TableSelection = Color.FromArgb(64, 64, 114);    // Seleção de linha suave
    public static readonly Color BorderSubtle = Color.FromArgb(68, 68, 116);      // Divisórias internas suaves
    public static readonly Color SecondaryBorder = Color.FromArgb(108, 108, 154); // Contorno sutil para destacar botões secundários

    // Estados de interação (Normal / Hover / Pressionado / Desabilitado)
    public static readonly Color LavenderHover = Color.FromArgb(154, 154, 190);
    public static readonly Color LavenderPressed = Color.FromArgb(112, 112, 152);
    public static readonly Color PurpleHover = Color.FromArgb(96, 96, 146);
    public static readonly Color PurplePressed = Color.FromArgb(64, 64, 110);
    public static readonly Color SubtleHover = Color.FromArgb(52, 52, 102);
    public static readonly Color DisabledFill = Color.FromArgb(33, 33, 76);
    public static readonly Color DisabledBorder = Color.FromArgb(56, 56, 96);
    public static readonly Color DisabledText = Color.FromArgb(104, 104, 142);

    // Texto e contraste
    public static readonly Color TextPrimary = Color.FromArgb(246, 246, 252);
    public static readonly Color TextSecondary = Color.FromArgb(182, 182, 212);
    public static readonly Color TextMuted = Color.FromArgb(134, 134, 172);       // #8686AC para placeholders
    public static readonly Color TextOnLavender = Color.FromArgb(15, 14, 71);     // #0F0E47 sobre #8686AC

    // Indicadores semânticos sóbrios
    public static readonly Color StatusOnline = Color.FromArgb(74, 222, 128);
    public static readonly Color StatusWarning = Color.FromArgb(250, 204, 21);
    public static readonly Color StatusDanger = Color.FromArgb(248, 113, 113);

    // Raios padronizados do Design System
    public const int RadiusCard = 16;
    public const int RadiusTable = 12;
    public const int RadiusControl = 10;
    public const int RadiusButton = 11;
    public const int RadiusBadge = 11;

    // Alturas padronizadas
    public const int ControlHeight = 36;

    // Tipografia padronizada (Segoe UI)
    public static readonly Font FontWindowTitle = new Font("Segoe UI", 9.25F, FontStyle.Regular);
    public static readonly Font FontHeroTitle = new Font("Segoe UI", 15.5F, FontStyle.Bold);
    public static readonly Font FontHeroSubtitle = new Font("Segoe UI", 9.25F, FontStyle.Regular);
    public static readonly Font FontCardTitle = new Font("Segoe UI", 11.5F, FontStyle.Bold);
    public static readonly Font FontCardSubtitle = new Font("Segoe UI", 8.75F, FontStyle.Regular);
    public static readonly Font FontKpiValue = new Font("Segoe UI", 13.5F, FontStyle.Bold);
    public static readonly Font FontTab = new Font("Segoe UI", 9.25F, FontStyle.Bold);
    public static readonly Font FontButton = new Font("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font FontLabel = new Font("Segoe UI", 8.5F, FontStyle.Bold);
    public static readonly Font FontInput = new Font("Segoe UI", 9F, FontStyle.Regular);
    public static readonly Font FontGridHeader = new Font("Segoe UI", 8.75F, FontStyle.Bold);
    public static readonly Font FontGridCell = new Font("Segoe UI", 9F, FontStyle.Regular);
    public static readonly Font FontEmptyTitle = new Font("Segoe UI", 10.75F, FontStyle.Bold);
    public static readonly Font FontEmptySubtitle = new Font("Segoe UI", 8.75F, FontStyle.Regular);

    // Padroniza todos os DataGridViews, removendo pontilhado nativo de foco e unificando cabeçalho
    public static void EstilizarGrid(DataGridView grid)
    {
        grid.Dock = DockStyle.Fill;
        grid.Margin = Padding.Empty;
        grid.BackgroundColor = TableSurface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = BorderSubtle;
        grid.EnableHeadersVisualStyles = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 38;

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = DeepBlue,
            ForeColor = TextSecondary,
            SelectionBackColor = DeepBlue,
            SelectionForeColor = TextSecondary,
            Font = FontGridHeader,
            Padding = new Padding(10, 0, 6, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = TableSurface,
            ForeColor = TextPrimary,
            SelectionBackColor = TableSelection,
            SelectionForeColor = Color.White,
            Font = FontGridCell,
            Padding = new Padding(10, 0, 6, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = TableRowAlt,
            ForeColor = TextPrimary,
            SelectionBackColor = TableSelection,
            SelectionForeColor = Color.White,
            Font = FontGridCell,
            Padding = new Padding(12, 0, 10, 0)
        };

        // Remove retângulo pontilhado clássico do Win32 ao selecionar células
        grid.CellPainting += (_, e) =>
        {
            if (e.RowIndex >= 0 && (e.PaintParts & DataGridViewPaintParts.Focus) == DataGridViewPaintParts.Focus)
            {
                e.Paint(e.ClipBounds, e.PaintParts & ~DataGridViewPaintParts.Focus);
                e.Handled = true;
            }
        };

        // Linha divisória inferior nítida de 1px abaixo do cabeçalho (idêntica ao Empty State)
        grid.Paint += (_, e) =>
        {
            if (grid.ColumnHeadersVisible && grid.Width > 0)
            {
                using Pen sep = new Pen(PurpleBlue, 1f);
                e.Graphics.DrawLine(sep, 0, grid.ColumnHeadersHeight - 1, grid.Width, grid.ColumnHeadersHeight - 1);
            }
        };
    }
}
