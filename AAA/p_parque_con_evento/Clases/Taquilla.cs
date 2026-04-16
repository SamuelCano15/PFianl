using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace p_parque.Clases
{
	// Taquilla hereda de TaquillaEventPublisher
	// esto le da acceso al evento OnManillasAgotadas y al metodo DispararManillasAgotadas
	public class Taquilla : TaquillaEventPublisher
	{
		private byte id;
		private List<Manilla> l_manillas_disp;
		private List<Manilla> l_manillas_vendidas;
		private ulong saldo_dinero;
		private bool abierta;

		public Taquilla(byte id)
		{
			this.id = id;
			l_manillas_disp = new List<Manilla>();
			l_manillas_vendidas = new List<Manilla>();
			saldo_dinero = 0;
			abierta = false;
		}

		public byte Id
		{
			get => id;
			// set => id = value >= Regla_parque.id_taq_min && value >= Regla_parque.id_taq_max
			set => id = value >= Regla_parque.id_taq_min && value <= Regla_parque.id_taq_max
				? value : throw new Exception("El id de la taquilla no es válido");
		}

		public ulong Saldo_dinero { get => saldo_dinero; }
		public bool Abierta { get => abierta; }

		internal List<Manilla> L_manillas_disp
		{
			get => l_manillas_disp;
			set => l_manillas_disp = value.Count == Regla_parque.cant_man_mani_taq ? value :
				throw new Exception($"Las manillas enviadas a la taquilla no son {Regla_parque.cant_man_mani_taq}");
		}

		internal List<Manilla> L_manillas_vendidas { get => l_manillas_vendidas; }

		public ushort ObtenerManillasVendidas() { return (ushort)l_manillas_vendidas.Count(); }

		public void AbrirTaquilla() { abierta = true; }
		public void CerrarTaquilla() { abierta = false; }

		internal Manilla VenderManilla(uint monto)
		{
			try
			{
				if (!abierta)
					throw new Exception("La taquilla esta cerrada");

				// if (monto <= Regla_parque.monto_min_compra)
				if (monto < Regla_parque.monto_min_compra)
					throw new Exception($"El monto minimo de venta es {Regla_parque.monto_min_compra:C}");

				if (l_manillas_disp.Count == 0)
					throw new Exception("No hay manillas disponibles");

				// Se calcula cuantos puntos recibe el cliente
				// se descuenta el valor de entrada y el resto se convierte en puntos
				uint tot_ptos = (monto - Regla_parque.val_entrada) / Regla_parque.val_pto;

				// Se toma la primera manilla disponible y se le asignan los puntos
				Manilla manilla_return = l_manillas_disp[0];
				manilla_return.Sdo_ptos += (ushort)tot_ptos;

				// Se mueve la manilla de disponibles a vendidas y se acumula el dinero
				l_manillas_vendidas.Add(manilla_return);
				l_manillas_disp.RemoveAt(0);
				saldo_dinero += monto;

				// DISPARAR EVENTO:
				// si despues de vender no quedan manillas, se llama al metodo
				// del publisher que dispara el evento y avisa al parque (suscriptor)
				if (l_manillas_disp.Count == 0)
				{
					Console.WriteLine($"  [EVENTO] Taquilla {id}: sin manillas, avisando al parque...");
					DispararManillasAgotadas(this);
				}

				return manilla_return;
			}
			catch (Exception e)
			{
				throw new Exception($"Error al vender manilla: {e.Message}");
			}
		}

		internal Manilla RecargarManilla(uint monto, Manilla manilla)
		{
			try
			{
				if (!abierta)
					throw new Exception("La taquilla esta cerrada");

				// if (monto <= Regla_parque.monto_min_compra)
				if (monto < Regla_parque.monto_min_compra)
					throw new Exception($"El monto minimo de recarga es {Regla_parque.monto_min_compra:C}");

				// Valida que la manilla fue vendida por esta taquilla
				// no se puede recargar una manilla de otra taquilla
				if (!l_manillas_vendidas.Contains(manilla))
					throw new Exception("La manilla no pertenece a esta taquilla");

				// En recarga no se descuenta valor de entrada
				// todo el monto se convierte directamente en puntos
				manilla.Sdo_ptos += (ushort)(monto / Regla_parque.val_pto);

				// Se acumula el dinero de la recarga en la taquilla
				saldo_dinero += monto;

				return manilla;
			}
			catch (Exception e)
			{
				throw new Exception($"Error al recargar manilla: {e.Message}");
			}
		}

		public override string ToString()
		{
			return $"Numero de taquilla: {id}\n" +
				   $"Manillas disponibles: {l_manillas_disp.Count}\n" +
				   $"Dinero acumulado: {saldo_dinero:C}\n" +
				   $"Abierta: {(abierta ? "Abierta" : "Cerrada")}";
		}
	}
}