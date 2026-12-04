using ParkFlow.Contracts;

namespace ParkFlow.models
{
    internal class AristaRuta : IEntity<int>
    {
        public int Id { get; set; }
        public int NodoOrigen { get; set; }
        public int NodoDestino { get; set; }

        public double Distancia { get; set; }
        public bool Bidireccional { get; set; }

        private AristaRuta()
        {
            Id = 0;
            NodoOrigen = 0;
            NodoDestino = 0;
            Distancia = 0;
            Bidireccional = true;
        }

        public static AristaRuta Create()
        {
            return new AristaRuta();
        }
    }
}
