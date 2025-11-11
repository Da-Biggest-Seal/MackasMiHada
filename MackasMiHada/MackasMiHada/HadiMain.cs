using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace MackasMiHada;

public class HadiMain : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    
    Snake snake;

    public HadiMain()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        int plocha = 20;
        
        int resX = 800;
        int resY = resX;
        
        int size = resY / plocha;
        int ctverecky = 1;
        
        _graphics.PreferredBackBufferWidth = resX;
        _graphics.PreferredBackBufferHeight = resY;
        _graphics.ApplyChanges();

        int snakeX = size;
        int snakeY = 0;
        
        snake = new Snake(_graphics, GraphicsDevice, resX, resY, size, ctverecky, snakeX, snakeY, Color.LimeGreen);
        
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

        snake.Move(Keyboard.GetState(), _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight, snake.Size, 4, snake.SnakeMoveX, snake.SnakeMoveY);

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