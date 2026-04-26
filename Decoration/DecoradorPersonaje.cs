using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Decoration
{
	public abstract class DecoradorPersonaje: IPersonaje
	{
		protected IPersonaje personaje;

		public DecoradorPersonaje(IPersonaje personaje)
		{
			this.personaje = personaje;
		}

		public virtual int ObtenerAtaque()
		{
			return personaje.ObtenerAtaque();
		}

		public virtual int ObtenerDefensa()
		{
			return personaje.ObtenerDefensa();
		}

		public virtual string Descripcion()
		{
			return personaje.Descripcion();
		}
	}
}

