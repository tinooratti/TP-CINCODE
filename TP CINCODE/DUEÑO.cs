using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_CINCODE
{
    class Dueno : Ejecutivo
    {
        public override void ModificarPrecioBase(int ID)
        {
            Console.WriteLine("Precio Base ACTUAL: $" + Program.basePropiedades[ID].precioBase);
            double precioNuevo = Validadora.PedirDoubleConMsje("Ingrese el NUEVO Precio Base (Presione 0 para volver atras):");

            if (precioNuevo == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            Program.basePropiedades[ID].precioBase = precioNuevo;

            Console.WriteLine("Cambiaste el Precio Base a: $" + Program.basePropiedades[ID].precioBase);
        }
            
        public void BajaPropiedad()
        {
            Console.WriteLine("\n- BAJA PROPIEDAD -" +
                              "\n");

            int opcionAlta = Validadora.PedirIntEntreConMsje("¿Desea dar de baja propiedad? - Presiona '1' para continuar || Presiona '0' para volver atras.", 0, 1);
            if (opcionAlta == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            //Mostrar propiedades disponibles
            bool hayDisponibles = MostrarDisponibles();

            if (hayDisponibles == false)
            {
                Console.WriteLine("No hay propiedades disponibles para dar de Baja" +
                                  "\nPresiona cualquier tecla para volver...");
                return;
            }

            //Seleccionar ID a Eliminar           
            int ID_Baja;
            ID_Baja = SeleccionarIDDisponible("# Selecciona el ID de la propiedad a ELIMINAR (0 para Cancelar y volver)");

            if (ID_Baja == 0)
            {
                Console.WriteLine("Volviendo... Presiona cualquier tecla");
                return;
            }

            for (int j = 1; j < Program.contadorID; j++)
            {
                if (Program.basePropiedades[j].ID == ID_Baja && Program.basePropiedades[j].disponible == true && Program.basePropiedades[j].baja == false)
                {
                    Console.WriteLine("------------------------------------------------");
                    int confirmar = Validadora.PedirIntEntreConMsje("¿Desea confirmar la BAJA de la propiedad?" +
                                                                    "\n1 = SI, confirmar baja." +
                                                                    "\n0 = NO, cancelar y volver.", 0, 1);
                   
                    if (confirmar == 0)
                    {
                        Console.WriteLine("Baja cancelada. Presione cualquier tecla.");
                        return;
                    }
                    else
                    {
                        Program.basePropiedades[j].disponible = false;
                        Program.basePropiedades[j].baja = true;

                        Console.WriteLine("------------------------------------------------");
                        Console.WriteLine("Propiedad dada de BAJA correctamente" +
                                          "\nPresione cualquier tecla.");
                        break;
                    }                       
                }
            }
        }
    }
}
