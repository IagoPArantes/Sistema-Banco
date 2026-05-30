namespace Projeto_Banco
{
    partial class Login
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

        private Button GetButton11()
        {
            return button1;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent(Button button1)
        {
            Cadastro = new Label();
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            this.button1 = new Button();
            SuspendLayout();
            // 
            // Cadastro
            // 
            Cadastro.AutoSize = true;
            Cadastro.Font = new Font("Segoe UI", 15F);
            Cadastro.Location = new Point(281, 18);
            Cadastro.Name = "Cadastro";
            Cadastro.Size = new Size(90, 28);
            Cadastro.TabIndex = 1;
            Cadastro.Text = "Cadastro";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(88, 142);
            label1.Name = "label1";
            label1.Size = new Size(49, 19);
            label1.TabIndex = 8;
            label1.Text = "Senha:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(88, 78);
            label2.Name = "label2";
            label2.Size = new Size(36, 19);
            label2.TabIndex = 9;
            label2.Text = "CPF:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(88, 100);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(419, 23);
            textBox1.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(88, 174);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(419, 23);
            textBox2.TabIndex = 11;
            // 
            // button1
            // 
            this.button1.Location = new Point(246, 218);
            this.button1.Name = "button1";
            this.button1.Size = new Size(75, 23);
            this.button1.TabIndex = 12;
            this.button1.Text = "Entrar";
            this.button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.button1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Cadastro);
            Name = "Login";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Cadastro;
        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private TextBox textBox2;
        private Button button1;

        public EventHandler button1_Click { get; private set; }
    }
}