using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Win32;

namespace p_parque.Clases
{
	internal class Atraccion
	{
		private string nombre;
		private byte ptos_ingresar;

		public Atraccion(string nombre, byte ptos_ingresar)
		{
			this.Nombre = nombre;
			this.Ptos_ingresar = ptos_ingresar;  //This diferencia parametros de atributos

		}

		//Encapsulamiento / Accesores}+


		public string Nombre
		{
			get => nombre;
			set => nombre = value.Length >= Regla_parque.long_min_nom ? value : throw new Exception($"El nombre debe tener longitud minima de {Regla_parque.long_min_nom}");
		}
		public byte Ptos_ingresar
		{
			get => ptos_ingresar;
			set => ptos_ingresar = value >= Regla_parque.cant_min_ptos && value <= Regla_parque.cant_max_ptos ?
				value : throw new Exception($"La cantidad de puntos debe estar entre {Regla_parque.cant_min_ptos} y {Regla_parque.cant_max_ptos}");
		}

		public Registro Registrar_ingreso(Manilla manilla)
		{
			try
			{
				bool ingreso_exitoso = false;
				if (manilla.Sdo_ptos >= ptos_ingresar)
				{
					manilla.Sdo_ptos -= ptos_ingresar;
					return new Registro(this, manilla);
				}
				else throw new Exception($"Se necesitan {ptos_ingresar} puntos para ingresar a {nombre} ");

			}
			catch (Exception e)
			{
				throw new Exception($"Error no esperado en Registrar Ingreso \n{e.Message.ToString()}");
			}
		}

		public override string ToString()
		{
			return $"Atracción {nombre} \n Puntos para ingresar: {ptos_ingresar}";
		}


	}
}
