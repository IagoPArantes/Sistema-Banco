namespace Projeto_Banco
{
    partial class FormHome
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
            menuStrip1 = new MenuStrip();
            menumToolStripMenuItem = new ToolStripMenuItem();
            saldoToolStripMenuItem = new ToolStripMenuItem();
            extratoToolStripMenuItem = new ToolStripMenuItem();
            pagarToolStripMenuItem = new ToolStripMenuItem();
            centralDeAtendimentoToolStripMenuItem = new ToolStripMenuItem();
            poupançaToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            button1 = new Button();
            Sacar = new Button();
            Agência = new Label();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            labelAgencia = new Label();
            labelConta = new Label();
            labelSaldo = new Label();
            button2 = new Button();
            fileSystemWatcher1 = new FileSystemWatcher();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menumToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // menumToolStripMenuItem
            // 
            menumToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { saldoToolStripMenuItem, extratoToolStripMenuItem, pagarToolStripMenuItem, centralDeAtendimentoToolStripMenuItem, poupançaToolStripMenuItem, sairToolStripMenuItem });
            menumToolStripMenuItem.Name = "menumToolStripMenuItem";
            menumToolStripMenuItem.Size = new Size(53, 20);
            menumToolStripMenuItem.Text = "MENU";
            // 
            // saldoToolStripMenuItem
            // 
            saldoToolStripMenuItem.Name = "saldoToolStripMenuItem";
            saldoToolStripMenuItem.Size = new Size(201, 22);
            saldoToolStripMenuItem.Text = "Saldo";
            // 
            // extratoToolStripMenuItem
            // 
            extratoToolStripMenuItem.Name = "extratoToolStripMenuItem";
            extratoToolStripMenuItem.Size = new Size(201, 22);
            extratoToolStripMenuItem.Text = "Extrato";
            // 
            // pagarToolStripMenuItem
            // 
            pagarToolStripMenuItem.Name = "pagarToolStripMenuItem";
            pagarToolStripMenuItem.Size = new Size(201, 22);
            pagarToolStripMenuItem.Text = "Pagar";
            // 
            // centralDeAtendimentoToolStripMenuItem
            // 
            centralDeAtendimentoToolStripMenuItem.Name = "centralDeAtendimentoToolStripMenuItem";
            centralDeAtendimentoToolStripMenuItem.Size = new Size(201, 22);
            centralDeAtendimentoToolStripMenuItem.Text = "Central de Atendimento";
            // 
            // poupançaToolStripMenuItem
            // 
            poupançaToolStripMenuItem.Name = "poupançaToolStripMenuItem";
            poupançaToolStripMenuItem.Size = new Size(201, 22);
            poupançaToolStripMenuItem.Text = "Poupança";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(201, 22);
            sairToolStripMenuItem.Text = "Sair";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(286, 152);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 4;
            label1.Text = "Saldo:";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 15F);
            button1.Location = new Point(113, 229);
            button1.Name = "button1";
            button1.Size = new Size(136, 39);
            button1.TabIndex = 6;
            button1.Text = "Transferir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Sacar
            // 
            Sacar.Font = new Font("Segoe UI", 15F);
            Sacar.Location = new Point(527, 229);
            Sacar.Name = "Sacar";
            Sacar.Size = new Size(136, 39);
            Sacar.TabIndex = 7;
            Sacar.Text = "Sacar";
            Sacar.UseVisualStyleBackColor = true;
            Sacar.Click += Sacar_Click;
            // 
            // Agência
            // 
            Agência.AutoSize = true;
            Agência.Font = new Font("Segoe UI", 12F);
            Agência.Location = new Point(216, 60);
            Agência.Name = "Agência";
            Agência.Size = new Size(65, 21);
            Agência.TabIndex = 11;
            Agência.Text = "Agência";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(451, 60);
            label3.Name = "label3";
            label3.Size = new Size(134, 21);
            label3.TabIndex = 12;
            label3.Text = "Número de Conta";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F);
            label2.Location = new Point(316, 9);
            label2.Name = "label2";
            label2.Size = new Size(0, 28);
            label2.TabIndex = 13;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 15F);
            label4.Location = new Point(322, 20);
            label4.Name = "label4";
            label4.Size = new Size(65, 28);
            label4.TabIndex = 14;
            label4.Text = "label4";
            label4.Click += label4_Click;
            // 
            // labelAgencia
            // 
            labelAgencia.AutoSize = true;
            labelAgencia.Font = new Font("Segoe UI", 15F);
            labelAgencia.Location = new Point(216, 84);
            labelAgencia.Name = "labelAgencia";
            labelAgencia.Size = new Size(0, 28);
            labelAgencia.TabIndex = 15;
            // 
            // labelConta
            // 
            labelConta.AutoSize = true;
            labelConta.Font = new Font("Segoe UI", 15F);
            labelConta.Location = new Point(451, 84);
            labelConta.Name = "labelConta";
            labelConta.Size = new Size(0, 28);
            labelConta.TabIndex = 16;
            // 
            // labelSaldo
            // 
            labelSaldo.AutoSize = true;
            labelSaldo.Font = new Font("Segoe UI", 15F);
            labelSaldo.Location = new Point(344, 152);
            labelSaldo.Name = "labelSaldo";
            labelSaldo.Size = new Size(0, 28);
            labelSaldo.TabIndex = 17;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 15F);
            button2.Location = new Point(322, 229);
            button2.Name = "button2";
            button2.Size = new Size(107, 39);
            button2.TabIndex = 18;
            button2.Text = "Extrato";
            button2.UseVisualStyleBackColor = true;
           // button2.Click += button2_Click_1;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // FormHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(labelSaldo);
            Controls.Add(labelConta);
            Controls.Add(labelAgencia);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(Agência);
            Controls.Add(Sacar);
            Controls.Add(button1);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "FormHome";
            Text = "FormHome";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Cadastro;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menumToolStripMenuItem;
        private ToolStripMenuItem saldoToolStripMenuItem;
        private ToolStripMenuItem extratoToolStripMenuItem;
        private ToolStripMenuItem pagarToolStripMenuItem;
        private ToolStripMenuItem centralDeAtendimentoToolStripMenuItem;
        private ToolStripMenuItem poupançaToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private Label label1;
        private Button button1;
        private Button Sacar;
        private Label Agência;
        private Label label3;
        private Label label2;
        private Label label4;
        private Label labelAgencia;
        private Label labelConta;
        private Label labelSaldo;
        private Button button2;
        private FileSystemWatcher fileSystemWatcher1;
    }
}