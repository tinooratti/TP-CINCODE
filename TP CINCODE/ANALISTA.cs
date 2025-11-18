using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_CINCODE
{
    class Analista
    {
        public void InformeGanancias()
        {
            Console.WriteLine("# INFORME DE GANANCIAS ");

            double totalBase = 0;
            double totalFinal = 0;
            double totalGanancia = 0;
            int cantVendidas = 0;

            for (int i = 1; i < Program.contadorID; i++)
            {
                if (Program.basePropiedades[i].vendida == true)
                {
                    cantVendidas++;

                    totalBase += Program.basePropiedades[i].precioBase;
                    totalFinal += Program.basePropiedades[i].precioFinal;                                      
                }
            }

            if (cantVendidas == 0)
            {
                Console.WriteLine("------------------------------------------------");
                Console.WriteLine("NO HAY PROPIEDADES VENDIDAS TODAVIA. Informe NO DISPONIBLE." +
                                  "\nPresiona cualquier tecla para salir...");
                return;
            }

            totalGanancia = totalFinal - totalBase;

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("- Cantidad de Propiedades Vendidas = " + cantVendidas +
                              "\n- Total de Capital ingresado por Ventas = " + totalFinal +
                              "\n- Costos por Ventas = " + totalBase +
                              "\n- Total de Ganancias adquiridas = " + totalGanancia);

            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir.");
        }

        public void InformeCantidad()
        {
            Console.WriteLine("# INFORME DE CANTIDAD DE PROPIEDADES");

            int totalProp = Program.contadorID - 1; //le resto 1 porque el contador inicia en 1

            //variables de cantidad segun estado
            int cantVendidas = 0;
            int cantDisponibles = 0;
            int cantBajas = 0;

            //variables de cantidad segun tipoEst
            int cantCasas = 0;
            int cantDepto = 0;
            int cantPH = 0;
            int cantLocal = 0;

            //variables segun ambientes
            int amb1 = 0;
            int amb2 = 0;
            int amb3 = 0;  
            int amb4 = 0;
            
            //contador segun estado
            for (int i = 1; i < Program.contadorID;i++)
            {
                if (Program.basePropiedades[i].vendida == true)
                {
                    cantVendidas++;
                }
                
                if (Program.basePropiedades[i].disponible == true && Program.basePropiedades[i].baja == false)
                {
                    cantDisponibles++;
                }
                
                if (Program.basePropiedades[i].baja == true)
                {
                    cantBajas++;
                }  
            }

            //contador segun tipo y segun ambientes (solo disp)
            for (int i = 1;i < Program.contadorID; i++)
            {
                if (Program.basePropiedades[i].disponible == true && Program.basePropiedades[i].baja == false)
                {
                    //contador segun tipo
                    if (Program.basePropiedades[i].tipoEst == "Casa")
                    {
                        cantCasas++;
                    }
                    else if (Program.basePropiedades[i].tipoEst == "Departamento")
                    {
                        cantDepto++;
                    }
                    else if (Program.basePropiedades[i].tipoEst == "PH")
                    {
                        cantPH++;
                    }
                    else if (Program.basePropiedades[i].tipoEst == "Local")
                    {
                        cantLocal++;
                    }

                    //contador segun ambientes (solo disp)
                    if (Program.basePropiedades[i].ambientes == 1)
                    {
                        amb1++;
                    }
                    else if (Program.basePropiedades[i].ambientes == 2)
                    {
                        amb2++;
                    }
                    else if (Program.basePropiedades[i].ambientes == 3)
                    {
                        amb3++;
                    }
                    else if (Program.basePropiedades[i].ambientes == 4)
                    {
                        amb4++;
                    }
                }
            }

            //Informe completo.
            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("TOTAL DE PROPIEDADES: " + totalProp +
                              "\n");

            Console.WriteLine("# Cantidad de propiedades segun Estadio ");
            Console.WriteLine("- Vendidas: " + cantVendidas +
                              "\n- Disponibles: " + cantDisponibles +
                              "\n- Bajas: " + cantBajas +
                              "\n");

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("# Cantidad de propiedades segun Tipo de Establecimiento (solo 'Disponibles')");
            Console.WriteLine("- Casa: " + cantCasas +
                              "\n- Departamento: " + cantDepto +
                              "\n- PH: " + cantPH +
                              "\n- Local: " + cantLocal +
                              "\n");

            Console.WriteLine("------------------------------------------------");
            Console.WriteLine("# Cantidad de propiedades segun Ambientes (solo 'Disponibles')");
            Console.WriteLine("- Con 1 ambiente: " + amb1 +
                              "\n- Con 2 ambientes: " + amb2 +
                              "\n- Con 3 ambientes: " + amb3 +
                              "\n- Con 4 ambientes: " + amb4 +
                              "\n");

            Console.WriteLine();
            Console.WriteLine("Presiona cualquier tecla para salir.");
        }
    }
}
