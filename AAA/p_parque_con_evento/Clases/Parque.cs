using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace p_parque.Clases
{
	// SUSCRIPTOR: Parque escucha el evento OnManillasAgotadas de cada taquilla
	// cuando una taquilla dispara el evento, Parque_RecibirAvisoManillas se ejecuta
	internal class Parque
	{
		private String nombre;
		private List<Atraccion> l_atracciones;
		private List<Taquilla> l_taquillas;
		private List<Manilla> l_manillas;
		private List<Registro> l_registros;
		private bool abierto;

		public Parque(string nombre, List<Atraccion> l_atracciones)
		{
			l_manillas = new List<Manilla>();
			l_registros = new List<Registro>();
			l_taquillas = new List<Taquilla>();
			this.l_atracciones = new List<Atraccion>();
			this.Nombre = nombre;
			this.L_atracciones = l_atracciones;

			Crear_taquillas();
			Crear_manillas();

			// for (uint man = 1; man <= Regla_parque.cant_max_mani_par; man++)
			// { l_manillas.Add(new Manilla()); }
			// l_registros = new List<Registro>();
			// abierto = true;

			abierto = true;
		}

		public string Nombre
		{
			get => nombre;
			set => nombre = value.Length >= Regla_parque.long_min_nom ? value :
				throw new Exception($"El nombre debe tener el minimo de longitud");
		}

		internal List<Atraccion> L_atracciones { get => l_atracciones; set => l_atracciones = value; }
		internal List<Taquilla> L_taquillas { get => l_taquillas; set => l_taquillas = value; }
		internal List<Manilla> L_manillas { get => l_manillas; set => l_manillas = value; }
		internal List<Registro> L_registros { get => l_registros; set => l_registros = value; }

		internal void Cerrar()
		{
			foreach (Taquilla t in l_taquillas) { t.CerrarTaquilla(); }
			abierto = false;
		}

		private void Crear_taquillas()
		{
			try
			{
				l_taquillas = new List<Taquilla>();
				for (byte nro = Regla_parque.id_taq_min; nro <= Regla_parque.id_taq_max; nro++)
				{
					Taquilla t = new Taquilla(nro);

					// SUSCRIPCION: el parque se suscribe al evento de cada taquilla
					// += agrega Parque_RecibirAvisoManillas como oyente del evento
					// cuando la taquilla dispare OnManillasAgotadas este metodo se ejecuta
					t.OnManillasAgotadas += Parque_RecibirAvisoManillas;

					l_taquillas.Add(t);
				}
			}
			catch (Exception err)
			{
				throw new Exception("Error al crear taquillas: " + err.Message);
			}
		}

		private void Crear_manillas()
		{
			try
			{
				// for (byte man = 1; man <= Regla_parque.cant_max_mani_par; man++)
				for (uint man = 1; man <= Regla_parque.cant_max_mani_par; man++)
				{
					l_manillas.Add(new Manilla());
				}
				// l_registros = new List<Registro>();
				// abierto = true;
			}
			catch (Exception err)
			{
				// throw new Exception("Error al crear taquillas: " + err.Message);
				throw new Exception("Error al crear manillas: " + err.Message);
			}
		}

		// SUSCRIPTOR: este metodo se ejecuta automaticamente cuando una taquilla
		// dispara el evento OnManillasAgotadas
		// recibe la taquilla que se quedo sin manillas para saber a quien enviarle
		private void Parque_RecibirAvisoManillas(Taquilla taquilla)
		{
			try
			{
				Console.WriteLine($"  [PARQUE] Aviso recibido de taquilla {taquilla.Id}, enviando manillas...");

				if (!abierto)
				{
					Console.WriteLine($"  [PARQUE] El parque esta cerrado, no se pueden enviar manillas");
					return;
				}

				if (l_manillas.Count < Regla_parque.cant_man_mani_taq)
				{
					Console.WriteLine($"  [PARQUE] No hay suficientes manillas en el parque para enviar");
					return;
				}

				// Toma las primeras 100 manillas del parque y se las manda a la taquilla
				List<Manilla> l_man_aux = l_manillas
					.Take((int)Regla_parque.cant_man_mani_taq)
					.ToList();

				l_manillas.RemoveRange(0, (int)Regla_parque.cant_man_mani_taq);
				taquilla.L_manillas_disp = l_man_aux;

				Console.WriteLine($"  [PARQUE] {Regla_parque.cant_man_mani_taq} manillas enviadas a taquilla {taquilla.Id}. " +
								  $"Quedan {l_manillas.Count} en el parque");
			}
			catch (Exception err)
			{
				throw new Exception($"Error en reabastecimiento de manillas: {err.Message}");
			}
		}

		internal bool Entregar_manillas(Taquilla taquilla)
		{
			try
			{
				if (!abierto)
					throw new Exception("El parque esta cerrado, no puede enviar manillas");

				if (!l_taquillas.Contains(taquilla))
					throw new Exception($"La taquilla {taquilla.Id} no existe en el parque");

				if (!taquilla.Abierta)
					throw new Exception($"La taquilla {taquilla.Id} esta cerrada, no puede recibir manillas");

				if (l_manillas.Count < Regla_parque.cant_man_mani_taq)
					throw new Exception($"No hay suficientes manillas para entregar a la taquilla {taquilla.Id}");

				// if (taquilla.L_manillas_disp.Count > Regla_parque.cant_min_man_taq)
				if (taquilla.L_manillas_disp.Count > 0)
					throw new Exception($"La taquilla {taquilla.Id} ya tiene manillas, no puede recibir mas");

				// List<Manilla> l_man_aux = new List<Manilla>();
				// l_man_aux.Take((int)Regla_parque.cant_man_mani_taq).ToList();
				List<Manilla> l_man_aux = l_manillas
					.Take((int)Regla_parque.cant_man_mani_taq)
					.ToList();

				l_manillas.RemoveRange(0, (int)Regla_parque.cant_man_mani_taq);
				taquilla.L_manillas_disp = l_man_aux;

				return true;
			}
			catch (Exception err)
			{
				throw new Exception($"Error entregando manillas a la taquilla {taquilla.Id} \n {err.Message}");
			}
		}

		internal Registro Registrar_ingreso(Atraccion atraccion, Manilla manilla)
		{
			try
			{
				if (!abierto)
					throw new Exception("El parque esta cerrado");

				if (!l_atracciones.Contains(atraccion))
					throw new Exception($"La atraccion {atraccion.Nombre} no existe en el parque");

				bool manilla_valida = l_taquillas.Any(t => t.L_manillas_vendidas.Contains(manilla));
				if (!manilla_valida)
					throw new Exception("La manilla no fue emitida por este parque");

				Registro reg = atraccion.Registrar_ingreso(manilla);
				l_registros.Add(reg);
				return reg;
			}
			catch (Exception err)
			{
				throw new Exception($"Error registrando ingreso: {err.Message}");
			}
		}

		internal void Recuperar_manillas(Taquilla taquilla)
		{
			try
			{
				if (!l_taquillas.Contains(taquilla))
					throw new Exception("La taquilla no pertenece al parque");

				l_manillas.AddRange(taquilla.L_manillas_disp);
				taquilla.L_manillas_disp = new List<Manilla>();
			}
			catch (Exception err)
			{
				throw new Exception($"Error recuperando manillas: {err.Message}");
			}
		}
	}
}