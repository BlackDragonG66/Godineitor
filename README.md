# Godineitor

Godineitor es una aplicación de escritorio para mantenimiento y productividad en Windows con interfaz bilingüe (ES/EN).

## Requisitos
- .NET SDK 9.0 o superior
- Windows 10/11

## Compilar y ejecutar
- Compilar: dotnet build
- Ejecutar: dotnet run

## Estado actual
- Interfaz principal con 7 herramientas y navegación.
- Cambio de idioma en tiempo real (ES/EN).
- Detección de modo administrador y opción de reinicio con privilegios.
- Herramienta de hash (generar/validar) funcional.
- Herramientas PDF (unir, partir, compresión básica) funcionales.
- Limpieza de Excel con OpenXML (copia hojas, estilos y gráficos cuando es posible).
- Limpieza de temporales y caché (Edge, Chrome, Firefox, Opera, Windows temp).

## Dependencias
- PdfSharpCore (merge/split/compress PDF)
- DocumentFormat.OpenXml (limpieza de Excel)

