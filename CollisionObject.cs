using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Xna.Framework;
using MonoGame.Entity;
using MonoGame.Extended;
using MonoGame.Extended.Collisions;

namespace MonoGame
{
    public class CollisionTargetComponent : Component, ICollisionActor
    {
        internal static CollisionComponent CollisionComponent = new (new RectangleF(0,0, GameLoop.MapWidth, GameLoop.MapHeight));

        public IShapeF Shape { get; set; }
        public bool IsStatic { get; set; }

        public override void Update(GameTime gameTime)
        {
            //Console.WriteLine(GameObject.Name + " " + Shape.Position);
            Shape.Position = GameObject.Position;
        }

        protected override void Start()
        {
            CollisionComponent.Insert(this);

            Console.WriteLine(Enabled);
        }

        protected override void OnEnabledChanged(object sender, EventArgs args)
        {
            if(Enabled)
                CollisionComponent.Insert(this);
            else
                CollisionComponent.Remove(this);
        }

        public void OnCollision(CollisionEventArgs collisionInfo)
        {
            Console.WriteLine("colliosion");

            if(!IsStatic)
                Position -= collisionInfo.PenetrationVector;

            //if both objects are not static: displace each object by half the PenetrationVector
            else if (collisionInfo.Other is CollisionTargetComponent collisionTarget)
                if(collisionTarget.IsStatic != false)
                    Position -= collisionInfo.PenetrationVector * .5f;
        }
    }
}
