using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent(GetButton11());
        }

        


private async void buttonEntrar_Click(object sender, EventArgs e)
    {
        string cpf = textBox1.Text;
        string senha = textBox2.Text;

        // Validação básica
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

        using (HttpClient client = new HttpClient())
        {
            try
            {
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync("http://localhost:8080/login", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Login realizado com sucesso!");

                    // Abrir próxima tela
                    FormHome tela = new FormHome();
                    tela.Show();
                    
                }
                else
                {
                    string erro = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Erro: " + erro);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar com a API: " + ex.Message);
            }
        }
    }
}
}
