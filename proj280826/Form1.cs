using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proj280826
{
    public partial class Form1 : Form
    {
        int contador = 0,
            delta_x = 1, // px/s
            delta_y = 1; // px/s

        public Form1()
        {
            InitializeComponent();
        }

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    pct.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\db4reoe-1790b1fb-98b7-446f-9318-4fc9aacf89e0.png");
        //    timer1.Start();
        //}

        private void Form1_Load(object sender, EventArgs e)
        {
            pct.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\db4reoe-1790b1fb-98b7-446f-9318-4fc9aacf89e0.png");
            timer1.Start();
        }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //              pct.BackgroundImage = Image.FromFile("C:\\Users\\Gustavo\\Downloads\\db4reoe-1790b1fb-98b7-446f-9318-4fc9aacf89e0.png");

        //    timer1.Stop();
        //}

        private void timer1_Tick(object sender, EventArgs e)
        {

            int W = this.Size.Width,
                H = this.Size.Height-25;

            int w = pct.Size.Width,
                h = pct.Size.Height;

            int x = pct.Location.X,
                y = pct.Location.Y;
            // (x,y) da pct

            x = x + delta_x;
            y = y + delta_y;

            if ((x > (W - w)) || (x < 0))
            {
                delta_x = -delta_x;
            }
            else
            {
                pct.Location = new Point(x, y);
            }
            if ((y > (H - h)) || (y < 0))
            {
                delta_y = -delta_y;
            }
            else
            {
                pct.Location = new Point(x, y);
            }












            /*contador = contador + 11;

            /*    
             *    lbl.Text = Convert.ToString(contador);
             */
            /*
            int resto = (contador % 2) + 1;

            pct.BackgroundImage = Image.FromFile("C:\\Users\\Rodrigo\\Desktop\\image"+resto.ToString()+".jpeg");

            /* if((contador % 5) == 0)
             {
                 pct.Visible = !pct.Visible;
             }*/
            /*
            pct.Location = new Point(contador, contador);
            */
        }
    }
}
