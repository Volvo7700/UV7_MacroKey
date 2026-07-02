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
    public partial class Form_main : Form
    {
        public Form_main()
        {
            InitializeComponent();
        }

        private void Keyboard(object sender, EventArgs e)
        {
            if (Application.OpenForms.OfType<Form_keyboard>().Count() > 0)
            {
                Application.OpenForms.OfType<Form_keyboard>().First().Focus();
            }
            else
            {
                Form_keyboard form_keyboard = new Form_keyboard();
                form_keyboard.Show();
            }
        }

        public void Log(string text)
        {
            textBox_log.AppendText(text);
        }
    }
}
