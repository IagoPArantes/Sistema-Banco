using System;
using System.Collections.Generic;
using System.Text;

namespace Projeto_Banco
{
    public class ContaResponse
    {
        public string numeroConta { get; set; }
        public string agencia { get; set; }
        public double saldo { get; set; }
        public int clienteId { get; set; }
    }
}
