using System;
using MonoGame.Extended;

namespace RetroEngine;

/// <inheritdoc cref="IReactableCollidable"/>
/// <typeparam name="T">Type of shape for the collider.</typeparam>
public class ReactiveCollider<T>: ColliderComponent<T>, IReactableCollidable
	where T : struct, IShapeF
{
	public override bool IsTrigger { get; set; }
	public override bool IsStatic => false;
	public event Action<CollisionEventArgs>? OnCollisionEv;

	public ReactiveCollider() : this(default) { }
	public ReactiveCollider(T shape)
	{
		Shape = shape;
	}

	void IReactableCollidable.OnCollision(CollisionEventArgs collisionInfo)
	{
		if (IsTrigger || collisionInfo.Other.IsTrigger)
		{
			OnCollisionEv?.Invoke(collisionInfo);
			return;
		}

		var penVec = collisionInfo.PenetrationVector;

		//if both objects are not static: displace each object by half the PenetrationVector.
		if (!IsStatic && !collisionInfo.Other.IsStatic)
			GameObject.Position += penVec * .5f;
		else
			GameObject.Position += penVec;

		OnCollisionEv?.Invoke(collisionInfo);
	}
}
