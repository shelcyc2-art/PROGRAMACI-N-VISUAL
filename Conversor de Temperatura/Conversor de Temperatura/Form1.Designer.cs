namespace Conversor_de_Temperatura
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
            txtTemp = new TextBox();
            rbCtoF = new RadioButton();
            rbFtoC = new RadioButton();
            btnConvertir = new Button();
            lblResultado = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(559, 20);
            label1.Name = "label1";
            label1.Size = new Size(348, 48);
            label1.TabIndex = 0;
            label1.Text = "Ingrese temperatura";
            // 
            // txtTemp
            // 
            txtTemp.Location = new Point(559, 90);
            txtTemp.Name = "txtTemp";
            txtTemp.Size = new Size(348, 27);
            txtTemp.TabIndex = 1;
            // 
            // rbCtoF
            // 
            rbCtoF.AutoSize = true;
            rbCtoF.Location = new Point(559, 123);
            rbCtoF.Name = "rbCtoF";
            rbCtoF.Size = new Size(159, 24);
            rbCtoF.TabIndex = 2;
            rbCtoF.TabStop = true;
            rbCtoF.Text = "Celsius a Fahrenheit";
            rbCtoF.UseVisualStyleBackColor = true;
            // 
            // rbFtoC
            // 
            rbFtoC.AutoSize = true;
            rbFtoC.Location = new Point(748, 123);
            rbFtoC.Name = "rbFtoC";
            rbFtoC.Size = new Size(159, 24);
            rbFtoC.TabIndex = 3;
            rbFtoC.TabStop = true;
            rbFtoC.Text = "Fahrenheit a Celsius";
            rbFtoC.UseVisualStyleBackColor = true;
            // 
            // btnConvertir
            // 
            btnConvertir.Location = new Point(559, 163);
            btnConvertir.Name = "btnConvertir";
            btnConvertir.Size = new Size(348, 29);
            btnConvertir.TabIndex = 4;
            btnConvertir.Text = "Convertir";
            btnConvertir.UseVisualStyleBackColor = true;
            btnConvertir.Click += btnConvertir_Click;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BorderStyle = BorderStyle.Fixed3D;
            lblResultado.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(664, 195);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(148, 40);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "Resultado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(1462, 512);
            Controls.Add(lblResultado);
            Controls.Add(btnConvertir);
            Controls.Add(rbFtoC);
            Controls.Add(rbCtoF);
            Controls.Add(txtTemp);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtTemp;
        private RadioButton rbCtoF;
        private RadioButton rbFtoC;
        private Button btnConvertir;
        private Label lblResultado;
    }
}
