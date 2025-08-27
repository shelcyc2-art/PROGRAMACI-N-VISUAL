namespace Contador_de_Clics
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
            btnContar = new Button();
            lblContador = new Label();
            SuspendLayout();
            // 
            // btnContar
            // 
            btnContar.Location = new Point(226, 11);
            btnContar.Margin = new Padding(3, 2, 3, 2);
            btnContar.Name = "btnContar";
            btnContar.Size = new Size(224, 50);
            btnContar.TabIndex = 0;
            btnContar.Text = "Contar clic";
            btnContar.UseVisualStyleBackColor = true;
            // 
            // lblContador
            // 
            lblContador.AutoSize = true;
            lblContador.BorderStyle = BorderStyle.Fixed3D;
            lblContador.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContador.Location = new Point(284, 80);
            lblContador.Name = "lblContador";
            lblContador.Size = new Size(115, 19);
            lblContador.TabIndex = 1;
            lblContador.Text = "Has hecho 0 clics";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 255);
            ClientSize = new Size(624, 253);
            Controls.Add(lblContador);
            Controls.Add(btnContar);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            TransparencyKey = Color.FromArgb(255, 192, 255);
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnContar;
        private Label lblContador;
    }
}
