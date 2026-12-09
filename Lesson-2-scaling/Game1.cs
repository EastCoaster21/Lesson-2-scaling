using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Lesson_2_scaling
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Random generator;
        List<Texture2D> spawnedCars;
        List<Rectangle> carPositions;
        List<Rectangle> parkingSpots;
        int numberOfCars;

        Rectangle window;
        //Rectangle blackRect;
        //Rectangle purpCirc;
        //Rectangle redRect;

        //Rectangle topRect;
        //Rectangle halfRect;
        //Rectangle bottomRect;
        //Rectangle topCenterRect;
        Texture2D parkingSpot;
        Rectangle parkingSpotRec;

        List<Texture2D> cars;
        Texture2D carPlace;
        Texture2D redCar;
        Rectangle redCarRec;
        Texture2D greenCar;
        Rectangle greenCarRec;
        Texture2D blueCar;
        Rectangle blueCarRec;
        Texture2D yellowCar;
        Rectangle yellowCarRec;

        SpriteFont textFont;

        Texture2D rectangle;
        Texture2D circle;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;

            //blackRect = new Rectangle(200, 450, 100, 25);
            //redRect = new Rectangle(50, 500, 100, 25);
            //purpCirc = new Rectangle(250, 50, 500, 500);

            //topRect = new Rectangle(0, 0, window.Width, 15);
            //halfRect = new Rectangle(0, 100, window.Width/2, window.Height/2);
            //bottomRect = new Rectangle(0, window.Height-20, window.Width, 20);
            //topCenterRect = new Rectangle(window.Width/2, 0, window.Width/2, 20);

            generator = new Random(); 
            this.Window.Title = "Liminal Parking Lot";
            parkingSpots = new List<Rectangle>();
            spawnedCars = new List<Texture2D>();
            carPositions = new List<Rectangle>();

            numberOfCars = 15;

            _graphics.ApplyChanges();

            for (int row = 0; row < 6; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    parkingSpots.Add(new Rectangle(col * 100, row * 100, 100, 100));
                }
            }

           
            base.Initialize();// content is loaded

            cars = new List<Texture2D>() { yellowCar, redCar, greenCar, blueCar };
            List<Rectangle> availableSpots = new List<Rectangle>(parkingSpots);

            for (int i = 0; i < numberOfCars; i++)
            {
                int spot = generator.Next(availableSpots.Count);

                Rectangle selectedSpot = availableSpots[spot];

                availableSpots.RemoveAt(spot);

                int car = generator.Next(cars.Count);

                spawnedCars.Add(cars[car]);

                carPositions.Add(new Rectangle(selectedSpot.X + 25, selectedSpot.Y + 10, 50, 80));
            }


        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            textFont = Content.Load<SpriteFont>("TextFont");

            // TODO: use this.Content to load your game content here
            circle = Content.Load<Texture2D>("Circle");
            rectangle = Content.Load<Texture2D>("Rectangle");
            textFont = Content.Load<SpriteFont>("TextFont");
            parkingSpot = Content.Load<Texture2D>("space (1)");
            blueCar = Content.Load<Texture2D>("blue_car");
            yellowCar = Content.Load<Texture2D>("yellow_car");
            greenCar = Content.Load<Texture2D>("green_car");
            redCar = Content.Load<Texture2D>("red_car");
            
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.White);
            _spriteBatch.Begin();

            //_spriteBatch.Draw(rectangle, blackRect, Color.Black);
            //_spriteBatch.Draw(rectangle, redRect, Color.Red);
            //_spriteBatch.Draw(circle, purpCirc, Color.BlueViolet);
            //_spriteBatch.Draw(rectangle, topRect, Color.DeepPink);
            //_spriteBatch.Draw(rectangle, halfRect, Color.Gray);
            //_spriteBatch.Draw(rectangle, bottomRect, Color.MonoGameOrange);
            //_spriteBatch.Draw(rectangle, topCenterRect, Color.Blue);

            //_spriteBatch.DrawString(textFont, "What's Up", new Vector2(100, 100), Color.Black);

            foreach (Rectangle spot in parkingSpots)
            {
                _spriteBatch.Draw(parkingSpot, spot, Color.White);
            }

            // Draw randomly spawned cars
            for (int i = 0; i < spawnedCars.Count; i++)
            {
                _spriteBatch.Draw(spawnedCars[i],carPositions[i],Color.White);
            }

            _spriteBatch.Draw(greenCar, greenCarRec, Color.White);
            _spriteBatch.Draw(yellowCar, yellowCarRec, Color.White);
            _spriteBatch.Draw(blueCar, blueCarRec, Color.White);
            _spriteBatch.Draw(redCar, redCarRec, Color.White);

            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
