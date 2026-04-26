using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class Espada: DecoradorPersonaje
	{
		public Espada(IPersonaje personaje) : base(personaje) { }

		public override int ObtenerAtaque()
		{
			return base.ObtenerAtaque() + 7;
		}

		public override string Descripcion()
		{
			return base.Descripcion() + ", Espada";
		}
	}
}
