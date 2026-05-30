using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string cpf = textBox1.Text;
            string senha = textBox2.Text;

            if (string.IsNullOrEmpty(cpf) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            var loginData = new
            {
                cpf = cpf,
                senha = senha
            };

            string json = JsonConvert.SerializeObject(loginData);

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
                            "http://localhost:8080/auth/login",
                            content
                        );

                    string responseString =
                        await response.Content.ReadAsStringAsync();

                    LoginResponse result =
                        JsonConvert.DeserializeObject<LoginResponse>(responseString);

                    if (result.sucesso)
                    {
                        FormHome tela = new FormHome(
                            result.nome,
                            result.agencia,
                            result.numeroConta,
                            result.saldo ?? 0
                        );

                        tela.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(result.mensagem);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao conectar com a API: " + ex.Message
                );
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form1 novaTela = new Form1();
            novaTela.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 novaTela = new Form1();
            novaTela.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form1 novaTela = new Form1();
            novaTela.Show();
        }
    }
}