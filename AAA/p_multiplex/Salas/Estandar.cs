using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Estandar : Sala
    {
        public Estandar( ushort cant_sillas_gnral, ushort cant_sillas_vip, uint precio_gnral, uint precio_vip) : base( cant_sillas_gnral, cant_sillas_vip, precio_gnral, precio_vip)
        {
            EquiparEfectos();
        }
        public override void EquiparEfectos()
        {
            this.Sonido = "LCR"; 
            this.Sillas_moviles = false; 
            this.Chorros_agua = false;
        }
        public override string ToString()
        {
            return $"-SALA ESTÁNDAR =\\n\" " +
                base.ToString()  +
                $"\nConfiguración: Sonido {Sonido} | Sin efectos especiales.";

        }
    }
}
