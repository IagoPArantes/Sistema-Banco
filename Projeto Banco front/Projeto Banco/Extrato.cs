using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Banco
{
    public partial class Extrato : Form
    {
        // CONTA LOGADA
        private string numeroConta;

        // CONSTRUTOR
        public Extrato(string numeroConta)
        {
            InitializeComponent();

            this.numeroConta = numeroConta;
        }

        // QUANDO ABRIR A TELA
        private async void Extrato_Load(
            object sender,
            EventArgs e
        )
        {
            await BuscarExtrato();
        }

        // BUSCAR EXTRATO API
        private async Task BuscarExtrato()
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url =
                        $"http://localhost:8080/extrato/{numeroConta}";

                    HttpResponseMessage response =
                        await client.GetAsync(url);

                    string json =
                        await response.Content.ReadAsStringAsync();

                    // CONVERTE JSON
                    List<ExtratoDto> lista =
                        JsonConvert.DeserializeObject
                        <List<ExtratoDto>>(json);

                    // LIMPA GRID
                    dataGridView1.Rows.Clear();

                    // ADICIONA DADOS
                    foreach (var item in lista)
                    {
                        dataGridView1.Rows.Add(
                            item.tipo,
                            item.nomeOrigem,
                            item.nomeDestino,
                            item.contaOrigem,
                            item.contaDestino,
                            item.valor,
                            item.dataHora
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao carregar extrato: "
                    + ex.Message
                );
            }
        }
    }
}