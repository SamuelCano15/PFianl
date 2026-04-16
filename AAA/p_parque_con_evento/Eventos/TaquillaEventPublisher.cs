using System;

namespace p_parque.Clases
{
	// DELEGADO: define la firma que debe tener cualquier metodo
	// que quiera suscribirse al evento OnManillasAgotadas
	// "el metodo suscriptor debe recibir una Taquilla como parametro"
	public delegate void ManillasAgotadasHandler(Taquilla taquilla);

	// PUBLISHER: esta clase declara y dispara el evento
	// Taquilla hereda de esta clase para obtener la capacidad de publicar eventos
	public class TaquillaEventPublisher
	{
		// EVENTO: usa el delegado ManillasAgotadasHandler como tipo
		public event ManillasAgotadasHandler OnManillasAgotadas;

		// METODO PROTEGIDO: solo Taquilla y sus hijos pueden llamarlo
		// es el que realmente dispara el evento hacia los suscriptores
		protected void DispararManillasAgotadas(Taquilla taquilla)
		{
			// ?. significa "solo dispara si hay alguien suscrito"
			// Invoke envia esta taquilla como parametro al suscriptor
			OnManillasAgotadas?.Invoke(taquilla);
		}
	}
}