using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal abstract class Contenido
    {
        private string titulo;
        private TimeSpan duracion;
        private byte edad_min;

        protected Contenido(string titulo, TimeSpan duracion, byte edad_min)
        {
            this.Titulo = titulo;
            this.Duracion = duracion;
            this.Edad_min = edad_min;
        }

        public string Titulo { get => titulo; 
            set => titulo = (!string.IsNullOrWhiteSpace(value) && value.Length >=Rglas_Negocio.nro_char_min_tit && value.Length <=Rglas_Negocio.nro_char_max_tit) ?
                value.ToUpper() : throw new Exception($"La longitud del titulo debe estar entre  {Rglas_Negocio.nro_char_min_tit} y {Rglas_Negocio.nro_char_max_tit} " +
                    $"y no puede tener espacios nulos o en blanco");
        }
        public TimeSpan Duracion
        {
            get => duracion;
            set => duracion = (value < TimeSpan.Zero || value > Rglas_Negocio.hora_max)
                ? throw new Exception($"La duracion debe ser mayor a 0 y menor a {Rglas_Negocio.hora_max}")
                : value;
        }
        public byte Edad_min { get => edad_min; 
            set => edad_min = Rglas_Negocio.edadesPermitidas.Contains(value) ? value
                : throw new Exception($"Edad no válida. Los valores permitidos son: {string.Join(", ", Rglas_Negocio.edadesPermitidas)}.");
        }
        public override string ToString()
        {
            return $"-CONTENIDO-\n" +
           $"Título:    {titulo}\n" +
           $"Categoría: {this.GetType().Name}\n" +
           $"Duración:  {duracion}\n" +
           $"Clasificación: +{edad_min} años";
        }
    }
}
