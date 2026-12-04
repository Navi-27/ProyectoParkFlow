using ParkFlow.models;

namespace ParkFlow.Logica
{
    internal class ParametrosDistribucion
    {
        public double AnchoTerreno { get; set; } = 30;
        public double LargoTerreno { get; set; } = 40;
        public double AnchoPlaza { get; set; } = 2.5;
        public double LargoPlaza { get; set; } = 5;
        public double AnchoPasillo { get; set; } = 6;
        public double PorcentajeVisitantes { get; set; } = 20;
        public int PlazasPorMovilidad { get; set; } = 25;
    }

    internal readonly struct Rectangulo
    {
        public double X1 { get; }
        public double Y1 { get; }
        public double X2 { get; }
        public double Y2 { get; }

        public Rectangulo(double x1, double y1, double x2, double y2)
        {
            X1 = Math.Min(x1, x2);
            Y1 = Math.Min(y1, y2);
            X2 = Math.Max(x1, x2);
            Y2 = Math.Max(y1, y2);
        }

        public double Ancho => X2 - X1;
        public double Alto => Y2 - Y1;
        public Punto Centro => new Punto((X1 + X2) / 2, (Y1 + Y2) / 2);
    }

    internal class PlazaGenerada
    {
        public int IdTemporal { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Tipo { get; set; } = "RESIDENTE";
        public Rectangulo Area { get; set; }
        public double Distancia { get; set; }
        public Punto Centro => Area.Centro;
    }

    internal class Distribucion
    {
        public ParametrosDistribucion Parametros { get; }
        public string Orientacion { get; }
        public List<PlazaGenerada> Plazas { get; } = new List<PlazaGenerada>();
        public List<Rectangulo> Pasillos { get; } = new List<Rectangulo>();
        public List<NodoRuta> Nodos { get; } = new List<NodoRuta>();
        public List<AristaRuta> Aristas { get; } = new List<AristaRuta>();
        public Punto Entrada { get; set; }
        public int PlazasOtraOrientacion { get; set; }

        public Distribucion(ParametrosDistribucion parametros, string orientacion)
        {
            Parametros = parametros;
            Orientacion = orientacion;
        }

        public int Total => Plazas.Count;
        public int Residentes => Plazas.Count(p => p.Tipo == "RESIDENTE");
        public int Visitantes => Plazas.Count(p => p.Tipo == "VISITANTE");
        public int Movilidad => Plazas.Count(p => p.Tipo == "MOVILIDAD_REDUCIDA");

        public double AreaTerreno => Geometria.AreaRectangulo(Parametros.AnchoTerreno, Parametros.LargoTerreno);
        public double AreaPlazas => Total * Parametros.AnchoPlaza * Parametros.LargoPlaza;
        public double Aprovechamiento => AreaTerreno == 0 ? 0 : AreaPlazas * 100 / AreaTerreno;

        public int EstimacionPorArea =>
            Geometria.Capacidad(AreaTerreno, Geometria.PorcentajeUtil, Parametros.AnchoPlaza * Parametros.LargoPlaza);
    }

    internal static class GeneradorDistribucion
    {
        public const string Horizontal = "HORIZONTAL";
        public const string Vertical = "VERTICAL";
        private const double Tolerancia = 1e-9;

        public static Distribucion Generar(ParametrosDistribucion p)
        {
            int horizontal = ContarPlazas(p, Horizontal);
            int vertical = ContarPlazas(p, Vertical);

            Distribucion d = Generar(p, vertical > horizontal ? Vertical : Horizontal);
            d.PlazasOtraOrientacion = vertical > horizontal ? horizontal : vertical;
            return d;
        }

        public static int ContarPlazas(ParametrosDistribucion p, string orientacion)
        {
            (double ancho, double largo) = MedidasLocales(p, orientacion);
            int porFila = PlazasPorFila(p, ancho);
            return porFila * FilasQueCaben(p, largo).Count;
        }

