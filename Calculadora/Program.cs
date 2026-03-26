string notatexto = Console.ReadLine();
int nota = Convert.ToInt32(notatexto);
if (nota < 5)
{
    Console.WriteLine("vc foi reprovado");
}
else if (nota >= 5 && nota <= 7)
{
    Console.WriteLine("vc esta de recuperação");
}
else
{
    Console.WriteLine("aprovado");
}
