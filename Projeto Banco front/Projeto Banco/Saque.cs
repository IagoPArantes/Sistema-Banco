using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class Saque : Form
    {
        public Saque()
        {
            InitializeComponent();
        }

        private async void buttonSalvar_Click(
            object sender,
            EventArgs e
        )
        {
            string numeroContaTexto = numeroConta.Text;

            string agenciaTexto = agencia.Text;

            double valorSaque;

            bool sucesso =
                double.TryParse(valor.Text, out valorSaque);

            if (
                string.IsNullOrEmpty(numeroContaTexto) ||
                string.IsNullOrEmpty(agenciaTexto) ||
                !sucesso ||
                valorSaque <= 0
            )
            {
                MessageBox.Show(
                    "Preencha corretamente!"
                );

                return;
            }

            var dados = new
            {
                numeroConta = numeroContaTexto,
                agencia = agenciaTexto,
                valor = valorSaque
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
                            "http://localhost:8080/conta/saque",
                            content
                        );

                    string resposta =
                        await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Saque realizado!"
                        );

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resposta);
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

        private async void button1_Click(object sender, EventArgs e)
        {
            string numeroContaTexto = numeroConta.Text;

            string agenciaTexto = agencia.Text;

            double valorSaque;

            bool sucesso =
                double.TryParse(valor.Text, out valorSaque);

            if (
                string.IsNullOrEmpty(numeroContaTexto) ||
                string.IsNullOrEmpty(agenciaTexto) ||
                !sucesso ||
                valorSaque <= 0
            )
            {
                MessageBox.Show(
                    "Preencha corretamente!"
                );

                return;
            }

            var dados = new
            {
                numeroConta = numeroContaTexto,
                agencia = agenciaTexto,
                valor = valorSaque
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
                            "http://localhost:8080/conta/saque",
                            content
                        );

                    string resposta =
                        await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(
                            "Saque realizado!"
                        );

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resposta);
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
    }
}