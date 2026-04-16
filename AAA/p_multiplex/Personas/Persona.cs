using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace p_multiplex
{
    internal abstract class Persona
    {
        private string nombre;
        private int id;
        private string correo;
        private string telefono;

        protected Persona(string nombre, int id, string correo, string telefono)
        {
            this.Nombre = nombre;
            this.Id = id;
            this.Correo = correo;
            this.Telefono = telefono;
        }
        
        public string Nombre { get => nombre; 
            set => nombre = (!string.IsNullOrWhiteSpace(value) && value.Length >= Rglas_Negocio.nro_char_min_nom && value.Length <= Rglas_Negocio.nro_char_max_nom) ?
                value.ToUpper() :  throw new Exception($"La longitud del nombre debe estar entre  {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} " +
                    $"y no puede tener espacios nulos o en blanco"); }
        public int Id { get => id; set => id = (Regex.IsMatch(value.ToString(),Rglas_Negocio.regex_id)) ? value : throw new Exception("Error en formato de identificación") ; }
        public string Correo { get => correo; set => correo = (Regex.IsMatch(value,Rglas_Negocio.regex_correo))? value :throw new Exception (" Error en formato del correo"); }
        public string Telefono { get => telefono; set => telefono = (Regex.IsMatch(value,Rglas_Negocio.regex_telefono)) ? value : throw new Exception (" Error en formato del telefono"); }
        public override string ToString()
        {
            return 
                   $"NOMBRE:   {nombre}\n" +
                   $"ID:       {id}\n" +
                   $"CORREO:   {correo}\n" +
                   $"TELÉFONO: {telefono}";
        }
    }
}
