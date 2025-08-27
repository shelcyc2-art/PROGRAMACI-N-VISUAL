using System;
using System.Windows.Forms;

namespace Contador_de_Clics
{
    public partial class Form1 : Form
    {
        // Campo de clase (no dentro de un método)
        private int contador = 0;

        public Form1()
        {
            InitializeComponent();

            // Texto inicial
            lblContador.Text = "Has hecho 0 clics.";

            // Asegura el evento por código 
            btnContar.Click += btnContar_Click;
        }

        private void btnContar_Click(object sender, EventArgs e)
        {
            contador++;
            lblContador.Text = $"Has hecho {contador} clics.";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }
    }
}
