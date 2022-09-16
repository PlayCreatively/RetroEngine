using MonoGame.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonoGame.Entity
{


    /// <summary>
    /// Visual physics game object
    /// </summary>
    public class BasicObject : PhysicsGameObject
	{
		public Renderer Renderer { get; protected set; }

		public BasicObject(string fileName) : base(fileName)
        {
			Renderer = this.AddComponent<Renderer>();
			SetTexture(fileName);
		}

		public void SetTexture(string fileName)
		{
			Renderer.SetTexture(fileName);
			CreateBody(Renderer.Extents);
		}
	}
}
