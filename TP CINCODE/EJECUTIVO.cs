using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_CINCODE
{
    class Ejecutivo : Vendedor
    {

        public override void Modificar_datos()
        {
            Console.WriteLine("\n- MODIFICAR DATOS DE PROPIEDAD -" +
                              "\n");


            int opcion = Validadora.PedirIntEntreConMsje("¿Desea modificar los datos de una propiedad? - Presiona '1' para continuar || Presiona '0' para volver atras.", 0, 1);
            if (opcion == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            //Mostrar Propiedades
            bool hayDisponibles = MostrarDisponibles();
            if (!hayDisponibles)
            {
                Console.WriteLine("No hay propiedades disponibles para Modificar" +
                                  "\nPresiona cualquier tecla para volver...");
                return;
            }

            //Seleccionar ID
            int ID_Elegido = SeleccionarIDDisponible("# Selecciona el ID de la propiedad a MODIFICAR (0 para volver)");

            if (ID_Elegido == 0)
            {
                Console.WriteLine("Volviendo... Presiona cualquier tecla");
                return;
            }

            //Modificar datos de la propiedad segun ID
            bool volverMenu = false;
            do
            {
                Console.WriteLine("------------------------------------------------");
                int opcionModificar = Validadora.PedirIntEntreConMsje("¿Que dato desea modificar? (Presiona 0 para volver atras):" +
                                                                      "\n1 - Tipo de establecimiento." +
                                                                      "\n2 - Ambientes." +
                                                                      "\n3 - Metros Cuadrados." +
                                                                      "\n4 - Precio Base", 0, 4);

                if (opcionModificar == 0)
                {
                    Console.WriteLine("Volviendo... Presiona cualquier tecla.");
                    break;
                }

                else if (opcionModificar == 1) //Modificar tipo
                {
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine("Tipo de establecimiento ACTUAL: " + Program.basePropiedades[ID_Elegido].tipoEst);
                    int opcionTipo = Validadora.PedirIntEntreConMsje("Seleccione el NUEVO tipo de establecimiento (Presiona 0 para volver atras):" +
                                                                      "\n1 - Casa." +
                                                                      "\n2 - Departamento." +
                                                                      "\n3 - PH." +
                                                                      "\n4 - Local", 0, 4);

                    if (opcionTipo == 0)
                    {
                        Console.WriteLine("Saliendo...");
                    }

                    else
                    {
                        if (opcionTipo == 1)
                        {
                            Program.basePropiedades[ID_Elegido].tipoEst = "Casa"; //reemplazo el Tipo
                        }
                        else if (opcionTipo == 2)
                        {
                            Program.basePropiedades[ID_Elegido].tipoEst = "Departamento";
                        }
                        else if (opcionTipo == 3)
                        {
                            Program.basePropiedades[ID_Elegido].tipoEst = "PH";
                        }
                        else
                        {
                            Program.basePropiedades[ID_Elegido].tipoEst = "Local";
                        }

                        Console.WriteLine("------------------------------------------------");
                        Console.WriteLine("Cambiaste el tipo de establecimiento a: " + Program.basePropiedades[ID_Elegido].tipoEst);
                    }
                }

                else if (opcionModificar == 2) // Modificar ambientes
                {
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine("Ambientes ACTUALES: " + Program.basePropiedades[ID_Elegido].ambientes);
                    int opcionAmb;

                    do
                    {
                        opcionAmb = Validadora.PedirEnteroConMsje("Seleccione la NUEVA CANTIDAD de ambientes (4 maximo || 0 para volver atras):");

                        if (opcionAmb == 0)
                        {
                            Console.WriteLine("Saliendo...");
                            break;
                        }
                        else if (opcionAmb > 4)
                        {
                            Console.WriteLine("Ambientes invalidos, no puede haber mas de 4 ambientes.");
                        }

                    } while (opcionAmb > 4);

                    if (opcionAmb != 0)
                    {
                        Program.basePropiedades[ID_Elegido].ambientes = opcionAmb; //Reemplazo la Cantidad de ambientes

                        Console.WriteLine("------------------------------------------------");
                        Console.WriteLine("Cambiaste la cantidad de ambientes a: " + Program.basePropiedades[ID_Elegido].ambientes);
                    }
                }

                else if (opcionModificar == 3)
                {
                    Console.WriteLine("------------------------------------------------");
                    Console.WriteLine("Metros Cuadrados ACTUALES: " + Program.basePropiedades[ID_Elegido].mts_cuadrados);
                    int opcionMts2 = Validadora.PedirEnteroConMsje("Ingrese la NUEVA CANTIDAD de Metros Cuadrados (Presiona 0 para volver atras): ");

                    if (opcionMts2 == 0)
                    {
                        Console.WriteLine("Saliendo...");
                    }
                    else
                    {
                        Program.basePropiedades[ID_Elegido].mts_cuadrados = opcionMts2;

                        Console.WriteLine("------------------------------------------------");
                        Console.WriteLine("Cambiaste la cantidad de Metros Cuadrados a: " + Program.basePropiedades[ID_Elegido].mts_cuadrados);
                    }
                }

                else if (opcionModificar == 4) 
                {
                    ModificarPrecioBase(ID_Elegido);
                }

                Console.WriteLine();
                Console.WriteLine("¿Desea modificar otro dato? (1 = Sí || 0 = No)");
                int continuar = Validadora.PedirNumeroEntre(0, 1);

                if (continuar == 0)
                {
                    Console.WriteLine("Volviendo... Presiona cualquier tecla.");
                    volverMenu = true;
                }

            } while (volverMenu == false);
        }

        // Hago el Metodo aparte para hacer override solo de esto.
        public virtual void ModificarPrecioBase(int ID)
        {           
            double precioNuevo;
            do
            {
                Console.WriteLine("------------------------------------------------");
                Console.WriteLine("Precio Base ACTUAL: $" + Program.basePropiedades[ID].precioBase);
                precioNuevo = Validadora.PedirDoubleConMsje("Ingrese el NUEVO Precio Base (Solo puede ser mayor al anterior) (Presiona 0 para volver atras):");

                if (precioNuevo == 0)
                {
                    Console.WriteLine("Saliendo...");
                    return;
                }

                if (precioNuevo < Program.basePropiedades[ID].precioBase)
                {
                    Console.WriteLine("El Ejecutivo no puede bajar el precio base.");
                    Console.WriteLine("Intente Nuevamente.");
                }
                
            } while (precioNuevo < Program.basePropiedades[ID].precioBase);

            Program.basePropiedades[ID].precioBase = precioNuevo;
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("Cambiaste el Precio Base a: $" + Program.basePropiedades[ID].precioBase);
        }

        public void AltaPropiedad()
        {                       
            Console.WriteLine("\n- ALTA PROPIEDAD -" +
                              "\n");

            int opcionAlta = Validadora.PedirIntEntreConMsje("¿Desea cargar una nueva propiedad? - Presiona '1' para continuar || Presiona '0' para volver atras.",0,1);
            if (opcionAlta == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            //Seleccionar el tipo de establecimiento
            Propiedad propiedad = new Propiedad();

            Console.WriteLine("------------------------------------------------");
            
            int opcionTipoEst = Validadora.PedirIntEntreConMsje("# Tipo de Establecimiento (seleccione Nº correspondiente): " +
                                                            "\n1 - Casa" +
                                                            "\n2 - Departamento" +
                                                            "\n3 - PH" +
                                                            "\n4 - Local" +
                                                            "\nPresiona '0' para volver al menu anterior", 0, 4);

            if (opcionTipoEst == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");               
                return;
            }
            else if(opcionTipoEst == 1)
            {
                propiedad.tipoEst = "Casa";
            }
            else if (opcionTipoEst == 2)
            {
                propiedad.tipoEst = "Departamento";
            }
            else if (opcionTipoEst == 3)
            {
                propiedad.tipoEst = "PH";
            }
            else if (opcionTipoEst == 4)
            {
                propiedad.tipoEst = "Local";
            }

            //Seleccionar ambientes          
            Console.WriteLine("------------------------------------------------");
            do
            {
                propiedad.ambientes = Validadora.PedirEnteroConMsje("# Ambientes (4 Maximo || 0 para volver al menu anterior):");

                if (propiedad.ambientes == 0)
                {
                    Console.WriteLine("Volviendo... presiona cualquier tecla.");
                    return;
                }
                else if (propiedad.ambientes > 4)
                {
                    Console.WriteLine("Ambientes invalidos, no puede haber mas de 4 ambientes.");
                    Console.WriteLine();
                }
            } while (propiedad.ambientes > 4);

            //Seleccionar Mts Cuadrados
            Console.WriteLine("------------------------------------------------");
            propiedad.mts_cuadrados = Validadora.PedirDoubleConMsje("# Metros Cuadrados (0 para volver al menu anterior):");

            if (propiedad.mts_cuadrados == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }

            //Seleccionar precio Base
            Console.WriteLine("------------------------------------------------");
            propiedad.precioBase = Validadora.PedirDoubleConMsje("# Precio Base (0 para volver al menu anterior):");

            if (propiedad.precioBase == 0)
            {
                Console.WriteLine("Volviendo... presiona cualquier tecla.");
                return;
            }


            Console.WriteLine("------------------------------------------------");
            int opcionGuardado = Validadora.PedirIntEntreConMsje("# Propiedad a punto de cargarse. ¿Desea continuar? " +
                                                                 "\n1 = SI, cargar propiedad." +
                                                                 "\n0 = NO, cancelar y salir.",0, 1);
            if (opcionGuardado == 0)
            {
                Console.WriteLine("Cancelando... presiona cualquier tecla.");
                return;
            }
            else
            {
                //Asigno ID Automatico
                propiedad.ID = Program.contadorID;
                Program.contadorID++;

                propiedad.disponible = true;

                //Guardo en el array segun ID
                Program.basePropiedades[propiedad.ID] = propiedad;

                //Muestro datos cargados
                Console.WriteLine("------------------------------------------------");
                Console.WriteLine("# PROPIEDAD CARGADA." +
                                  "\nID: " + propiedad.ID +
                                  "\nTipo de Establecimiento: " + propiedad.tipoEst +
                                  "\nAmbientes: " + propiedad.ambientes +
                                  "\nMts Cuadrados: " + propiedad.mts_cuadrados +
                                  "\nPrecio Base: " + propiedad.precioBase +
                                  "\n" +
                                  "\nPresiona cualquier tecla");                                
            }

        }
    }
}
