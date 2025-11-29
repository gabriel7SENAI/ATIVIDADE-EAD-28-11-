using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ATIVIDADE_EAD__28_11_
{
    public class Aluno
    {
        public string Nome { get; set; }
        public double Nota1 { get; set; }
        public double Nota2 { get; set; }
        public double CalcularMedia()
        {
            return (Nota1 + Nota2) / 2;
        }
        public string VerificarSituacao()
        {
            if (CalcularMedia() >= 7)
            {
                return "aprovado";
            }
            else if (CalcularMedia() >= 5)
            {
                return "recuperação";
            }
            else
            {
                return "reprovado";
            }
        }
    }
}