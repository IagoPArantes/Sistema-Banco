using System.Text;
using Newtonsoft.Json;

namespace Projeto_Banco
{
    public partial class Form1 : Form
    {
        // HttpClient estático para reutilização segura
        private static readonly HttpClient _httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            FormHome telaLogin = new();
        }

        // Corrigido: async void para eventos de formulário
        private async void button1_Click(object sender, EventArgs e)
        {

            if (textBox7.Text != textBox8.Text)
            {
                MessageBox.Show("As senhas não coincidem!");
                return;
            }

            // Validação básica antes de enviar
            if (string.IsNullOrWhiteSpace(textBox1.Text) || string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Nome e CPF são obrigatórios!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cliente = new
            {
                nome = textBox1.Text,
                cpf = textBox2.Text,
                rg = textBox3.Text,
                email = textBox4.Text,
                telefone = textBox5.Text,
                endereco = textBox6.Text,
                senha = textBox7.Text,
                confirmacaoSenha = textBox8.Text
            };

            try
            {
                var json = JsonConvert.SerializeObject(cliente);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("http://localhost:8080/cliente", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimparCampos();
                }
                else
                {
                    string erro = await response.Content.ReadAsStringAsync();
                    MessageBox.Show($"Erro ao cadastrar cliente:\n{erro}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Erro de conexão com o servidor:\n{ex.Message}", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro inesperado:\n{ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método para limpar os campos após cadastro bem-sucedido
        private void LimparCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox1.Focus();
            textBox7.Focus();
            textBox8.Focus();
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {
            textBox7.UseSystemPasswordChar = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var form3 = new Form3();
            form3.Show(); // reabre a tela de login
            this.Close();     // fecha a tela atual
        }
    }
}