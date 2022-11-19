using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Entity;
using MonoGame.Extended;
using MonoGame.Extended.Sprites;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace MonoGame
{
    public class GameLoop : Game
	{
		readonly GraphicsDeviceManager _graphics;
		private SpriteBatch _spriteBatch;
		private SpriteBatch _canvasBatch;
		RenderTarget2D target;

		public static GameLoop Main { get; private set; }

		//960x540
		//640x360
		//480x270
		//384x216
		//320x180
		//240x135
		//192x108
		//160x90
		//128x72
		//96x54
		//80x45
		//64x36
		//48x27
		//32x18

		//Link to the past: 256 × 224 | 30 tiles
		//Other             320 x 180 | 31.25 tiles
		//63 / 72
		//4:3.5
		public const int
			MapWidth = 320-16*5,
			MapHeight = 180;

		//const int camSize = 1;
		const int defaultWindowSize = 4;
		readonly Color backgroundColor;

		internal readonly List<Renderer> renderers = new ();


		public Action OnStart;

		public GameLoop(Action onStart, Color? backgroundColor = null): base()
		{
			
			this.OnStart = onStart;
			Main = this;
			_graphics = new GraphicsDeviceManager(this);
			Window.AllowUserResizing = true;
			IsMouseVisible = true;

			Content.RootDirectory = "Content";

			Units.resolution = new Point(MapWidth, MapHeight);
			Units.PixelsPerUnit = 8;

			this.backgroundColor = backgroundColor ?? Color.Black;
		}

		protected override void Initialize()
		{

			////Initialize all gameObjects
			//foreach (var gameObject in gameObjects)
			//{
			//	gameObject.Initialize();
			//}


			Window.ClientSizeChanged += (e, x) => ResizeCanvas();

			_graphics.PreferredBackBufferWidth = MapWidth * defaultWindowSize;
			_graphics.PreferredBackBufferHeight = MapHeight * defaultWindowSize;
			_graphics.ApplyChanges();
			Window.AllowUserResizing = true;
			ResizeCanvas();

			
			base.Initialize();
		}

		public Texture2D Load(string name) => Content.Load<Texture2D>(name);

		protected override void LoadContent()
		{
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _canvasBatch = new SpriteBatch(GraphicsDevice);
            target = new RenderTarget2D(GraphicsDevice, Units.resolution.X, Units.resolution.Y);
			CollisionTargetComponent.CollisionComponent.Initialize();

            // TODO: use this.Content to load your game content here
            OnStart?.Invoke();

		}

		bool fullscreenInput;
		static bool GetFullscreenInput => Keyboard.GetState().IsKeyDown(Keys.Enter) || Keyboard.GetState().IsKeyDown(Keys.F);
		static bool GetExitInput => GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape);
		protected override void Update(GameTime gameTime)
		{
			Time.gameTime = gameTime;
			Time.deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
			Physics.World.Step(gameTime.ElapsedGameTime);
			CollisionTargetComponent.CollisionComponent.Update(gameTime);

			if (GetExitInput)
				Exit();
			if (fullscreenInput == false & (fullscreenInput = GetFullscreenInput))
				SetFullscreen(!_graphics.IsFullScreen);

			base.Update(gameTime);
		}

		public void SetFullscreen(bool fullscreen)
		{
			Window.BeginScreenDeviceChange(fullscreen);
			_graphics.HardwareModeSwitch = false;
			_graphics.IsFullScreen = fullscreen;
            if (fullscreen)
			{
				DisplayMode curDisplayMode = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode;

                _graphics.PreferredBackBufferWidth = curDisplayMode.Width;
				_graphics.PreferredBackBufferHeight = curDisplayMode.Height;
                
            }
            else
			{
				_graphics.PreferredBackBufferWidth = MapWidth * defaultWindowSize;
				_graphics.PreferredBackBufferHeight = MapHeight * defaultWindowSize;
			}

			_graphics.ApplyChanges();
		}

		Vector2 canvasDif;
		float canvasScale;
		readonly SamplerState pointSampler = new SamplerState() { Filter = TextureFilter.Point };
		void ResizeCanvas()
		{
			if (!_graphics.IsFullScreen && Window.ClientBounds.Width < Units.resolution.X || Window.ClientBounds.Height < Units.resolution.Y)
			{
				_graphics.PreferredBackBufferWidth = Math.Max(Window.ClientBounds.Width, Units.resolution.X);
				_graphics.PreferredBackBufferHeight = Math.Max(Window.ClientBounds.Height, Units.resolution.Y);
				_graphics.ApplyChanges();
			}

			float heightScale = Window.ClientBounds.Height / Units.resolution.Y;
			float widthScale = Window.ClientBounds.Width / Units.resolution.X;
			canvasScale = _graphics.IsFullScreen ? GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / Units.resolution.Y : Math.Min(heightScale, widthScale);
			canvasScale = Math.Max(canvasScale, 1f);

			canvasDif = new Vector2(Window.ClientBounds.Width, Window.ClientBounds.Height) - Units.resolution.ToVector2() * canvasScale;
			canvasDif.X = MathF.Floor(canvasDif.X / 16f) * 16f;
			canvasDif.Y = MathF.Floor(canvasDif.Y / 16f) * 16f;
		}

		protected override void Draw(GameTime gameTime)
		{
			GraphicsDevice.SetRenderTarget(target);
			GraphicsDevice.Clear(backgroundColor);
			//GraphicsDevice.PresentationParameters.BackBufferHeight = 1;
			

			base.Draw(gameTime);

			var camPos = Camera.position.PixelUnits();
			camPos.Y = -camPos.Y;

            var translationMatrix = Matrix.CreateTranslation(new Vector3(-camPos + new Vector2(MapWidth, MapHeight) * .5f, 0f));
			var finalMatrix = Matrix.CreateScale(1, -1, 1) * translationMatrix;
				
            _spriteBatch.Begin(samplerState: pointSampler, transformMatrix: finalMatrix, rasterizerState: new RasterizerState() { CullMode = CullMode.None });
			SpriteEffects spriteEffect;

#if DEBUG
            ///Draw Grid///
			///Draws grid in world space
            int halfWidth = MapWidth / 2;
            int halfHeight = MapHeight / 2;


			for (int i = 0; i < MapHeight / Units.PixelsPerUnit + 1; i++)
			{
				int yPos = 
					(int)(Camera.position.Y) * Units.PixelsPerUnit + 
					-halfHeight +
					i * Units.PixelsPerUnit;

				Color lineColor = backgroundColor * 1.2f; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

				_spriteBatch.DrawLine(new Vector2(Camera.position.X * Units.PixelsPerUnit - halfWidth, yPos), MapWidth, 0f, lineColor);
			}
			for (int i = 0; i < MapWidth / Units.PixelsPerUnit + 1; i++)
			{
				int xPos = 
					(int)(Camera.position.X) * Units.PixelsPerUnit + 
					-halfWidth +
					i * Units.PixelsPerUnit;

				Color lineColor = backgroundColor * 1.2f; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

				_spriteBatch.DrawLine(new Vector2(xPos, Camera.position.Y * Units.PixelsPerUnit - halfHeight), MapHeight, 90f * (MathF.PI / 180f), lineColor);
			}
#endif


			//Draw every renderer component according to its position
			foreach (var renderer in renderers)
			{
				Vector2 boundsExtents = renderer.texture2D.Bounds.Center.ToVector2();

				//TODO: this flip offset might be a bad idea
                var pos = (renderer.Position + renderer.offset) * Units.Unit2Pixel;

				//pos.Y = MathF.Round(pos.Y);
				//pos.X = MathF.Round(pos.X);

				spriteEffect = 0;
				if (renderer.flipX)
					spriteEffect |= SpriteEffects.FlipHorizontally;
				if (!renderer.flipY)
					spriteEffect |= SpriteEffects.FlipVertically;
                _spriteBatch.Draw(renderer.texture2D, pos, null, renderer.color, 0f, boundsExtents, renderer.Scale, spriteEffect, .5f);
			}



#if !DEBUG
            _spriteBatch.End();
#else
			//Draw colliders
            foreach (var item in CollisionTargetComponent.CollisionComponent.CollisionActors.Values)
            {
				if (item.Target.Shape is RectangleF rectangle)
				{
					var rectangleInPixelSpace = new RectangleF(
						rectangle.X * Units.Unit2Pixel,
                        rectangle.Y * Units.Unit2Pixel,
                        rectangle.Width * Units.Unit2Pixel,
                        rectangle.Height * Units.Unit2Pixel
					);
					_spriteBatch.DrawRectangle(rectangleInPixelSpace, Color.Orange);
				}
				else if (item.Target.Shape is CircleF circle)
				{
					var circleInPixelSpace = new CircleF((Vector2)circle.Center * Units.PixelsPerUnit, circle.Radius * Units.PixelsPerUnit);
					_spriteBatch.DrawCircle(circleInPixelSpace, (int)(circle.Radius * 8f), Color.Orange);
				} 
            }

            //draw camera cursor
            _spriteBatch.DrawRectangle(new RectangleF(Camera.position * Units.PixelsPerUnit + new Vector2(-1f, 1f), new Size2(2, 2)), new Color(Color.Red * .7f, 1f));

            //Draw Lines
            while (Debug.drawCommands.TryPop(out var draw))
				draw(_spriteBatch);

			while (Debug.spriteDrawCommands[0].TryPop(out var draw))
                draw(_spriteBatch);

            _spriteBatch.End();

            _spriteBatch.Begin(samplerState: pointSampler, transformMatrix: Matrix.CreateTranslation(new Vector3(new Vector2(MapWidth, MapHeight) * .5f, 0f)));
            while (Debug.spriteDrawCommands[1].TryPop(out var draw))
                draw(_spriteBatch);
            _spriteBatch.End();

#endif


			//set rendering back to the back buffer
			GraphicsDevice.SetRenderTarget(null);

			//render target to back buffer
			_canvasBatch.Begin(samplerState: pointSampler);
			_canvasBatch.Draw(target, canvasDif * .5f, null, Color.White, 0f, Vector2.Zero, canvasScale, SpriteEffects.None, 0f);
			_canvasBatch.End();

		}
	}
}