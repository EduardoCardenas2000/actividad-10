//Cree un diccionario de estudiantes. Agregue 3 registros
//y luego elimine uno usando Remove.

Dictionary<int, string> estudiantes = new Dictionary<int, string>();

estudiantes.Add(1, "Juan");
estudiantes.Add(2, "Jose");
estudiantes.Add(3, "Andres");

Console.WriteLine("Lista principal");
foreach (var e in estudiantes)
{
    Console.WriteLine("ID: " + e.Key + " | nombre: " + e.Value);
}

estudiantes.Remove(1);

Console.WriteLine("Lista despues de eliminar estudiante 1: ");
foreach (var e in estudiantes)
{
    Console.WriteLine("ID: " + e.Key + " | nombre: " + e.Value);
}