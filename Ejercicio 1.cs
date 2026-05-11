double[] temperaturas = new double[7];
double sumaTemps = 0;

for (int i = 0; i < 7; i++)
{
    Console.Write($"Ingrese la temperatura del día {i + 1}: ");
    temperaturas[i] = double.Parse(Console.ReadLine());
    sumaTemps += temperaturas[i];
}

double maxTemp = temperaturas[0];
double minTemp = temperaturas[0];

Console.WriteLine("\nTemperaturas registradas:");
foreach (double t in temperaturas)
{
    Console.Write(t + "° ");
    if (t > maxTemp) maxTemp = t;
    if (t < minTemp) minTemp = t;
}

Console.WriteLine($"\nPromedio semanal: {sumaTemps / 7}");
Console.WriteLine($"Temperatura más alta: {maxTemp}");
Console.WriteLine($"Temperatura más baja: {minTemp}");