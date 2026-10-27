# Restaurant

Aplicación de consola en C# para la gestión de pedidos de un restaurante, desarrollada como práctica del módulo **Desarrollo Web en Entorno Servidor** · Grado Superior en DAW · Centro San Valero.

![C#](https://img.shields.io/badge/C%23-512BD4?style=flat&logo=dotnet&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![Estado](https://img.shields.io/badge/estado-en_desarrollo-orange?style=flat)

## 📖 Descripción

Restaurant simula la gestión de los pedidos de un restaurante: permite registrar los productos que pide un cliente, calcular el importe total y guardar el pedido para recuperarlo más adelante.

El proyecto aplica los fundamentos de la programación orientada a objetos en C#: herencia, clases abstractas, interfaces y polimorfismo.

## 📋 Funcionalidades

**Productos**

- Entrantes, platos principales, bebidas y postres con sus ingredientes
- Combos formados por un plato principal, una bebida y un postre
- Descuentos en los productos que lo admiten
- Control de alérgenos en las bebidas

**Pedidos**

- Añadir productos indicando la cantidad
- Consultar el pedido actual y calcular el total
- Gestionar el estado del pedido
- Guardar el pedido en JSON y recuperarlo al volver a abrir la aplicación

## 🛠️ Tecnologías

| Categoría | Tecnología |
|---|---|
| Lenguaje | C# |
| Framework | .NET 8 |
| Persistencia | JSON (System.Text.Json) |
| Entorno de desarrollo | Visual Studio Code |
| Control de versiones | Git / GitHub |

## 🚀 Puesta en marcha

**Requisitos:** [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/PabloUbieto-DAW/dwes-restaurant.git
cd dwes-restaurant
dotnet run
```

## 📁 Estructura

```
├── Clase/        # Código explicado en clase (demo y menú original)
├── Interfaces/   # Contratos: IDescontable, IConAlergenos
├── Models/       # Productos, pedidos y estados
├── Utils/        # Utilidades de fechas
├── Program.cs    # Punto de entrada de la práctica
└── Restaurant.sln
```

## 👤 Autor

**Pablo Ubieto Foncillas** · [GitHub](https://github.com/PabloUbieto) · [LinkedIn](https://www.linkedin.com/in/pablo-ubieto-foncillas)

2º DAW · Centro San Valero · Curso 2026/2027 · Desarrollo Web en Entorno Servidor
