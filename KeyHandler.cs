using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace mikey
{
    public class KeyHandler
    {
        //windows message id for hotkey
        public const int WM_HOTKEY_MSG_ID = 0x0312;
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x004;
        public const uint MOD_NOREPEAT = 0x400;
        public const int WM_HOTKEY = 0x312;
        public const int DSIX = 0x36;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private IntPtr hWnd;

        public KeyHandler(Form form)
        {
            this.hWnd = form.Handle;
        }

        public bool Register(int id, Keys key, uint modifier = 0)
        {
            return RegisterHotKey(hWnd, id, modifier, (int)key);
        }

        public void Unregister(int id)
        {
            UnregisterHotKey(hWnd, id);
        }
    }
}
