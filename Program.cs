
string opcion = "";

while (opcion != "4") {

 MostrarMenu(); 





System.Console.WriteLine("Presiona una tecla para finalizar...");
 opcion = Console.ReadLine();

 if (opcion == "1")
 {
    Console.WriteLine("Has seleccionado crear un pensamiento");
 } else if (opcion == "2")
 {
    Console.WriteLine("Has seleccionado listar pensamientos");
 } else if (opcion == "3")
 {
    Console.WriteLine("Has seleccionado eliminar un pensamiento");
 } else if (opcion == "4")
 {
    Environment.Exit(0);
 } else if (opcion != "1" && opcion != "2" && opcion != "3")
 {
    Console.WriteLine("Opción no válida");
 } }

Console.ReadKey();

void MostrarMenu()
{
    Console.WriteLine("-------------------------------");
    Console.WriteLine("Hola Pensamientos APP!");
    Console.WriteLine("-------------------------------");

    Console.WriteLine("1- Crear un pensamiento");
    Console.WriteLine("2- Listar pensamientos");
    Console.WriteLine("3- Eliminar un pensamiento");
    Console.WriteLine("4- Salir");
}
