using ATIVIDADE_EAD__28_11_;

Console.Clear();

// Pessoa pessoa = new Pessoa();

// Console.Write("digite seu nome: ");
// pessoa.Nome = Console.ReadLine();

// Console.Write("digite sua idade: ");
// pessoa.Idade = int.Parse(Console.ReadLine());

// Console.WriteLine(pessoa.ExibirDados());



// ContaBancaria contaBancaria = new ContaBancaria();

// Console.Write("digite o número da sua conta: ");
// contaBancaria.NumeroConta = Console.ReadLine();
// contaBancaria.Saldo = 500;

// Console.WriteLine($"seu saldo é de R${contaBancaria.Saldo}");

// Console.Write("selecione a opção: \n1 - Depositar \n2 - Sacar \n");
// string opcao = Console.ReadLine();

// if (opcao == "1")
// {
//     Console.Write("quanto deseja depositar: R$");
//     double deposito = double.Parse(Console.ReadLine());

//     contaBancaria.Depositar(deposito);
//     Console.WriteLine("depósito feito.");
// }
// else if (opcao == "2")
// {
//     Console.Write("quanto deseja sacar: R$");
//     double saque = double.Parse(Console.ReadLine());

//     if (contaBancaria.Saldo > 0)
//     {
//         contaBancaria.Sacar(saque);
//         Console.WriteLine("saque feito.");
//     }
//     else
//     {
//         Console.WriteLine("saldo insuficiente.");
//     }

// }
// else
// {
//     Console.WriteLine("opção inválida.");
// }

// Console.WriteLine($"seu saldo agora é de R${contaBancaria.Saldo}");



// Calculadora calculadora = new Calculadora();

// Console.Write("digite o primeiro número: ");
// int n1 = int.Parse(Console.ReadLine());

// Console.Write("digite o segundo número: ");
// int n2 = int.Parse(Console.ReadLine());

// Console.Write("selecione a opção: \n1 - somar \n2 - subtrair \n3 - multiplicar \n4 - dividir \nopção: ");
// string opcao = Console.ReadLine();

// if (opcao == "1")
// {
//     Console.WriteLine($"{n1} + {n2} = {calculadora.Somar(n1, n2)}");
// }
// else if (opcao == "2")
// {
//     Console.WriteLine($"{n1} - {n2} = {calculadora.Subtrair(n1, n2)}");
// }
// else if (opcao == "3")
// {
//     Console.WriteLine($"{n1} x {n2} = {calculadora.Multiplicar(n1, n2)}");
// }
// else if (opcao == "4")
// {
//     Console.WriteLine($"{n1} : {n2} = {calculadora.Dividir(n1, n2)}");
// }
// else
// {
//     Console.WriteLine("opção inválida");
// }



// Console.Write("nome do produto: ");
// string nome = Console.ReadLine();

// Console.Write("preço: R$");
// double preco = double.Parse(Console.ReadLine());

// Console.Write("quantidade: ");
// int quantidade = int.Parse(Console.ReadLine());

// Produto produto = new Produto(nome, preco, quantidade);

// Console.WriteLine($"produto: {produto.Nome}");
// Console.WriteLine($"valor total: R${produto.CalcularTotal():N2}");



// Aluno aluno = new Aluno();

// Console.Write("digite sua 1° nota: ");
// aluno.Nota1 = double.Parse(Console.ReadLine());

// Console.Write("digite sua 2° nota: ");
// aluno.Nota2 = double.Parse(Console.ReadLine());

// Console.WriteLine($"sua média é de {aluno.CalcularMedia()}. sua situação é: {aluno.VerificarSituacao()}");
