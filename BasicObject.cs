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
			Renderer = this.AddComponent<Renderer>(fileName);
            CreateBody(Renderer.Extents);
        }

        public void SetTexture(string fileName)
		{
			Renderer.SetTexture(fileName);
			CreateBody(Renderer.Extents);
		}
	}
}
