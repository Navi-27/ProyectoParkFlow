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
        public static readonly Color ColorPasillo = Color.FromArgb(236, 238, 241);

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
    }
}
