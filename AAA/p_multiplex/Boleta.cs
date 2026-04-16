using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace p_multiplex
{
    internal class Boleta
    {
        public static uint contador_boletas = 0;
        private uint nro;
        private Funcion funcion;
        private Socio socio;
        private string nombre_cliente;
        private float dscnto_aplicado;
        private uint precio_final;
        private bool silla_vip;

        public Boleta( Funcion funcion, Socio socio, string nombre_cliente, float dscnto_aplicado, bool sillaVip)
        {
            this.nro = GenerarNroBoleta();
            this.funcion = funcion;
            this.socio = socio;
            this.Nombre_cliente = nombre_cliente;
            this.Dscnto_aplicado = dscnto_aplicado;
            this.silla_vip = sillaVip;
            this.Precio_final = CalcularPrecioFinal();
            
        }

        public uint Nro { get => nro; }

        public string Nombre_cliente
        {
            get => nombre_cliente;
            set => nombre_cliente = value.Length >= Rglas_Negocio.nro_char_min_nom && value.Length <= Rglas_Negocio.nro_char_max_nom ?
                value.ToUpper() : throw new Exception($"La longitud del nombre del cliente debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom}");
        }
        public float Dscnto_aplicado { get => dscnto_aplicado;set => dscnto_aplicado = value;
        }
        public uint Precio_final { get => precio_final; set => precio_final = value; }
        public bool Silla_vip { get => silla_vip; }
        internal Funcion Funcion { get => funcion; }
        internal Socio Socio { get => socio; }

        private uint GenerarNroBoleta() => ++contador_boletas;
        private uint CalcularPrecioFinal()
        {
            uint precio = silla_vip ? funcion.Sala.Precio_vip : funcion.Sala.Precio_gnral;
            uint resultado =  (uint)(precio - (precio * dscnto_aplicado));
            uint minPermitido = silla_vip ? Rglas_Negocio.precio_vip_min : Rglas_Negocio.precio_gen_min;
            if (resultado < minPermitido)
            {
                resultado = minPermitido; 
            }
            return resultado;
        }
        public override string ToString()
        {
            string tipo_silla = silla_vip ? "VIP" : "General";

            return
           "             BOLETA           \n" +
           $"Nro Boleta:    {nro}\n" +
           $"Cliente:       {nombre_cliente}\n" +
           $"Tipo de silla: {tipo_silla}\n" +
           $"Descuento:     {dscnto_aplicado:P0}\n" +
           $"Precio final:  ${precio_final:C}\n";
        }
    }
}

