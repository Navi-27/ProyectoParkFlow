using ParkFlow.DynamicStructure;
using ParkFlow.models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ParkFlow.Logica
{
    internal class Ordenamiento
    {
        public static void Ordenar(Lista<Residente> residente, string campo)
        {
            switch (campo)
            {
                case "Nombre":
                    residente.Sort(
                        (Residente r1, Residente r2) =>
                        {
                            return r1.Nombre.CompareTo(r2.Nombre);
                        }
                    );
                    break;
                case "Apellido":
                    residente.Sort(
                        (Residente r1, Residente r2) =>
                        {
                            return r1.Apellido.CompareTo(r2.Apellido);
                        }

                    );
                    break;
                case "Documento":
                    residente.Sort(
                        (Residente r1 , Residente r2) =>
                        {
                            return r1.Id.CompareTo(r2.Id);
                        }

                    );
                    break;

            }
        }

        public static void OrdenarVisitas(Lista<Registro> visitas, string campo)
        {
            switch (campo)
            {
                case "Más recientes":
                    visitas.Sort((a, b) => b.FechaIngreso.CompareTo(a.FechaIngreso));
                    break;
                case "Doc. visitante":
                    visitas.Sort((a, b) => a.PersonaVisitante.CompareTo(b.PersonaVisitante));
                    break;
                case "Doc. residente":
                    visitas.Sort((a, b) => a.PersonaVisitada.CompareTo(b.PersonaVisitada));
                    break;
            }
        }

        public static void OrdenarEstancias(Lista<Estancia> estancias, string campo)
        {
            switch (campo)
            {
                case "Más recientes":
                    estancias.Sort((a, b) => b.FechaLlegada.CompareTo(a.FechaLlegada));
                    break;
                case "Placa":
                    estancias.Sort((a, b) => a.VehiculoPlaca.CompareTo(b.VehiculoPlaca));
                    break;
                case "Más tiempo":
                    estancias.Sort((a, b) => b.TiempoOcupado.CompareTo(a.TiempoOcupado));
                    break;
            }
        }
    }
}
