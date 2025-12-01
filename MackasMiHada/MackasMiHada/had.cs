using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MackasMiHada;

internal class Snake
{
    private Texture2D textura;
    private List<Vector2> segments;
    public int Size { get; set; }
    public int Squares { get; private set; }
    public int SnakeX { get; private set; }
    public int SnakeY { get; private set; }
    public int SnakeWidth { get; private set; }
    public int SnakeHeight { get; private set; }
    public int SnakeMoveX { get; set; }
    public int SnakeMoveY { get; set; }
    public double moveTimer { get; private set; }
    public double moveDelay { get; private set; }

    public Snake(GraphicsDeviceManager graphics, GraphicsDevice device, int size,int snakeX, int snakeY, int snakeWidth, int snakeHeight, Color barva)
    {
        Size = size;
        SnakeX = snakeX;
        SnakeY = snakeY;
        SnakeWidth = snakeWidth;
        SnakeHeight = snakeHeight;
        
        moveTimer = 0;
        moveDelay = 0.15;
        
        textura = new Texture2D(device, Size, Size);
        Color[] dataOoBarve = new Color[Size*Size];
        
        for (int i = 0; i < dataOoBarve.Length; i++) //pro kazdej pixel nastavi barvu
        {
            dataOoBarve[i] = barva;
        }

        textura.SetData(dataOoBarve);

        segments = new List<Vector2>();
        segments.Add(new Vector2(SnakeWidth, SnakeHeight));
        Squares = 1;
    }
    
    public void Vykresli(SpriteBatch spriteBatch)
    {
        foreach (Vector2 segment in segments)
        {
            spriteBatch.Draw(textura, segment, Color.White); 
        }
    }

    public void Move(GameTime gameTime, KeyboardState stavKlavesnice, int resX, int resY, int speed)
    {
        if (stavKlavesnice.IsKeyDown(Keys.W))
        {
            SnakeMoveY = -speed;
            SnakeMoveX = 0;
        }

        if (stavKlavesnice.IsKeyDown(Keys.S))
        {
            SnakeMoveY = speed;
            SnakeMoveX = 0;
        }

        if (stavKlavesnice.IsKeyDown(Keys.A))
        {
            SnakeMoveX = -speed;
            SnakeMoveY = 0;
        }

        if (stavKlavesnice.IsKeyDown(Keys.D))
        {
            SnakeMoveX = speed;
            SnakeMoveY = 0;
        }

        moveTimer += gameTime.ElapsedGameTime.TotalSeconds;
        Console.WriteLine(moveTimer);
        Console.WriteLine(moveDelay);

        if (moveTimer >= moveDelay)
        {
            SnakeWidth += SnakeMoveX;
            SnakeHeight += SnakeMoveY;
            moveTimer = 0;

            SnakeWidth = Math.Clamp(SnakeWidth, 0, resX - Size);
            SnakeHeight = Math.Clamp(SnakeHeight, 0, resY - Size);
        }
    }

    public void AddSquare(GraphicsDevice device, Color barva)
    {
        Squares ++;

        textura = new Texture2D(device, Squares * Size, Size);
        Color[] dataOoBarve = new Color[(Squares * Size) * Size];

        for (int i = 0; i < dataOoBarve.Length; i++)
            dataOoBarve[i] = barva;

        textura.SetData(dataOoBarve);
    }
}