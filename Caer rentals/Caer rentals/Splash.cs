using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Caer_rentals
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
             panel2.Width += 3;

             if (panel2.Width >= 599)
             {
                 timer1.Stop();
                 Login log = new Login();
                 log.Show();
                 this.Hide();
             }
        }

        private void Splash_Load(object sender, EventArgs e)
        {

        }
    }
}
