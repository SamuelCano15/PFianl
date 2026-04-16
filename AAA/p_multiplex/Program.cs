namespace p_multiplex
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //Crear un taquillero
                Taquillero t1 = new Taquillero("Carlos Perez", 10203040, "carlos@cine.com", "+57 3101234567");

                //Crear salas
               
                List<Sala> salasCine = new List<Sala>
                {
                    new Estandar(100, 20, Rglas_Negocio.precio_general, Rglas_Negocio.precio_vip),
                    new Max(80, 30, 18000, 28000),
                    new Promax(50, 50, 25000, 40000)
                };
                // Crear taquillas
                List<Taquilla> taquillasCine = new List<Taquilla>
                {
                    new Taquilla(t1) 
                };
                //Crear el multiplex
                Multiplex miCine = new Multiplex("cinecolombia", salasCine, taquillasCine);
                Console.WriteLine(miCine.ToString());
                // Crear programacion 
                Pelicula peli1 = new Pelicula("Batman", TimeSpan.FromHours(2), 12, "Matt Reeves");
                EncuentroDeportivo d1 = new EncuentroDeportivo( "Final ATP",TimeSpan.FromHours(2), 0, "Open de Tenis", "Medellin", "Estadio Atanasio Girardot", Rglas_Negocio.tipo_deporte.Tenis );
                Opera o1 = new Opera("La Traviata", TimeSpan.FromHours(3), 7, "Giuseppe Verdi", "Teatro Colón");

                //Agregar protagonistas y elenco
                o1.AgregarElenco("Violetta Valéry", "Anna Netrebko");
                o1.AgregarElenco("Alfredo Germont", "Rolando Villazón");
                peli1.AgregarProtagonista("Christian Bale");
                peli1.AgregarProtagonista("Michael Caine");

                // programar horario
                DateTime horario1 = DateTime.Today.AddHours(15);
                DateTime horario2 = DateTime.Today.AddHours(18);
                DateTime horario3 = DateTime.Today.AddHours(20);

                //programar funciones
                miCine.ProgramarFuncion(salasCine[0], peli1, horario1);
                miCine.ProgramarFuncion(salasCine[1], d1, horario2);
                miCine.ProgramarFuncion(salasCine[2], o1, horario3);

                //Mostrar cartelera
                Console.WriteLine("Cartelera");
                miCine.ObtenerProgramacion(DateTime.Today);

                // Crear clientes 
                Socio clienteSocio = new Socio("Ana Gomez", 556677, "ana@mail.com", "+57 3001112233", "VIP-123456");
                Espectador clienteEspectador = new Espectador("Luis Rodriguez", 998877, "luis@hotmail.com", "+57 3109876543");

                // abrir taquilla
                Taquilla taquillaActiva = miCine.L_taquillas[0];
                taquillaActiva.AbrirTaquilla();

                //hacer venta

                Venta venta1 = taquillaActiva.VenderBoletas(
                    miCine.L_funciones[0],
                    clienteSocio,
                    clienteSocio.Nombre,
                    2, 1 );
                Venta venta2 = taquillaActiva.VenderBoletas(
                    miCine.L_funciones[1], null,
                    clienteEspectador.Nombre,
                    3, 0);
                Venta venta3 = taquillaActiva.VenderBoletas(
                    miCine.L_funciones[2],
                    clienteSocio,
                    clienteSocio.Nombre,
                    1, 1);

                miCine.RegistrarVenta(venta1);
                Console.WriteLine(venta1.ToString());
                miCine.RegistrarVenta(venta2);
                Console.WriteLine(venta2.ToString());
                miCine.RegistrarVenta(venta3);
                Console.WriteLine(venta3.ToString());
                var busqueda = miCine.ProgramacionContenido("Batman", 1);
                Console.WriteLine($"Recaudo Batman: {miCine.VentasPorContenido(peli1):C}");
                Console.WriteLine($"Total Ventas Multiplex: {miCine.TotalizarVentas():C}");

                List<Venta> listaVentasT1 = miCine.VentasPorTaquilla(taquillaActiva.Nro);
                Console.WriteLine($"\n-VENTAS TAQUILLA #{taquillaActiva.Nro}-");
                foreach (Venta v in listaVentasT1){
                    Console.WriteLine(v.ToString());
                }

                    DateTime f_prueba = DateTime.Now;
                miCine.ObtenerProgramacion(f_prueba);
                Console.WriteLine(miCine.ToString());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR CRÍTICO EN EL SISTEMA: {ex.Message}");
            }
        }
    }
}
