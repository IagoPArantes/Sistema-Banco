namespace Projeto_Banco
{
    public class ExtratoDto
    {
        public string tipo { get; set; }

        public string contaOrigem { get; set; }

        public string agenciaOrigem { get; set; }

        public string nomeOrigem { get; set; }

        public string contaDestino { get; set; }

        public string agenciaDestino { get; set; }

        public string nomeDestino { get; set; }

        public double valor { get; set; }

        public string dataHora { get; set; }
    }
}