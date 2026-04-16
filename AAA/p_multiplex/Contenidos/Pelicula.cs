using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Pelicula : Contenido
    {
        private string director;
        private List<string> actores_ppales;

        public Pelicula(string titulo, TimeSpan duracion, byte edad_min, string director) : base(titulo, duracion, edad_min)
        {
            this.Director = director;
           actores_ppales = new List<string>();
        }
         
        public string Director { get => director; 
            set => director = string.IsNullOrWhiteSpace(value) || value.Length < Rglas_Negocio.nro_char_min_nom || value.Length > Rglas_Negocio.nro_char_max_nom ?
                throw new Exception($"La longitud del nombre del director debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper();
        }
        public List<string> Actores_ppales { get => actores_ppales;  }
        public void AgregarProtagonista(string nombre)
        {
            if (!string.IsNullOrEmpty(nombre))
            {
                actores_ppales.Add(nombre);
            }
        }

        public override string ToString()
        {
            string resultado = base.ToString() + "\n";
            resultado += $"DIRECTOR: {director}\n";
            resultado += "--- ACTORES PRINCIPALES ---\n";
            if (actores_ppales.Count > 0)
            {
                foreach (string actor in actores_ppales)
                {
                    resultado += $"- {actor}\n";
                }
            }
            else
            {
                resultado += "(No se han registrado actores aún)\n";
            }

            return resultado;
        }
    }
}
