using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SistemaCondominio.UI;

public enum IconType
{
    None,
    Building,
    Home,
    Users,
    UserPlus,
    UserAvatar,
    Coin,
    Calendar,
    Warning,
    Search,
    Plus,
    Check,
    Eye,
    Refresh,
    BuildingEmpty,
    UsersEmpty,
    CoinEmpty,
    CalendarEmpty,
    WarningEmpty
}

// Renderizador vetorial GDI+ com proporções, espessura de traço e recorte padronizados.
public static class VectorIcons
{
    public static void Draw(Graphics g, IconType icon, Rectangle bounds, Color color, float strokeWidth = 1.8f, Color? cutoutColor = null)
    {
        if (icon == IconType.None || bounds.Width <= 2 || bounds.Height <= 2)
            return;

        SmoothingMode prevSmooth = g.SmoothingMode;
        PixelOffsetMode prevOffset = g.PixelOffsetMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        Color cut = cutoutColor ?? (color == Theme.TextOnLavender ? Theme.Lavender : Theme.DeepBlue);

        using Pen pen = new Pen(color, strokeWidth)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round
        };
        using SolidBrush brush = new SolidBrush(color);
        using SolidBrush cutBrush = new SolidBrush(cut);

        float x = bounds.X;
        float y = bounds.Y;
        float w = bounds.Width;
        float h = bounds.Height;
        float cx = x + w / 2f;
        float cy = y + h / 2f;

