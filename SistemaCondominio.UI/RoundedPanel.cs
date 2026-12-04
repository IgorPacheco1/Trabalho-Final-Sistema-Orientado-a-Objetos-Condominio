using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

// Painel customizado com cantos arredondados sub-pixel suaves (RectangleF) e espessura uniforme de 1px.
public class RoundedPanel : Panel
{
    private int borderRadius = Theme.RadiusCard;
    private float borderSize = 1f;
    private Color borderColor = Theme.PurpleBlue;
    private Color fillColor = Theme.DeepBlue;

    [Category("Aparência")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int BorderRadius
    {
        get => borderRadius;
        set { borderRadius = Math.Max(0, value); Invalidate(); }
    }

    [Category("Aparência")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public float BorderSize
    {
        get => borderSize;
        set { borderSize = Math.Max(0f, value); Invalidate(); }
    }

    [Category("Aparência")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color BorderColor
    {
        get => borderColor;
        set { borderColor = value; Invalidate(); }
    }

    [Category("Aparência")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color FillColor
    {
        get => fillColor;
        set { fillColor = value; Invalidate(); }
    }

    public RoundedPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width > 2 && Height > 2)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float offset = borderSize > 0f ? borderSize / 2f : 0f;
            RectangleF rect = new RectangleF(offset, offset, Width - 1f - borderSize + offset, Height - 1f - borderSize + offset);
            if (rect.Width > 0f && rect.Height > 0f)
            {
                float radius = Math.Min(borderRadius, Math.Min(rect.Width, rect.Height) / 2f);

                using GraphicsPath path = CriarCaminhoArredondadoF(rect, radius);
                using SolidBrush brush = new SolidBrush(fillColor);
                g.FillPath(brush, path);

                if (borderSize > 0f && borderColor.A > 0)
                {
                    using Pen pen = new Pen(borderColor, borderSize);
                    g.DrawPath(pen, path);
                }
            }
        }

        // Dispara os assinantes do evento Paint APÓS desenhar o fundo e a borda,
        // garantindo que ícones e badges desenhados sobre o painel fiquem visíveis.
        base.OnPaint(e);
    }

    public static GraphicsPath CriarCaminhoArredondadoF(RectangleF rect, float radius)
    {
        GraphicsPath path = new GraphicsPath();
        if (radius <= 0.5f)
        {
            path.AddRectangle(rect);
            return path;
        }

        float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
        path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath CriarCaminhoArredondado(Rectangle rect, int radius) =>
        CriarCaminhoArredondadoF(new RectangleF(rect.X, rect.Y, rect.Width, rect.Height), radius);
}

// Container especializado para tabelas e Empty States: desenha faixa superior de cabeçalho (#272757)
// e corpo (#121148) recortados suavemente com AntiAlias, sem serrilhado de Region nem vazamento nos cantos.
public class TableContainerPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int HeaderBandHeight { get; set; } = 42;

    public TableContainerPanel()
    {
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        Padding = new Padding(4, 2, 4, 4);
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width > 2 && Height > 2)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 2f, Height - 2f);
            float radius = Math.Min(Theme.RadiusTable, Math.Min(rect.Width, rect.Height) / 2f);

            using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(rect, radius);
            using SolidBrush bodyBrush = new SolidBrush(Theme.TableSurface);
            g.FillPath(bodyBrush, path);

            Region prevClip = g.Clip;
            g.SetClip(path, CombineMode.Intersect);
            using (SolidBrush headerBrush = new SolidBrush(Theme.DeepBlue))
            {
                g.FillRectangle(headerBrush, 0, 0, Width, HeaderBandHeight);
            }
            using (Pen sepPen = new Pen(Theme.PurpleBlue, 1f))
            {
                g.DrawLine(sepPen, 0, HeaderBandHeight - 1, Width, HeaderBandHeight - 1);
            }
            g.Clip = prevClip;

            using Pen borderPen = new Pen(Theme.PurpleBlue, 1f);
            g.DrawPath(borderPen, path);
        }

        base.OnPaint(e);
    }
}
