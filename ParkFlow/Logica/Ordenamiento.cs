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

    }
}
