using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UV7_MacroKey
{
    public class TrayApplicationContext : ApplicationContext
    {
        private NotifyIcon icon;
        private bool enabled = true;

        private LowLevelKeyboardHook kbhook;

        public TrayApplicationContext()
        {
            icon = new NotifyIcon();
            icon.Icon = Properties.Resources.Active;
            icon.MouseClick += MouseClick;
            icon.Text = Application.ProductName;
            icon.ContextMenu = new ContextMenu(new MenuItem[]
            {
                new MenuItem(Application.ProductName) { Enabled = false },
                new MenuItem("-"),
                new MenuItem("Show Properties", ShowProperties),
                new MenuItem("Enabled", EnableDisable) { Checked = true },
                new MenuItem("-"),
                new MenuItem("Exit", Exit)
            });

            kbhook = new LowLevelKeyboardHook();
            kbhook.OnKeyPressed += KeyPressed;
            kbhook.OnKeyUnpressed += KeyUnpressed;
            kbhook.HookKeyboard();

            icon.Visible = true;
        }

        private void MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ShowProperties(sender, e);
            }
        }

        private void ShowProperties(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Form_main>().Count() > 0)
            {
                Application.OpenForms.OfType<Form_main>().First().Focus();
            }
            else
            {
                Form_main f = new Form_main();
                f.Show();
            }
        }

        private void EnableDisable(object sender, EventArgs e)
        {
            enabled = !(enabled);
            icon.ContextMenu.MenuItems[3].Checked = enabled;
            
            if (enabled)
            {
                kbhook.HookKeyboard();
                icon.Icon = Properties.Resources.Active;
            }
            else
            {
                kbhook.UnHookKeyboard();
                icon.Icon = Properties.Resources.Inactive;
            }
        }

        private void Exit(object sender, EventArgs e)
        {
            icon.Visible = false;
            Application.Exit();
        }

        private void KeyPressed(object sender, KeyEventArgs e)
        {
            Log($"{Environment.NewLine}Key Pressed: Code: {e.KeyCode}, Data: {e.KeyData}, Value: {e.KeyValue}");

            foreach (FileInfo file in new DirectoryInfo(Application.StartupPath).GetFiles())
            {
                if (e.KeyCode.ToString().Equals(Path.GetFileNameWithoutExtension(file.Name)))
                {
                    Log($"{Environment.NewLine}Found file for KeyCode: {file.Name}");
                    try
                    {
                        Process.Start(file.FullName);
                        Log($"{Environment.NewLine}Executed file {file.Name}");
                    }
                    catch
                    {
                        Log($"{Environment.NewLine}ERROR: File {file.Name} could not be executed");
                    }
                }
            }
        }

        private void KeyUnpressed(object sender, KeyEventArgs e)
        {
            Log($"{Environment.NewLine}Key UNpressed: Code: {e.KeyCode}, Data: {e.KeyData}, Value: {e.KeyValue}");
        }

        private void Log(string text)
        {
            foreach (Form_main f in Application.OpenForms.OfType<Form_main>())
            {
                f.Log(text);
            }
        }
    }
}
