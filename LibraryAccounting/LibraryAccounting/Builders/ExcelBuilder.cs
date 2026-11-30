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
            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var sheetData = new SheetData();
            worksheetPart.Worksheet = new Worksheet(sheetData);

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
            sheets.Append(sheet);

            // 1. Заголовок (защита от null)
            var titleRow = new Row();
            var titleCell = new Cell() { DataType = CellValues.String, CellValue = new CellValue(title ?? string.Empty) };
            titleRow.Append(titleCell);
            sheetData.Append(titleRow);

            // 2. Шапка таблицы
            var headerRow = new Row();
            var headerCells = headers.Select(h => new Cell { DataType = CellValues.String, CellValue = new CellValue(h ?? string.Empty) });
            headerRow.Append(headerCells);
            sheetData.Append(headerRow);

            // 3. Данные
            foreach (var rowData in rows)
            {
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

            // 4. Строка "Итого"
            var totalRow = new Row();
            foreach (var totalData in totals)
            {
                var cell = new Cell();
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
    }
}