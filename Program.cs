//Cree un diccionario de tipo string, double donde almacene el nombre
//de un estudiante y su nota. Muestre la nota de uno en específico.

Dictionary<string, double> estudiante = new Dictionary<string, double>();

estudiante.Add("Juan Gonzales", 78.2);
string nombre = "Juan Gonzales";
double nota = estudiante[nombre];
Console.WriteLine("estudiante: " + nombre + " nota: " + nota);