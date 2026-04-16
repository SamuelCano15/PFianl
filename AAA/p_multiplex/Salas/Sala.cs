using System;
using System.Collections.Generic;
using System.Text;


namespace p_multiplex
{
    internal abstract class Sala

    {
        public static byte contador_salas = 0;
        private byte nro;
        private ushort cant_sillas_gnral;
        private ushort cant_sillas_vip;
        private uint precio_gnral;
        private uint precio_vip;
        private string sonido;
        private bool sillas_moviles;
        private bool chorros_agua;

        protected Sala(ushort cant_sillas_gnral, ushort cant_sillas_vip, uint precio_gnral, uint precio_vip)
        {
            this.Nro = GenerarNroSala();
            this.Cant_sillas_gnral = cant_sillas_gnral;
            this.Cant_sillas_vip = cant_sillas_vip;
            this.Precio_gnral = precio_gnral;
            this.Precio_vip = precio_vip;
        }
        
        public byte Nro
        {
            get => nro;
            set => nro = value >= Rglas_Negocio.cant_min_salas && value <= Rglas_Negocio.cant_max_salas ? value :
                throw new Exception($"El numero de salas debe estar entre {Rglas_Negocio.cant_min_salas} y {Rglas_Negocio.cant_max_salas}");
        }
        public ushort Cant_sillas_gnral
        {
            get => cant_sillas_gnral;
            set => cant_sillas_gnral = (value >= Rglas_Negocio.sil_gen_min && value <= Rglas_Negocio.sil_gen_max)
            ? value
            : throw new Exception($"Las sillas generales deben estar entre {Rglas_Negocio.sil_gen_min} y {Rglas_Negocio.sil_gen_max}.");
        }
        public ushort Cant_sillas_vip
        {
            get => cant_sillas_vip;
            set => cant_sillas_vip = (value >= Rglas_Negocio.sil_vip_min && value <= Rglas_Negocio.sil_vip_max)
        ? value
        : throw new Exception($"Las sillas VIP deben estar entre {Rglas_Negocio.sil_vip_min} y {Rglas_Negocio.sil_vip_max}.");
        }
        public uint Precio_gnral
        {
            get => precio_gnral;
            set => precio_gnral = (value >= Rglas_Negocio.precio_gen_min && value <= Rglas_Negocio.precio_gen_max)
        ? value
        : throw new Exception($"El precio general debe estar entre {Rglas_Negocio.precio_gen_min} y {Rglas_Negocio.precio_gen_max}");
        }
        public uint Precio_vip
        {
            get => precio_vip;
            set => precio_vip = (value >= Rglas_Negocio.precio_vip_min && value <= Rglas_Negocio.precio_vip_max && value > precio_gnral) ?
                value : throw new Exception($"El precio VIP debe estar entre {Rglas_Negocio.precio_vip_min} y {Rglas_Negocio.precio_vip_max}" +
                    $"y precio VIP no puede ser menor al general");
        }
        public string Sonido
        {
            get => sonido; set => sonido = value.ToUpper()
                ;
        }
        public bool Sillas_moviles { get => sillas_moviles; protected set => sillas_moviles = value; }
        public bool Chorros_agua { get => chorros_agua; protected set => chorros_agua = value; }

        private byte GenerarNroSala() => ++contador_salas;
        public abstract void EquiparEfectos();

        public override string ToString()
        {
            return $"SALA NRO: {nro}\n" +
                   $"CAPACIDAD: {cant_sillas_gnral} General | {cant_sillas_vip} VIP\n" +
                   $"PRECIOS:   {precio_gnral:C} (General) | {precio_vip:C} (VIP)\n " +
                   $"SONIDO:    {sonido}\n" +
                   $"EFECTOS:   Sillas Móviles: {(sillas_moviles ? "SÍ" : "NO")} | Chorros Agua: {(chorros_agua ? "SÍ" : "NO")}";
        }

    }
}
