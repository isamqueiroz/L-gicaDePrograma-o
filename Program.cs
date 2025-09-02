//variáveis 
//c# - linguagem fortemente tipada 
//tipos de dados: string, int, float, double, bool
//tipoDeDado nomeDaVariavel = valor atribuido
string nome = "Isa"; //criando e atribuindo a variavel 
int idade = 17;

Console.WriteLine("o nome do usuário é: " + nome);
Console.WriteLine($"A idade do usuário é: {idade}");//imprimi a variael com interpolação



//var
 Console.WriteLine("---------------------------Var-------------------------------------------------");
var nomeDois = "adrielli";
var idadeDois = 17;
var verificação = true;
Console.WriteLine(nomeDois);
Console.WriteLine(idadeDois);
Console.WriteLine(verificação);


Console.WriteLine("---------------------------Constantes-------------------------------------------------");
//constantes
const int qtdDeMeses = 12;
Console.WriteLine($"um ano tem {qtdDeMeses} meses");


Console.WriteLine("---------------------------OPERADORES ARITIMÈTICOS-------------------------------------------------");
//operadores
int anoAtual = 2025;
int anoNascimento = 2008;

int idadeTres = anoAtual - anoNascimento;

float trocadoMae = 2.20f;
float trocadoVo = 150.60f;

float trocadoTotal = trocadoMae + trocadoVo;

Console.WriteLine("A idade da isa é " + idadeTres);
Console.WriteLine("O trocado total é R$" + trocadoTotal);

int numero01 = 6;
int numero02 = 2;

int multiplicação = numero01 * numero02;
int divisão = numero01 / numero02;
int resto = numero01 % numero02;

Console.WriteLine($"O resultado da multiplicação é: {multiplicação}");
Console.WriteLine($"O resultado da divisão é: {divisão}");
Console.WriteLine($"O resultado da resto é: {resto}");

Console.WriteLine("---------------------------OPERADORES LÓGICOS-------------------------------------------------");

int idadeKaue = 18;
bool suco = false;
bool roupaDeTime = false;

if(idadeKaue >=18 && !suco || !roupaDeTime )
{
    Console.WriteLine("Vamos começar, TUTS TUTS");
}
else
{
  Console.WriteLine("Uma pena é proibido a entrada de menores de idade e consumo");
}
Console.WriteLine("---------------------------------OPERADORES CONDICIONAIS------------------------------------------");

int dindinKaue = int.Parse(Console.ReadLine());
int dindinIsa =  int.Parse(Console.ReadLine());

if(dindinKaue > dindinIsa)
{
    Console.WriteLine("O kaue paga a pizza hoje!");

}else if(dindinKaue < dindinIsa)
{
 Console.WriteLine("a isa paga pizza hoje");
}else
{
 Console.WriteLine("vão rachar a pizza hoje😁");

}
Console.WriteLine("-----------------------------------------------------------------------");


//switch case
string diaDaSemana = "Terça-feira";
//domiNGO
//DOMINGO
//domingo != Domingo != DOMINGO
switch (diaDaSemana.ToLower())
{
    case "domingo":
        Console.WriteLine("Domingou, hora do fantástico comendo pastel");
        break;
    case "segunda-feira":
        Console.WriteLine("Segundou, sono bravo");
        break;
    case "terça-feira":
        Console.WriteLine("Terçou, dia da pizza em dobro!");
        break;
    case "quarta-feira":
        Console.WriteLine("Quartouuu, hora da fejuca");
        break;
    case "quinta-feira":
        Console.WriteLine("Quintouuu, NÃO AGUENTO MAIS");
        break;
    case "sexta-feira":
        Console.WriteLine("Sextouu, dia de maldade 😎");
        break;
    case "sábado":
        Console.WriteLine("Sábado, faxina, pipoca e chocolate 😋");
        break;
    default:
        Console.WriteLine("ops esse dia no exist");
        break;
}

//Laços
Console.WriteLine("----------- LAÇOS DE REPETIÇÃO---------------");
//for(inicializador; condição; incrementa/decrementa)
for (int i = 1; i <= 10; i++)
{
    Console.WriteLine(i);
}
//i-- == i - 1
//i++ == i + 1
for (int i = 10; i >= 1; i--)
{
    Console.WriteLine(i);
}

//while(condicao){}
bool amarVoce = true;

while (amarVoce)
{
    Console.WriteLine($"TE AMO ❤🤍🌻");
    amarVoce = false;
}
//do while
bool minerio = false;

do
{
    Console.WriteLine("Minerando...💎");
} while (minerio);

Console.WriteLine("-----------------------------------------------");