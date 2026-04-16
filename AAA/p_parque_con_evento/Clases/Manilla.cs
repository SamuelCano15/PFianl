using System;
using System.Collections.Generic;
using System.Text;

namespace p_parque.Clases
{
	internal class Manilla
	{
		private ulong id;
		private ushort sdo_ptos;

		public Manilla()
		{
			Random a = new Random();
			id = (ulong)(a.NextInt64(1000000, 10000000));
			Sdo_ptos = Regla_parque.sdo_inicial_manilla;  //Clase estatica, no se crea para acceder  

		}

		public ushort Sdo_ptos
		{
			get => sdo_ptos;
			set => sdo_ptos = value >= 0 ? value :
				throw new Exception("El saldo debe ser mayot o igual a 0");
		}
		public ulong Id { get => id; }

		public override string ToString()
		{
			return $"Id Manilla: {id} \n Salddo en puntos {sdo_ptos}";
		}
	}
}
