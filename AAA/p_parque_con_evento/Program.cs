using Microsoft.Win32;
using p_parque.Clases;

namespace p_parque_con_evento
{
	internal class Program
	{
		static void Main(string[] args)
		{
			try
			{
				Console.WriteLine("=============================");
				Console.WriteLine("     PARQUE DE ATRACCIONES   ");
				Console.WriteLine("=============================\n");

				// 1. Crear atracciones
				List<Atraccion> atracciones = new List<Atraccion>
	{
		new Atraccion("Montaña Rusa", 20),
		new Atraccion("Casa del Terror", 15),
		new Atraccion("Carrusel Magico", 10),
		new Atraccion("Tobogan Acuatico", 25),
		new Atraccion("Rueda de Chicago", 10),
		new Atraccion("Tren Fantasma", 10),
		new Atraccion("Botes Chocones", 10),
		new Atraccion("Silla Voladora", 10),
		new Atraccion("Laberinto Espejos", 10),
		new Atraccion("Castillo Inflable", 10)
	};
				Console.WriteLine("Atracciones creadas");

				// 2. Crear parque (aquí también se suscriben los eventos internamente)
				Parque parque = new Parque("Parque Sur", atracciones);
				Console.WriteLine(" Parque creado");

				// 3. Abrir taquilla
				Taquilla taquilla = parque.L_taquillas[0];
				taquilla.AbrirTaquilla();
				Console.WriteLine(" Taquilla abierta");

				// 4. Entregar manillas iniciales (100 manillas)
				parque.Entregar_manillas(taquilla);
				Console.WriteLine($" Manillas entregadas | Disponibles en taquilla: {taquilla.L_manillas_disp.Count}");

				// 5. Vender 99 manillas para dejar solo 1
				Console.WriteLine("\n--- VENDIENDO 99 MANILLAS ---");
				Manilla ultimaManilla = null;
				for (int i = 0; i < 99; i++)
				{
					ultimaManilla = taquilla.VenderManilla(20000);
				}
				Console.WriteLine($" 99 manillas vendidas | Quedan en taquilla: {taquilla.L_manillas_disp.Count}");

				// 6. Vender la última manilla  DISPARA EL EVENTO
				Console.WriteLine("\n- VENDIENDO ÚLTIMA MANILLA (dispara evento) -");
				Manilla manilla = taquilla.VenderManilla(50000);
				Console.WriteLine($"Última manilla vendida");
				Console.WriteLine($"  ID: {manilla.Id} | Puntos: {manilla.Sdo_ptos} pts");
				Console.WriteLine($"  Manillas en taquilla ahora: {taquilla.L_manillas_disp.Count}");
				Console.WriteLine($"  Manillas restantes en parque: {parque.L_manillas.Count}");

				// 7. Demostrar que la taquilla puede seguir vendiendo con las nuevas manillas
				Console.WriteLine("\n--- VENTA DESPUÉS DEL REABASTECIMIENTO ---");
				Manilla manilla2 = taquilla.VenderManilla(30000);
				Console.WriteLine($" Venta exitosa con manillas nuevas");
				Console.WriteLine($"  ID: {manilla2.Id} | Puntos: {manilla2.Sdo_ptos} pts");

				// 8. Recargar manilla
				Console.WriteLine("\n--- RECARGA DE MANILLA ---");
				Console.WriteLine($"  Saldo antes : {manilla.Sdo_ptos} pts");
				taquilla.RecargarManilla(20000, manilla);
				Console.WriteLine($" Recarga exitosa");
				Console.WriteLine($"  Saldo después: {manilla.Sdo_ptos} pts");

				// 9. Ingresar a atraccion
				Console.WriteLine("\n--- INGRESO A ATRACCIÓN ---");
				Console.WriteLine($"  Saldo antes : {manilla.Sdo_ptos} pts");
				Registro reg = atracciones[0].Registrar_ingreso(manilla);
				Console.WriteLine($" Ingreso a {atracciones[0].Nombre} registrado");
				Console.WriteLine($"  Saldo después: {manilla.Sdo_ptos} pts");

				// 10. Cerrar
				Console.WriteLine("\n--- CIERRE ---");
				taquilla.CerrarTaquilla();
				parque.Cerrar();
				Console.WriteLine(" Taquilla cerrada");
				Console.WriteLine(" Parque cerrado");

				Console.WriteLine("\n=============================");
				Console.WriteLine("     TODO FUNCIONÓ      ");
				Console.WriteLine("=============================");
			}
			catch (Exception ex)
			{
				Console.WriteLine($"\n ERROR: {ex.Message}");
			}

			Console.WriteLine("\nPresiona cualquier tecla...");
			Console.ReadKey();
		}
	}
}
