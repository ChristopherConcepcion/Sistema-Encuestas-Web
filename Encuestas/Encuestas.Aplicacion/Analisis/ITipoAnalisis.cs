using System;
using System.Collections.Generic;
using System.Linq;
using Encuestas.Dominio.Interfaces;

namespace Encuestas.Aplicacion.Analisis;

public interface ITipoAnalisis
{
    object Analizar(IEnumerable<string> respuestas, object? extra = null);
}