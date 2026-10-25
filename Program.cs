using Clase;
using Models;

// ================================================== //
// CÓDIGO DE CLASE (descomentar para verlo) //
// ================================================== //
// DemoClase.Ejecutar(); //
// var menuApp = new MenuApp(); //
// menuApp.MostrarMenu(); //

// ================================================== //
// PRÁCTICA - RESTAURANTE //
// ================================================== //
Console.WriteLine("========== RESTAURANTE ==========");

Console.Write("Primer entrante -> ");
Entrante entrante1 = new Entrante("Patatas bravas", 6m, 3, true);
Console.WriteLine(entrante1.ObtenerDescripcion());

Console.Write("Segundo entrante -> ");
Entrante entrante2 = new Entrante("Nachos", 14m, 5, false);
Console.WriteLine(entrante2.ObtenerDescripcion());

Console.Write("Tercer entrante -> ");
Entrante entrante3 = new Entrante("Ensaladilla rusa", 20m, 10, true);
Console.WriteLine(entrante3.ObtenerDescripcion());