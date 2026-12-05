namespace LibraryAccounting.Forms
{
    partial class FormPdfReport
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
            dateTimePickerDate = new DateTimePicker();
            buttonGenerate = new Button();
            saveFileDialog1 = new SaveFileDialog();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(32, 24);
            label1.Name = "label1";
            label1.Size = new Size(111, 20);
            label1.TabIndex = 0;
            label1.Text = "Дата поставки:";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(32, 56);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(107, 27);
            dateTimePickerDate.TabIndex = 1;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Location = new Point(32, 99);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(173, 29);
            buttonGenerate.TabIndex = 2;
            buttonGenerate.Text = "Сформировать PDF...";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += buttonGenerate_Click;
            // 
            // FormPdfReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(298, 163);
            Controls.Add(buttonGenerate);
            Controls.Add(dateTimePickerDate);
            Controls.Add(label1);
            Name = "FormPdfReport";
            Text = "Диаграмма в PDF";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DateTimePicker dateTimePickerDate;
        private Button buttonGenerate;
        private SaveFileDialog saveFileDialog1;
    }
}