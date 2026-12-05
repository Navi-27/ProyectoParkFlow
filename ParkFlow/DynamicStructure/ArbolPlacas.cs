using ParkFlow.models;

namespace ParkFlow.DynamicStructure
{
    internal class ArbolPlacas
    {
        private NodoArbol? _raiz;

        public void Insertar(Vehiculo v)
        {
            if (_raiz == null)
            {
                _raiz = new NodoArbol(v);
                return;
            }

            NodoArbol actual = _raiz;
            while (true)
            {
                if (string.CompareOrdinal(v.Id, actual.Vehiculo.Id) < 0)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new NodoArbol(v);
                        return;
                    }
                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new NodoArbol(v);
                        return;
                    }
                    actual = actual.Derecho;
                }
            }
        }

        public Vehiculo? Buscar(string placa)
        {
            NodoArbol? actual = _raiz;
            while (actual != null)
            {
                int c = string.CompareOrdinal(placa, actual.Vehiculo.Id);
                if (c == 0) return actual.Vehiculo;
                actual = c < 0 ? actual.Izquierdo : actual.Derecho;
            }
            return null;
        }
    }
}
