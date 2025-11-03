using System;

namespace Encuestas.Aplicacion.Analisis;

public class AnalisisFactory
{
    public static ITipoAnalisis Crear(string tipo)
    {
        return tipo.ToLower() switch
        {
            "escala" => new AnalisisEscala(),
            "multiple" or "opcion"=> new AnalisisMultiple(),
            "texto" => new AnalisisTexto(),
            _ => throw new NotSupportedException("Tipo de pregunta no soportado")
        };
    }
}
