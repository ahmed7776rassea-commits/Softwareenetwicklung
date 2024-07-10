using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CsvHelper;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace NachhaltigekitMaterialdatenbank.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ExportController> _logger;

        public ExportController(ApplicationDbContext context, ILogger<ExportController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ExportFlowData(string id, [FromQuery] string format)
        {
            try
            {
                _logger.LogInformation("Starting export process for flow ID: {id} with format: {format}", id, format);

                var flow = await _context.Flows.Include(f => f.LciaMethodCfs).FirstOrDefaultAsync(f => f.FLOW_uuid == id);
                if (flow == null)
                {
                    _logger.LogWarning("Flow with ID {id} not found.", id);
                    return NotFound();
                }

                _logger.LogInformation("Flow found: {flow}", flow);

                var lciaMethodIds = flow.LciaMethodCfs.Select(c => c.LCIAMethod_uuid_EF31).ToList();
                var lciaMethods = await _context.LciaMethods.Where(m => lciaMethodIds.Contains(m.LCIAMethod_uuid_EF31)).ToListAsync();

                if (format == "pdf")
                {
                    using (var stream = new MemoryStream())
                    {
                        var document = new Document(PageSize.A4);
                        PdfWriter.GetInstance(document, stream).CloseStream = false;

                        document.Open();
                        var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16, BaseColor.BLACK);
                        var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                        var bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, BaseColor.BLACK);

                        document.Add(new Paragraph($"Flow Details: {flow.FLOW_name}", titleFont));
                        document.Add(new Paragraph($"CAS Number: {flow.FLOW_casnumber}", bodyFont));
                        document.Add(new Paragraph($"EC Number: {flow.FLOW_ecnumber}", bodyFont));
                        document.Add(new Paragraph($"Category 0: {flow.FLOW_class0}", bodyFont));
                        document.Add(new Paragraph($"Category 1: {flow.FLOW_class1}", bodyFont));
                        document.Add(new Paragraph($"Category 2: {flow.FLOW_class2}", bodyFont));
                        document.Add(new Paragraph($"Property: {flow.FLOW_property}", bodyFont));
                        document.Add(new Paragraph($"Property Unit: {flow.FLOW_propertyUnit}", bodyFont));
                        document.Add(new Paragraph($"Version: {flow.FLOW_version}", bodyFont));

                        document.Add(new Paragraph("LCIA Methods", headerFont));
                        var table = new PdfPTable(8) { WidthPercentage = 100 };
                        table.SpacingBefore = 10f;
                        table.SpacingAfter = 10f;
                        table.AddCell(new PdfPCell(new Phrase("Method Name", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("CF", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Location", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Derivation", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Direction", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Class 0", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Class 1", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        table.AddCell(new PdfPCell(new Phrase("Class 2", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });

                        foreach (var method in flow.LciaMethodCfs)
                        {
                            table.AddCell(new PdfPCell(new Phrase(method.LCIAMethod_name, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.CF_EF31.ToString(), bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.LCIAMethod_location, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.LCIAMethod_derivation, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.LCIAMethod_direction, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.FLOW_class0, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.FLOW_class1, bodyFont)));
                            table.AddCell(new PdfPCell(new Phrase(method.FLOW_class2, bodyFont)));
                        }

                        document.Add(table);

                        document.Add(new Paragraph("LCIA Methods Details", headerFont));
                        var lciaTable = new PdfPTable(8) { WidthPercentage = 100 };
                        lciaTable.SpacingBefore = 10f;
                        lciaTable.SpacingAfter = 10f;
                        lciaTable.AddCell(new PdfPCell(new Phrase("UUID", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Name", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Type", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Impact Indicator", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Impact Category", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Methodology", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Duration", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
                        lciaTable.AddCell(new PdfPCell(new Phrase("Year", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });

                        foreach (var lciaMethod in lciaMethods)
                        {
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_uuid_EF31, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_name, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_type, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_impactIndicator, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_impactCategory, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_methodology, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_duration, bodyFont)));
                            lciaTable.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_year, bodyFont)));
                        }

                        document.Add(lciaTable);

                        document.Close();

                        stream.Position = 0;
                        var content = stream.ToArray();
                        var contentType = "application/pdf";
                        var fileName = $"{flow.FLOW_name}.pdf";

                        _logger.LogInformation("PDF export completed successfully for flow ID: {id}", id);

                        return File(content, contentType, fileName);
                    }
                }
                else if (format == "csv")
                {
                    using (var stream = new MemoryStream())
                    using (var writer = new StreamWriter(stream, Encoding.UTF8))
                    using (var csv = new CsvWriter(writer, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        // Write headers
                        csv.WriteField("Name");
                        csv.WriteField("CAS Number");
                        csv.WriteField("EC Number");
                        csv.WriteField("Category 0");
                        csv.WriteField("Category 1");
                        csv.WriteField("Category 2");
                        csv.WriteField("Property");
                        csv.WriteField("Property Unit");
                        csv.WriteField("Version");
                        csv.NextRecord();

                        // Write flow details
                        csv.WriteField(flow.FLOW_name);
                        csv.WriteField(flow.FLOW_casnumber);
                        csv.WriteField(flow.FLOW_ecnumber);
                        csv.WriteField(flow.FLOW_class0);
                        csv.WriteField(flow.FLOW_class1);
                        csv.WriteField(flow.FLOW_class2);
                        csv.WriteField(flow.FLOW_property);
                        csv.WriteField(flow.FLOW_propertyUnit);
                        csv.WriteField(flow.FLOW_version);
                        csv.NextRecord();

                        // Write LCIA methods headers
                        csv.WriteField("Method Name");
                        csv.WriteField("CF");
                        csv.WriteField("Location");
                        csv.WriteField("Derivation");
                        csv.WriteField("Direction");
                        csv.WriteField("Class 0");
                        csv.WriteField("Class 1");
                        csv.WriteField("Class 2");
                        csv.NextRecord();

                        // Write LCIA methods details
                        foreach (var method in flow.LciaMethodCfs)
                        {
                            csv.WriteField(method.LCIAMethod_name);
                            csv.WriteField(method.CF_EF31);
                            csv.WriteField(method.LCIAMethod_location);
                            csv.WriteField(method.LCIAMethod_derivation);
                            csv.WriteField(method.LCIAMethod_direction);
                            csv.WriteField(method.FLOW_class0);
                            csv.WriteField(method.FLOW_class1);
                            csv.WriteField(method.FLOW_class2);
                            csv.NextRecord();
                        }

                        // Write LCIA method details headers
                        csv.WriteField("UUID");
                        csv.WriteField("Name");
                        csv.WriteField("Type");
                        csv.WriteField("Impact Indicator");
                        csv.WriteField("Impact Category");
                        csv.WriteField("Methodology");
                        csv.WriteField("Duration");
                        csv.WriteField("Year");
                        csv.NextRecord();

                        // Write LCIA method details
                        foreach (var lciaMethod in lciaMethods)
                        {
                            csv.WriteField(lciaMethod.LCIAMethod_uuid_EF31);
                            csv.WriteField(lciaMethod.LCIAMethod_name);
                            csv.WriteField(lciaMethod.LCIAMethod_type);
                            csv.WriteField(lciaMethod.LCIAMethod_impactIndicator);
                            csv.WriteField(lciaMethod.LCIAMethod_impactCategory);
                            csv.WriteField(lciaMethod.LCIAMethod_methodology);
                            csv.WriteField(lciaMethod.LCIAMethod_duration);
                            csv.WriteField(lciaMethod.LCIAMethod_year);
                            csv.NextRecord();
                        }

                        writer.Flush();
                        var content = stream.ToArray();
                        var contentType = "text/csv";
                        var fileName = $"{flow.FLOW_name}.csv";

                        _logger.LogInformation("CSV export completed successfully for flow ID: {id}", id);

                        return File(content, contentType, fileName);
                    }
                }
                else
                {
                    _logger.LogWarning("Unsupported export format requested: {format}", format);
                    return BadRequest("Unsupported export format. Use 'pdf' or 'csv'.");
                }
            }
            catch (DocumentException ex)
            {
                _logger.LogError(ex, "PDF document error: {message}", ex.Message);
                return StatusCode(500, "Error generating PDF document");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting flow data: {message}", ex.Message);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
