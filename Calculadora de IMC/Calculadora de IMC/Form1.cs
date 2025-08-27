using System;
using System.Windows.Forms;

namespace Calculadora_de_IMC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Conectar el evento del botón por código
            btnCalcular.Click += btnCalcular_Click;

            // Texto inicial del Label
            lblResultado.Text = "Resultado:";
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso, altura;

            // Validar que peso y altura sean números
            if (!double.TryParse(txtPeso.Text, out peso) || !double.TryParse(txtAltura.Text, out altura))
            {
                MessageBox.Show("Por favor ingrese valores numéricos válidos.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que altura sea mayor que 0
            if (altura <= 0)
            {
                MessageBox.Show("La altura debe ser mayor a 0.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calcular IMC
            double imc = peso / (altura * altura);
            string categoria = "";

            // Determinar categoría según IMC
            if (imc < 18.5)
                categoria = "Bajo peso";
            else if (imc < 25)
                categoria = "Normal";
            else if (imc < 30)
                categoria = "Sobrepeso";
            else
                categoria = "Obesidad";

            // Mostrar resultado
            lblResultado.Text = $"IMC: {imc:F2} - {categoria}";
        }

        private void txtPeso_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAltura_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click_1(object sender, EventArgs e)
        {

        }

        private void lblResultado_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
