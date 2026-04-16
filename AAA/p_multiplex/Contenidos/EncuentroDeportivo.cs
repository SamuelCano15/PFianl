using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class EncuentroDeportivo : Contenido
    {
        private string competencia;
        private string ciudad;
        private string escenario;
        private Rglas_Negocio.tipo_deporte tipo_deporte;

        public EncuentroDeportivo(string titulo, TimeSpan duracion, byte edad_min, string competencia, string ciudad, string escenario, Rglas_Negocio.tipo_deporte tipo_deporte) : base(titulo, duracion, edad_min)
        {
          this.Competencia = competencia;
            this.Ciudad = ciudad;
            this.Escenario = escenario;
            this.tipo_deporte = tipo_deporte;
        }
        public string Competencia { get => competencia;
            set => competencia = string.IsNullOrWhiteSpace(value) || value.Length < Rglas_Negocio.nro_char_min_tit || value.Length > Rglas_Negocio.nro_char_max_tit ?
                throw new Exception($"La longitud del nombre de la competencia debe estar entre {Rglas_Negocio.nro_char_min_tit} y {Rglas_Negocio.nro_char_max_tit} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper();
        }
        public string Ciudad { get => ciudad;
            set => ciudad = string.IsNullOrWhiteSpace (value) || value.Length < Rglas_Negocio.nro_char_min_nom || value.Length > Rglas_Negocio.nro_char_max_nom ?
                throw new Exception($"La longitud del nombre de la Ciudad debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper();
        }
        public string Escenario { get => escenario; 
            set => escenario = string.IsNullOrWhiteSpace(value) || value.Length < Rglas_Negocio.nro_char_min_nom || value.Length > Rglas_Negocio.nro_char_max_nom ?
                throw new Exception($"La longitud del nombre de Escenario  debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper();
        }
        public Rglas_Negocio.tipo_deporte Tipo_deporte { get => tipo_deporte; }
        public override string ToString()
        {
            return base.ToString() +
           $"\nDeporte:    {tipo_deporte}\n" +
           $"Competencia: {competencia}\n" +
           $"Lugar:       {escenario} ({ciudad})";

        }

    }
}
