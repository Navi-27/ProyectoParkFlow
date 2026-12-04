using ParkFlow.Logica;
using System.Drawing.Drawing2D;

namespace ParkFlow.Tools
{
    internal class Transformacion
    {
        private readonly double _escala;
        private readonly double _origenX;
        private readonly double _origenY;
        private readonly double _maxY;
        private readonly double _minX;

        public Transformacion(Rectangle area, double minX, double minY, double maxX, double maxY, int margen, int arriba)
        {
            double anchoUtil = area.Width - 2 * margen;
            double altoUtil = area.Height - 2 * margen - arriba;
            double rangoX = Math.Max(maxX - minX, 1);
            double rangoY = Math.Max(maxY - minY, 1);

            _escala = Math.Max(0, Math.Min(anchoUtil / rangoX, altoUtil / rangoY));
            _origenX = area.X + margen + (anchoUtil - rangoX * _escala) / 2;
            _origenY = area.Y + arriba + margen + (altoUtil - rangoY * _escala) / 2;
            _minX = minX;
            _maxY = maxY;
        }

        public bool Valida => _escala > 0;

        public PointF APantalla(Punto p)
        {
            return new PointF((float)(_origenX + (p.X - _minX) * _escala), (float)(_origenY + (_maxY - p.Y) * _escala));
        }

        public RectangleF APantalla(Rectangulo r)
        {
            PointF arribaIzquierda = APantalla(new Punto(r.X1, r.Y2));
            return new RectangleF(arribaIzquierda.X, arribaIzquierda.Y, (float)(r.Ancho * _escala), (float)(r.Alto * _escala));
        }
    }

    internal static class DibujoParqueadero
    {
        public static readonly Color ColorResidente = Color.FromArgb(214, 226, 245);
        public static readonly Color ColorVisitante = Color.FromArgb(253, 230, 190);
        public static readonly Color ColorMovilidad = Color.FromArgb(40, 90, 170);
        public static readonly Color ColorPasillo = Color.FromArgb(236, 238, 241);

        public static Transformacion TransformacionDe(Rectangle area, Distribucion d, int margen = 36, int arriba = 34)
        {
            return new Transformacion(area, 0, 0, d.Parametros.AnchoTerreno, d.Parametros.LargoTerreno, margen, arriba);
        }

        public static void Dibujar(Graphics g, Rectangle area, Distribucion d, string? mensaje)
        {
            Transformacion t = TransformacionDe(area, d);
            if (!t.Valida) return;

            DibujarTerreno(g, t, d);

            using Font fuente = new Font("Segoe UI", 7.5F);
            using SolidBrush residente = new SolidBrush(ColorResidente);
            using SolidBrush visitante = new SolidBrush(ColorVisitante);
            using SolidBrush movilidad = new SolidBrush(ColorMovilidad);
            using StringFormat centrado = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            foreach (PlazaGenerada plaza in d.Plazas)
            {
                RectangleF r = t.APantalla(plaza.Area);
                Brush fondo = plaza.Tipo == "MOVILIDAD_REDUCIDA" ? movilidad
                            : plaza.Tipo == "VISITANTE" ? visitante
                            : residente;
                g.FillRectangle(fondo, r);
                g.DrawRectangle(Pens.Gray, r.X, r.Y, r.Width, r.Height);

                if (r.Width >= 22 && r.Height >= 12)
                {
                    g.DrawString(plaza.Codigo, fuente, plaza.Tipo == "MOVILIDAD_REDUCIDA" ? Brushes.White : Brushes.Black, r, centrado);
                }
            }

            DibujarLeyenda(g, area, fuente, new (Color, string)[]
            {
                (ColorResidente, "Residentes"),
                (ColorVisitante, "Visitantes"),
                (ColorMovilidad, "Movilidad reducida"),
                (ColorPasillo, "Pasillos")
            });

            if (!string.IsNullOrEmpty(mensaje))
            {
                g.DrawString(mensaje, fuente, Brushes.DimGray, area.X + 12, area.Bottom - 22);
            }
        }

        public static void DibujarTerreno(Graphics g, Transformacion t, Distribucion d)
        {
            RectangleF terreno = t.APantalla(new Rectangulo(0, 0, d.Parametros.AnchoTerreno, d.Parametros.LargoTerreno));

            using (SolidBrush pasto = new SolidBrush(Color.FromArgb(247, 248, 250)))
            {
                g.FillRectangle(pasto, terreno);
            }

            using (SolidBrush pasillo = new SolidBrush(ColorPasillo))
            {
                foreach (Rectangulo p in d.Pasillos)
                {
                    g.FillRectangle(pasillo, t.APantalla(p));
                }
            }

            using (Pen borde = new Pen(Color.FromArgb(120, 125, 135), 2) { DashStyle = DashStyle.Dash })
            {
                g.DrawRectangle(borde, terreno.X, terreno.Y, terreno.Width, terreno.Height);
            }

            using Font fuente = new Font("Segoe UI", 8F, FontStyle.Bold);
            string medidas = $"Terreno {d.Parametros.AnchoTerreno:0.##} m × {d.Parametros.LargoTerreno:0.##} m";
            g.DrawString(medidas, fuente, Brushes.DimGray, terreno.X, terreno.Y - 18);

            if (d.Total == 0) return;

            PointF entrada = t.APantalla(d.Entrada);
            using SolidBrush colorEntrada = new SolidBrush(Estilo.Principal);
            g.FillEllipse(colorEntrada, entrada.X - 7, entrada.Y - 7, 14, 14);
            g.DrawString("ENTRADA", fuente, colorEntrada, entrada.X + 9, entrada.Y + 2);
        }

        public static void DibujarLeyenda(Graphics g, Rectangle area, Font fuente, IEnumerable<(Color Color, string Texto)> items)
        {
            float x = area.X + 12;
            float y = area.Y + 10;

            foreach ((Color color, string texto) in items)
            {
                using SolidBrush brocha = new SolidBrush(color);
                g.FillRectangle(brocha, x, y, 14, 14);
                g.DrawRectangle(Pens.Gray, x, y, 14, 14);
                g.DrawString(texto, fuente, Brushes.Black, x + 19, y);
                x += 19 + g.MeasureString(texto, fuente).Width + 18;
            }
        }
    }
}
