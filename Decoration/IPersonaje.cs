using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public interface IPersonaje
	{
		int ObtenerAtaque();
		int ObtenerDefensa();
		string Descripcion();
	}
}
