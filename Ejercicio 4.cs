int[] categorias = new int[5];
int totalLibros = 0;

for (int i = 0; i < 5; i++)
{
    Console.Write($"Libros vendidos en categoría {i + 1}: ");
    categorias[i] = int.Parse(Console.ReadLine());
    totalLibros += categorias[i];
}

int mayorVenta = categorias[0];
int indiceCategoria = 1;
for (int i = 1; i < 5; i++)
{
    if (categorias[i] > mayorVenta)
    {
        mayorVenta = categorias[i];
        indiceCategoria = i + 1;
    }
}

Console.WriteLine($"\nTotal de libros vendidos: {totalLibros}");
Console.WriteLine($"Categoría con más ventas: Categoría {indiceCategoria} ({mayorVenta} unidades)");
Console.WriteLine($"Promedio de ventas: {totalLibros / 5.0}");