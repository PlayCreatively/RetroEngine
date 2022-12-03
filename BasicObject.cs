namespace RetroEngine;

/// <summary>
/// Visual physics game object
/// </summary>
public class BasicObject : PhysicsGameObject
{
	public SpriteRenderer Renderer { get; protected set; }

	public BasicObject(string fileName) : base(fileName)
    {
		Renderer = this.AddComponent<SpriteRenderer>(fileName);
    }

    public void SetTexture(string fileName)
	{
		Renderer.SetTexture(fileName);
	}
}
