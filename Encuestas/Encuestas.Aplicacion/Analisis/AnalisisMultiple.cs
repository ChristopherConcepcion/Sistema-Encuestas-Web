using System;
using System.Collections.Generic;
using System.Linq;

namespace Encuestas.Aplicacion.Analisis;

public class AnalisisMultiple : ITipoAnalisis
{
    public object Analizar(IEnumerable<string> respuestas, object? extra = null)
    {
        if (extra is not IEnumerable<(int Id, string Texto)> opciones)
            return "Sin opciones";

        var total = respuestas.Count();

        return opciones
            .Select(op =>
            {
                var conteo = respuestas.Count(r => r == op.Id.ToString());
                var porcentaje = total > 0 ? (conteo * 100.0 / total) : 0;

                return new
                {
                    Texto = op.Texto,
                    Votos = conteo,
                    Porcentaje = Math.Round(porcentaje, 2)
                };

            })
            .Where(r => r.Votos > 0)
            .ToList();
    }
}
