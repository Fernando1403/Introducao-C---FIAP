//bool isAdult = true;
//bool hasPermission = false;
//bool isMember = true;

//if(isAdult && hasPermission)
//{
//    Console.WriteLine("Acesso Concedido! Voce e adulto e tem permissao");
//}
//else
//{
//    Console.WriteLine("Acesso negado! Voce nao atende aos requisitos");
//}

//if(isAdult || hasPermission)
//{
//    Console.WriteLine("Voce e adulto ou tem permissao");
//}
//else
//{
//    Console.WriteLine("Voce nao e adulto e nao tem permissao");
//}

//if (!hasPermission)
//{
//    Console.WriteLine("Voce nao tem permissao");
//}

//if(isAdult && (hasPermission || isMember))
//{
//    Console.WriteLine("Acesso condedido, voce é adulto e ou tem permissao ou e membro");
//}
//else
//{
//    Console.WriteLine("Acesso negado, voce nao atende aos requisitos");
//}

//int numero = 10;
//Console.WriteLine("Valor inicial: " + numero);

//numero += 5;
//Console.WriteLine("Valor apos +=5 " + numero);

//numero -= 3;
//Console.WriteLine("Valor apos -=3 " + numero);

//numero *= 2;
//Console.WriteLine("Valor apos *=2 " + numero);

//numero /= 4;
//Console.WriteLine("Valor apos /=4 " + numero);

//int idade = 30;
//int populacaoSaoPaulo = 1200000;

//float altura = 1.75f;
//decimal precoProduto = 9.99m;
//double pi = 3.14;

//char primeiraLetra = 'J';
//string nome = "Joao da Silva";

//bool estaAprovado = true;

//Console.WriteLine("Idade: " + idade);
//Console.WriteLine("População SP: " + populacaoSaoPaulo);
//Console.WriteLine("Altura: " + altura);
//Console.WriteLine("Pi: " + pi);
//Console.WriteLine("Preço do produto: " + precoProduto);
//Console.WriteLine("Primeira Letra: " + primeiraLetra);
//Console.WriteLine("Nome: " + nome);
//Console.WriteLine("Está Aprovado: " + estaAprovado);

double CalcularMedia(double nota1, double nota2, double nota3)
{
    double media = (nota1 + nota2 + nota3) / 3;

    return media;
}

Console.WriteLine("Digite a nota 1:");
double nota1 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a nota 3:");
double nota2 = double.Parse(Console.ReadLine());

Console.WriteLine("Digite a nota 3:");
double nota3 = double.Parse(Console.ReadLine());

double mediaCalculada = CalcularMedia(nota1, nota2, nota3);

if (mediaCalculada >= 6)
{
    Console.WriteLine("A sua media é: " + mediaCalculada + " você passou parabens!");
}
else
{
    Console.WriteLine("A sua media é: " + mediaCalculada + " você reprovou!");
}