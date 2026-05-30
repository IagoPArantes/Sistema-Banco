namespace Projeto_Banco
{
    partial class Saque
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            numeroConta = new TextBox();
            agencia = new TextBox();
            valor = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // numeroConta
            // 
            numeroConta.Location = new Point(132, 66);
            numeroConta.Name = "numeroConta";
            numeroConta.Size = new Size(100, 23);
            numeroConta.TabIndex = 0;
            // 
            // agencia
            // 
            agencia.Location = new Point(132, 115);
            agencia.Name = "agencia";
            agencia.Size = new Size(100, 23);
            agencia.TabIndex = 1;
            // 
            // valor
            // 
            valor.Location = new Point(132, 164);
            valor.Name = "valor";
            valor.Size = new Size(100, 23);
            valor.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 69);
            label1.Name = "label1";
            label1.Size = new Size(103, 15);
            label1.TabIndex = 3;
            label1.Text = "Número da conta:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 115);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 4;
            label2.Text = "Agência:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 164);
            label3.Name = "label3";
            label3.Size = new Size(36, 15);
            label3.TabIndex = 5;
            label3.Text = "Valor:";
            // 
            // button1
            // 
            button1.Location = new Point(269, 164);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Sacar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Saque
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(valor);
            Controls.Add(agencia);
            Controls.Add(numeroConta);
            Name = "Saque";
            Text = "Sacar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox numeroConta;
        private TextBox agencia;
        private TextBox valor;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}