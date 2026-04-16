using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Taquillero : Persona
    {
        private string cod_interno;

        public Taquillero(string nombre, int id, string correo, string telefono) : base(nombre, id, correo, telefono)
        {
            this.cod_interno = GenerarCodigo();
        }

        public string Cod_interno { get => cod_interno; }

        private string GenerarCodigo()
        {
            Random r= new Random();
            long nro = r.NextInt64(1000000, 100000000);
           return $"TQ-{nro}";
        }
        public override string ToString()
        {
            return base.ToString() +
                   $"\nTaquillero\n " +
                   $"CÓDIGO:   {cod_interno}";
        }
    }   
}
