using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MackasMiHada;

public class HadiMain : Game //TU definuj promenny
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    Snake snake;
    int sizeCtverecku;
    int snakeWidth;
    int snakeHeight;
    int snakeX;
    int snakeY;
    int gridSize;
    int resX;
    int resY;

    public HadiMain()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize() //TU jim dej hodnotu
    {
        int gridSize = 20;
        
        int resX = 800;
        int resY = resX;
        sizeCtverecku = resY / gridSize;
        
        _graphics.PreferredBackBufferWidth = resX;
        _graphics.PreferredBackBufferHeight = resY;
        _graphics.ApplyChanges();

        snakeWidth = sizeCtverecku;
        snakeHeight = 0;
        snakeX = 0;
        snakeY = 0;
        
        snake = new Snake(_graphics, GraphicsDevice, sizeCtverecku, snakeX, snakeY, snakeWidth, snakeHeight, Color.LimeGreen);
        
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
            Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        snake.Move(gameTime, Keyboard.GetState(), _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight, sizeCtverecku);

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
        
        snake.Vykresli(_spriteBatch);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}