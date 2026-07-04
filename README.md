# Conway3D

A 3D implementation of Conway's Game of Life, built in C# using MonoGame (XNA) and OpenGL.

## Rules

Currently follows the **B4/S45** rule set:
- A dead cell becomes alive if it has exactly **4** live neighbors (Birth)
- A live cell survives if it has **4 or 5** live neighbors (Survival)

## Built With

- C#
- MonoGame (XNA)
- OpenGL

## Getting Started

### Prerequisites

- .NET SDK
- MonoGame

### Running

```bash
git clone https://github.com/hritik-patel/Conways-3D.git
cd Conways-3D
dotnet run
```
