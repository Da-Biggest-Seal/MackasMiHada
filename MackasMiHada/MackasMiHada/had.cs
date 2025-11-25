using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MackasMiHada;

internal class Snake
{
    private Texture2D textura;
    public int Size { get; set; }
    public int Squares { get; private set; }
    public int SnakeWidth { get; private set; }
    public int SnakeHeight { get; private set; }
    public int SnakeMoveX { get; set; }
    public int SnakeMoveY { get; set; }

    public Snake(GraphicsDeviceManager graphics, GraphicsDevice device, int size, int snakeWidth, int snakeHeight, Color barva)
    {
        Size = size;
        SnakeWidth = snakeHeight;
        SnakeWidth = snakeWidth;
        
        textura = new Texture2D(device, Size, Size);
        Color[] dataOoBarve = new Color[Size*Size];
        
        for (int i = 0; i < dataOoBarve.Length; i++) //pro kazdej pixel nastavi barvu
        {
            dataOoBarve[i] = barva;
        }

        textura.SetData(dataOoBarve);
    }
    
    public void Vykresli(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(textura, new Vector2(SnakeWidth, SnakeHeight), Color.White);
    }

    public void Move(KeyboardState stavKlavesnice, int resX, int resY, int speed)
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

        
        SnakeWidth += SnakeMoveX;
        SnakeHeight += SnakeMoveY;
        
        SnakeWidth = Math.Clamp(SnakeWidth, 0, resX - Size);
        SnakeHeight = Math.Clamp(SnakeHeight, 0, resY - Size);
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