using Encuestas.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Encuestas.Aplicacion.Servicios;
using Microsoft.AspNetCore.Mvc;
using Encuestas.API.Documentos;

namespace Encuestas.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AnalisisController : ControllerBase
{
    private readonly ServicioAnalisis _servicio;

    public AnalisisController(ServicioAnalisis servicio)
    {
        _servicio = servicio;
    }

    [HttpGet("encuesta/{encuestaId}")]
    public async Task<IActionResult> Analizar(int encuestaId)
    {
        var resultado = await _servicio.AnalizarEncuestaAsync(encuestaId);
        return Ok(resultado);
    }

    [HttpGet("exportar/excel/{encuestaId}")]
    public async Task<IActionResult> ExportarExcel(int encuestaId)
    {
        var resultado = await _servicio.AnalizarEncuestaAsync(encuestaId);

        using var workbook = new ClosedXML.Excel.XLWorkbook();
        var hoja = workbook.Worksheets.Add("Análisis");

        int fila = 1;
        hoja.Cell(fila++, 1).Value = $"Análisis de Encuesta #{encuestaId}";
        hoja.Cell(fila++, 1).Value = $"Generado: {DateTime.Now}";

        foreach (var item in resultado)
        {
            hoja.Cell(fila++, 1).Value = $"Pregunta #{item.PreguntaId}: {item.Texto}";
            hoja.Cell(fila++, 1).Value = $"Tipo: {item.Tipo}";

            if (item.Resultado is IEnumerable<object> lista)
            {
                var primerElemento = lista.FirstOrDefault();

                if (primerElemento is string) // caso texto libre
                {
                    hoja.Cell(fila++, 1).Value = "Respuestas:";
                    foreach (var texto in lista)
                    {
                        hoja.Cell(fila++, 1).Value = texto?.ToString();
                    }
                }
                else // caso tipo opción (lista de objetos)
                {
                    var props = primerElemento?.GetType().GetProperties()
                        .Where(p => p.GetIndexParameters().Length == 0)
                        .ToArray();

                    if (props != null && props.Length > 0)
                    {
                        // Encabezados
                        for (int i = 0; i < props.Length; i++)
                            hoja.Cell(fila, i + 1).Value = props[i].Name;

                        fila++;

                        // Filas de datos
                        foreach (var filaLista in lista)
                        {
                            for (int i = 0; i < props.Length; i++)
                            {
                                if (props[i].GetIndexParameters().Length == 0)
                                {
                                    hoja.Cell(fila, i + 1).Value = props[i].GetValue(filaLista)?.ToString();
                                }
                            }
                            fila++;
                        }
                    }
                    else
                    {
                        hoja.Cell(fila++, 1).Value = "Sin datos analizables.";
                    }
                }
            }
            else if (item.Resultado is string texto)
            {
                hoja.Cell(fila++, 1).Value = texto;
            }
            else if (item.Resultado != null)
            {
                var props = item.Resultado.GetType().GetProperties()
                    .Where(p => p.GetIndexParameters().Length == 0)
                    .ToArray();

                foreach (var prop in props)
                {
                    hoja.Cell(fila, 1).Value = prop.Name;
                    hoja.Cell(fila, 2).Value = prop.GetValue(item.Resultado)?.ToString();
                    fila++;
                }
            }
            else
            {
                hoja.Cell(fila++, 1).Value = "Sin resultados.";
            }

            fila++; // espacio entre preguntas
        }

        using var tempStream = new MemoryStream();
        workbook.SaveAs(tempStream);
        var buffer = tempStream.ToArray();

        return File(
            buffer,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Analisis_Encuesta_{encuestaId}.xlsx"
        );
    }


    [HttpGet("exportar/pdf/{encuestaId}")]
    public async Task<IActionResult> ExportarPDF(int encuestaId)
    {
        var resultado = await _servicio.AnalizarEncuestaAsync(encuestaId);
        var pdfBytes = AnalisisPdfGenerator.GenerarPDF(encuestaId, resultado);

        return File(
            pdfBytes,
            "application/pdf",
            $"Analisis_Encuesta_{encuestaId}.pdf"
        );
    }



}

