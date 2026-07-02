using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace UV7_MacroKey
{
    public partial class Form_keyboard : Form
    {
        public Form_keyboard()
        {
            InitializeComponent();
        }

        private void Form_keyboard_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void F13(object sender, EventArgs e)
        {
            SendKeys.Send("F13");
        }

        private void F14(object sender, EventArgs e)
        {
            SendKeys.Send("F14");
        }

        private void F15(object sender, EventArgs e)
        {
            SendKeys.Send("F15");
        }

        private void F16(object sender, EventArgs e)
        {
            SendKeys.Send("F16");
        }

        private void F17(object sender, EventArgs e)
        {
            SendKeys.Send("F17");
        }

        private void F18(object sender, EventArgs e)
        {
            SendKeys.Send("{F18}");
        }

        private void F19(object sender, EventArgs e)
        {
            SendKeys.Send("{F19}");
        }

        private void F20(object sender, EventArgs e)
        {
            SendKeys.Send("{F20}");
        }

        private void F21(object sender, EventArgs e)
        {
            SendKeys.Send("{F21}");
        }

        private void F22(object sender, EventArgs e)
        {
            SendKeys.Send("{F22}");
        }

        private void F23(object sender, EventArgs e)
        {
            SendKeys.Send("{F23}");
        }

        private void F24(object sender, EventArgs e)
        {
            SendKeys.Send("{F24}");
        }
    }
}
