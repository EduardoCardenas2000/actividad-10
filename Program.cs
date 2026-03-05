//Cree un diccionario que almacene ID (int) y nombre (string) de 3 estudiantes.
//Luego muestre el nombre de uno específico usando su ID.

Dictionary<int, string> productos = new Dictionary<int, string>();
productos.Add(1, "pc gamer");
productos.Add(2, "balon");
productos.Add(3, "dispositivo movil");

Console.WriteLine("Lista de productos: ");
foreach  (var producto in productos)
{
    Console.WriteLine("codigo: " + producto.Key + "producto: " + producto.Value);
}