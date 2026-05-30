using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class Deposito : Form
    {
        private string contaOrigem;

        private string agenciaOrigem;

        private FormHome home;

        public Deposito()
        {
            InitializeComponent();
        }

        public Deposito(
            string contaOrigem,
            string agenciaOrigem,
            FormHome formHome
        )
        {
            InitializeComponent();

            this.contaOrigem = contaOrigem;

            this.agenciaOrigem = agenciaOrigem;

            this.home = formHome;
        }

        private async void buttonSalvar_Click(
            object sender,
            EventArgs e
        )
        {
            // conta destino
            string contaDestino = textBox2.Text;

            // agencia destino
            string agenciaDestino = textBox3.Text;

            // valor
            double valor;

            bool sucesso =
                double.TryParse(valorTransferencia.Text, out valor);

            // validação
            if (
                string.IsNullOrEmpty(contaDestino) ||
                string.IsNullOrEmpty(agenciaDestino) ||
                !sucesso ||
                valor <= 0
            )
            {
                MessageBox.Show(
                    "Preencha os campos corretamente!"
                );

                return;
            }

            var dados = new
            {
                contaOrigem = contaOrigem,

                agenciaOrigem = agenciaOrigem,

                contaDestino = contaDestino,

                agenciaDestino = agenciaDestino,

                valor = valor
            };

            string json =
                JsonConvert.SerializeObject(dados);

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    var content = new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"
                    );

                    HttpResponseMessage response =
                        await client.PostAsync(
                            "http://localhost:8080/transferencia",
                            content
                        );

                    string resposta =
                        await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Transferência realizada!"
                        );

                        // atualizar saldo da home
                        home.AtualizarSaldo();

                        // fechar tela
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Erro API: " + resposta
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

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}