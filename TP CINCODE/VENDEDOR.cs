using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_CINCODE
{
    class Vendedor
    {
        public virtual void Modificar_datos()
        {
            Console.WriteLine("\n- VENDER PROPIEDAD -" +
                              "\n");

            int opcion = Validadora.PedirIntEntreConMsje("¿Desea vender una propiedad? - Presiona '1' para continuar || Presiona '0' para volver atras.", 0, 1);
            if (opcion == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            //
            bool hayDisponibles = MostrarDisponibles();
            if (!hayDisponibles)
            {
                Console.WriteLine("No hay propiedades disponibles para vender" +
                                  "\nPresiona cualquier tecla para volver...");
                return;
            }

            //Seleccionar ID a VENDER            
            int ID_Venta;
            ID_Venta = SeleccionarIDDisponible("# Selecciona el ID de la propiedad a VENDER (0 para volver)");

            if (ID_Venta == 0)
            {
                Console.WriteLine("Volviendo... Presiona cualquier tecla");
                return;
            }

            bool precioValido = false;
            double veintePorcientoPB = Program.basePropiedades[ID_Venta].precioBase * 0.20;

            do   // DO - While para pedir precio final hasta que este dentro del rango valido del 20%
            {

                Program.basePropiedades[ID_Venta].precioFinal = Validadora.PedirDoubleConMsje("------------------------------------------------" +
                                                                               "\n#Ingrese el Precio Final de Venta (0 para salir). " +
                                                                               "\nPuede ser 20% mayor o menor que el Precio Base. " +
                                                                               "\n-> Precio BASE = " + Program.basePropiedades[ID_Venta].precioBase);

                if (Program.basePropiedades[ID_Venta].precioFinal == 0)
                {
                    Console.WriteLine("Cancelando venta... Presione cualquier tecla.");
                    return;
                }

                if (Program.basePropiedades[ID_Venta].precioFinal >= (Program.  basePropiedades[ID_Venta].precioBase - veintePorcientoPB) && Program.basePropiedades[ID_Venta].precioFinal <= (Program.basePropiedades[ID_Venta].precioBase + veintePorcientoPB))
                {
                    precioValido = true;
                }
                else
                {
                    Console.WriteLine();
                    Console.WriteLine("# Precio Final invalido." +
                                      "\n Debe estar entre: " + ("$" + (Program.basePropiedades[ID_Venta].precioBase - veintePorcientoPB) + " y $" + (Program.basePropiedades[ID_Venta].precioBase + veintePorcientoPB)));
                    Console.WriteLine("Intente nuevamente");
                }

            } while (precioValido == false);

            Console.WriteLine("------------------------------------------------");
            int confirmar = Validadora.PedirIntEntreConMsje("¿Desea confirmar la venta de la propiedad? ( 1 = SI, Confirmar venta | 0 = NO, Cancelar y salir).", 0, 1);

            if (confirmar == 0)
            {
                Console.WriteLine("Venta cancelada. Presione cualquier tecla.");
                return;
            }
            else
            {
                Program.basePropiedades[ID_Venta].disponible = false;  // La propiedad no esta mas disponible
                Program.basePropiedades[ID_Venta].vendida = true;      // La propiedad esta Vendida.

                Console.WriteLine("Propiedad VENDIDA correctamente" +
                                  "\nPresione cualquier tecla.");
            }
        }

        public bool MostrarDisponibles()
        {
            //Mostrar propiedades disponibles
            Console.WriteLine("# PROPIEDADES DISPONIBLES ");
            bool hayDisponibles = false;

            for (int i = 1; i < Program.contadorID; i++)
            {
                if (Program.basePropiedades[i].disponible == true && Program.basePropiedades[i].baja == false)
                {
                    hayDisponibles = true;
                    Console.WriteLine("- ID: " + Program.basePropiedades[i].ID + " || Tipo: " + Program.basePropiedades[i].tipoEst + " || Precio Base: " + Program.basePropiedades[i].precioBase);
                }
            }

            return hayDisponibles;
        }

        public int SeleccionarIDDisponible(string mensaje) //metodo para Seleccionar IDs disponibles
        {
            int ID_Seleccionado;

            do
            {
                bool Id_Encontrado = false;
                Console.WriteLine("------------------------------------------------");
                ID_Seleccionado = Validadora.PedirEnteroConMsje(mensaje);

                if (ID_Seleccionado == 0)
                {                   
                    return 0;
                }

                for (int j = 1; j < Program.contadorID; j++)
                {
                    if (Program.basePropiedades[j].ID == ID_Seleccionado && Program.basePropiedades[j].disponible == true && Program.basePropiedades[j].baja == false)
                    {
                        Id_Encontrado = true;
                        break;
                    }
                }

                if (Id_Encontrado == false)
                {
                    Console.WriteLine("No existe una propiedad disponible con ese ID." +
                                      "\nIntente nuevamente..." +
                                      "\n");

                    //Le vulevo a mostrar las prop. disponibles
                    Console.WriteLine();
                    MostrarDisponibles();
                }

                if (Id_Encontrado == true)
                {
                    return ID_Seleccionado;
                }
            } while (true);
        }
    }
}
