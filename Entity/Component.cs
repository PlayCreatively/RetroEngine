using Microsoft.Xna.Framework;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace RetroEngine.Entity;

public interface IComponent: IGameComponent, IUpdateable, ILateUpdateable, IHasPosition
{
	new bool Enabled { get; set; }
	string Tag
	{
		get => GameObject.Tag;
		set => GameObject.Tag = value;
	}
	IGameObject GameObject { get; }
	internal void Dispose();
	void Initialize(IGameObject gameObject);
}

public interface ILateUpdateable: IUpdateable
{
	void LateUpdate(GameTime gameTime);
}

public abstract class Component: IComponent
{
	[DisallowNull]
	internal IGameObject? gameObject;
	public virtual IGameObject GameObject => gameObject!;

	public string Tag
	{
		get => GameObject.Tag;
		set => GameObject.Tag = value;
	}

	public virtual Vector2 Position
	{
		get => GameObject.Position;
		set => GameObject.Position = value;
	}

	private bool _enabled = true;

	private int _updateOrder;

	public GameLoop Game { get; private set; }

	/// <summary>
	/// Determines if the component gets updated.
	/// <br/>
	/// NB! Component is disabled if <see cref="GameObject.Enabled"/> is.
	/// </summary>
	public bool Enabled
	{
		get => _enabled && GameObject.Enabled;
		set
		{
			if (_enabled != value)
			{
				_enabled = value;
				if (GameObject.Enabled)
					OnEnabledChanged(this, EventArgs.Empty);
			}
		}
	}

	public int UpdateOrder
	{
		get
		{
			return _updateOrder;
		}
		set
		{
			if (_updateOrder != value)
			{
				_updateOrder = value;
				OnUpdateOrderChanged(this, EventArgs.Empty);
			}
		}
	}

	public event EventHandler<EventArgs>? EnabledChanged;

	public event EventHandler<EventArgs>? UpdateOrderChanged;

	void OnGameObjectEnableChanged(object? sender, EventArgs args)
	{
		if (_enabled)
			EnabledChanged?.Invoke(sender, args);
	}

	public Component(GameLoop game)
	{
		Game = game;
	}
	public Component() : this(GameLoop.Main) { }

	void IGameComponent.Initialize() => Initialize();
	protected virtual void Initialize() { }

	void IComponent.Initialize(IGameObject gameObject)
	{
		if (this.gameObject != null)
			throw new Exception($"Trying to assign Component: {GetType()} to {gameObject} when already assigned to {this.gameObject}");

		this.gameObject = gameObject;
		gameObject.ComponentsIn.Add(this);
		Game.Components.Add(this);
		gameObject.EnabledChanged += OnGameObjectEnableChanged;
		Initialize();
	}

	void IUpdateable.Update(GameTime gameTime) => Update(gameTime);
	protected virtual void Update(GameTime gameTime) { }

	void ILateUpdateable.LateUpdate(GameTime gameTime) => LateUpdate(gameTime);
	protected virtual void LateUpdate(GameTime gameTime) { }

	protected virtual void OnUpdateOrderChanged(object sender, EventArgs args)
	{
		UpdateOrderChanged?.Invoke(sender, args);
	}

	protected virtual void OnEnabledChanged(object sender, EventArgs args)
	{
		EnabledChanged?.Invoke(sender, args);
	}

	protected virtual void Dispose()
	{
		Enabled = false;
		gameObject!.EnabledChanged -= OnGameObjectEnableChanged;
		EnabledChanged = null;
		UpdateOrderChanged = null;
		gameObject.ComponentsIn.Remove(this);
		gameObject = null!;
		Game.Components.Remove(this);
		Game = null!;
		GC.SuppressFinalize(this);
	}

	void IComponent.Dispose() => Dispose();
}
