using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace LibraryAccounting.Builders
{
    public class PdfBuilder
    {
        private readonly string _filePath;

        public PdfBuilder(string filePath)
        {
            _filePath = filePath;
        }

        public void CreateChartReport(string title, string subtitle, Dictionary<string, double> data)
        {
            Document document = new Document();

            var style = document.Styles["Normal"];
            style!.Font.Name = "Arial";

            Section section = document.AddSection();

            Paragraph paragraph = section.AddParagraph(title);
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.Alignment = ParagraphAlignment.Center;
            paragraph.Format.SpaceAfter = 10;

            Paragraph sub = section.AddParagraph(subtitle);
            sub.Format.Font.Size = 12;
            sub.Format.Alignment = ParagraphAlignment.Center;
            sub.Format.SpaceAfter = 20;

            Chart chart = section.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(15);
            chart.Height = Unit.FromCentimeter(10);

            var legend = chart.RightArea.AddLegend();
            legend.Format.Font.Name = "Arial";
            legend.Format.Font.Size = 10;

            Series series = chart.SeriesCollection.AddSeries();
            double[] values = data.Values.ToArray();
            series.Add(values);

            XSeries xSeries = chart.XValues.AddXSeries();
            string[] labels = data.Keys.ToArray();
            xSeries.Add(labels);

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

            PdfDocumentRenderer pdfRenderer = new PdfDocumentRenderer();
            pdfRenderer.Document = document;
            pdfRenderer.RenderDocument();
            pdfRenderer.PdfDocument.Save(_filePath);
        }
    }
}