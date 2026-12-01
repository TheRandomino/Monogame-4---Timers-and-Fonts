using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Net.Http.Headers;

namespace Monogame_4___Timers_and_Fonts
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Rectangle window;
        SpriteFont bombFont;
        Texture2D bombTexture;
        Rectangle bombRect;
        SoundEffect boom;
        float seconds;
        bool exploded = false;
        bool disarmed = false;
        Texture2D pliersTexture;
        Rectangle pliersRect;
        SoundEffectInstance boomInstance;
        Texture2D explosion;
        Rectangle explosionRect;
        MouseState mouseState;
        MouseState prevMouseState;
        Rectangle disarmed1Rect;
        SoundEffect cutSound;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 500);
            window = new Rectangle(0, 0, 800, 500);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            this.Window.Title = "Da Bomb";
            _graphics.ApplyChanges();
            bombRect = new Rectangle(50, 50, 700, 400);
            explosionRect = new Rectangle(0, 0, 800, 500);
            pliersRect = new Rectangle(0, 0, 150, 150);
            disarmed1Rect = new Rectangle(490, 170, 300, 50);
            seconds = 5;
            
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            bombTexture = Content.Load<Texture2D>("bomb");
            boom = Content.Load<SoundEffect>("explosion");
            bombFont = Content.Load<SpriteFont>("bombFont");
            explosion = Content.Load<Texture2D>("explosionImage");
            pliersTexture = Content.Load<Texture2D>("pliers");
            cutSound = Content.Load<SoundEffect>("cut");
            boomInstance = boom.CreateInstance();
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            prevMouseState = mouseState;
            mouseState = Mouse.GetState();

            pliersRect.Y = mouseState.Y;
            pliersRect.X = mouseState.X;

            if (mouseState.LeftButton == ButtonState.Pressed && prevMouseState.LeftButton == ButtonState.Released)
            {
                if (disarmed1Rect.Contains(mouseState.Position))
                {
                    disarmed = true;
                    cutSound.Play();
                }


            }

            if (!disarmed)
                seconds -= (float)gameTime.ElapsedGameTime.TotalSeconds;


            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (seconds <= 0 && !exploded && !disarmed)
            {
                boomInstance.Play();
                exploded = true;
                seconds = 0;

            }
            if (boomInstance.State == SoundState.Stopped && exploded == true)
            {
                Exit();
            }
            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Gray);

            _spriteBatch.Begin();

            _spriteBatch.Draw(bombTexture, bombRect, Color.White);
            _spriteBatch.DrawString(bombFont, seconds.ToString("0:00"), new Vector2(270, 200), Color.Black);
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);
            if (exploded)
            {
              _spriteBatch.Draw(explosion, explosionRect, Color.White);
            }
                

            _spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
