using System;
using System.Collections.Generic;
using System.Text;


namespace p_multiplex
{
    internal class Funcion
    {
        public static byte contador_funcion = 0;
        private byte consecutivo;
        private DateTime hora_inicio;
        private DateTime hora_fin;
        private ushort sillas_vend_general;
        private ushort sillas_vend_vip;
        private Sala sala;
        private Contenido contenido;


        public Funcion(DateTime hora_inicio, Sala sala, Contenido contenido)
        {
            
            this.sala = sala;
            this.contenido = contenido;
            this.consecutivo = GenerarConsecutivo();
            this.Hora_inicio = hora_inicio;
            this.hora_fin = Calcular_hora_fin(contenido.Duracion);
            this.Sillas_vend_general = 0;
            this.Sillas_vend_vip = 0;
        }

        public byte Consecutivo { get => consecutivo; 
        }
        public DateTime Hora_inicio { get => hora_inicio; 
            set => hora_inicio = value.TimeOfDay < Rglas_Negocio.hora_apertura ? throw new Exception($"Horario inválido. El multiplex abre a las {Rglas_Negocio.hora_apertura}.") : value;
        }
        public DateTime Hora_fin { get => hora_fin;
            set => hora_fin = value.TimeOfDay > Rglas_Negocio.hora_cierre? throw new Exception($"Horario inválido. El multiplex cierra a las {Rglas_Negocio.hora_cierre}.") : value;

        }
        public ushort Sillas_vend_general { get => sillas_vend_general; set => sillas_vend_general =
                (value <= Rglas_Negocio.sil_gen_max && value <= sala.Cant_sillas_gnral)? value : 
                throw new Exception($"Las sillas generales vendidas no pueden exceder {Math.Min(Rglas_Negocio.sil_gen_max, sala.Cant_sillas_gnral)}.");
        }
        public ushort Sillas_vend_vip { get => sillas_vend_vip; 
            set => sillas_vend_vip = (value <= Rglas_Negocio.sil_vip_max && value <= sala.Cant_sillas_vip) ? value: 
                throw new Exception($"Cantidad inválida. El máximo permitido es {Math.Min(Rglas_Negocio.sil_vip_max, sala.Cant_sillas_vip)} sillas VIP.");
        }
        internal Sala Sala { get => sala; }
        internal Contenido Contenido { get => contenido;  }

        private byte GenerarConsecutivo() => ++contador_funcion;

        public DateTime Calcular_hora_fin(TimeSpan duracion)
        {
            return Hora_inicio
                .Add(Rglas_Negocio.min_cortos) 
                .Add(duracion)
                .Add(Rglas_Negocio.min_aseo);
        }
        public bool ValidarDispo(ushort gnral, ushort vip)
        {
            bool tot_gnral_dispo = (sillas_vend_general + gnral) <= this.Sala.Cant_sillas_gnral;
            bool tot_vip_dispo = (sillas_vend_vip + vip) <= this.Sala.Cant_sillas_vip;
            return tot_gnral_dispo && tot_vip_dispo;
        }
        public void DescontarSillas(ushort gnral, ushort vip)
        {
            if (!ValidarDispo(gnral, vip))
                throw new Exception("No hay suficientes asientos.");
            this.sillas_vend_general += gnral;
            this.sillas_vend_vip += vip;
        }
        public override string ToString()
        {
            return
                   $"      FUNCIÓN Nro: {consecutivo}        \n" +
                   $"CONTENIDO: {contenido.Titulo}\n" +
                   $"SALA:      {sala.Nro} ({sala.GetType().Name})\n" +
                   $"HORARIO:   {hora_inicio} - {hora_fin}\n" +
                   $"OCUPACIÓN:\n" +
                   $"- General: {sillas_vend_general} / {sala.Cant_sillas_gnral}\n" +
                   $"- VIP:     {sillas_vend_vip} / {sala.Cant_sillas_vip}\n";
        }

    }

}

