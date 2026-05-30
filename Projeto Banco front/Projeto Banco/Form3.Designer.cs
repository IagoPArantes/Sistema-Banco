namespace Projeto_Banco
{
    partial class Form3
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
            Cadastro = new Label();
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // Cadastro
            // 
            Cadastro.AutoSize = true;
            Cadastro.Font = new Font("Segoe UI", 18F);
            Cadastro.Location = new Point(275, 22);
            Cadastro.Name = "Cadastro";
            Cadastro.Size = new Size(73, 32);
            Cadastro.TabIndex = 1;
            Cadastro.Text = "Login";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F);
            label1.Location = new Point(169, 70);
            label1.Name = "label1";
            label1.Size = new Size(59, 32);
            label1.TabIndex = 2;
            label1.Text = "CPF:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(169, 116);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(419, 23);
            textBox1.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(169, 188);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(419, 23);
            textBox2.TabIndex = 4;
           // textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F);
            label2.Location = new Point(169, 153);
            label2.Name = "label2";
            label2.Size = new Size(85, 32);
            label2.TabIndex = 5;
            label2.Text = "Senha:";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 18F);
            button1.Location = new Point(319, 230);
            button1.Name = "button1";
            button1.Size = new Size(102, 46);
            button1.TabIndex = 6;
            button1.Text = "Entrar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F);
            label3.Location = new Point(275, 289);
            label3.Name = "label3";
            label3.Size = new Size(184, 32);
            label3.TabIndex = 7;
            label3.Text = "Não tem conta?";
            label3.Click += label3_Click;
            // 
            // button2
            // 
            button2.Location = new Point(465, 299);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 8;
            button2.Text = "Clique aqui";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(Cadastro);
            Name = "Form3";
            Text = "Form3";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Cadastro;
        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label2;
        private Button button1;
        private Label label3;
        private Button button2;
    }
}