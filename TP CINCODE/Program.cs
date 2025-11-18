using System;
namespace TP_CINCODE
{
    class Program
    {
        public static Propiedad[] basePropiedades = new Propiedad[10000];
        public static int contadorID = 1; 

        static void Main(string[] args)
        {            
            
            Dueno dueno1 = new Dueno();
            Ejecutivo ejecutivo1 = new Ejecutivo();
            Vendedor vendedor1 = new Vendedor();
            Analista analista1 = new Analista();
           
            bool funcionando = true;
            int opcionPrincipal;

            do
            {
                Console.Clear();
                Console.WriteLine("------ Bienvenido a Sistema CINCODE ------" +
                                "\n" +    
                                "\nINGRESE EL TIPO DE USUARIO:" +
                                "\n1 - Dueño." +
                                "\n2 - Ejecutivo." +
                                "\n3 - Vendedor." +
                                "\n4 - Analista Contable" +
                                "\n0 - Salir del Sistema");

                opcionPrincipal = Validadora.PedirNumeroEntre(0, 4);

                if (opcionPrincipal == 0)
                {
                    Console.Clear();
                    Console.WriteLine("Gracias por usar CINCODE. Hasta Luego!");
                    funcionando = false;
                }
                else if (opcionPrincipal == 1)
                {
                    int OpcionDueno;

                    do
                    {

                        Console.Clear();
                        Console.WriteLine("-- Usuario: Dueño --" +
                                        "\n" +
                                        "\n# Que accion desea realizar?" +
                                        "\n1 - Dar de Alta una Propiedad." +
                                        "\n2 - Dar de Baja una Propiedad." +
                                        "\n3 - Modificar datos de una Propiedad." +
                                        "\n0 - Volver al Menu Principal");

                        OpcionDueno = Validadora.PedirNumeroEntre(0, 3);

                        if (OpcionDueno == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Dueño --");
                            dueno1.AltaPropiedad();
                            Console.ReadKey();
                        }
                        else if (OpcionDueno == 2)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Dueño --");
                            dueno1.BajaPropiedad();
                            Console.ReadKey();
                        }
                        else if (OpcionDueno == 3)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Dueño --");
                            dueno1.Modificar_datos();
                            Console.ReadKey();
                        }
                        
                    } while (OpcionDueno != 0);
                }

                else if (opcionPrincipal == 2)
                {
                    int opcionEjecutivo;

                    do
                    {
                        Console.Clear();
                        Console.WriteLine("-- Usuario: Ejecutivo --" +
                                        "\n" +
                                        "\n# Que accion desea realizar?" +
                                        "\n1 - Dar de Alta una Propiedad." +
                                        "\n2 - Modificar datos de una Propiedad." +
                                        "\n0 - Volver al Menu Principal");

                        opcionEjecutivo = Validadora.PedirNumeroEntre(0, 2);

                        if (opcionEjecutivo == 1)
                        {   
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Ejecutivo --");
                            ejecutivo1.AltaPropiedad();
                            Console.ReadKey();
                        }
                        else if (opcionEjecutivo == 2)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Ejecutivo --");
                            ejecutivo1.Modificar_datos();
                            Console.ReadKey();
                        }

                    } while (opcionEjecutivo != 0);

                }

                else if (opcionPrincipal == 3)
                {
                    int opcionVendedor;

                    do
                    {
                        Console.Clear();
                        Console.WriteLine("-- Usuario: Vendedor --" +
                                        "\n" +
                                        "\n# Que accion desea realizar?" +
                                        "\n1 - Vender una Propiedad" +
                                        "\n0 - Volver al Menu Principal");

                        opcionVendedor = Validadora.PedirNumeroEntre(0, 1);

                        if (opcionVendedor == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Vendedor -- ");
                            vendedor1.Modificar_datos();
                            Console.ReadKey();
                        }

                    } while (opcionVendedor != 0);
                }

                else if(opcionPrincipal == 4)
                {
                    int opcionAnalista;

                    do
                    {
                        Console.Clear();
                        Console.WriteLine("-- Usuario: Analista Contable --" +
                                          "\n" +
                                          "\n# Que accion desea realizar?" +
                                          "\n1 - Emitir Informe de Ganancias." +
                                          "\n2 - Emitir Informe de Cantidad de Propiedades." +
                                          "\n0 - Volver al Menu Principal");

                        opcionAnalista = Validadora.PedirNumeroEntre(0, 2);

                        if (opcionAnalista == 1)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Analista Contable --");
                            analista1.InformeGanancias();
                            Console.ReadKey();
                        }
                        else if (opcionAnalista == 2)
                        {
                            Console.Clear();
                            Console.WriteLine("-- Usuario: Analista Contable --");
                            analista1.InformeCantidad();
                            Console.ReadKey();
                        }

                    } while(opcionAnalista != 0);
                }
            } while (funcionando);
        }
    }

    public struct Propiedad
    {
        public bool disponible;
        public bool vendida;
        public bool baja;
        public string tipoEst;
        public int ID;
        public int ambientes;
        public double mts_cuadrados;
        public double precioBase;
        public double precioFinal;
    }
}