double[] notas = new double[8];
double sumaNotas = 0;
int reprobados = 0;

for (int i = 0; i < 8; i++)
{
    Console.Write($"Nota del estudiante {i + 1}: ");
    notas[i] = double.Parse(Console.ReadLine());
    sumaNotas += notas[i];
    if (notas[i] < 60) reprobados++; // Suponiendo que se aprueba con 70
}

Console.WriteLine("\nNotas aprobadas (>= 60):");
foreach (double n in notas)
{
    if (n >= 60) Console.Write(n + " ");
}

Console.WriteLine($"\nEstudiantes reprobados: {reprobados}");
Console.WriteLine($"Promedio general: {sumaNotas / 8}");