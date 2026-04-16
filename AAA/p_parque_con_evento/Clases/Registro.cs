using System;
using System.Collections.Generic;
using System.Text;

namespace p_parque.Clases
{
	internal class Registro
	{
		private Atraccion atraccion;
		private Manilla manilla;
		private DateTime fecha_hora;

		public Registro(Atraccion atraccion, Manilla manilla)
		{
			this.atraccion = atraccion;
			this.manilla = manilla;
			fecha_hora = DateTime.Now;
		}

		public DateTime Fecha_hora { get => fecha_hora; }
		internal Atraccion Atraccion { get => atraccion; }
		internal Manilla Manilla { get => manilla; }

		public override string ToString()
		{
			return $"Se registró una entrada en {atraccion.Nombre} con la manidda {manilla.Id}" +
				$"el la fecha {fecha_hora}";
		}
	}
}
