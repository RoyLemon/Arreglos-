double[] ventas = new double[7];
double totalVentas = 0;
int diasSuperiores150 = 0;

for (int i = 0; i < 7; i++)
{
    Console.Write($"Venta del día {i + 1}: ");
    ventas[i] = double.Parse(Console.ReadLine());
    totalVentas += ventas[i];
    
    if (ventas[i] > 150) diasSuperiores150++;
}

double ventaBaja = ventas[0];
foreach (double v in ventas)
{
    if (v < ventaBaja) ventaBaja = v;
}

Console.WriteLine($"\nTotal vendido: {totalVentas}");
Console.WriteLine($"Días con ventas > 150: {diasSuperiores150}");
Console.WriteLine($"Venta más baja: {ventaBaja}");