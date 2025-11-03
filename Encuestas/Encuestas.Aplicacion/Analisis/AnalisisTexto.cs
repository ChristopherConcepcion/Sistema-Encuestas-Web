using System.Collections.Generic;
using System.Linq;

namespace Encuestas.Aplicacion.Analisis;

public class AnalisisTexto : ITipoAnalisis
{
    public object Analizar(IEnumerable<string> respuestas, object? extra = null)
    {
        return respuestas.ToList();
    }
}