        public static Distribucion Generar(ParametrosDistribucion p, string orientacion)
        {
            Distribucion d = new Distribucion(p, orientacion);
            (double ancho, double largo) = MedidasLocales(p, orientacion);
            int porFila = PlazasPorFila(p, ancho);
            List<(double Desde, double Hasta, int Pasillo)> filas = FilasQueCaben(p, largo);
            List<double> pasillos = CentrosDePasillos(p, largo);

            double c = p.AnchoPasillo;
            bool vertical = orientacion == Vertical;

            Punto Global(double u, double v) => vertical ? new Punto(v, u) : new Punto(u, v);
            Rectangulo RectGlobal(double u1, double v1, double u2, double v2) =>
                vertical ? new Rectangulo(v1, u1, v2, u2) : new Rectangulo(u1, v1, u2, v2);

            if (porFila == 0 || filas.Count == 0) return d;

            d.Pasillos.Add(RectGlobal(0, 0, c, largo));
            foreach (double centro in pasillos)
            {
                d.Pasillos.Add(RectGlobal(c, centro - c / 2, ancho, centro + c / 2));
            }

            int idNodo = 1;
            NodoRuta Nodo(string nombre, string tipo, Punto punto, int? idPlaza = null)
            {
                NodoRuta n = NodoRuta.Create();
                n.Id = idNodo++;
                n.Nombre = nombre;
                n.Tipo = tipo;
                n.CoordX = Math.Round(punto.X, 3);
                n.CoordY = Math.Round(punto.Y, 3);
                n.IdParqueo = idPlaza;
                d.Nodos.Add(n);
                return n;
            }

            void Unir(NodoRuta a, NodoRuta b)
            {
                AristaRuta arista = AristaRuta.Create();
                arista.Id = d.Aristas.Count + 1;
                arista.NodoOrigen = a.Id;
                arista.NodoDestino = b.Id;
                arista.Distancia = Math.Round(Geometria.Distancia(a.Posicion, b.Posicion), 2);
                arista.Bidireccional = true;
                d.Aristas.Add(arista);
            }

            d.Entrada = Global(c / 2, 0);
            NodoRuta entrada = Nodo("ENTRADA", "ENTRADA", d.Entrada);

            List<NodoRuta[]> puntosPasillo = new List<NodoRuta[]>();
            NodoRuta anterior = entrada;
            for (int j = 0; j < pasillos.Count; j++)
            {
                NodoRuta cruce = Nodo($"PASILLO LATERAL #{j + 1}", "CRUCE", Global(c / 2, pasillos[j]));
                Unir(anterior, cruce);
                anterior = cruce;

                NodoRuta[] puntos = new NodoRuta[porFila];
                NodoRuta previo = cruce;
                for (int i = 0; i < porFila; i++)
                {
                    double u = c + p.AnchoPlaza * i + p.AnchoPlaza / 2;
                    puntos[i] = Nodo($"PASILLO {j + 1} #{i + 1:00}", "CRUCE", Global(u, pasillos[j]));
                    Unir(previo, puntos[i]);
                    previo = puntos[i];
                }
                puntosPasillo.Add(puntos);
            }

            int idPlaza = 1;
            for (int f = 0; f < filas.Count; f++)
            {
                string letra = LetraFila(f);
                for (int i = 0; i < porFila; i++)
                {
                    double u1 = c + p.AnchoPlaza * i;
                    PlazaGenerada plaza = new PlazaGenerada
                    {
                        IdTemporal = idPlaza++,
                        Codigo = $"{letra}-{i + 1:00}",
                        Area = RectGlobal(u1, filas[f].Desde, u1 + p.AnchoPlaza, filas[f].Hasta)
                    };
                    d.Plazas.Add(plaza);

                    NodoRuta nodoPlaza = Nodo(plaza.Codigo, "PLAZA", plaza.Centro, plaza.IdTemporal);
                    Unir(puntosPasillo[filas[f].Pasillo][i], nodoPlaza);
                }
            }

            AsignarTipos(d, entrada);
            return d;
        }

