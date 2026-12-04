using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryAccounting.Builders
{
    public class WordBuilder
    {
        private readonly string _filePath;

        public WordBuilder(string filePath)
        {
            _filePath = filePath;
        }

        public void CreateDocument(string title, Action<Body> buildContent)
        {
            using var wordDocument = WordprocessingDocument.Create(_filePath, WordprocessingDocumentType.Document);
            var mainPart = wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document();
            var body = mainPart.Document.AppendChild(new Body());

            AddHeading(body, title);
            buildContent(body);

            mainPart.Document.Save();
        }

        public void AddHeading(Body body, string text)
        {
            var para = new Paragraph(new ParagraphProperties(new Justification() { Val = JustificationValues.Center }));
            var run = new Run(new Text(text));
            run.RunProperties = new RunProperties(new Bold(), new FontSize() { Val = "32" });
            para.AppendChild(run);
            body.AppendChild(para);
        }

        public void AddParagraph(Body body, string text)
        {
            var para = new Paragraph();
            var run = new Run(new Text(text));
            para.AppendChild(run);
            body.AppendChild(para);
        }

        public void AddTable(Body body, List<string> headers, List<List<string>> rows)
        {
            var table = new Table();

            var tblBorders = new TableBorders(
                new TopBorder() { Val = BorderValues.Single, Size = 4 },
                new BottomBorder() { Val = BorderValues.Single, Size = 4 },
                new LeftBorder() { Val = BorderValues.Single, Size = 4 },
                new RightBorder() { Val = BorderValues.Single, Size = 4 },
                new InsideHorizontalBorder() { Val = BorderValues.Single, Size = 4 },
                new InsideVerticalBorder() { Val = BorderValues.Single, Size = 4 }
            );
            table.AppendChild(new TableProperties(tblBorders));

            var headerRow = new TableRow();
            foreach (var header in headers)
            {
                var cell = new TableCell(new Paragraph(new Run(new Text(header))));
                cell.AppendChild(new TableCellProperties(new Bold(), new TableCellWidth { Type = TableWidthUnitValues.Pct, Width = "5000" }));
                headerRow.AppendChild(cell);
            }
            table.AppendChild(headerRow);

            if (rows.Any())
            {
                var firstRow = rows.First();
                var lastRows = rows.Skip(1);

                var dataRows = lastRows.Select(rowData =>
                {
                    var row = new TableRow();
                    foreach (var cellData in rowData)
                    {
                        row.AppendChild(new TableCell(new Paragraph(new Run(new Text(cellData ?? "")))));
                    }
                    return row;
                });

                foreach (var row in dataRows)
                {
                    table.AppendChild(row);
                }
            }

            body.AppendChild(table);
        }
    }
}