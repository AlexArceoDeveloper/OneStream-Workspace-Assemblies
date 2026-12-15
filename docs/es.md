# Informe de gestión con C# y OneStream

[Ver informe de marzo](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/flash-2026M3.html) · [Código](../src/ReportingCore.cs) · [Instalación](deployment.md) · [Recetas de integración](recipes.md)

**¿De dónde salen los 6.100 € por encima del presupuesto?** Los ingresos subieron 8.500 € sobre el plan y los gastos fueron 2.400 € mayores de lo esperado. El resultado fue 47.600 €, frente a los 41.500 € presupuestados. Son cifras ficticias.

Para reproducir el análisis con el SDK de .NET 10, ejecuta desde la raíz:

```sh
dotnet run --project demo -- 2026M3
dotnet run --project tests/core
dotnet run --project tests/routing
```

Abre `flash-2026M3.html`. Cambia a `2026M2` para comprobar cómo se representa una bajada de gastos. El archivo se genera en la carpeta actual y se sustituye si vuelves a elegir el mismo mes.

## Flujo dentro de OneStream

1. Crea una unidad de mantenimiento **ReportingLab** dentro del workspace **Default**. La unidad que también se llama Default no permite alojar la biblioteca.
2. En la aplicación de pruebas crea el assembly C# **ArceoReporting**. Usa solo los siete archivos indicados en la [guía](deployment.md). Compila antes de registrar la fábrica.
3. Para el título usa `XFBR(WSMU,FlashTitle,Period=2026M3)`. Para los datos usa `{WSMU}{FlashVariance}{Period=2026M3}` y `{WSMU}{FlashTrend}{Period=2026M3}`. Los dos adaptadores usan datos de demostración.
4. Si necesitas que los cálculos los haga el cubo, prepara las [dos vistas](dynamic-views.md), mapea las cuentas a tu aplicación y comprueba la fábrica de ámbito workspace. La vista mensual y la acumulada comparten las columnas del diseño guardado. No sustituyas otras rutas ya instaladas.
5. Cada error genera una referencia para buscarlo en el registro sin volcar datos financieros. Las pruebas locales usan sustitutos de las interfaces. **No equivalen a compilar ni ejecutar en una instalación de OneStream.**