        private static void AsignarTipos(Distribucion d, NodoRuta entrada)
        {
            Grafo grafo = new Grafo();
            foreach (NodoRuta n in d.Nodos) grafo.AgregarNodo(n.Id);
            foreach (AristaRuta a in d.Aristas)
            {
                NodoRuta o = d.Nodos[a.NodoOrigen - 1];
                NodoRuta t = d.Nodos[a.NodoDestino - 1];
                grafo.AgregarArista(o.Id, t.Id, Geometria.Distancia(o.Posicion, t.Posicion), a.Bidireccional);
            }

            ResultadoDijkstra rutas = Dijkstra.Calcular(grafo, entrada.Id);
            foreach (NodoRuta n in d.Nodos.Where(n => n.IdParqueo.HasValue))
            {
                d.Plazas[n.IdParqueo!.Value - 1].Distancia = rutas.DistanciaA(n.Id);
            }

            int total = d.Plazas.Count;
            int movilidad = d.Parametros.PlazasPorMovilidad <= 0 ? 0
                : (int)Math.Ceiling(total / (double)d.Parametros.PlazasPorMovilidad);
            int visitantes = (int)Math.Round(total * d.Parametros.PorcentajeVisitantes / 100, MidpointRounding.AwayFromZero);
            movilidad = Math.Min(movilidad, total);
            visitantes = Math.Min(visitantes, total - movilidad);

            List<PlazaGenerada> porCercania = d.Plazas
                .OrderBy(x => x.Distancia)
                .ThenBy(x => x.Codigo, StringComparer.Ordinal)
                .ToList();

            for (int i = 0; i < porCercania.Count; i++)
            {
                porCercania[i].Tipo = i < movilidad ? "MOVILIDAD_REDUCIDA"
                                    : i < movilidad + visitantes ? "VISITANTE"
                                    : "RESIDENTE";
            }
        }

        private static (double Ancho, double Largo) MedidasLocales(ParametrosDistribucion p, string orientacion)
        {
            return orientacion == Vertical
                ? (p.LargoTerreno, p.AnchoTerreno)
                : (p.AnchoTerreno, p.LargoTerreno);
        }

        private static int PlazasPorFila(ParametrosDistribucion p, double ancho)
        {
            if (p.AnchoPlaza <= 0) return 0;
            double disponible = ancho - p.AnchoPasillo;
            return disponible <= 0 ? 0 : (int)Math.Floor(disponible / p.AnchoPlaza + Tolerancia);
        }

        private static List<(double Desde, double Hasta, int Pasillo)> FilasQueCaben(ParametrosDistribucion p, double largo)
        {
            List<(double, double, int)> filas = new List<(double, double, int)>();
            double plaza = p.LargoPlaza;
            double c = p.AnchoPasillo;
            if (plaza <= 0 || c <= 0) return filas;

            double bloque = 2 * plaza + c;
            int bloques = (int)Math.Floor(largo / bloque + Tolerancia);
            for (int k = 0; k < bloques; k++)
            {
                double y0 = k * bloque;
                filas.Add((y0, y0 + plaza, k));
                filas.Add((y0 + plaza + c, y0 + bloque, k));
            }

            double sobrante = largo - bloques * bloque;
            if (sobrante + Tolerancia >= c + plaza)
            {
                double y0 = bloques * bloque;
                filas.Add((y0 + c, y0 + c + plaza, bloques));
            }
            return filas;
        }

        private static List<double> CentrosDePasillos(ParametrosDistribucion p, double largo)
        {
            List<double> centros = new List<double>();
            List<(double Desde, double Hasta, int Pasillo)> filas = FilasQueCaben(p, largo);
            double bloque = 2 * p.LargoPlaza + p.AnchoPasillo;

            foreach (int k in filas.Select(f => f.Pasillo).Distinct())
            {
                double y0 = k * bloque;
                bool esBloqueCompleto = filas.Count(f => f.Pasillo == k) == 2;
                centros.Add(esBloqueCompleto ? y0 + p.LargoPlaza + p.AnchoPasillo / 2 : y0 + p.AnchoPasillo / 2);
            }
            return centros;
        }

        private static string LetraFila(int indice)
        {
            string letra = string.Empty;
            indice++;
            while (indice > 0)
            {
                indice--;
                letra = (char)('A' + indice % 26) + letra;
                indice /= 26;
            }
            return letra;
        }
    }
}
