using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;
using System.Collections.Generic;

namespace RetroEngine;

public interface IRequire<T> : IRequire where T : IComponent
{
	T AssignRequired { set; }
}

public interface IRequire<T, G> : IRequire where T : IComponent
{
	void AssignRequired((T, G) required);
}

public interface IRequire : IComponent
{

}


public interface IInitialize
{
	void Initialize();
}
public interface IHasPosition: IMovable { }
public interface IHasParent
{
	Vector2 LocalPosition { get; set; }
	IGameObject? Parent { get; }
}

public interface IGameObject : IHasPosition, IHasParent, IHasLayerFlag, IDisposable
{
	string Name { get; }
	bool Enabled { get; set; }
	IReadOnlyList<IComponent> Components { get; }
	/// <summary>
	/// Internal list of components
	/// </summary>
    internal List<IComponent> ComponentsIn { get; }

}


public class GameObject : IGameObject
{
	readonly string name;
	public string Name => name;

	/// <summary>
	/// Overrides containing <see cref="Component"/>s' enabled state.
	/// </summary>
	public bool Enabled { get; set; } = true;

    public IGameObject? Parent { get; set; }

	public int LayerFlag { get; set; }

	/// <summary>
	/// Gets position relative to its parent; world position if no parent.
	/// </summary>
	public Vector2 LocalPosition { get; set; }
	public Vector2 Position
	{
		get => Parent == null ? LocalPosition : Parent.Position + LocalPosition;
		set => LocalPosition = Parent == null ? value : value - Parent.Position;
	}

	readonly List<IComponent> components = new ();
	public IReadOnlyList<IComponent> Components => components;
	List<IComponent> IGameObject.ComponentsIn => components;

    public override string ToString() => name;

    public virtual void Dispose()
    {
		
		GC.SuppressFinalize(this);
    }

    public GameObject(string name)
	{
		this.name = name;
	}

	public GameObject(string name, params IComponent[] components) : this(name)
	{
		this.components = new (components);
	}
}
