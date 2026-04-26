using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public class PersonajeBase: IPersonaje
	{
		public int ObtenerAtaque()
		{
			return 10;
		}

		public int ObtenerDefensa()
		{
			return 5;
		}

		public string Descripcion()
		{
			return "Personaje base";
		}
	}
}
