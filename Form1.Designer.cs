namespace CalculadoraOOP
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
            txtVisor = new TextBox();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnSoma = new Button();
            btnDividir = new Button();
            btnMultiplicar = new Button();
            btnSubtrair = new Button();
            btnIgual = new Button();
            btnLimpar = new Button();
            SuspendLayout();
            // 
            // txtVisor
            // 
            txtVisor.Font = new Font("Segoe UI", 24F);
            txtVisor.Location = new Point(12, 113);
            txtVisor.Name = "txtVisor";
            txtVisor.ReadOnly = true;
            txtVisor.Size = new Size(946, 71);
            txtVisor.TabIndex = 0;
            txtVisor.Text = "0";
            txtVisor.TextAlign = HorizontalAlignment.Right;
            // 
            // btn0
            // 
            btn0.Location = new Point(250, 514);
            btn0.Name = "btn0";
            btn0.Size = new Size(232, 60);
            btn0.TabIndex = 1;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += BotoesNumeros_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(12, 448);
            btn1.Name = "btn1";
            btn1.Size = new Size(232, 60);
            btn1.TabIndex = 2;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += BotoesNumeros_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(250, 448);
            btn2.Name = "btn2";
            btn2.Size = new Size(232, 60);
            btn2.TabIndex = 3;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += BotoesNumeros_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(488, 448);
            btn3.Name = "btn3";
            btn3.Size = new Size(232, 60);
            btn3.TabIndex = 4;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += BotoesNumeros_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(12, 382);
            btn4.Name = "btn4";
            btn4.Size = new Size(232, 60);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += BotoesNumeros_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(250, 382);
            btn5.Name = "btn5";
            btn5.Size = new Size(232, 60);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += BotoesNumeros_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(488, 382);
            btn6.Name = "btn6";
            btn6.Size = new Size(232, 60);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += BotoesNumeros_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(488, 316);
            btn9.Name = "btn9";
            btn9.Size = new Size(232, 60);
            btn9.TabIndex = 8;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += BotoesNumeros_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(250, 316);
            btn8.Name = "btn8";
            btn8.Size = new Size(232, 60);
            btn8.TabIndex = 9;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += BotoesNumeros_Click;
            // 
            // btn7
            // 
            btn7.Location = new Point(12, 316);
            btn7.Name = "btn7";
            btn7.Size = new Size(232, 60);
            btn7.TabIndex = 10;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += BotoesNumeros_Click;
            // 
            // btnSoma
            // 
            btnSoma.Location = new Point(726, 514);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(232, 60);
            btnSoma.TabIndex = 11;
            btnSoma.Text = "+";
            btnSoma.UseVisualStyleBackColor = true;
            btnSoma.Click += BotoesOperacao_Click;
            // 
            // btnDividir
            // 
            btnDividir.Location = new Point(726, 316);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(232, 60);
            btnDividir.TabIndex = 12;
            btnDividir.Text = "/";
            btnDividir.UseVisualStyleBackColor = true;
            btnDividir.Click += BotoesOperacao_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.Location = new Point(726, 382);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(232, 60);
            btnMultiplicar.TabIndex = 13;
            btnMultiplicar.Text = "*";
            btnMultiplicar.UseVisualStyleBackColor = true;
            btnMultiplicar.Click += BotoesOperacao_Click;
            // 
            // btnSubtrair
            // 
            btnSubtrair.Location = new Point(726, 448);
            btnSubtrair.Name = "btnSubtrair";
            btnSubtrair.Size = new Size(232, 60);
            btnSubtrair.TabIndex = 14;
            btnSubtrair.Text = "-";
            btnSubtrair.UseVisualStyleBackColor = true;
            btnSubtrair.Click += BotoesOperacao_Click;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(488, 514);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(232, 60);
            btnIgual.TabIndex = 15;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(12, 514);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(232, 60);
            btnLimpar.TabIndex = 16;
            btnLimpar.Text = "C";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(971, 635);
            Controls.Add(btnLimpar);
            Controls.Add(btnIgual);
            Controls.Add(btnSubtrair);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnDividir);
            Controls.Add(btnSoma);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btn0);
            Controls.Add(txtVisor);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtVisor;
        private Button btn0;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnSoma;
        private Button btnDividir;
        private Button btnMultiplicar;
        private Button btnSubtrair;
        private Button btnIgual;
        private Button btnLimpar;
    }
}
