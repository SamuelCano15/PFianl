using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Rglas_Negocio
    {
        //Enums/vectores
        public static readonly byte[] edadesPermitidas = { 0, 7, 12, 15, 18 };
        public static readonly List<DayOfWeek> dias_descuento_socio = new List<DayOfWeek> { DayOfWeek.Tuesday, DayOfWeek.Thursday };
        public enum tipo_deporte { Futbol, Tenis, Automovilismo }

        //Reglas


        public static readonly byte bol_min = 1;
        public static readonly byte nro_min_dia = 1;
        public static readonly byte nro_max_dia = 3;
        public static readonly byte max_bol_so = 10;
        public static readonly byte max_bol_esp = 6;
        public static readonly byte cant_min_taq = 1;
        public static readonly byte cant_max_taq = 5; 
        public static readonly float desc_socio_esp = 0.50f;
        public static readonly float desc_socio_norm = 0.25f;
        public static readonly byte max_funciones = 4;
        public static readonly byte valor_min_list = 0;
        public static readonly uint precio_gen_min = 5000;
        public static readonly uint precio_general = 15000;
        public static readonly uint precio_gen_max = 100000;
        public static readonly uint precio_vip_min = 10000;
        public static readonly uint precio_vip = 25000;
        public static readonly uint precio_vip_max = 300000;
        public static readonly ushort sil_gen_min = 10;
        public static readonly ushort sil_gen_max = 200;
        public static readonly ushort sil_vip_min = 5;
        public static readonly ushort sil_vip_max = 100;
        public static readonly byte cant_min_salas = 1;
        public static readonly byte cant_max_salas = 12;
        public static readonly byte nro_char_min_nom = 3;
        public static readonly byte nro_char_max_nom = 30;
        public static readonly double nro_dscto_min = 0.02;
        public static readonly double nro_dscto_max = 0.05;
        public static readonly byte nro_char_min_tit = 2;
        public static readonly byte nro_char_max_tit = 80;
        public static readonly TimeSpan hora_max = TimeSpan.FromHours(9);
        public static readonly TimeSpan min_cortos = TimeSpan.FromMinutes(15);
        public static readonly TimeSpan min_aseo = TimeSpan.FromMinutes(20);
        public static readonly TimeSpan hora_apertura = new TimeSpan(14, 0, 0);
        public static readonly TimeSpan hora_cierre = new TimeSpan(24, 0, 0);


        // Expresiones Regulares
        public static readonly string regex_id = @"^\d{6,12}$";
        public static readonly string regex_correo = @"^[\w\.-]+@[\w\.-]+\.\w{2,}$";
        public static readonly string regex_telefono = @"^\+57\s?3\d{9}$";
        public static readonly string regex_tarj_VIP = @"^VIP-\d{6}$";
    }
}
