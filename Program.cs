//Cree un diccionario de tipo int, string y agregue 5 ciudades
//con su respectivo código. Luego muestre una ciudad usando su clave.

Dictionary<int, string> ciudades = new Dictionary<int, string>();

ciudades.Add(1, "Guatemala");
ciudades.Add(2, "Madrid");
ciudades.Add(3, "New York");
ciudades.Add(4, "Paris");
ciudades.Add(5, "Londres");

int primerClave = 1;
string primerCiudad = ciudades[primerClave];
Console.WriteLine("La primer ciudad es: " + primerCiudad);