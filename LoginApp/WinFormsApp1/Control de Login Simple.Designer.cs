namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtUser = new TextBox();
            txtPass = new TextBox();
            btnLogin = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Segoe UI Emoji", 16.2F, FontStyle.Bold);
            label1.Location = new Point(359, 52);
            label1.Name = "label1";
            label1.Size = new Size(120, 39);
            label1.TabIndex = 0;
            label1.Text = "Usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe UI Emoji", 16.2F, FontStyle.Bold);
            label2.Location = new Point(326, 122);
            label2.Name = "label2";
            label2.Size = new Size(168, 39);
            label2.TabIndex = 1;
            label2.Text = "Contraseña";
            // 
            // txtUser
            // 
            txtUser.Location = new Point(513, 64);
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(194, 27);
            txtUser.TabIndex = 2;
            txtUser.Text = "txtUser";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(513, 134);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(194, 27);
            txtPass.TabIndex = 3;
            txtPass.Text = "txtPass";
            txtPass.UseSystemPasswordChar = true;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(433, 188);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(240, 90);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Iniciar Sesión";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Blue;
            label3.Location = new Point(-4, 310);
            label3.Name = "label3";
            label3.Size = new Size(575, 190);
            label3.TabIndex = 5;
            label3.Text = " Control de Login Simple\n\nVerificar nombre de usuario y contraseña.\n\nMostrar un mensaje de bienvenida o error.\n";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PowderBlue;
            ClientSize = new Size(1190, 656);
            Controls.Add(label3);
            Controls.Add(btnLogin);
            Controls.Add(txtPass);
            Controls.Add(txtUser);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtUser;
        private TextBox txtPass;
        private Button btnLogin;
        private Label label3;
    }
}
