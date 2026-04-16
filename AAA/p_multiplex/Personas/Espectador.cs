using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Espectador : Persona
    {
        private double bono_dscto;

        public Espectador(string nombre, int id, string correo, string telefono ) : base(nombre, id, correo, telefono)
        {
            GenerarBono();
        }
         
        public double Bono_dscto { get => bono_dscto;}
        private void GenerarBono()
        {
            Random r = new Random();
            bono_dscto = Rglas_Negocio.nro_dscto_min +
                 (r.NextDouble() *
                 (Rglas_Negocio.nro_dscto_max - Rglas_Negocio.nro_dscto_min));
        }
        public override string ToString()
        {
            return base.ToString() +
           $"\nBONO: Espectador con bono de descuento del {bono_dscto:P1}%";
        }

    }
    
}
