using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ATIVIDADE_EAD__28_11_
{
    public class ContaBancaria
    {
        public string NumeroConta { get; set; }
        public double Saldo { get; set; }
        public void Depositar(double valor)
        {
            Saldo += valor;
        }
        public bool Sacar(double valor)
        {
            if (valor <= Saldo)
            {
                Saldo -= valor;
                return true;
            }

            return false;
        }

        public double ExibirSaldo()
        {
            return Saldo;
        }
    }
}