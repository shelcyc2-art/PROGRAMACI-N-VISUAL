namespace Conversor_de_Temperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            lblResultado.Text = "Resultado:"; // Texto inicial
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            double temperatura;

            // Validar que el usuario ingrese un número
            if (!double.TryParse(txtTemp.Text, out temperatura))
            {
                MessageBox.Show("Por favor ingrese un valor numérico válido.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTemp.Clear();
                txtTemp.Focus();
                return;
            }

            double resultado = 0;

            // Verificar qué RadioButton está seleccionado
            if (rbCtoF.Checked)
            {
                // Celsius a Fahrenheit
                resultado = (temperatura * 9 / 5) + 32;
                lblResultado.Text = $"{temperatura} °C = {resultado:F2} °F";
            }
            else if (rbFtoC.Checked)
            {
                // Fahrenheit a Celsius
                resultado = (temperatura - 32) * 5 / 9;
                lblResultado.Text = $"{temperatura} °F = {resultado:F2} °C";
            }
            else
            {
                MessageBox.Show("Seleccione una opción de conversión.",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
