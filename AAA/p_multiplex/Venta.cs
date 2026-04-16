using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Venta

    {
        public static ulong contador_ventas = 0;
        private ulong id_venta;
        private byte nro_taquilla;
        private DateTime fecha;
        private List<Boleta> l_boletas;
        private uint tot_monto;
        private Taquillero taquillero;

        public Venta( List<Boleta> l_boletas, Taquillero taquillero, byte nro_taquilla)
        {
            this.id_venta = GenerarIdVenta();
            this.fecha = DateTime.Now;
            this.l_boletas = l_boletas;
            this.taquillero = taquillero;
            this.nro_taquilla = nro_taquilla;
            this.tot_monto = CalcularMontoTotal();
        }

        public ulong Id_venta { get => id_venta;  }
        public DateTime Fecha { get => fecha;  }
        public uint Tot_monto { get => tot_monto;  }
        internal List<Boleta> L_boletas { get => l_boletas; }
        internal Taquillero Taquillero { get => taquillero;  }
        public byte Nro_taquilla { get => nro_taquilla;  }

        private ulong GenerarIdVenta() => ++contador_ventas;
        private uint CalcularMontoTotal()
        {
            uint total = 0;
            foreach (Boleta boleta in l_boletas)
            {
                total += boleta.Precio_final;
            }
            return total;
        }
        public override string ToString()
        {
            string resumen =
                             "           RESUMEN DE VENTA             \n" +
                             $"ID VENTA:    {id_venta}\n" +
                             $"FECHA:       {fecha}\n" +
                             $"TAQUILLA:    {nro_taquilla}\n" +
                             $"TAQUILLERO:  {taquillero.Nombre}\n";
            foreach (var b in l_boletas)
            {
                string tipo = b.Silla_vip ? "VIP" : "GENERAL";
                resumen += $"Boleta #{b.Nro} - {tipo} - {b.Precio_final:C}\n";
            }

            resumen +=
                       $"TOTAL PAGADO: {tot_monto:C}\n";

            return resumen;
        }
    }
}
