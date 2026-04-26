using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class Pantalon: DecoradorPersonaje
	{
		public Pantalon(IPersonaje personaje) : base(personaje) { }

		public override int ObtenerDefensa()
		{
			return base.ObtenerDefensa() + 2;
		}

		public override string Descripcion()
		{
			return base.Descripcion() + ", Pantalón";
		}
	}
}
