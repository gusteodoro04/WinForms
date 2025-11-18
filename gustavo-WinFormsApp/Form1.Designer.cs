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
            label3 = new Label();
            btnCalcular = new Button();
            txtAltura = new TextBox();
            txtPeso = new TextBox();
            lblResultado = new Label();
            lblSituacao = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaption;
            label1.Location = new Point(480, 9);
            label1.Margin = new Padding(7, 0, 7, 0);
            label1.Name = "label1";
            label1.Size = new Size(218, 46);
            label1.TabIndex = 0;
            label1.Text = "Sistema IMC";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DarkCyan;
            label2.Location = new Point(173, 317);
            label2.Margin = new Padding(7, 0, 7, 0);
            label2.Name = "label2";
            label2.Size = new Size(91, 38);
            label2.TabIndex = 1;
            label2.Text = "Altura";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.DarkBlue;
            label3.Location = new Point(173, 154);
            label3.Margin = new Padding(7, 0, 7, 0);
            label3.Name = "label3";
            label3.Size = new Size(75, 38);
            label3.TabIndex = 2;
            label3.Text = "Peso";
            label3.Click += label3_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(480, 452);
            btnCalcular.Margin = new Padding(7, 6, 7, 6);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(223, 59);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += button1_Click;
            // 
            // txtAltura
            // 
            txtAltura.Location = new Point(534, 311);
            txtAltura.Margin = new Padding(7, 6, 7, 6);
            txtAltura.Name = "txtAltura";
            txtAltura.Size = new Size(648, 47);
            txtAltura.TabIndex = 4;
            txtAltura.TextChanged += txtAltura_TextChanged;
            // 
            // txtPeso
            // 
            txtPeso.Location = new Point(534, 154);
            txtPeso.Margin = new Padding(7, 6, 7, 6);
            txtPeso.Name = "txtPeso";
            txtPeso.Size = new Size(648, 47);
            txtPeso.TabIndex = 5;
            txtPeso.TextChanged += txtPeso_TextChanged;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.ForeColor = SystemColors.ActiveCaption;
            lblResultado.Location = new Point(173, 625);
            lblResultado.Margin = new Padding(7, 0, 7, 0);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(187, 46);
            lblResultado.TabIndex = 6;
            lblResultado.Text = "Resultado:";
            // 
            // lblSituacao
            // 
            lblSituacao.AutoSize = true;
            lblSituacao.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSituacao.ForeColor = SystemColors.ActiveCaption;
            lblSituacao.Location = new Point(173, 779);
            lblSituacao.Margin = new Padding(7, 0, 7, 0);
            lblSituacao.Name = "lblSituacao";
            lblSituacao.Size = new Size(165, 46);
            lblSituacao.TabIndex = 7;
            lblSituacao.Text = "Situação:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(19F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1900, 922);
            Controls.Add(lblSituacao);
            Controls.Add(lblResultado);
            Controls.Add(txtPeso);
            Controls.Add(txtAltura);
            Controls.Add(btnCalcular);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Segoe UI Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ForeColor = SystemColors.ControlDarkDark;
            Margin = new Padding(7, 6, 7, 6);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCalcular;
        private TextBox txtAltura;
        private TextBox txtPeso;
        private Label lblResultado;
        private Label lblSituacao;
    }
}
