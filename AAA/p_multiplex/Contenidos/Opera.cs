using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Opera : Contenido
    {
        private string director_music;
        private string teatro;
        private Dictionary<string, string> elenco; // actores- papel


        public Opera(string titulo, TimeSpan duracion, byte edad_min, string director_music, string teatro) : base(titulo, duracion, edad_min)
        {
            this.Director_music = director_music;
            this.Teatro = teatro;
            this.elenco = new Dictionary<string, string>();
        }
        
        public string Director_music { get => director_music;
            set => director_music = string.IsNullOrWhiteSpace(value) || value.Length < Rglas_Negocio.nro_char_min_nom || value.Length > Rglas_Negocio.nro_char_max_nom ?
                throw new Exception($"La longitud del nombre del Director debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper(); }
        public string Teatro
        {
            get => teatro; set => teatro = string.IsNullOrWhiteSpace(value) || value.Length < Rglas_Negocio.nro_char_min_tit || value.Length > Rglas_Negocio.nro_char_max_tit ?
                throw new Exception($"La longitud del nombre del teatro estar entre {Rglas_Negocio.nro_char_min_tit} y {Rglas_Negocio.nro_char_max_tit} " +
                    $"y no puede tener espacios nulos o en blanco") : value.ToUpper();
        }
        public Dictionary<string, string> Elenco { get => elenco;  } 
        public void AgregarElenco(string personaje, string actor)
        {
            if (!elenco.ContainsKey(personaje))
            {
                elenco.Add(personaje, actor);
            }
        }
        public override string ToString()
        {
            string resultado = base.ToString() + "\n";
            resultado += $"DIRECTOR MUSICAL: {director_music}\n";
            resultado += $"TEATRO DE ORIGEN: {teatro}\n";
            resultado += "--- ELENCO ---\n";
            if (elenco.Count > 0)
            {
                foreach (var v in elenco)
                {
                    resultado += $"- Actor {v.Key} (Papel: {v.Value}) \n";
                }
            }
            else
            {
                resultado += "(Sin elenco registrado)\n";
            }
            return resultado;
        }

    }
}
