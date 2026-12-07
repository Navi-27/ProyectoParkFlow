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
                    visitas.Sort(
                        (Registro r1, Registro r2) =>
                        {
                            return r1.FechaIngreso.CompareTo(r2.FechaIngreso);
                        }
                    );
                    break;
                case "Doc. visitante":
                    visitas.Sort(
                        (Registro r1, Registro r2) =>
                        {
                            return r1.PersonaVisitante.CompareTo(r2.PersonaVisitante);
                        }
                    );
                    break;
                case "Doc. residente":
                    visitas.Sort(
                        (Registro r1, Registro r2) =>
                        {
                            return r1.PersonaVisitada.CompareTo(r2.PersonaVisitada);
                        }
                    );
                    break;
            }
        }

        public static void OrdenarEstancias(Lista<Estancia> estancias, string campo)
        {
            switch (campo)
            {
                case "Más recientes":
                    estancias.Sort(
                        (Estancia e1, Estancia e2) =>
                        {
                            return e1.FechaLlegada.CompareTo(e2.FechaLlegada);
                        }
                    );
                    break;
                case "Placa":
                    estancias.Sort(
                        (Estancia e1, Estancia e2) =>
                        {
                            return e1.VehiculoPlaca.CompareTo(e2.VehiculoPlaca);
                        }
                    );
                    break;
                case "Más tiempo":
                    estancias.Sort(
                        (Estancia e1, Estancia e2) =>
                        {
                            return e1.TiempoOcupado.CompareTo(e2.TiempoOcupado);
                        }
                    );
                    break;
            }
        }
    }
}
