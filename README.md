<div align="center">

**Español** | [English](README.en.md)

# Restaurant

Aplicación de consola en C# para gestionar los pedidos de un restaurante.

</div>

## Descripción

Práctica del módulo **Desarrollo Web en Entorno Servidor** · Grado Superior en DAW · Centro San Valero.

Restaurant simula la gestión de los pedidos de un restaurante: permite registrar los productos que pide un cliente, calcular el importe total y guardar el pedido para recuperarlo más adelante.

El proyecto aplica los fundamentos de la programación orientada a objetos en C#:

- Herencia y clases abstractas: `Producto` y sus clases derivadas
- Interfaces: `IDescontable` e `IConAlergenos`
- Polimorfismo: listas de `Producto` con entrantes, platos, bebidas y postres
- Serialización JSON polimórfica con `System.Text.Json`

## Funcionalidades

**Productos**

- Entrantes, platos principales, bebidas y postres con sus ingredientes
- Combos formados por un plato principal, una bebida y un postre
- Descuentos en los productos que lo admiten
- Control de alérgenos en las bebidas

**Pedidos**

- Añadir productos indicando la cantidad
- Consultar el pedido actual y calcular el total
- Gestionar el estado del pedido: nuevo, pendiente, en preparación, enviado, entregado, cancelado o perdido
- Guardar el pedido en JSON y recuperarlo al volver a abrir la aplicación

## Tecnologías

C# · .NET 8 · JSON (System.Text.Json) · Visual Studio Code · Git / GitHub

## Estructura

```
├── Clase/        # Código explicado en clase (demo y menú original)
├── Interfaces/   # Contratos: IDescontable, IConAlergenos
├── Models/       # Productos, pedidos y estados
├── Utils/        # Utilidades de fechas
├── Program.cs    # Punto de entrada de la práctica
└── Restaurant.sln
```

## Puesta en marcha

**Requisitos:** [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/PabloUbieto-DAW/dwes-restaurant.git
cd dwes-restaurant
dotnet run
```

`Program.cs` contiene la práctica del módulo. El menú original de clase está en `Clase/` y se activa descomentando las líneas del principio de `Program.cs`.

## Autor

Pablo Ubieto Foncillas ([@PabloUbieto](https://github.com/PabloUbieto))

---

<div align="center">

2º DAW · Centro San Valero · Curso 2026/2027 · Desarrollo Web en Entorno Servidor

</div>
