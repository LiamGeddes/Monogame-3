using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame_3
{
    enum Screen
    {
        Intro,
        TribbleYard,
        EndGame
    }

   

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        MouseState mouseState;
        Rectangle window;

        Texture2D tribbleGreyTexture;
        Texture2D tribbleCreamTexture;
        Texture2D tribbleOrangeTexture;
        Texture2D tribbleBrownTexture;
        Texture2D tribbleIntroTexture;
        

        
        Vector2 tribbleGreySpeed;
        Vector2 tribbleCreamSpeed;
        Vector2 tribbleOrangeSpeed;
        Vector2 tribbleBrownSpeed;


        Rectangle tribbleGreyRect;
        Rectangle tribbleCreamRect;
        Rectangle tribbleOrangeRect;
        Rectangle tribbleBrownRect;

        SoundEffect tribbleCoo;

        SpriteFont spriteFont;

        KeyboardState keyboardState;

        

        Screen screen;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();

            screen = Screen.Intro;


            tribbleGreySpeed = new Vector2(2, 2);


            tribbleGreyRect = new Rectangle(300, 10, 100, 100);


            tribbleCreamSpeed = new Vector2(3, 0);
            tribbleCreamRect = new Rectangle(100, 150, 100, 100);


            tribbleOrangeSpeed = new Vector2(0, 3);
            tribbleOrangeRect = new Rectangle(500, 200, 100, 100);


            tribbleBrownSpeed = new Vector2(3, -2);
            tribbleBrownRect = new Rectangle(250, 400, 100, 100);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            tribbleGreyTexture = Content.Load<Texture2D>("tribbleGrey");
            tribbleCoo = Content.Load<SoundEffect>("tribble_Coo");

            tribbleCreamTexture = Content.Load<Texture2D>("tribbleCream");
            tribbleOrangeTexture = Content.Load<Texture2D>("tribbleOrange");
            tribbleBrownTexture = Content.Load<Texture2D>("tribbleBrown");
            tribbleIntroTexture = Content.Load<Texture2D>("tribble_intro");
            spriteFont = Content.Load<SpriteFont>("spriteFont");
        }

        protected override void Update(GameTime gameTime)
        {

            mouseState = Mouse.GetState();
            keyboardState = Keyboard.GetState();

           

            // TODO: Add your update logic here

            

            if (screen == Screen.Intro)
            {
               if (mouseState.LeftButton == ButtonState.Pressed)
                    {
                        screen = Screen.TribbleYard;
                    }
            }
            else if (screen == Screen.TribbleYard)
            {
                if (keyboardState.IsKeyDown(Keys.Escape))
                {
                    screen = Screen.EndGame;
                   
                }
                tribbleGreyRect.X += (int)tribbleGreySpeed.X;
                if (tribbleGreyRect.Right > window.Width || tribbleGreyRect.Left < 0)
                {
                    tribbleGreySpeed.X *= -1;
                    tribbleCoo.Play();
                }
                tribbleGreyRect.Y += (int)tribbleGreySpeed.Y;

                if (tribbleGreyRect.Bottom > window.Height || tribbleGreyRect.Top < 0)
                {
                    tribbleGreySpeed.Y *= -1;
                    tribbleCoo.Play();
                }

                tribbleCreamRect.X += (int)tribbleCreamSpeed.X;

                if (tribbleCreamRect.Right > window.Width || tribbleCreamRect.Left < 0)
                {
                    tribbleCreamSpeed.X *= -1;
                    tribbleCoo.Play();
                }


                tribbleOrangeRect.Y += (int)tribbleOrangeSpeed.Y;

                if (tribbleOrangeRect.Bottom > window.Height || tribbleOrangeRect.Top < 0)
                {
                    tribbleOrangeSpeed.Y *= -1;
                    tribbleCoo.Play();
                }


                tribbleBrownRect.X += (int)tribbleBrownSpeed.X;
                tribbleBrownRect.Y += (int)tribbleBrownSpeed.Y;

                if (tribbleBrownRect.Right > window.Width || tribbleBrownRect.Left < 0)
                {
                    tribbleBrownSpeed.X *= -1;
                    tribbleCoo.Play();
                }

                if (tribbleBrownRect.Bottom > window.Height || tribbleBrownRect.Top < 0)
                {
                    tribbleBrownSpeed.Y *= -1;
                    tribbleCoo.Play();
                }
            }
                base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            
            _spriteBatch.Begin();

            if (screen == Screen.Intro)
            {
                _spriteBatch.Draw(tribbleIntroTexture, new Rectangle(0, 0, window.Width, window.Height), Color.White);
                string message = "Click anywhere to start!";
                Vector2 textSize = spriteFont.MeasureString(message);

                _spriteBatch.DrawString(spriteFont, message, new Vector2((window.Width - textSize.X) / 2, (window.Height - textSize.Y) / 2), Color.White);
            }
            else if (screen == Screen.TribbleYard)
            {
                _spriteBatch.Draw(tribbleGreyTexture, tribbleGreyRect, Color.White);

                _spriteBatch.Draw(tribbleCreamTexture, tribbleCreamRect, Color.White);

                _spriteBatch.Draw(tribbleOrangeTexture, tribbleOrangeRect, Color.White);

                _spriteBatch.Draw(tribbleBrownTexture, tribbleBrownRect, Color.White);
            }
            else if (screen == Screen.EndGame)
            {
                _spriteBatch.DrawString(spriteFont, "Thanks for playing!", new Vector2(200,250), Color.White);
            }



            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
