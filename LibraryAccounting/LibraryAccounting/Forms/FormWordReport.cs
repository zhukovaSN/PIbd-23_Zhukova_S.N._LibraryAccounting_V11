using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
using DocumentFormat.OpenXml.Wordprocessing;
using LibraryAccounting.Builders;
using LibraryAccounting.Repositories;

namespace LibraryAccounting.Forms
{
    public partial class FormWordReport : Form
    {
        private readonly IReaderRepository _readerRepository;
        private readonly ILibrarianRepository _librarianRepository;
        private readonly ILiteraryItemRepository _itemRepository;
        private readonly ILogger<FormWordReport> _logger;

        public FormWordReport(IReaderRepository readerRepository,
                              ILibrarianRepository librarianRepository,
                              ILiteraryItemRepository itemRepository,
                              ILogger<FormWordReport> logger)
        {
            InitializeComponent();
            _readerRepository = readerRepository;
            _librarianRepository = librarianRepository;
            _itemRepository = itemRepository;
            _logger = logger;
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            if (!checkBoxReaders.Checked && !checkBoxLibrarians.Checked && !checkBoxLiteraryItems.Checked)
            {
                MessageBox.Show("Выберите хотя бы один справочник!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            saveFileDialog1.Filter = "Документ Word (*.docx)|*.docx";
            saveFileDialog1.FileName = "Справочники.docx";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _logger.LogInformation("Начато формирование Word-отчета. Выбраны: Читатели={0}, Библиотекари={1}, Издания={2}",
                        checkBoxReaders.Checked, checkBoxLibrarians.Checked, checkBoxLiteraryItems.Checked);

                    var builder = new WordBuilder(saveFileDialog1.FileName);

                    builder.CreateDocument("Выгрузка справочников", (body) =>
                    {
                        if (checkBoxReaders.Checked)
                        {
                            builder.AddHeading(body, "Читатели");
                            var readers = _readerRepository.ReadReaders().ToList();
                            var rows = readers.Select(r => new List<string> { r.Id.ToString(), r.FullName, r.TicketNumber }).ToList();
                            builder.AddTable(body, new List<string> { "Код", "ФИО", "Номер билета" }, rows);
                            builder.AddParagraph(body, "");
                        }

                        if (checkBoxLibrarians.Checked)
                        {
                            builder.AddHeading(body, "Библиотекари");
                            var librarians = _librarianRepository.ReadLibrarians().ToList();
                            var rows = librarians.Select(l => new List<string> { l.Id.ToString(), l.LastName, l.FirstName, l.AllowedThemes.ToString() }).ToList();
                            builder.AddTable(body, new List<string> { "Код", "Фамилия", "Имя", "Темы" }, rows);
                            builder.AddParagraph(body, "");
                        }

                        if (checkBoxLiteraryItems.Checked)
                        {
                            builder.AddHeading(body, "Издания");
                            var items = _itemRepository.ReadItems().ToList();
                            if (items.Any())
                            {
                                var firstItemTitle = items.First().Title;
                                builder.AddParagraph(body, $"Всего изданий: {items.Count}. Первое в списке: {firstItemTitle}");
                            }
                            var rows = items.Select(i => new List<string> { i.Id.ToString(), i.Title, i.Theme.ToString(), i.Type.ToString() }).ToList();
                            builder.AddTable(body, new List<string> { "Код", "Название", "Тематика", "Тип" }, rows);
                        }
                    });

                    _logger.LogInformation("Word-отчет успешно сохранен по пути: {Path}", saveFileDialog1.FileName);
                    MessageBox.Show("Отчет успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании Word-отчета");
                    MessageBox.Show(ex.Message, "Ошибка при создании отчета", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}