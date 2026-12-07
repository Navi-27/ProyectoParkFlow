using ParkFlow.models;

namespace ParkFlow.DynamicStructure
{
    internal class NodoArbol
    {
        public Vehiculo Vehiculo;
        public NodoArbol? Izquierdo;
        public NodoArbol ? Derecho;

        public NodoArbol(Vehiculo v)
        {
            Vehiculo = v;
        }
    }
}
