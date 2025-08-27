/*
try
{
    Console.WriteLine("Informe seu nome: ");
    string nome = Console.ReadLine();
    Console.WriteLine("Informe seu salário: ");
    decimal salario = decimal.Parse(Console.ReadLine());
    Console.WriteLine("Seja bem-vinda(o) {0}, o salário informado foi {1:C3}", nome, salario);

    //informem o valor do IRPF a ser pago de acordo com o salário informado. Utilize a tabela real de desconto de IRPF
    decimal irpfDevido;
    if (salario <= 2259.20m)
        irpfDevido = 0;
    else if (salario <= 2826.65m)
        irpfDevido = salario * 0.075m - 169.21m;
    else if (salario <= 3751.05m)
        irpfDevido = salario * 0.15m - 381.44m;
    else if (salario <= 4664.68m)
        irpfDevido = salario * 0.225m - 662.77m;
    else
        irpfDevido = salario * 0.275m - 896m;

    Console.WriteLine($"Para o salário de {salario} o valor a ser pago de IRPF é {irpfDevido}, então o salário com desconto de IRPF será {salario - irpfDevido}");
}
catch (FormatException)
{
    Console.WriteLine("O salário deve ser informado em formato numérico.");
}
catch (Exception e)
{
    Console.WriteLine("Ocorreu um erro. Contate o suporte técnico.");
    Console.WriteLine(e.StackTrace);
}
*/
using ConceitosBasicos.uteis;
int opcao;

do
{

    Console.WriteLine("O que deseja fazer?");
    Console.WriteLine("Opcão 1- Soma dois numero \n1, Opção 2- Metros e milimetros \n2, Opção 3- Calcula aumento \n3 nehuma das anteriores digite 0");
    opcao = int.Parse(Console.ReadLine());


    switch (opcao)
    {

        case 1:
            SomaDoisNumeros somaDoisNumeros = new SomaDoisNumeros();
            Console.WriteLine("Entre com o primeiro numero: ");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("Entre com o segundo numero: ");
            int n2 = int.Parse(Console.ReadLine());
            int resultado = somaDoisNumeros.Somar(n1, n2);
            Console.WriteLine(resultado);
            break;

        case 2:
            MetrosMilimetros metrosMilimetros = new MetrosMilimetros();
            int milimetros = MetrosMilimetros.Converter(2);
            Console.Write(milimetros);
            break;

        case 3:
            CalculaAumento calculaAumento = new CalculaAumento();
            Console.WriteLine("informe o salário: ");
            decimal salario = Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Informe o percentual de aumento: ");
            float percentual = float.Parse(Console.ReadLine());
            decimal percentualAumento = calculaAumento.Calcular(salario, percentual);
            Console.WriteLine($"Para o salério {salario:c2}, o aumento de {percentual}% corresponde a {percentualAumento}");
            Console.WriteLine($"O novo salário é {salario + percentualAumento}");
            break;

        default:
            Console.WriteLine("Opção invalida");
            break;
    }

} while (opcao != 0);




