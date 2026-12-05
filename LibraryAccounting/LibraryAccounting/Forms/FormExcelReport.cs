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

            comboBoxItem.DataSource = _itemRepository.ReadItems();
            comboBoxItem.DisplayMember = "Title";
            comboBoxItem.ValueMember = "Id";
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (comboBoxItem.SelectedIndex < 0)
            {
                MessageBox.Show("Выберите издание для отчета!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog1.Filter = "Файл Excel (*.xlsx)|*.xlsx";
            saveFileDialog1.FileName = "Операции_по_изданию.xlsx";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var selectedItemId = (int)comboBoxItem.SelectedValue!;
                    var selectedItemTitle = comboBoxItem.Text;
                    var startDate = dateTimePickerStart.Value.Date;
                    var endDate = dateTimePickerEnd.Value.Date;

                    _logger.LogInformation("Формирование Excel-отчета по изданию '{Title}' за период с {Start} по {End}",
                        selectedItemTitle, startDate, endDate);

                    var loans = _loanRepository.ReadLoans()
                        .Where(l => l.LiteraryItemId == selectedItemId &&
                                    l.LoanDate.ToLocalTime().Date >= startDate &&
                                    l.LoanDate.ToLocalTime().Date <= endDate)
                        .ToList();

                    var supplies = _supplyRepository.ReadSupplies()
                        .Where(s => s.SupplyDate.ToLocalTime().Date >= startDate &&
                                    s.SupplyDate.ToLocalTime().Date <= endDate)
                        .ToList();

                    var loanData = loans.Select(l => new { Date = l.LoanDate.ToLocalTime().Date, Type = "Выдача", Qty = 1 });
                    var supplyData = supplies.SelectMany(s => s.SupplyItems
                        .Where(si => si.LiteraryItemId == selectedItemId)
                        .Select(si => new { Date = s.SupplyDate.ToLocalTime().Date, Type = "Поставка", Qty = si.Count }));

                    var allOperations = loanData.Concat(supplyData)
                        .GroupBy(x => new { x.Date, x.Type })
                        .Select(g => new { g.Key.Date, g.Key.Type, TotalQty = g.Sum(x => x.Qty) })
                        .OrderBy(x => x.Date)
                        .ThenBy(x => x.Type)
                        .ToList();

                    var rows = new List<List<object>>();
                    foreach (var op in allOperations)
                    {
                        rows.Add(new List<object> { op.Date.ToString("dd.MM.yyyy"), op.Type, op.TotalQty });
                    }

                    int totalSupplied = supplyData.Sum(x => x.Qty);
                    int totalLoaned = loanData.Sum(x => x.Qty);
                    int finalBalance = totalSupplied - totalLoaned;

                    var totals = new List<object> { "", "Осталось", finalBalance };

                    var builder = new ExcelBuilder(saveFileDialog1.FileName);
                    builder.CreateDocument(
                        $"Отчет по изданию: {selectedItemTitle} (с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy})",
                        new List<string> { "Дата", "Тип операции", "Количество" },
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