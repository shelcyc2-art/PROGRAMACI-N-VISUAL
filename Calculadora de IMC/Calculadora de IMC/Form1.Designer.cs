namespace Calculadora_de_IMC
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
            txtPeso = new TextBox();
            label2 = new Label();
            txtAltura = new TextBox();
            btnCalcular = new Button();
            lblResultado = new Label();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Stencil", 18F, FontStyle.Bold);
            label1.Location = new Point(510, 50);
            label1.Name = "label1";
            label1.Size = new Size(140, 31);
            label1.TabIndex = 0;
            label1.Text = "Peso (kg)";
            label1.Click += label1_Click;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(444, 91);
            txtPeso.Margin = new Padding(3, 2, 3, 2);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(258, 23);
            txtPeso.TabIndex = 1;
            txtPeso.TextChanged += txtPeso_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.Fixed3D;
            label2.Font = new Font("Stencil", 18F, FontStyle.Bold);
            label2.Location = new Point(505, 116);
            label2.Name = "label2";
            label2.Size = new Size(160, 31);
            label2.TabIndex = 2;
            label2.Text = "Altura (m)";
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(444, 154);
            txtAltura.Margin = new Padding(3, 2, 3, 2);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(258, 23);
            txtAltura.TabIndex = 3;
            txtAltura.TextChanged += txtAltura_TextChanged;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(468, 196);
            btnCalcular.Margin = new Padding(3, 2, 3, 2);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(209, 22);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular IMC";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click_1;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.BorderStyle = BorderStyle.Fixed3D;
            lblResultado.Font = new Font("Stencil", 18F, FontStyle.Bold);
            lblResultado.Location = new Point(490, 247);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(157, 31);
            lblResultado.TabIndex = 5;
            lblResultado.Text = "Resultado";
            lblResultado.Click += lblResultado_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(835, 7);
            label3.Name = "label3";
            label3.Size = new Size(292, 30);
            label3.TabIndex = 6;
            label3.Text = " Calculadora de IMC ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.BlueViolet;
            ClientSize = new Size(1162, 418);
            Controls.Add(label3);
            Controls.Add(lblResultado);
            Controls.Add(btnCalcular);
            Controls.Add(txtAltura);
            Controls.Add(label2);
            Controls.Add(txtPeso);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtPeso;
        private Label label2;
        private TextBox txtAltura;
        private Button btnCalcular;
        private Label lblResultado;
        private Label label3;
    }
}
