int[] puntajes = new int[6];
int mayoresA500 = 0;

for (int i = 0; i < 6; i++)
{
    Console.Write($"Ingrese puntaje de partida {i + 1}: ");
    puntajes[i] = int.Parse(Console.ReadLine());
    if (puntajes[i] > 500) mayoresA500++;
}


int puntajeMax = puntajes[0];
for (int i = 1; i < 6; i++)
{
    if (puntajes[i] > puntajeMax) puntajeMax = puntajes[i];
}

for (int i = 0; i < 6 - 1; i++)
{
    for (int j = 0; j < 6 - i - 1; j++)
    {
        if (puntajes[j] > puntajes[j + 1])
        {
            int temp = puntajes[j];
            puntajes[j] = puntajes[j + 1];
            puntajes[j + 1] = temp;
        }
    }
}

Console.WriteLine($"\nPuntaje más alto: {puntajeMax}");
Console.WriteLine($"Puntajes mayores a 500: {mayoresA500}");
Console.WriteLine("Puntajes ordenados:");
foreach (int p in puntajes) Console.Write(p + " ");