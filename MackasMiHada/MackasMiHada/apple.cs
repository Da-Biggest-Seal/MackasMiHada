using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MackasMiHada;

internal class Apple
{
    private Texture2D textura;
    private Vector2 position;
    private Random random;
    public int SquareSize { get; set; }
    public Vector2 Position => position;
    
    public Apple(GraphicsDevice device, int size, Color barva)
    {
        SquareSize = size;
        random = new Random();
        
        textura = new Texture2D(device, SquareSize, SquareSize);
        Color[] dataOoBarve = new Color[SquareSize * SquareSize];
        
        for (int i = 0; i < dataOoBarve.Length; i++)
        {
            dataOoBarve[i] = barva;
        }

        textura.SetData(dataOoBarve);
    }
    
    public void Spawn(int resX, int resY, Snake snake)
    {
        bool validPosition = false;
        
        while (!validPosition)
        {
            // Generate random grid position
            int gridX = random.Next(0, resX / SquareSize);
            int gridY = random.Next(0, resY / SquareSize);
            
            position = new Vector2(gridX * SquareSize, gridY * SquareSize);
            
            // Check if position overlaps with snake
            validPosition = true;
            foreach (Vector2 segment in snake.GetSegments())
            {
                if (segment == position)
                {
                    validPosition = false;
                    break;
                }
            }
        }
    }
    
    public void Vykresli(SpriteBatch spriteBatch, Color color)
    {
        spriteBatch.Draw(textura, position, color);
    }
    
    public bool CheckCollision(Vector2 headPosition)
    {
        return position == headPosition;
    }
}