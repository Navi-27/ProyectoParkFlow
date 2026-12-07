using ParkFlow.Contracts;
using ParkFlow.Logica;

namespace ParkFlow.models
{
    internal class ConfiguracionParqueadero : IEntity<int>
    {
        public int Id { get; set; }
        public double AnchoTerreno { get; set; }
        public double LargoTerreno { get; set; }
        public double AnchoPlaza { get; set; }
        public double LargoPlaza { get; set; }
        public double AnchoPasillo { get; set; }
        public double PorcentajeVisitantes { get; set; }
        public int PlazasPorMovilidad { get; set; }
        public string Orientacion { get; set; }
        public int TotalPlazas { get; set; }
        public DateTime Fecha { get; set; }
        public bool Vigente { get; set; }

        private ConfiguracionParqueadero()
        {
            Id = 0;
            AnchoTerreno = 30;
            LargoTerreno = 40;
            AnchoPlaza = 2.5;
            LargoPlaza = 5;
            AnchoPasillo = 6;
            PorcentajeVisitantes = 20;
            PlazasPorMovilidad = 25;
            Orientacion = GeneradorDistribucion.Horizontal;
            Fecha = DateTime.Now;
            Vigente = true;
        }

        public static ConfiguracionParqueadero Create()
        {
            return new ConfiguracionParqueadero();
        }

        public static ConfiguracionParqueadero Desde(Distribucion d)
        {
            ParametrosDistribucion p = d.Parametros;
            return new ConfiguracionParqueadero
            {
                AnchoTerreno = p.AnchoTerreno,
                LargoTerreno = p.LargoTerreno,
                AnchoPlaza = p.AnchoPlaza,
                LargoPlaza = p.LargoPlaza,
                AnchoPasillo = p.AnchoPasillo,
                PorcentajeVisitantes = p.PorcentajeVisitantes,
                PlazasPorMovilidad = p.PlazasPorMovilidad,
                Orientacion = d.Orientacion,
                TotalPlazas = d.Total
            };
        }

        public ParametrosDistribucion Parametros()
        {
            return new ParametrosDistribucion
            {
                AnchoTerreno = AnchoTerreno,
                LargoTerreno = LargoTerreno,
                AnchoPlaza = AnchoPlaza,
                LargoPlaza = LargoPlaza,
                AnchoPasillo = AnchoPasillo,
                PorcentajeVisitantes = PorcentajeVisitantes,
                PlazasPorMovilidad = PlazasPorMovilidad
            };
        }

        public Distribucion Distribucion()
        {
            return GeneradorDistribucion.Generar(Parametros(), Orientacion);
        }
    }
}
