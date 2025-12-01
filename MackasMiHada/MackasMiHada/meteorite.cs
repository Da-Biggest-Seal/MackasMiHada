using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MackasMiHada;

internal class Meteorite
{
    private Texture2D textura;
    private Vector2 position;

    public bool Active { get; private set; }
    private int squareSize;
    private int fallSpeed = 40;
    public Vector2 Position => position;

    public Meteorite(GraphicsDevice device, int size, Color color)
    {
        squareSize = size;
        Active = false;

        textura = new Texture2D(device, size, size);
        Color[] data = new Color[size * size];
        for (int i = 0; i < data.Length; i++)
            data[i] = color;

        textura.SetData(data);
    }

    public void SpawnAboveApple(Vector2 applePos)
    {
        position = new Vector2(applePos.X, -squareSize);
        Active = true;
    }

    public void Update(Vector2 applePos)
    {
        if (!Active) return;

        // fall down
        position.Y += fallSpeed;

        // stop exactly on apple
        if (position.Y >= applePos.Y)
        {
            position.Y = applePos.Y;
            Active = false; // now it's permanently stuck there
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (Active || position.Y >= 0)
            spriteBatch.Draw(textura, position, Color.DarkGray);
    }
}