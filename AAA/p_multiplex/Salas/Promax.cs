using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Promax : Sala
    {
        public Promax( ushort cant_sillas_gnral, ushort cant_sillas_vip, uint precio_gnral, uint precio_vip) : base(cant_sillas_gnral, cant_sillas_vip, precio_gnral, precio_vip)
        {
            EquiparEfectos();
        }
        public override void EquiparEfectos()
        {
            this.Sonido = "Surround 7.1";
            this.Sillas_moviles = true;
            this.Chorros_agua = true;
        }
        public override string ToString()
        {
            return $"-SALA PROMAX-\n" +
                   base.ToString() +
                   $"\nConfiguración: Sonido {Sonido} |  Sillas con Movimiento | Efectos de Agua Activos";
        }
    }
}
