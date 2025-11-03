using Encuestas.Aplicacion.Servicios;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using QuestPDF.Drawing;

namespace Encuestas.API.Documentos;

public class AnalisisPdfGenerator
{
    public static byte[] GenerarPDF(int encuestaId, IEnumerable<ServicioAnalisis.AnalisisPreguntaDTO> preguntas)
    {
        var doc = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Margin(30);
                page.Size(PageSizes.A4);

                page.Header().Text($" Análisis de Encuesta #{encuestaId}")
                    .FontSize(20).Bold().FontColor(Colors.Blue.Medium);

                page.Content().Column(column =>
                {
                    column.Spacing(15);

                    column.Item().Text($" Generado: {DateTime.Now:g}").FontSize(10);

                    foreach (var pregunta in preguntas)
                    {
                        column.Item().BorderBottom(1).PaddingBottom(5).Column(c =>
                        {
                            c.Item().Text($" Pregunta #{pregunta.PreguntaId}").Bold().FontSize(12);
                            c.Item().Text(pregunta.Texto);
                            c.Item().Text($"Tipo: {pregunta.Tipo}").Italic().FontSize(10);

                            if (pregunta.Resultado is IEnumerable<object> lista)
                            {
                                // ⚠️ Si es lista de string (texto libre)
                                if (lista.FirstOrDefault() is string)
                                {
                                    foreach (var respuesta in lista)
                                    {
                                        c.Item().Text($"• {respuesta?.ToString()}");
                                    }
                                }
                                else
                                {
                                    var firstItem = lista.FirstOrDefault();
                                    var props = firstItem?.GetType().GetProperties()
                                        .Where(p => p.GetIndexParameters().Length == 0)
                                        .ToArray();

                                    if (props != null && props.Any())
                                    {
                                        c.Item().Table(t =>
                                        {
                                            t.ColumnsDefinition(columns =>
                                            {
                                                foreach (var _ in props)
                                                    columns.RelativeColumn();
                                            });

                                            // Encabezados
                                            foreach (var prop in props)
                                                t.Cell().Element(CellStyle).Text(prop.Name).Bold();

                                            // Datos
                                            foreach (var item in lista)
                                            {
                                                foreach (var prop in props)
                                                {
                                                    var value = prop.GetValue(item);
                                                    t.Cell().Element(CellStyle).Text(value?.ToString() ?? "");
                                                }
                                            }
                                        });
                                    }
                                    else
                                    {
                                        c.Item().Text("Sin propiedades analizables.");
                                    }
                                }
                            }
                            else if (pregunta.Resultado is string textoPlano)
                            {
                                c.Item().Text($"Resultado: {textoPlano}");
                            }
                            else if (pregunta.Resultado != null)
                            {
                                var props = pregunta.Resultado.GetType().GetProperties()
                                    .Where(p => p.GetIndexParameters().Length == 0)
                                    .ToArray();

                                c.Item().Table(t =>
                                {
                                    t.ColumnsDefinition(x =>
                                    {
                                        x.RelativeColumn();
                                        x.RelativeColumn();
                                    });

                                    foreach (var prop in props)
                                    {
                                        var value = prop.GetValue(pregunta.Resultado);
                                        t.Cell().Element(CellStyle).Text(prop.Name).Bold();
                                        t.Cell().Element(CellStyle).Text(value?.ToString() ?? "");
                                    }
                                });
                            }
                            else
                            {
                                c.Item().Text("Sin resultados.");
                            }
                        });
                    }
                });
            });
        });

        return doc.GeneratePdf();
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container.PaddingVertical(2).PaddingHorizontal(5);
    }
}



