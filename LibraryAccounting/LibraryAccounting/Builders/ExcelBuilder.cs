using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using System.Linq;

namespace LibraryAccounting.Builders
{
    public class ExcelBuilder
    {
        private readonly string _filePath;

        public ExcelBuilder(string filePath)
        {
            _filePath = filePath;
        }

        public void CreateDocument(string title, List<string> headers, List<List<object>> rows, List<object> totals)
        {
            using var document = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = new Stylesheet();

            var fonts = new Fonts();
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font());
            fonts.Append(new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold()));
            stylesPart.Stylesheet.Append(fonts);

            var fills = new Fills();
            fills.Append(new Fill());
            fills.Append(new Fill(new PatternFill() { PatternType = PatternValues.Gray125 }));
            stylesPart.Stylesheet.Append(fills);

            var borders = new Borders();
            borders.Append(new Border());
            stylesPart.Stylesheet.Append(borders);

            var cellFormats = new CellFormats();
            cellFormats.Append(new CellFormat() { FontId = 0, FillId = 0, BorderId = 0 });
            cellFormats.Append(new CellFormat() { FontId = 1, FillId = 0, BorderId = 0, ApplyFont = true });
            stylesPart.Stylesheet.Append(cellFormats);

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();
            worksheetPart.Worksheet = new Worksheet(sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
            sheets.Append(sheet);

            var titleRow = new Row();
            var titleCell = new Cell() { DataType = CellValues.String, CellValue = new CellValue(title ?? string.Empty) };
            titleRow.Append(titleCell);
            sheetData.Append(titleRow);

            AddText(sheetData, "Сформировано автоматически системой учета библиотеки.");

            var headerRow = new Row();
            var headerCells = headers.Select(h => new Cell { DataType = CellValues.String, CellValue = new CellValue(h ?? string.Empty) });
            headerRow.Append(headerCells);
            sheetData.Append(headerRow);

            foreach (var rowData in rows)
            {
                if (rowData.Count != headers.Count) continue;

                var row = new Row();
                foreach (var cellData in rowData)
                {
                    var cell = new Cell();
                    if (cellData is int || cellData is double || cellData is decimal)
                    {
                        cell.DataType = CellValues.Number;
                        cell.CellValue = new CellValue(cellData.ToString() ?? string.Empty);
                    }
                    else
                    {
                        cell.DataType = CellValues.String;
                        cell.CellValue = new CellValue(cellData?.ToString() ?? string.Empty);
                    }
                    row.Append(cell);
                }
                sheetData.Append(row);
            }

            var totalRow = new Row();
            foreach (var totalData in totals)
            {
                var cell = new Cell() { StyleIndex = 1 };
                if (totalData is int || totalData is double || totalData is decimal)
                {
                    cell.DataType = CellValues.Number;
                    cell.CellValue = new CellValue(totalData.ToString() ?? string.Empty);
                }
                else
                {
                    cell.DataType = CellValues.String;
                    cell.CellValue = new CellValue(totalData?.ToString() ?? string.Empty);
                }
                totalRow.Append(cell);
            }
            sheetData.Append(totalRow);

            workbookPart.Workbook.Save();
        }

        private void AddText(SheetData sheetData, string text)
        {
            var row = new Row();
            var cell = new Cell { DataType = CellValues.String, CellValue = new CellValue(text) };
            row.Append(cell);
            sheetData.Append(row);
        }
    }
}