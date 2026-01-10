using System.Linq;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.PD1
{
    public static class UserInput
    {
        public static KeyboardState _currentKBS, _previousKBS;
        public static MouseState _currentMS, _previousMS;

        public static void Update()
        {
            _previousKBS = _currentKBS;
            _currentKBS = Keyboard.GetState();
            _previousMS = _currentMS;
            _currentMS = Mouse.GetState();
        }

        public static bool IsKeyRelease(Keys key)
        {
            return _currentKBS.IsKeyUp(key) && _previousKBS.IsKeyDown(key);
        }

        public static Keys[] GetReleasedKeys()
        {
            return _previousKBS.GetPressedKeys().Except(_currentKBS.GetPressedKeys()).ToArray();
        }
    }
}
