using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Taquilla
    {
        public static byte contador_taquillas = 0;
        private byte nro;
        private Taquillero taquillero;
        private bool estado;
        private List<Boleta> boletas_vendidas;
        public Taquilla(Taquillero taquillero)
        {
            this.taquillero = taquillero;
            this.Nro = GenerarNroTaquilla();
            this.Estado = false;
            this.boletas_vendidas = new List<Boleta>();
        }
     
 
        public byte Nro { get => nro; 
            set => nro = value >= Rglas_Negocio.cant_min_taq && value <= Rglas_Negocio.cant_max_taq ? value :
                throw new Exception($"El numero de taquillas debe estar entre {Rglas_Negocio.cant_min_taq} y {Rglas_Negocio.cant_max_taq}")
                ; }
        public bool Estado { get => estado; set => estado = value; }
        internal List<Boleta> Boletas_vendidas { get => boletas_vendidas; }
        internal Taquillero Taquillero { get => taquillero;  }

        private byte GenerarNroTaquilla() => ++contador_taquillas;
        public void AbrirTaquilla() => estado = true;
        public void CerrarTaquilla() => estado = false;

        
        public Venta VenderBoletas(Funcion funcion, Socio socio, string nombre, ushort cant_gnral,ushort cant_vip)
        {
            if (!estado)
                throw new Exception(" La taquilla está cerrada.");
            ushort totalsillas = (ushort)(cant_gnral + cant_vip);
            ushort limitesillas = (socio !=  null) ? Rglas_Negocio.max_bol_so : Rglas_Negocio.max_bol_esp;
            string tipo = (socio != null) ? "Socio" : "Espectador";
            if (totalsillas < Rglas_Negocio.bol_min || totalsillas > limitesillas)
                throw new Exception($"Cantidad inválida: Entre {Rglas_Negocio.bol_min} y {limitesillas} para {tipo}.");
            if(!funcion.ValidarDispo(cant_gnral, cant_vip))
                throw new Exception("No hay suficientes sillas disponibles para esta función.");
            float dscto = (socio != null) ? socio.CalcularDescuento(DateTime.Now) : 0.0f;
            List<Boleta> l_boletas = new List<Boleta>();
            for (int i = 0; i < cant_gnral; i++)
            {
                l_boletas.Add(new Boleta(funcion, socio, nombre, dscto, false));
            }
            for (int i = 0; i < cant_vip; i++)
            {
                l_boletas.Add(new Boleta(funcion, socio, nombre, dscto, true));
            }
            funcion.DescontarSillas(cant_gnral, cant_vip);
            this.boletas_vendidas.AddRange(l_boletas);
            Venta venta = new Venta(l_boletas, this.taquillero, this.nro);

            return venta;
        }
        public override string ToString()
        {
            string estado_taq  = estado ? "ABIERTA" : "CERRADA";
            return
                   $"          TAQUILLA Nro: {nro}           \n" +
                   $"ESTADO:     {estado_taq}\n" +
                   $"ENCARGADO:  {taquillero.Nombre}\n" +
                   $"COD. EMP:   {taquillero.Cod_interno}\n" +
                   $"VENTAS:     {boletas_vendidas.Count} boletas emitidas hoy\n";
        }
    }
}