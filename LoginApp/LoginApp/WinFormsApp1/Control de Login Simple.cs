namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            txtPass.UseSystemPasswordChar = true; // oculta la contraseña
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Credenciales válidas (puedes cambiarlas)
            string usuarioValido = "admin";
            string contrasenaValida = "1234";

            // Lo que escribió el usuario
            string usuario = txtUser.Text.Trim();
            string contrasena = txtPass.Text;

            if (usuario == usuarioValido && contrasena == contrasenaValida)
            {
                MessageBox.Show(
                    $"¡Bienvenido {usuario}!",
                    "Acceso concedido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Opcional: aquí puedes abrir otro formulario (ejemplo: Form2)
                // Form2 f2 = new Form2();
                // f2.Show();
                // this.Hide();
            }
            else
            {
                MessageBox.Show(
                    "Usuario o contraseña incorrectos.",
                    "Acceso denegado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPass.Clear();
                txtPass.Focus();
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
