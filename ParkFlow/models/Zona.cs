using ParkFlow.Contracts;
using ParkFlow.Logica;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkFlow.models
{
    internal class Zona : IEntity<int>
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public double Ancho { get; set; }
        public double Largo { get; set; }

        public List<Punto> Vertices { get; set; }

        private Zona()
        {
            Id = 0;
            Nombre = string.Empty;
            Ancho = 0;
            Largo = 0;
            Vertices = new List<Punto>();
        }

        public static Zona Create()
        {
            return new Zona();
        }

        public double Area
        {
            get { return Geometria.AreaRectangulo(Ancho, Largo); }
        }

        public bool TieneVertices
        {
            get { return Vertices.Count >= 3; }
        }

        public double AreaReal
        {
            get { return TieneVertices ? Geometria.AreaPoligono(Vertices) : Area; }
        }

        public int CapacidadEstimada
        {
            get { return Geometria.Capacidad(AreaReal); }
        }
    }
}
