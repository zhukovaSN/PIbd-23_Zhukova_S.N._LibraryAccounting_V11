using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using LibraryAccounting.Builders;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
    public partial class FormPdfReport : Form
    {
        private readonly ISupplyRepository _supplyRepository;
        private readonly ILiteraryItemRepository _itemRepository;
        private readonly ILogger<FormPdfReport> _logger;

        public FormPdfReport(ISupplyRepository supplyRepository, ILiteraryItemRepository itemRepository, ILogger<FormPdfReport> logger)
        {
            InitializeComponent();
            _supplyRepository = supplyRepository;
            _itemRepository = itemRepository;
            _logger = logger;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Файл PDF (*.pdf)|*.pdf";
            saveFileDialog1.FileName = "Диаграмма_поставок.pdf";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var targetDate = dateTimePickerDate.Value.Date;
                    _logger.LogInformation("Начато формирование PDF-отчета за дату: {Date}", targetDate);

                    var supplies = _supplyRepository.ReadSupplies()
                        .Where(s => s.SupplyDate.ToLocalTime().Date == targetDate)
                        .SelectMany(s => s.SupplyItems)
                        .ToList();

                    if (supplies.Count == 0)
                    {
                        MessageBox.Show("За выбранную дату поставок не было!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var itemsDict = _itemRepository.ReadItems().ToDictionary(i => i.Id, i => i.Title);

                    var chartData = supplies
                        .GroupBy(si => si.LiteraryItemId)
                        .ToDictionary(
                            g => itemsDict.ContainsKey(g.Key) ? itemsDict[g.Key] : "Неизвестно",
                            g => (double)g.Sum(x => x.Count)
                        );

                    var builder = new PdfBuilder(saveFileDialog1.FileName);
                    builder.CreateChartReport(
                        "Распределение поставок",
                        $"Дата: {targetDate:dd.MM.yyyy}",
                        chartData
                    );

                    _logger.LogInformation("PDF-отчет успешно сохранен по пути: {Path}", saveFileDialog1.FileName);
                    MessageBox.Show("PDF-отчет успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании PDF-отчета");
                    MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}