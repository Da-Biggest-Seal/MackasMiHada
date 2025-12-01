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

    public int SquareSize { get; set; }
    public int Squares { get; private set; }
    public int SnakeWidth { get; private set; }
    public int SnakeHeight { get; private set; }
    public int SnakeMoveX { get; set; }
    public int SnakeMoveY { get; set; }

    public int SnakeLength { get; private set; }
    public double moveTimer { get; private set; }
    public double moveDelay { get; private set; }
    public List<Vector2> GetSegments() { return segments; }

    public Snake(GraphicsDeviceManager graphics, GraphicsDevice device, int size, int snakeX, int snakeY,
        int snakeWidth, int snakeHeight, int snakeLength, Color barva)
    {
        SquareSize = size;
        SnakeWidth = snakeWidth;
        SnakeHeight = snakeHeight;
        SnakeLength = snakeLength;

        moveTimer = 0;
        moveDelay = 0.15;

        SnakeMoveX = 0;
        SnakeMoveY = 0;

        textura = new Texture2D(device, SquareSize, SquareSize);
        Color[] dataOoBarve = new Color[SquareSize * SquareSize];

        for (int i = 0; i < dataOoBarve.Length; i++)
        {
            dataOoBarve[i] = barva;
        }

        textura.SetData(dataOoBarve);

        segments = new List<Vector2>();
        segments.Add(new Vector2(SnakeWidth, SnakeHeight));

        Squares = 1;
    }

    public void Vykresli(SpriteBatch spriteBatch, Color color)
    {
        foreach (Vector2 segment in segments)
        {
            spriteBatch.Draw(textura, segment, color);
        }
    }

    private bool justAddedSegment = false;

    public bool Move(GameTime gameTime, KeyboardState stavKlavesnice, int resX, int resY, int speed)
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

        if (moveTimer >= moveDelay)
        {
            // Move body segments - each segment moves to where the one in front was
            for (int i = segments.Count - 1; i >= 1; i--)
            {
                segments[i] = segments[i - 1];
            }

            // Move head
            SnakeWidth += SnakeMoveX;
            SnakeHeight += SnakeMoveY;

            // Check if hit border
            if (SnakeWidth < 0 || SnakeWidth >= resX || SnakeHeight < 0 || SnakeHeight >= resY)
            {
                return true; // Snake is dead
            }

            segments[0] = new Vector2(SnakeWidth, SnakeHeight);

            // Check if head collides with any body segment (skip if just added a segment)
            if (!justAddedSegment)
            {
                for (int i = 1; i < segments.Count; i++)
                {
                    if (segments[0] == segments[i])
                    {
                        return true; // Snake hit itself - dead
                    }
                }
            }

            justAddedSegment = false;
            moveTimer = 0;
        }

        return false; // Snake is alive
    }

    public void AddSquare(GraphicsDevice device, Color barva)
    {
        SnakeLength++;

        if (segments.Count > 0)
        {
            segments.Add(segments[segments.Count - 1]);
            justAddedSegment = true;
        }
    }
}