using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using LibraryAccounting.Builders;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
    public partial class FormExcelReport : Form
    {
        private readonly ILoanRepository _loanRepository;
        private readonly ISupplyRepository _supplyRepository;
        private readonly ILiteraryItemRepository _itemRepository;
        private readonly ILogger<FormExcelReport> _logger;

        public FormExcelReport(ILoanRepository loanRepository,
                               ISupplyRepository supplyRepository,
                               ILiteraryItemRepository itemRepository,
                               ILogger<FormExcelReport> logger)
        {
            InitializeComponent();
            _loanRepository = loanRepository;
            _supplyRepository = supplyRepository;
            _itemRepository = itemRepository;
            _logger = logger;

            dateTimePickerStart.Value = DateTime.Now.AddMonths(-1);
            dateTimePickerEnd.Value = DateTime.Now;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            saveFileDialog1.Filter = "Файл Excel (*.xlsx)|*.xlsx";
            saveFileDialog1.FileName = "Операции.xlsx";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var startDate = dateTimePickerStart.Value.Date;
                    var endDate = dateTimePickerEnd.Value.Date;

                    _logger.LogInformation("Начато формирование Excel-отчета за период с {Start} по {End}", startDate, endDate);

                    var loans = _loanRepository.ReadLoans()
                        .Where(l => l.LoanDate.ToLocalTime().Date >= startDate && l.LoanDate.ToLocalTime().Date <= endDate)
                        .ToList();

                    var supplies = _supplyRepository.ReadSupplies()
                        .Where(s => s.SupplyDate.ToLocalTime().Date >= startDate && s.SupplyDate.ToLocalTime().Date <= endDate)
                        .ToList();

                    var items = _itemRepository.ReadItems().ToList();

                    var loansGrouped = loans.GroupBy(l => l.LiteraryItemId).ToDictionary(g => g.Key, g => g.Count());
                    var suppliesGrouped = supplies
                        .SelectMany(s => s.SupplyItems)
                        .GroupBy(si => si.LiteraryItemId)
                        .ToDictionary(g => g.Key, g => g.Sum(x => x.Count));

                    var rows = new List<List<object>>();
                    int totalLoans = 0;
                    int totalSupplied = 0;

                    foreach (var item in items)
                    {
                        int loanCount = loansGrouped.ContainsKey(item.Id) ? loansGrouped[item.Id] : 0;
                        int supplyCount = suppliesGrouped.ContainsKey(item.Id) ? suppliesGrouped[item.Id] : 0;

                        if (loanCount > 0 || supplyCount > 0)
                        {
                            rows.Add(new List<object> { item.Id, item.Title, loanCount, supplyCount });
                            totalLoans += loanCount;
                            totalSupplied += supplyCount;
                        }
                    }

                    var totals = new List<object> { "", "ИТОГО", totalLoans, totalSupplied };

                    var builder = new ExcelBuilder(saveFileDialog1.FileName);
                    builder.CreateDocument(
                        $"Отчет по операциям с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}",
                        new List<string> { "Код", "Название издания", "Выдано (шт.)", "Поставлено (шт.)" },
                        rows,
                        totals
                    );

                    _logger.LogInformation("Excel-отчет успешно сохранен по пути: {Path}", saveFileDialog1.FileName);
                    MessageBox.Show("Excel-отчет успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании Excel-отчета");
                    MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}