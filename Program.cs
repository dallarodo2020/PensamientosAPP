
string opcion = "";


Console.WriteLine("-------------------------------");
Console.WriteLine("Hola Pensamientos APP!");
Console.WriteLine("-------------------------------");

Console.WriteLine("1- Crear un pensamiento");
Console.WriteLine("2- Listar pensamientos");
Console.WriteLine("3- Eliminar un pensamiento");
Console.WriteLine("4- Salir");



System.Console.WriteLine("Presiona una tecla para finalizar...");
 opcion = Console.ReadLine();

 if (opcion == "4")
 {
    Environment.Exit(0);
 } else if (opcion != "1" && opcion != "2" && opcion != "3")
 {
    Console.WriteLine("Opción no válida");
 }

Console.ReadKey();