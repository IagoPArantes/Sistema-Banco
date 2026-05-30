namespace Projeto_Banco
{
    partial class Extrato
    {
        /// <summary>
        /// Variável do designer
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar recursos
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Forms Designer

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();

            tipo = new DataGridViewTextBoxColumn();

            nomeOrigem = new DataGridViewTextBoxColumn();

            nomeDestino = new DataGridViewTextBoxColumn();

            contaOrigem = new DataGridViewTextBoxColumn();

            contaDestino = new DataGridViewTextBoxColumn();

            valor = new DataGridViewTextBoxColumn();

            dataHora = new DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();

            SuspendLayout();

            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AllowUserToOrderColumns = true;

            dataGridView1.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.AutoSize;

            dataGridView1.Columns.AddRange(
                new DataGridViewColumn[]
                {
                    tipo,
                    nomeOrigem,
                    nomeDestino,
                    contaOrigem,
                    contaDestino,
                    valor,
                    dataHora
                }
            );

            dataGridView1.Location =
                new Point(12, 12);

            dataGridView1.Name =
                "dataGridView1";

            dataGridView1.Size =
                new Size(760, 400);

            dataGridView1.TabIndex = 0;

            // 
            // tipo
            // 
            tipo.HeaderText = "Tipo";

            tipo.Name = "tipo";

            // 
            // nomeOrigem
            // 
            nomeOrigem.HeaderText =
                "Quem enviou";

            nomeOrigem.Name =
                "nomeOrigem";

            // 
            // nomeDestino
            // 
            nomeDestino.HeaderText =
                "Quem recebeu";

            nomeDestino.Name =
                "nomeDestino";

            // 
            // contaOrigem
            // 
            contaOrigem.HeaderText =
                "Conta origem";

            contaOrigem.Name =
                "contaOrigem";

            // 
            // contaDestino
            // 
            contaDestino.HeaderText =
                "Conta destino";

            contaDestino.Name =
                "contaDestino";

            // 
            // valor
            // 
            valor.HeaderText =
                "Valor";

            valor.Name =
                "valor";

            // 
            // dataHora
            // 
            dataHora.HeaderText =
                "Data/hora";

            dataHora.Name =
                "dataHora";

            // 
            // Extrato
            // 
            AutoScaleDimensions =
                new SizeF(7F, 15F);

            AutoScaleMode =
                AutoScaleMode.Font;

            ClientSize =
                new Size(800, 450);

            Controls.Add(dataGridView1);

            Name =
                "Extrato";

            Text =
                "Extrato";

            Load += Extrato_Load;

            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();

            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;

        private DataGridViewTextBoxColumn tipo;

        private DataGridViewTextBoxColumn nomeOrigem;

        private DataGridViewTextBoxColumn nomeDestino;

        private DataGridViewTextBoxColumn contaOrigem;

        private DataGridViewTextBoxColumn contaDestino;

        private DataGridViewTextBoxColumn valor;

        private DataGridViewTextBoxColumn dataHora;
    }
}