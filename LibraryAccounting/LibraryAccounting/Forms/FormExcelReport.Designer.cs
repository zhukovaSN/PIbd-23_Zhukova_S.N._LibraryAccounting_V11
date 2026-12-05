namespace LibraryAccounting.Forms
{
    partial class FormExcelReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            dateTimePickerEnd = new DateTimePicker();
            buttonGenerate = new Button();
            saveFileDialog1 = new SaveFileDialog();
            dateTimePickerStart = new DateTimePicker();
            label3 = new Label();
            comboBoxItem = new ComboBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 91);
            label1.Name = "label1";
            label1.Size = new Size(58, 20);
            label1.TabIndex = 0;
            label1.Text = "С даты:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 153);
            label2.Name = "label2";
            label2.Size = new Size(65, 20);
            label2.TabIndex = 2;
            label2.Text = "По дату:";
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.Format = DateTimePickerFormat.Short;
            dateTimePickerEnd.Location = new Point(26, 176);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.Size = new Size(105, 27);
            dateTimePickerEnd.TabIndex = 3;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Location = new Point(26, 219);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(191, 32);
            buttonGenerate.TabIndex = 4;
            buttonGenerate.Text = "Сформировать Excel...";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += buttonGenerate_Click;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.Format = DateTimePickerFormat.Short;
            dateTimePickerStart.Location = new Point(26, 114);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.Size = new Size(105, 27);
            dateTimePickerStart.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 23);
            label3.Name = "label3";
            label3.Size = new Size(143, 20);
            label3.TabIndex = 5;
            label3.Text = "Выберите издание:";
            // 
            // comboBoxItem
            // 
            comboBoxItem.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxItem.FormattingEnabled = true;
            comboBoxItem.Location = new Point(26, 46);
            comboBoxItem.Name = "comboBoxItem";
            comboBoxItem.Size = new Size(151, 28);
            comboBoxItem.TabIndex = 6;
            // 
            // FormExcelReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 267);
            Controls.Add(comboBoxItem);
            Controls.Add(label3);
            Controls.Add(buttonGenerate);
            Controls.Add(dateTimePickerEnd);
            Controls.Add(label2);
            Controls.Add(dateTimePickerStart);
            Controls.Add(label1);
            Name = "FormExcelReport";
            Text = "Экспорт операций в Excel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DateTimePicker dateTimePickerEnd;
        private Button buttonGenerate;
        private SaveFileDialog saveFileDialog1;
        private DateTimePicker dateTimePickerStart;
        private Label label3;
        private ComboBox comboBoxItem;
    }
}