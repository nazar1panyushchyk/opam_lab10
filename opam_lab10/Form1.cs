using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace opam_lab10
{
    public partial class Form1 : Form
    {
        private int buttonCount = 0;
        private int textBoxCount = 0;
        private int labelCount = 0;

        public Form1()
        {
            InitializeComponent();

            panel1.Click += panel1_Click;
            panel2.Click += panel2_Click;
            panel3.Click += panel3_Click;
        }

        private void panel1_Click(object sender, EventArgs e)
        {
            Button btn = new Button();

            buttonCount++;
            btn.Text = "Button " + buttonCount;
            btn.Size = new Size(80, 30);

            btn.Location = new Point(
                10,
                10 + (buttonCount - 1) * 35
            );

            panel2.Controls.Add(btn);
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            TextBox tb = new TextBox();

            textBoxCount++;
            tb.Text = "TextBox " + textBoxCount;

            tb.Location = new Point(
                10,
                10 + (textBoxCount - 1) * 30
            );

            panel3.Controls.Add(tb);
        }

        private void panel3_Click(object sender, EventArgs e)
        {
            Label lbl = new Label();

            labelCount++;
            lbl.Text = "Hello " + labelCount;
            lbl.AutoSize = true;

            lbl.Location = new Point(
                10,
                10 + (labelCount - 1) * 25
            );

            panel1.Controls.Add(lbl);
        }
    }
}
