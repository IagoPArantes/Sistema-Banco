using System;
using System.Net.Http;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class FormHome : Form
    {
        // SALDO
        private double saldo = 0;

        // DADOS DO USUÁRIO
        private string nomeUsuario;

        private string agencia;

        private string numeroConta;

        // CONSTRUTOR PRINCIPAL
        public FormHome(
            string nome,
            string agencia,
            string numeroConta,
            double saldo = 0
        )
        {
            InitializeComponent();

            // GUARDAR DADOS
            nomeUsuario = nome;

            this.agencia = agencia;

            this.numeroConta = numeroConta;

            this.saldo = saldo;

            // MOSTRAR DADOS
            label4.Text =
                "Bem-vindo, " + nomeUsuario;

            labelAgencia.Text =
                "Agência: " + this.agencia;

            labelConta.Text =
                "Conta: " + this.numeroConta;

            labelSaldo.Text =
                "Saldo: R$ " +
                this.saldo.ToString("F2");
        }

        // CONSTRUTOR VAZIO
        public FormHome()
        {
            InitializeComponent();
        }

        // ATUALIZAR SALDO AUTOMATICAMENTE
        public async void AtualizarSaldo()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url =
                        $"http://localhost:8080/conta/saldo/{numeroConta}/{agencia}";

                    HttpResponseMessage response =
                        await client.GetAsync(url);

                    string resposta =
                        await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        saldo =
                            Convert.ToDouble(resposta);

                        labelSaldo.Text =
                            "Saldo: R$ " +
                            saldo.ToString("F2");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Erro ao atualizar saldo"
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro: " + ex.Message
                );
            }
        }

        // BOTÃO TRANSFERÊNCIA
        private void buttonTransferencia_Click(
    object sender,
    EventArgs e
)
        {
            Deposito nova_tela = new Deposito(
                this.numeroConta,
                this.agencia,
                this
            );

            nova_tela.ShowDialog();
        }

        // BOTÃO SAQUE
        private void buttonSacar_Click(
            object sender,
            EventArgs e
        )
        {
            Saque nova_tela = new Saque();

            nova_tela.ShowDialog();

            AtualizarSaldo();
        }

        // EVENTOS VAZIOS
        private void textBox1_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void textBox2_TextChanged(
            object sender,
            EventArgs e
        )
        {

        }

        private void label4_Click(
            object sender,
            EventArgs e
        )
        {

        }

        private void Sacar_Click(object sender, EventArgs e)
        {
            Saque nova_tela = new Saque();

            nova_tela.ShowDialog();

            AtualizarSaldo();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Deposito novaTela = new Deposito(
                this.numeroConta,
                this.agencia,
                this
            );
            novaTela.ShowDialog();
        }

        private void buttonExtrato_Click(
    object sender,
    EventArgs e
)
        {
            Extrato tela =
                new Extrato(this.numeroConta);

            tela.ShowDialog();
        }

       // private void button2_Click(object sender, EventArgs e)
       // {
        //    Extrato tela =
       // new Extrato(this.numeroConta);

         //   tela.ShowDialog();
       // }

        
    }


}