using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE_EAD__28_11_
{
    public class Pessoa
    {
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string ExibirDados()
        {
            return "Nome: " + Nome + "\nIdade: " + Idade;
        }
    }
}