using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NachhaltigekitMaterialdatenbank.Data;
using NachhaltigekitMaterialdatenbank.Models;
using System;
using System.Collections.Generic;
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
    public class CompareExportController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CompareExportController> _logger;

        public CompareExportController(ApplicationDbContext context, ILogger<CompareExportController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("{leftId}/{rightId}")]
        public async Task<IActionResult> ExportCompareFlowData(string leftId, string rightId, [FromQuery] string format)
        {
            try
            {
                var leftFlow = await _context.Flows.Include(f => f.LciaMethodCfs).FirstOrDefaultAsync(f => f.FLOW_uuid == leftId);
                var rightFlow = await _context.Flows.Include(f => f.LciaMethodCfs).FirstOrDefaultAsync(f => f.FLOW_uuid == rightId);
                if (leftFlow == null || rightFlow == null)
                {
                    return NotFound();
                }

                var leftLciaMethods = await _context.LciaMethods.Where(m => leftFlow.LciaMethodCfs.Select(c => c.LCIAMethod_uuid_EF31).Contains(m.LCIAMethod_uuid_EF31)).ToListAsync();
                var rightLciaMethods = await _context.LciaMethods.Where(m => rightFlow.LciaMethodCfs.Select(c => c.LCIAMethod_uuid_EF31).Contains(m.LCIAMethod_uuid_EF31)).ToListAsync();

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

                        document.Add(new Paragraph($"Comparison of Flows: {leftFlow.FLOW_name} vs {rightFlow.FLOW_name}", titleFont));

                        AddFlowDetails(document, leftFlow, bodyFont, headerFont);
                        AddLciaMethods(document, leftFlow.LciaMethodCfs, bodyFont, headerFont);

                        AddFlowDetails(document, rightFlow, bodyFont, headerFont);
                        AddLciaMethods(document, rightFlow.LciaMethodCfs, bodyFont, headerFont);

                        AddLciaMethodsDetails(document, leftLciaMethods, rightLciaMethods, bodyFont, headerFont);

                        document.Close();

                        stream.Position = 0;
                        var content = stream.ToArray();
                        var contentType = "application/pdf";
                        var fileName = "comparison.pdf";

                        return File(content, contentType, fileName);
                    }
                }
                else if (format == "csv")
                {
                    using (var stream = new MemoryStream())
                    using (var writer = new StreamWriter(stream, Encoding.UTF8))
                    using (var csv = new CsvWriter(writer, System.Globalization.CultureInfo.InvariantCulture))
                    {
                        WriteCsvHeaders(csv);

                        WriteFlowDetails(csv, leftFlow);
                        WriteFlowDetails(csv, rightFlow);

                        WriteLciaMethodHeaders(csv);

                        foreach (var method in leftFlow.LciaMethodCfs)
                        {
                            WriteMethodDetails(csv, method);
                        }

                        foreach (var method in rightFlow.LciaMethodCfs)
                        {
                            WriteMethodDetails(csv, method);
                        }

                        WriteLciaDetailsHeaders(csv);

                        foreach (var lciaMethod in leftLciaMethods)
                        {
                            WriteLciaMethodDetails(csv, lciaMethod);
                        }

                        foreach (var lciaMethod in rightLciaMethods)
                        {
                            WriteLciaMethodDetails(csv, lciaMethod);
                        }

                        writer.Flush();
                        var content = stream.ToArray();
                        var contentType = "text/csv";
                        var fileName = "comparison.csv";

                        return File(content, contentType, fileName);
                    }
                }
                else
                {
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

        private static void AddFlowDetails(Document document, Flow flow, Font bodyFont, Font headerFont)
        {
            document.Add(new Paragraph($"Flow Details: {flow.FLOW_name}", headerFont));
            document.Add(new Paragraph($"CAS Number: {flow.FLOW_casnumber}", bodyFont));
            document.Add(new Paragraph($"EC Number: {flow.FLOW_ecnumber}", bodyFont));
            document.Add(new Paragraph($"Category 0: {flow.FLOW_class0}", bodyFont));
            document.Add(new Paragraph($"Category 1: {flow.FLOW_class1}", bodyFont));
            document.Add(new Paragraph($"Category 2: {flow.FLOW_class2}", bodyFont));
            document.Add(new Paragraph($"Property: {flow.FLOW_property}", bodyFont));
            document.Add(new Paragraph($"Property Unit: {flow.FLOW_propertyUnit}", bodyFont));
            document.Add(new Paragraph($"Version: {flow.FLOW_version}", bodyFont));
        }

        private static void AddLciaMethods(Document document, IEnumerable<LciaMethodCf> methods, Font bodyFont, Font headerFont)
        {
            document.Add(new Paragraph("LCIA Methods", headerFont));
            var table = new PdfPTable(8) { WidthPercentage = 100 };
            table.SpacingBefore = 10f;
            table.SpacingAfter = 10f;
            AddLciaMethodsTableHeaders(table, headerFont);

            foreach (var method in methods)
            {
                AddLciaMethodsTableDetails(table, method, bodyFont);
            }

            document.Add(table);
        }

        private static void AddLciaMethodsTableHeaders(PdfPTable table, Font headerFont)
        {
            table.AddCell(new PdfPCell(new Phrase("Method Name", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("CF", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Location", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Derivation", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Direction", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Class 0", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Class 1", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Class 2", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
        }

        private static void AddLciaMethodsTableDetails(PdfPTable table, LciaMethodCf method, Font bodyFont)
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

        private static void AddLciaMethodsDetails(Document document, IEnumerable<LciaMethod> leftMethods, IEnumerable<LciaMethod> rightMethods, Font bodyFont, Font headerFont)
        {
            document.Add(new Paragraph("LCIA Methods Details", headerFont));
            var table = new PdfPTable(8) { WidthPercentage = 100 };
            table.SpacingBefore = 10f;
            table.SpacingAfter = 10f;
            AddLciaTableHeaders(table, headerFont);

            foreach (var lciaMethod in leftMethods)
            {
                AddLciaMethodDetails(table, lciaMethod, bodyFont);
            }

            foreach (var lciaMethod in rightMethods)
            {
                AddLciaMethodDetails(table, lciaMethod, bodyFont);
            }

            document.Add(table);
        }

        private static void AddLciaTableHeaders(PdfPTable table, Font headerFont)
        {
            table.AddCell(new PdfPCell(new Phrase("UUID", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Name", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Type", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Impact Indicator", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Impact Category", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Methodology", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Duration", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
            table.AddCell(new PdfPCell(new Phrase("Year", headerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY });
        }

        private static void AddLciaMethodDetails(PdfPTable table, LciaMethod lciaMethod, Font bodyFont)
        {
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_uuid_EF31, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_name, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_type, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_impactIndicator, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_impactCategory, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_methodology, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_duration, bodyFont)));
            table.AddCell(new PdfPCell(new Phrase(lciaMethod.LCIAMethod_year, bodyFont)));
        }

        private Task<byte[]> RenderChart(IEnumerable<LciaMethodCf> leftMethods, IEnumerable<LciaMethodCf> rightMethods)
        {
            return Task.FromResult<byte[]>(null);
        }

        private static void WriteCsvHeaders(CsvWriter csv)
        {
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
        }

        private static void WriteFlowDetails(CsvWriter csv, Flow flow)
        {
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
        }

        private static void WriteLciaMethodHeaders(CsvWriter csv)
        {
            csv.WriteField("Method Name");
            csv.WriteField("CF");
            csv.WriteField("Location");
            csv.WriteField("Derivation");
            csv.WriteField("Direction");
            csv.WriteField("Class 0");
            csv.WriteField("Class 1");
            csv.WriteField("Class 2");
            csv.NextRecord();
        }

        private static void WriteMethodDetails(CsvWriter csv, LciaMethodCf method)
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

        private static void WriteLciaDetailsHeaders(CsvWriter csv)
        {
            csv.WriteField("UUID");
            csv.WriteField("Name");
            csv.WriteField("Type");
            csv.WriteField("Impact Indicator");
            csv.WriteField("Impact Category");
            csv.WriteField("Methodology");
            csv.WriteField("Duration");
            csv.WriteField("Year");
            csv.NextRecord();
        }

        private static void WriteLciaMethodDetails(CsvWriter csv, LciaMethod lciaMethod)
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
    }
}
