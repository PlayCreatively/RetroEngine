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
	IGameObject? Parent { get; set; }
}

public interface IEnableable
{
    bool Enabled { get; set; }
	event EventHandler<EventArgs> EnabledChanged;
}

public interface IDisposeBroadcaster: IDisposable
{
    event Action OnDispose;
}

public interface IGameObject : IHasPosition, IHasParent, IHasLayerFlag, IDisposeBroadcaster
{
	string Name { get; }
	bool Enabled { get; set; }
	event EventHandler<EventArgs> EnabledChanged;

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
	public virtual bool Enabled
	{
		get => Parent != null ? (Parent.Enabled && _enabled) : _enabled;
		set
		{
			if(value != _enabled)
			{
				_enabled = value;
				EnabledChanged?.Invoke(this, EventArgs.Empty);
			}
		}
	}
	bool _enabled = true;
	void OnParentEnableChanged(object? sender, EventArgs args)
	{
		if(_enabled)
			EnabledChanged?.Invoke(sender, args);
	}

    public event EventHandler<EventArgs> EnabledChanged;
    public event Action OnDispose;

    IGameObject? _parent;
    public IGameObject? Parent
	{
		get => _parent;
		set
		{
			// if assigning same parent
			if (value == _parent)
				return;
			// if already has a parent
			if(_parent != null)
			{
                _parent.EnabledChanged -= OnParentEnableChanged;
				_parent.OnDispose -= Dispose;
				_parent = null;
			}
			// if assigning a non null parent
			if(value != null)
			{
				_parent = value;
				_parent.EnabledChanged += OnParentEnableChanged;
                _parent.OnDispose += Dispose;

            }

        }
    }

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
		OnDispose?.Invoke();

		while (components.Count > 0)
			components[0].Dispose();
		components.Clear();

		Parent = null;

		GC.SuppressFinalize(this);
    }

    public GameObject(string name)
	{
		this.name = name;
	}

	public GameObject(string name, params IComponent[] components) : this(name)
	{
		for (int i = 0; i < components.Length; i++)
			components[i].Initialize(this);
	}
}
