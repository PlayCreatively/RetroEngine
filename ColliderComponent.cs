using System;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace RetroEngine;

/// <summary>
/// Simple generic collider that's static by default and does nothing on collision.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ColliderComponent<T>: Component, ICollidable
	where T : struct, IShapeF
{
	public virtual bool IsTrigger { get; set; }

	public virtual bool IsStatic => true;

	public virtual int LayerFlag
	{
		get => GameObject.LayerFlag;
		set => GameObject.LayerFlag = value;
	}

	public bool HasLayer => LayerFlag != 0;
	public bool HasCustomMask => CustomMask != int.MaxValue;

	public virtual int CustomMask { get; set; } = int.MaxValue;
	public virtual int Mask
	{
		get => HasCustomMask ? CustomMask : HasLayer ? Physics.GetLayerFlagMask(LayerFlag) : int.MaxValue;
	}

	/// <summary>
	/// Offset of the collider from the GameObject.
	/// </summary>
	public Vector2 Offset
	{
		get => shape.Position;
		set => shape.Position = value;
	}
	private T shape;
	public T Shape
	{
		get => shape;
		set => shape = value;
	}
	IShapeF ICollidable.Shape => shape;

	/// <summary>
	/// World position of the <typeparamref name="T"/>.
	/// <code>GameObject.Position + Offset </code>
	/// Setting this will move the whole GameObject in relation to the <typeparamref name="T"/>.
	/// <br/>
	/// The offset will stay the same.
	/// </summary>
	public override Vector2 Position
	{
		get => GameObject.Position + Offset;
		set => GameObject.Position = value - Offset;
	}

	protected override void Dispose(bool disposing)
	{
		if (true)
		{
			Collider.RemoveFromSimulation(this);
		}
	}

	protected override void Initialize()
	{
		Collider.AddToSimulation(this);
	}

	protected override void OnEnabledChanged(object sender, EventArgs args)
	{
		//if (Enabled)
		//    Collider.AddToSimulation(this);
		//else
		//    Collider.RemoveFromSimulation(this);
	}
}
