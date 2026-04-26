using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class Pechera: DecoradorPersonaje
	{
		public Pechera(IPersonaje personaje) : base(personaje) { }

		public override int ObtenerDefensa()
		{
			return base.ObtenerDefensa() + 5;
		}

		public override string Descripcion()
		{
			return base.Descripcion() + ", Pechera";
		}
	}
}
