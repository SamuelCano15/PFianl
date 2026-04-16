using System;
using System.Collections.Generic;
using System.Text;

namespace p_multiplex
{
    internal class Multiplex
    {
        private string nombre;
        private List<Sala> l_salas;
        private List<Taquilla> l_taquillas;
        private List<Venta> l_ventas;
        private List<Funcion> l_funciones;
        // modificar constructor
        public Multiplex(string nombre, List<Sala> l_salas, List<Taquilla> l_taquillas)
        {
            this.Nombre = nombre;
            this.l_salas = l_salas;
            this.l_taquillas = l_taquillas;
            this.l_ventas = new List<Venta>();
            this.l_funciones = new List<Funcion>();
        }

        //Validar

        public string Nombre { get => nombre; 
            set => nombre = value.Length >= Rglas_Negocio.nro_char_min_nom && value.Length <= Rglas_Negocio.nro_char_max_nom ?
                value.ToUpper() : throw new Exception($"La longitud del nombre del multiplex debe estar entre {Rglas_Negocio.nro_char_min_nom} y {Rglas_Negocio.nro_char_max_nom} ")
                ; }
        public List<Sala> L_salas { get => l_salas; }
        internal List<Taquilla> L_taquillas { get => l_taquillas; }
        internal List<Venta> L_ventas { get => l_ventas;  }
        internal List<Funcion> L_funciones { get => l_funciones;}

        public void ProgramarFuncion(Sala sala, Contenido contenido, DateTime horario )
        {
            int cantFuncionesSala = 0;

            foreach (Funcion f in l_funciones)
            {
                if (f.Sala == sala)
                {
                    cantFuncionesSala++;
                }
                if (f.Sala == sala && horario < f.Hora_fin && horario.Add(contenido.Duracion) > f.Hora_inicio)
                {
                    throw new Exception ($"Cruce de horarios: La sala {sala.Nro} ya está ocupada.");
                }
            }
            if (cantFuncionesSala >= Rglas_Negocio.max_funciones)
            {
                throw new Exception($"La sala {sala.Nro} ya tiene el máximo de {Rglas_Negocio.max_funciones} funciones.");
            }
            Funcion nueva = new Funcion(horario, sala, contenido);
            l_funciones.Add(nueva);
        }
        public uint TotalizarVentas()
        {
            uint total = 0;
            foreach (Venta venta in l_ventas)
            {
                total += venta.Tot_monto;
            }
            return total;
        }
        public List<Venta> VentasPorTaquilla(byte nro)
        {
            List<Venta> resultado = new List<Venta>();
            foreach (Venta venta in l_ventas)
            {
                if (venta.Nro_taquilla == nro)
                {
                    resultado.Add(venta);
                }
            }
            return resultado;
        }
        public uint VentasPorContenido(Contenido contenido)
        {
            if (contenido == null)
            {
                throw new Exception("Debe especificar un contenido válido para la consulta.");
            }
            uint total = 0;
            foreach (Venta venta in l_ventas)
            {
                foreach (Boleta boleta in venta.L_boletas)
                {
                    if(boleta.Funcion.Contenido == contenido)
                    {
                        total += boleta.Precio_final;
                    }
                }
            }
            return total;

        }
        public void ObtenerProgramacion(DateTime fecha)
        {
            Console.WriteLine($"- Programación para el día {fecha.ToShortDateString()} -");
            foreach (Funcion f in l_funciones)
            {
                if (f.Hora_inicio.Date == fecha.Date)
                {
                    Console.WriteLine($"Sala {f.Sala.Nro}: {f.Contenido.Titulo} | Inicio: {f.Hora_inicio.ToShortTimeString()}");
                }
            }
        }
        public List<Funcion> ProgramacionContenido (string titulo, byte nro_dia)
        {
           if(nro_dia< Rglas_Negocio.nro_min_dia || nro_dia > Rglas_Negocio.nro_max_dia)
            {
                throw new Exception($"La búsqueda de programación debe estar entre {Rglas_Negocio.nro_min_dia} y {Rglas_Negocio.nro_max_dia}días.");
            }
            List<Funcion> contenido = new List<Funcion>();
            DateTime f_actual = DateTime.Now;
            DateTime f_limite = f_actual.AddDays(nro_dia);
            foreach (Funcion f in l_funciones)
            {
                bool coincide_tit = f.Contenido.Titulo.ToLower().Contains(titulo.ToLower());
                bool rango_valid = f.Hora_inicio >= f_actual && f.Hora_inicio <= f_limite;
                if (coincide_tit && rango_valid)
                {
                    contenido.Add(f);
                }
            }
            return contenido;
        }
        public void RegistrarVenta(Venta venta)
        {
            if (venta == null)
            {
                throw new Exception($"No se puede registrar una venta nula ");
            }
            else
            {
                this.l_ventas.Add(venta);
            }
        }
        public override string ToString()
        {
            return
                   $"      MULTIPLEX: {nombre}               \n" +
                   $"SALAS :    {l_salas.Count}\n" +
                   $"TAQUILLAS:        {l_taquillas.Count}\n" +
                   $"FUNCIONES :   {l_funciones.Count}\n" +
                   $"RECAUDO TOTAL:    {TotalizarVentas():C}\n";
        }
    }
}
