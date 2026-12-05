namespace LibraryAccounting.Forms
{
    partial class FormWordReport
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
            groupBox1 = new GroupBox();
            checkBoxLiteraryItems = new CheckBox();
            checkBoxLibrarians = new CheckBox();
            checkBoxReaders = new CheckBox();
            buttonGenerate = new Button();
            saveFileDialog1 = new SaveFileDialog();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(checkBoxLiteraryItems);
            groupBox1.Controls.Add(checkBoxLibrarians);
            groupBox1.Controls.Add(checkBoxReaders);
            groupBox1.Location = new Point(25, 45);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(238, 142);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Выберите справочники:";
            // 
            // checkBoxLiteraryItems
            // 
            checkBoxLiteraryItems.AutoSize = true;
            checkBoxLiteraryItems.Location = new Point(8, 89);
            checkBoxLiteraryItems.Name = "checkBoxLiteraryItems";
            checkBoxLiteraryItems.Size = new Size(91, 24);
            checkBoxLiteraryItems.TabIndex = 2;
            checkBoxLiteraryItems.Text = "Издания";
            checkBoxLiteraryItems.UseVisualStyleBackColor = true;
            // 
            // checkBoxLibrarians
            // 
            checkBoxLibrarians.AutoSize = true;
            checkBoxLibrarians.Location = new Point(8, 59);
            checkBoxLibrarians.Name = "checkBoxLibrarians";
            checkBoxLibrarians.Size = new Size(131, 24);
            checkBoxLibrarians.TabIndex = 1;
            checkBoxLibrarians.Text = "Библиотекари";
            checkBoxLibrarians.UseVisualStyleBackColor = true;
            // 
            // checkBoxReaders
            // 
            checkBoxReaders.AutoSize = true;
            checkBoxReaders.Location = new Point(8, 26);
            checkBoxReaders.Name = "checkBoxReaders";
            checkBoxReaders.Size = new Size(95, 24);
            checkBoxReaders.TabIndex = 0;
            checkBoxReaders.Text = "Читатели";
            checkBoxReaders.UseVisualStyleBackColor = true;
            // 
            // buttonGenerate
            // 
            buttonGenerate.Location = new Point(25, 207);
            buttonGenerate.Name = "buttonGenerate";
            buttonGenerate.Size = new Size(238, 29);
            buttonGenerate.TabIndex = 1;
            buttonGenerate.Text = "Сформировать отчет...";
            buttonGenerate.UseVisualStyleBackColor = true;
            buttonGenerate.Click += buttonGenerate_Click;
            // 
            // FormWordReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(328, 276);
            Controls.Add(buttonGenerate);
            Controls.Add(groupBox1);
            Name = "FormWordReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Экспорт справочников в Word";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox checkBoxLiteraryItems;
        private CheckBox checkBoxLibrarians;
        private CheckBox checkBoxReaders;
        private Button buttonGenerate;
        private SaveFileDialog saveFileDialog1;
    }
}