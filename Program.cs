Console.WriteLine ("Me informe seu peso");
string pesodigitado = Console.ReadLine ()!;
double peso = Convert.ToDouble (pesodigitado);

Console.WriteLine ("Me informe sua altura");
string alturadigitada = Console.ReadLine ()!;
double altura = Convert.ToDouble (alturadigitada);

double imc = peso/(altura * altura); 
Console.WriteLine ($"seu imc é:  {imc}");
