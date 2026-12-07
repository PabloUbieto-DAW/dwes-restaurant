<div align="center">

[Español](README.md) | **English**

# Restaurant

Console application in C# for managing restaurant orders.

</div>

## Description

Practice project for the module **Server-Side Web Development** · Higher Vocational Diploma in Web Application Development (DAW) · Centro San Valero.

Restaurant simulates the management of a restaurant's orders: it lets you register the products a customer orders, calculate the total and save the order to retrieve it later.

The project applies the fundamentals of object-oriented programming in C#:

- Inheritance and abstract classes: `Producto` and its derived classes
- Interfaces: `IDescontable` and `IConAlergenos`
- Polymorphism: lists of `Producto` with starters, main courses, drinks and desserts
- Polymorphic JSON serialization with `System.Text.Json`

## Features

**Products**

- Starters, main courses, drinks and desserts with their ingredients
- Combos made up of a main course, a drink and a dessert
- Discounts on the products that support them
- Allergen control on drinks

**Orders**

- Add products specifying the quantity
- View the current order and calculate the total
- Manage the order status: new, pending, in preparation, sent, delivered, cancelled or lost
- Save the order to JSON and recover it when reopening the application

## Technologies

C# · .NET 8 · JSON (System.Text.Json) · Visual Studio Code · Git / GitHub

## Structure

```
├── Clase/        # Code explained in class (original demo and menu)
├── Interfaces/   # Contracts: IDescontable, IConAlergenos
├── Models/       # Products, orders and statuses
├── Utils/        # Date utilities
├── Program.cs    # Entry point of the practice
└── Restaurant.sln
```

## Getting started

**Requirements:** [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
git clone https://github.com/PabloUbieto-DAW/dwes-restaurant.git
cd dwes-restaurant
dotnet run
```

`Program.cs` contains the module's practice. The original class menu lives in `Clase/` and is enabled by uncommenting the lines at the top of `Program.cs`.

## Author

Pablo Ubieto Foncillas ([@PabloUbieto](https://github.com/PabloUbieto))

---

<div align="center">

2nd year DAW · Centro San Valero · Course 2026/2027 · Server-Side Web Development

</div>
