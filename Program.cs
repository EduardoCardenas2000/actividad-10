//Cree un diccionario que almacene ID (int) y nombre (string) de 3 estudiantes.
//Luego muestre el nombre de uno específico usando su ID.

Dictionary<int, string> estudiantes = new Dictionary<int, string>();
estudiantes.Add(1, "Juan Gonzales");
estudiantes.Add(2, "Jose Torres");
estudiantes.Add(3, "Anderson Garcia");
int mostrarID = 1;
string  nombreID = estudiantes[mostrarID];
Console.WriteLine("El estudiante con ID " + mostrarID + " es: " + nombreID);