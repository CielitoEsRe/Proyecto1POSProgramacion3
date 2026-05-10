using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto1PuntodeVentaPOS
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Trastienda ventana = new Trastienda();
            ventana.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PuntodeVenta ventana = new PuntodeVenta();
            ventana.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Reportes ventana = new Reportes();
            ventana.Show();
        }
    }
}
