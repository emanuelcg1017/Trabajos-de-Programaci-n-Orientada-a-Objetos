using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class Casco: DecoradorPersonaje
	{
		public Casco(IPersonaje personaje) : base(personaje) { }

		public override int ObtenerDefensa()
		{
			return base.ObtenerDefensa() + 3;
		}

		public override string Descripcion()
		{
			return base.Descripcion() + ", Casco";
		}
	}
}
