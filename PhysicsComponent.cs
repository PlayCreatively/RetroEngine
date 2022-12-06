using Microsoft.Xna.Framework;
using System;

namespace RetroEngine;

public class PhysicsComponent : Component
{
    float _gravity = 1f;
    public Vector2 velocity;
    public float GravityScalar
    {
        get => _gravity;
        set => _gravity = Math.Clamp(value, 0f, 1f);
    }

    protected override void Initialize()
    {
        UpdateOrder = 100;
    }

    protected override void Update(GameTime gameTime)
    {
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        //update velocity
        velocity += Physics.Gravity * GravityScalar * deltaTime;

        GameObject.Position += velocity * deltaTime;
    }
}
