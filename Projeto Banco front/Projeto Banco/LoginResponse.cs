using System;
using System.Collections.Generic;
using System.Text;

namespace Projeto_Banco
{
    public class LoginResponse
    {
        public bool sucesso { get; set; }
        public string mensagem { get; set; }
        public string nome { get; set; }
        public string agencia { get; set; }
        public string numeroConta { get; set; }
        public double? saldo { get; set; }
    }
}
