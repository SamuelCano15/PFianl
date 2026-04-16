using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace p_multiplex
{
    internal class Socio : Persona
    {
        private string nro_tarj_vip;

        public Socio(string nombre, int id, string correo, string telefono, string nro_tarj_vip) : base(nombre, id, correo, telefono)
        {
            this.Nro_tarj_vip = nro_tarj_vip;
        }

        public string Nro_tarj_vip { get => nro_tarj_vip; set => nro_tarj_vip = Regex.IsMatch(value,Rglas_Negocio.regex_tarj_VIP) ?
                value : throw new Exception("Error en formato del número de tarjeta VIP");
        }
        public float CalcularDescuento(DateTime fecha)
        {
            if (Rglas_Negocio.dias_descuento_socio.Contains(fecha.DayOfWeek))
            {
                return Rglas_Negocio.desc_socio_esp;
            }
            else
            {
                return Rglas_Negocio.desc_socio_norm;
            }
        }
        public override string ToString()
        {
           
            return base.ToString() +
                   $"\n Socio VIP | Tarjeta: {nro_tarj_vip}";
        }


    }
}