        switch (icon)
        {
            case IconType.Building:
                {
                    // Duas torres sem sobreposição de transparência (evita faixa escura na junção)
                    RectangleF leftTower = new RectangleF(x + w * 0.12f, y + h * 0.34f, w * 0.28f, h * 0.54f);
                    RectangleF mainTower = new RectangleF(x + w * 0.43f, y + h * 0.14f, w * 0.45f, h * 0.74f);

                    using SolidBrush secBrush = new SolidBrush(Color.FromArgb(190, color));
                    g.FillRectangle(secBrush, leftTower);
                    g.FillRectangle(brush, mainTower);

                    // Janelas vazadas usando a cor exata da superfície de fundo
                    float winW = Math.Max(1.6f, w * 0.085f);
                    float winH = Math.Max(1.6f, h * 0.085f);
                    for (int row = 0; row < 3; row++)
                    {
                        float wy = y + h * (0.24f + row * 0.155f);
                        g.FillRectangle(cutBrush, x + w * 0.52f, wy, winW, winH);
                        g.FillRectangle(cutBrush, x + w * 0.69f, wy, winW, winH);
                        if (row > 0)
                            g.FillRectangle(cutBrush, x + w * 0.215f, wy + h * 0.11f, winW, winH);
                    }
                    g.FillRectangle(cutBrush, x + w * 0.60f, y + h * 0.71f, w * 0.11f, h * 0.17f);
                    break;
                }

            case IconType.Home:
                {
                    PointF[] house =
                    {
                        new PointF(cx, y + h * 0.16f),
                        new PointF(x + w * 0.14f, y + h * 0.48f),
                        new PointF(x + w * 0.24f, y + h * 0.48f),
                        new PointF(x + w * 0.24f, y + h * 0.84f),
                        new PointF(x + w * 0.76f, y + h * 0.84f),
                        new PointF(x + w * 0.76f, y + h * 0.48f),
                        new PointF(x + w * 0.86f, y + h * 0.48f)
                    };
                    g.FillPolygon(brush, house);
                    g.FillRectangle(cutBrush, cx - w * 0.09f, y + h * 0.57f, w * 0.18f, h * 0.27f);
                    break;
                }

            case IconType.Users:
                {
                    using SolidBrush sideBrush = new SolidBrush(Color.FromArgb(185, color));
                    g.FillEllipse(sideBrush, x + w * 0.10f, y + h * 0.28f, w * 0.21f, h * 0.21f);
                    g.FillPie(sideBrush, x + w * 0.04f, y + h * 0.54f, w * 0.33f, h * 0.42f, 180, 180);

                    g.FillEllipse(sideBrush, x + w * 0.69f, y + h * 0.28f, w * 0.21f, h * 0.21f);
                    g.FillPie(sideBrush, x + w * 0.63f, y + h * 0.54f, w * 0.33f, h * 0.42f, 180, 180);

                    g.FillEllipse(brush, cx - w * 0.15f, y + h * 0.19f, w * 0.30f, h * 0.30f);
                    g.FillPie(brush, cx - w * 0.28f, y + h * 0.51f, w * 0.56f, h * 0.48f, 180, 180);
                    break;
                }

            case IconType.UserPlus:
                {
                    g.DrawEllipse(pen, x + w * 0.15f, y + h * 0.17f, w * 0.33f, h * 0.33f);
                    g.DrawArc(pen, x + w * 0.06f, y + h * 0.55f, w * 0.51f, h * 0.42f, 185, 170);
                    float px = x + w * 0.77f;
                    float py = y + h * 0.44f;
                    g.DrawLine(pen, px - w * 0.13f, py, px + w * 0.13f, py);
                    g.DrawLine(pen, px, py - h * 0.13f, px, py + h * 0.13f);
                    break;
                }

            case IconType.UserAvatar:
                {
                    g.FillEllipse(brush, cx - w * 0.17f, y + h * 0.18f, w * 0.34f, h * 0.34f);
                    g.FillPie(brush, cx - w * 0.31f, y + h * 0.56f, w * 0.62f, h * 0.48f, 180, 180);
                    break;
                }

            case IconType.Coin:
                {
                    RectangleF circle = new RectangleF(x + w * 0.12f, y + h * 0.12f, w * 0.76f, h * 0.76f);
                    g.FillEllipse(brush, circle);

                    // Desenha o cifrão vetorialmente para centralização óptica exata em qualquer DPI
                    using Pen innerPen = new Pen(cut, Math.Max(1.5f, w * 0.095f))
                    {
                        StartCap = LineCap.Round,
                        EndCap = LineCap.Round,
                        LineJoin = LineJoin.Round
                    };
                    float sw = w * 0.14f;
                    float sh = h * 0.12f;
                    g.DrawLine(innerPen, cx, cy - h * 0.23f, cx, cy + h * 0.23f);
                    g.DrawBezier(innerPen,
                        new PointF(cx + sw * 0.85f, cy - sh * 1.15f),
                        new PointF(cx - sw * 1.4f, cy - sh * 1.6f),
                        new PointF(cx - sw * 1.3f, cy - sh * 0.05f),
                        new PointF(cx, cy));
                    g.DrawBezier(innerPen,
                        new PointF(cx, cy),
                        new PointF(cx + sw * 1.3f, cy + sh * 0.05f),
                        new PointF(cx + sw * 1.4f, cy + sh * 1.6f),
                        new PointF(cx - sw * 0.85f, cy + sh * 1.15f));
                    break;
                }

            case IconType.Calendar:
                {
                    RectangleF box = new RectangleF(x + w * 0.15f, y + h * 0.22f, w * 0.70f, h * 0.64f);
                    using GraphicsPath path = RoundedPanel.CriarCaminhoArredondadoF(box, Math.Max(2f, w * 0.12f));
                    g.FillPath(brush, path);
                    g.DrawLine(pen, x + w * 0.33f, y + h * 0.13f, x + w * 0.33f, y + h * 0.26f);
                    g.DrawLine(pen, x + w * 0.67f, y + h * 0.13f, x + w * 0.67f, y + h * 0.26f);
                    g.FillRectangle(cutBrush, x + w * 0.23f, y + h * 0.42f, w * 0.54f, h * 0.35f);
                    break;
                }

            case IconType.Warning:
                {
                    PointF[] tri =
                    {
                        new PointF(cx, y + h * 0.15f),
                        new PointF(x + w * 0.13f, y + h * 0.84f),
                        new PointF(x + w * 0.87f, y + h * 0.84f)
                    };
                    g.FillPolygon(brush, tri);
                    using Pen innerPen = new Pen(cut, Math.Max(1.6f, w * 0.095f)) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawLine(innerPen, cx, y + h * 0.39f, cx, y + h * 0.59f);
                    g.FillEllipse(cutBrush, cx - w * 0.055f, y + h * 0.68f, w * 0.11f, h * 0.11f);
                    break;
                }

            case IconType.Search:
                {
                    g.DrawEllipse(pen, x + w * 0.16f, y + h * 0.16f, w * 0.50f, h * 0.50f);
                    g.DrawLine(pen, x + w * 0.58f, y + h * 0.58f, x + w * 0.84f, y + h * 0.84f);
                    break;
                }

            case IconType.Plus:
                {
                    g.DrawLine(pen, cx, y + h * 0.20f, cx, y + h * 0.80f);
                    g.DrawLine(pen, x + w * 0.20f, cy, x + w * 0.80f, cy);
                    break;
                }

            case IconType.Check:
                {
                    g.DrawLines(pen, new[]
                    {
                        new PointF(x + w * 0.18f, cy + h * 0.02f),
                        new PointF(x + w * 0.41f, y + h * 0.74f),
                        new PointF(x + w * 0.82f, y + h * 0.26f)
                    });
                    break;
                }

            case IconType.Eye:
                {
                    g.DrawArc(pen, x + w * 0.12f, y + h * 0.26f, w * 0.76f, h * 0.52f, 200, 140);
                    g.DrawArc(pen, x + w * 0.12f, y + h * 0.22f, w * 0.76f, h * 0.52f, 20, 140);
                    g.FillEllipse(brush, cx - w * 0.12f, cy - h * 0.12f, w * 0.24f, h * 0.24f);
                    break;
                }

            case IconType.Refresh:
                {
                    g.DrawArc(pen, x + w * 0.18f, y + h * 0.18f, w * 0.64f, h * 0.64f, 30, 290);
                    g.DrawLines(pen, new[]
                    {
                        new PointF(x + w * 0.66f, y + h * 0.14f),
                        new PointF(x + w * 0.82f, y + h * 0.28f),
                        new PointF(x + w * 0.62f, y + h * 0.34f)
                    });
                    break;
                }

            case IconType.BuildingEmpty:
                {
                    using SolidBrush softBrush = new SolidBrush(Color.FromArgb(145, color));
                    using SolidBrush darkBrush = new SolidBrush(Theme.TableSurface);

                    PointF[] building =
                    {
                        new PointF(x + w * 0.34f, y + h * 0.20f),
                        new PointF(x + w * 0.68f, y + h * 0.08f),
                        new PointF(x + w * 0.68f, y + h * 0.86f),
                        new PointF(x + w * 0.34f, y + h * 0.86f)
                    };
                    g.FillPolygon(brush, building);

                    for (int r = 0; r < 3; r++)
                    {
                        float wy = y + h * (0.24f + r * 0.16f);
                        g.FillRectangle(darkBrush, x + w * 0.42f, wy, w * 0.08f, h * 0.10f);
                        g.FillRectangle(darkBrush, x + w * 0.54f, wy, w * 0.08f, h * 0.10f);
                    }
                    g.FillRectangle(darkBrush, x + w * 0.47f, y + h * 0.70f, w * 0.10f, h * 0.16f);

                    g.FillEllipse(softBrush, x + w * 0.14f, y + h * 0.56f, w * 0.16f, h * 0.20f);
                    g.DrawLine(pen, x + w * 0.22f, y + h * 0.74f, x + w * 0.22f, y + h * 0.86f);

                    g.FillEllipse(softBrush, x + w * 0.72f, y + h * 0.56f, w * 0.16f, h * 0.20f);
                    g.DrawLine(pen, x + w * 0.80f, y + h * 0.74f, x + w * 0.80f, y + h * 0.86f);
                    break;
                }

            case IconType.UsersEmpty:
                Draw(g, IconType.Users, bounds, color, 2.2f, Theme.TableSurface);
                break;

            case IconType.CoinEmpty:
                Draw(g, IconType.Coin, bounds, color, 2.2f, Theme.TableSurface);
                break;

            case IconType.CalendarEmpty:
                Draw(g, IconType.Calendar, bounds, color, 2.2f, Theme.TableSurface);
                break;

            case IconType.WarningEmpty:
                Draw(g, IconType.Warning, bounds, color, 2.2f, Theme.TableSurface);
                break;
        }

        g.SmoothingMode = prevSmooth;
        g.PixelOffsetMode = prevOffset;
    }
}
