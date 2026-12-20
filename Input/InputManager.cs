using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace MonoGameLibrary.Input;

public class InputManager
{
    /// <summary>
    /// Gets the state information of keyboard input.
    /// </summary>
    public KeyboardInfo Keyboard { get; private set; }

    /// <summary>
    /// Gets the state information of mouse input.
    /// </summary>
    public MouseInfo Mouse { get; private set; }

    /// <summary>
    /// Gets the state information of a gamepad.
    /// </summary>
    public GamePadInfo[] GamePads { get; private set; }

    /// <summary>
    /// Creates a new InputManager.
    /// </summary>
    public InputManager()
    {
        Keyboard = new KeyboardInfo();
        Mouse = new MouseInfo();

        GamePads = new GamePadInfo[4];
        for (int i = 0; i < 4; i++)
        {
            GamePads[i] = new GamePadInfo((PlayerIndex)i);
        }
    }

    /// <summary>
    /// Updates the state information for the keyboard, mouse, and gamepad inputs.
    /// </summary>
    /// <param name="gameTime">A snapshot of the timing values for the current frame.</param>
    public void Update(GameTime gameTime)
    {
        Keyboard.Update();
        Mouse.Update();

        for (int i = 0; i < 4; i++)
        {
            GamePads[i].Update(gameTime);
        }
    }

    public bool WasUpJustPressed()
    {
        for (int i = 0; i < 4; i++)
        {
            GamePadInfo gamePad = GamePads[i];
            if (gamePad.WasButtonJustPressed(Buttons.DPadUp) || gamePad.WasButtonJustPressed(Buttons.LeftThumbstickUp) || gamePad.WasButtonJustPressed(Buttons.RightThumbstickUp))
                return true;
        }
        return Keyboard.WasKeyJustPressed(Keys.Up);
    }

    public bool WasRightJustPressed()
    {
        for (int i = 0; i < 4; i++)
        {
            GamePadInfo gamePad = GamePads[i];
            if (gamePad.WasButtonJustPressed(Buttons.DPadRight) || gamePad.WasButtonJustPressed(Buttons.LeftThumbstickRight) || gamePad.WasButtonJustPressed(Buttons.RightThumbstickRight))
                return true;
        }
        return Keyboard.WasKeyJustPressed(Keys.Right);
    }

    public bool WasDownJustPressed()
    {
        for (int i = 0; i < 4; i++)
        {
            GamePadInfo gamePad = GamePads[i];
            if (gamePad.WasButtonJustPressed(Buttons.DPadDown) || gamePad.WasButtonJustPressed(Buttons.LeftThumbstickDown) || gamePad.WasButtonJustPressed(Buttons.RightThumbstickDown))
                return true;
        }
        return Keyboard.WasKeyJustPressed(Keys.Down);
    }

    public bool WasLeftJustPressed()
    {
        for (int i = 0; i < 4; i++)
        {
            GamePadInfo gamePad = GamePads[i];
            if (gamePad.WasButtonJustPressed(Buttons.DPadLeft) || gamePad.WasButtonJustPressed(Buttons.LeftThumbstickLeft) || gamePad.WasButtonJustPressed(Buttons.RightThumbstickLeft))
                return true;
        }
        return Keyboard.WasKeyJustPressed(Keys.Left);
    }
}

