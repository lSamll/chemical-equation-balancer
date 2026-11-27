# Balanceador de ecuaciones químicas en C#

Proyecto académico de **Ingeniería en Sistemas Computacionales**: una aplicación de consola que recibe una ecuación química y calcula coeficientes de balanceo usando operaciones matriciales.

**Tecnologías:** C# · .NET 9 · MathNet.Numerics 5.0.0 · programación orientada a objetos.

## ¿Qué hace?

- Recibe ecuaciones como `H2 + O2 -> H2O`.
- Identifica los elementos de cada compuesto mediante expresiones regulares.
- Construye una matriz de conservación de elementos y calcula un vector del núcleo con MathNet.Numerics.
- Normaliza los coeficientes a valores enteros y realiza comprobaciones de consistencia.
- Muestra la ecuación resultante y los nombres de los elementos identificados en una tabla periódica incluida en el proyecto.
- Genera mensajes de **diagnóstico** sobre el procedimiento; estos mensajes no sustituyen pruebas unitarias automatizadas.

## Requisitos

- [.NET SDK 9](https://dotnet.microsoft.com/download/dotnet/9.0)
- Conexión a NuGet para restaurar **MathNet.Numerics 5.0.0** la primera vez.

## Ejecución

Clona el repositorio y, desde la carpeta principal, ejecuta:

```bash
dotnet restore
dotnet run --project BalanceadorCompleto.csproj
```

El programa solicitará una ecuación con reactivos y productos separados por `->`, y compuestos separados por `+`.

**Entrada de ejemplo:**

```text
H2 + O2 -> H2O
```

**Balance esperado para ese ejemplo:**

```text
2H2 + O2 -> 2H2O
```

> El balance mostrado es un ejemplo matemático esperado; la ejecución y compilación del código publicado todavía requieren validación en un entorno .NET con dependencias restauradas.

## Estructura

```text
.
├── BalanceadorCompleto.csproj
├── Program.cs
├── Centro/
│   └── Balanceador.cs
├── Modelos/
│   ├── Compuesto.cs
│   └── Ecuacion.cs
├── Datos/
│   └── TablaPeriodica.cs
└── Diagnostico/
    └── TestLog.cs
```

- `Program.cs`: entrada por consola, control de errores y presentación de resultados.
- `Centro/Balanceador.cs`: matriz, cálculo del núcleo y normalización de coeficientes.
- `Modelos/`: representación y análisis de fórmulas y ecuaciones.
- `Datos/TablaPeriodica.cs`: consulta de nombres y números atómicos.
- `Diagnostico/TestLog.cs`: impresión de pasos y verificaciones del algoritmo.

## Alcance y limitaciones

Esta versión es **educativa**. El parser de fórmulas reconoce símbolos de elementos y cantidades simples, pero **no interpreta correctamente todas las fórmulas químicas**, como grupos entre paréntesis, cargas iónicas o notaciones más complejas. El balanceo basado en el primer vector del núcleo y el redondeo puede no producir una solución adecuada en casos ambiguos o avanzados.

No debe considerarse una herramienta de validación química para aplicaciones profesionales sin pruebas y mejoras adicionales.

## Autoría

Desarrollado por **Samuel Lozano Orona** como proyecto académico en el **Instituto Tecnológico de Durango**.

Para su publicación en GitHub se organizó el código fuente y se omitieron archivos compilados y datos académicos personales. No se incluye material de clase de terceros.
