using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class Juego
	{
		public void Ejecutar()
		{
			// 🔹 Personaje base
			IPersonaje personajeBase = new PersonajeBase();

			Console.WriteLine("=== Personaje Base ===");
			Console.WriteLine("Descripción: " + personajeBase.Descripcion());
			Console.WriteLine("Ataque: " + personajeBase.ObtenerAtaque());
			Console.WriteLine("Defensa: " + personajeBase.ObtenerDefensa());

			// 🔹 Personaje decorado
			IPersonaje personaje = personajeBase;

			personaje = new Casco(personaje);
			personaje = new Pechera(personaje);
			personaje = new Pantalon(personaje);
			personaje = new Espada(personaje);

			Console.WriteLine("\n=== Personaje Equipado ===");
			Console.WriteLine("Descripción: " + personaje.Descripcion());
			Console.WriteLine("Ataque: " + personaje.ObtenerAtaque());
			Console.WriteLine("Defensa: " + personaje.ObtenerDefensa());
		}
	}
}
