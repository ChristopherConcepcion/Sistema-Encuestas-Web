using System;
using System.Collections.Generic;
using System.Linq;

namespace Encuestas.Aplicacion.Analisis;

public class AnalisisEscala : ITipoAnalisis
{
    public object Analizar(IEnumerable<string> respuestas, object? extra = null)
    {
        var valores = respuestas
            .Select(r => int.TryParse(r, out var val) ? val : (int?)null)
            .Where(v => v.HasValue)
            .Select(v => v.Value)
            .OrderBy(v => v)
            .ToList();

        int count = valores.Count;
        double mediana = 0;

        if (count > 0)
        {
            mediana = count % 2 == 1
                ? valores[count / 2]
                : (valores[(count / 2) - 1] + valores[count / 2]) / 2.0;
        }

        return new
        {
            Promedio = valores.Any() ? valores.Average() : 0,
            Moda = valores.GroupBy(v => v).OrderByDescending(g => g.Count()).FirstOrDefault()?.Key ?? 0,
            Mediana = mediana
        };
    }
}
