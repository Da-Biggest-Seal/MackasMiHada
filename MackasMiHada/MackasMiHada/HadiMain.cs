using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MackasMiHada;

public class HadiMain : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    Snake snake;
    List<Apple> apples;

    List<Meteorite> meteorites;      // multiple meteorites
    List<Apple> meteorTargets;       // each meteorite has its own apple target

    int sizeCtverecku;

    int snakeWidth;
    int snakeHeight;
    int snakeX;
    int snakeY;
    int snakeLength;

    int gridSize;
    int resX;
    int resY;

    Random rnd = new Random();

    public HadiMain()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        gridSize = 20;

        resX = 800;
        resY = resX;

        sizeCtverecku = resY / gridSize;

        _graphics.PreferredBackBufferWidth = resX;
        _graphics.PreferredBackBufferHeight = resY;
        _graphics.ApplyChanges();

        snakeWidth = sizeCtverecku;
        snakeHeight = sizeCtverecku;
        snakeLength = 1;
        snakeX = 0;
        snakeY = 0;

        snake = new Snake(
            _graphics,
            GraphicsDevice,
            sizeCtverecku,
            snakeX,
            snakeY,
            snakeWidth,
            snakeHeight,
            snakeLength,
            Color.LimeGreen
        );

        // create multiple apples
        apples = new List<Apple>();
        for (int i = 0; i < 3; i++)
        {
            Apple a = new Apple(GraphicsDevice, sizeCtverecku, Color.Red);
            a.Spawn(resX, resY, snake);
            apples.Add(a);
        }

        // METEORITES
        meteorites = new List<Meteorite>();
        meteorTargets = new List<Apple>();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
    }

    protected override void Update(GameTime gameTime)
    {
        if (Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        bool isDead = snake.Move(
            gameTime,
            Keyboard.GetState(),
            _graphics.PreferredBackBufferWidth,
            _graphics.PreferredBackBufferHeight,
            sizeCtverecku
        );

        if (isDead)
            Exit();

        Vector2 snakeHead = snake.GetSegments()[0];

        // === METEORITE COLLISION KILLS THE SNAKE ===
        foreach (var m in meteorites)
        {
            if (m.Position == snakeHead)
            {
                Exit(); // dead
            }
        }

        // === APPLE EATING ===
        for (int i = 0; i < apples.Count; i++)
        {
            Apple a = apples[i];

            if (a.CheckCollision(snakeHead))
            {
                snake.AddSquare(GraphicsDevice, Color.LimeGreen);

                // 20% chance meteorite falls when new apple spawns
                bool meteorChance = rnd.NextDouble() <= 0.50;

                // respawn apple
                a.Spawn(resX, resY, snake);

                // spawn new meteorite if chance hits
                if (meteorChance)
                {
                    Meteorite m = new Meteorite(GraphicsDevice, sizeCtverecku, Color.DarkGray);
                    m.SpawnAboveApple(a.Position);

                    meteorites.Add(m);
                    meteorTargets.Add(a); // link meteor → apple target
                }
            }
        }

        // === UPDATE METEORITES ===
        for (int i = 0; i < meteorites.Count; i++)
        {
            Meteorite m = meteorites[i];
            Apple target = meteorTargets[i];

            // make meteorite fall
            m.Update(target.Position);

            // === 1) METEORITE KILLS SNAKE ===
            if (m.Position == snakeHead)
            {
                Exit();
            }

            // === 2) METEORITE LANDS ON APPLE → NEW APPLE SPAWNS ===
            // meteorite has finished falling if its Y == apple Y
            if (!m.Active && m.Position == target.Position)
            {
                // respawn the apple somewhere else
                target.Spawn(resX, resY, snake);
            }
        }

        // manual grow
        if (Keyboard.GetState().IsKeyDown(Keys.OemPlus) || Keyboard.GetState().IsKeyDown(Keys.Add))
        {
            snake.AddSquare(GraphicsDevice, Color.LimeGreen);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.White);

        _spriteBatch.Begin();

        // snake
        snake.Vykresli(_spriteBatch, Color.LimeGreen);

        // apples
        foreach (var a in apples)
            a.Vykresli(_spriteBatch, Color.Red);

        // meteorites
        foreach (var m in meteorites)
            m.Draw(_spriteBatch);

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
