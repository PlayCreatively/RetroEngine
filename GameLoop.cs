using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Entity;
using System;
using System.Collections.Generic;

namespace MonoGame
{
	public class GameLoop : Game
	{
		private GraphicsDeviceManager graphicsManager;
		private SpriteBatch spriteBatch;
		SpriteBatch targetBatch;
		RenderTarget2D target;
		BasicEffect BasicEffect;

		public static GameLoop Main { get; private set; }

		const int camSize = 5;
		public readonly Point resolution = new Point(80 * camSize, 45 * camSize);

		internal readonly List<GameObject> gameObjects = new List<GameObject>();
		internal readonly List<Renderer> renderers = new List<Renderer>();


		public GameLoop(Action init)
		{
			Main = this;
			graphicsManager = new GraphicsDeviceManager(this);
			Window.AllowUserResizing = true;

			Content.RootDirectory = "Content";
			IsMouseVisible = true;

			this.init = init;
		}

        readonly Action init;

		protected override void Initialize()
		{
			// TODO: Add your initialization logic here
			
			Physics.Init();
			init();

			//Initialize all gameObjects
			foreach (var gameObject in gameObjects)
			{
				gameObject.Init();
			}

			BasicEffect = new BasicEffect(GraphicsDevice)
			{
				VertexColorEnabled = true,
				//World = Matrix.CreateTranslation(-.1f, -.1f, 0),

		};
			targetBatch = new SpriteBatch(GraphicsDevice);
			target = new RenderTarget2D(GraphicsDevice, resolution.X, resolution.Y);

			

			base.Initialize();
		}

		public Texture2D Load(string name) => Content.Load<Texture2D>(name);

		protected override void LoadContent()
		{
			spriteBatch = new SpriteBatch(GraphicsDevice);

			// TODO: use this.Content to load your game content here
		}

		protected override void Update(GameTime gameTime)
		{
			Time.gameTime = gameTime;
			Time.deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

			if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
				Exit();

			Physics.World.Step(gameTime.ElapsedGameTime);
			//Physics.Iterate();

			// TODO: Add your update logic here
			foreach (var gameObject in gameObjects)
			{
				gameObject.Update(gameTime);
			}
			base.Update(gameTime);
		}

		readonly Color SKYBLUE = new Color(136, 136, 165);
		protected override void Draw(GameTime gameTime)
		{
			//Set buffer size
			graphicsManager.PreferredBackBufferWidth = resolution.X;
			graphicsManager.PreferredBackBufferHeight = resolution.Y;
			graphicsManager.ApplyChanges();


			GraphicsDevice.SetRenderTarget(target);
			GraphicsDevice.Clear(Color.Black);
			
			spriteBatch.Begin(samplerState: new SamplerState() { Filter = TextureFilter.Point });
			//Draw every renderer component according to its position
			foreach (var renderer in renderers)
			{
				spriteBatch.Draw(texture: renderer.texture2D, position: renderer.GetComponent<RigidBody>()?.Position ?? renderer.GameObject.Position - renderer.texture2D.Bounds.Center.ToVector2(), color: Color.White);
				//if (renderer.gameObject.GetComponent(out RigidBody rb))
    //            {
				//	Vector2 pos = new Vector2(rb.Position.X / GraphicsDevice.DisplayMode.Width, -rb.Position.Y / GraphicsDevice.DisplayMode.Height) * 10;
				//	//pos -= new Vector2(1000f/GraphicsDevice.DisplayMode.Width, -1000f/GraphicsDevice.DisplayMode.Height);
				//	BasicEffect.DrawRay(pos, Vector2.One*.1f);
    //            }
					//BasicEffect.DrawRay(rb.Position + renderer.texture2D.Bounds.Location.ToVector2(), new Vector2(renderer.texture2D.Width, renderer.texture2D.Height));
			}
			spriteBatch.End();

			BasicEffect.DrawRay(Vector2.Zero, Vector2.One * .1f);
			BasicEffect.DrawRay(Color.Yellow, Vector2.Zero, Vector2.UnitY * .1f);

			//set rendering back to the back buffer
			GraphicsDevice.SetRenderTarget(null);

			float scale = 1f / ((float)resolution.Y / GraphicsDevice.Viewport.Height);

			Console.WriteLine(GraphicsDevice.Viewport.Bounds.Size);
			Console.WriteLine(resolution);


			//render target to back buffer
			targetBatch.Begin(samplerState: new SamplerState { Filter = TextureFilter.Point });
			targetBatch.Draw(target, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
			targetBatch.End();

			base.Draw(gameTime);
		}
	}
}


namespace MonoGame
{

	public static class Time
	{
		public static GameTime gameTime;
		public static float deltaTime { get; internal set; }
	}

	public static class Extensions
	{

        #region Draw Overrides
        public static void DrawRay(this BasicEffect basicEffect, Vector2 start, Vector2 end)
            =>
			basicEffect.DrawLines(Color.Red, start, start + end);
        public static void DrawRay(this BasicEffect basicEffect, Color color, Vector2 start, Vector2 end)
            =>
			basicEffect.DrawLines(color, start, start + end);
        public static void DrawLines(this BasicEffect basicEffect, params Vector2[] vertices)
            =>
			basicEffect.DrawLines(Color.Red, vertices); 
        #endregion

        public static void DrawLines(this BasicEffect basicEffect, Color color, params Vector2[] vertices)
		{
			basicEffect.CurrentTechnique.Passes[0].Apply();

			int length = vertices.Length;
			VertexPositionColor[] verticies = new VertexPositionColor[length];
			short[] indecies = new short[length];
			for (short i = 0; i < length; i++)
			{
				indecies[i] = i;
				verticies[i] = new VertexPositionColor(new Vector3(vertices[i], 0f), color);
			}

			basicEffect.GraphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.LineStrip, verticies, 0, length, indecies, 0, length - 1);
		}

		public static Vector2 GetRound(this Vector2 vector2)
			=> new Vector2(MathF.Round(vector2.X), MathF.Round(vector2.Y));

		public static Point Divide(this Point point, int times) => new Point(point.X / times, point.Y / times);

		public static void Binary(ref this Vector2 vector)
		{
			vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
				? new Vector2(MathF.CopySign(1, vector.X), 0f)
				: new Vector2(0f, MathF.CopySign(1, vector.X));
		}

		public static void BinaryAbs(ref this Vector2 vector)
		{
			vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
				? Vector2.UnitX
				: Vector2.UnitY;
		}

		public static void Switch(ref this Vector2 vector)
			=> vector = new Vector2(vector.Y, vector.X);

		public static void UnitMultiply(ref this Vector2 vector, Vector2 other)
			=> vector = new Vector2(vector.X * other.X, vector.Y * other.Y);
	}
}