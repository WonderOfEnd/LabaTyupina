namespace WindowsFormsApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnLoadTables;
        private System.Windows.Forms.ComboBox comboBoxTables;
        private System.Windows.Forms.ComboBox comboBoxSpecialists;
        private System.Windows.Forms.Button btnAddToSelection;
        private System.Windows.Forms.Button btnRemoveFromSelection; // Кнопка удаления
        private System.Windows.Forms.Button btnClearSelection;     // Кнопка очищения списка
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button btnSearchCandidate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            btnLoadTables = new Button();
            comboBoxTables = new ComboBox();
            comboBoxSpecialists = new ComboBox();
            btnAddToSelection = new Button();
            btnRemoveFromSelection = new Button();
            btnClearSelection = new Button();
            textBoxSearch = new TextBox();
            btnSearchCandidate = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(13, 43);
            dataGridView1.Margin = new Padding(4, 3, 4, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(887, 440);
            dataGridView1.TabIndex = 0;
            // 
            // btnLoadTables
            // 
            btnLoadTables.Location = new Point(14, 10);
            btnLoadTables.Margin = new Padding(4, 3, 4, 3);
            btnLoadTables.Name = "btnLoadTables";
            btnLoadTables.Size = new Size(140, 27);
            btnLoadTables.TabIndex = 1;
            btnLoadTables.Text = "Загрузить таблицы";
            btnLoadTables.UseVisualStyleBackColor = true;
            btnLoadTables.Click += btnLoadTables_Click;
            // 
            // comboBoxTables
            // 
            comboBoxTables.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxTables.FormattingEnabled = true;
            comboBoxTables.Location = new Point(162, 10);
            comboBoxTables.Margin = new Padding(4, 3, 4, 3);
            comboBoxTables.Name = "comboBoxTables";
            comboBoxTables.Size = new Size(233, 23);
            comboBoxTables.TabIndex = 2;
            comboBoxTables.SelectedIndexChanged += comboBoxTables_SelectedIndexChanged;
            // 
            // comboBoxSpecialists
            // 
            comboBoxSpecialists.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSpecialists.FormattingEnabled = true;
            comboBoxSpecialists.Location = new Point(12, 522);
            comboBoxSpecialists.Margin = new Padding(4, 3, 4, 3);
            comboBoxSpecialists.Name = "comboBoxSpecialists";
            comboBoxSpecialists.Size = new Size(233, 23);
            comboBoxSpecialists.TabIndex = 3;
            // 
            // btnAddToSelection
            // 
            btnAddToSelection.Location = new Point(253, 522);
            btnAddToSelection.Margin = new Padding(4, 3, 4, 3);
            btnAddToSelection.Name = "btnAddToSelection";
            btnAddToSelection.Size = new Size(140, 27);
            btnAddToSelection.TabIndex = 4;
            btnAddToSelection.Text = "Добавить в выбор";
            btnAddToSelection.UseVisualStyleBackColor = true;
            btnAddToSelection.Click += btnAddToSelection_Click;
            // 
            // btnRemoveFromSelection
            // 
            btnRemoveFromSelection.Location = new Point(401, 522);
            btnRemoveFromSelection.Margin = new Padding(4, 3, 4, 3);
            btnRemoveFromSelection.Name = "btnRemoveFromSelection";
            btnRemoveFromSelection.Size = new Size(140, 27);
            btnRemoveFromSelection.TabIndex = 5;
            btnRemoveFromSelection.Text = "Удалить специалиста";
            btnRemoveFromSelection.UseVisualStyleBackColor = true;
            btnRemoveFromSelection.Click += btnRemoveFromSelection_Click;
            // 
            // btnClearSelection
            // 
            btnClearSelection.Location = new Point(549, 522);
            btnClearSelection.Margin = new Padding(4, 3, 4, 3);
            btnClearSelection.Name = "btnClearSelection";
            btnClearSelection.Size = new Size(140, 27);
            btnClearSelection.TabIndex = 6;
            btnClearSelection.Text = "Очистить список";
            btnClearSelection.UseVisualStyleBackColor = true;
            btnClearSelection.Click += btnClearSelection_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(12, 489);
            textBoxSearch.Margin = new Padding(4, 3, 4, 3);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(200, 23);
            textBoxSearch.TabIndex = 7;
            // 
            // btnSearchCandidate
            // 
            btnSearchCandidate.Location = new Point(220, 489);
            btnSearchCandidate.Margin = new Padding(4, 3, 4, 3);
            btnSearchCandidate.Name = "btnSearchCandidate";
            btnSearchCandidate.Size = new Size(120, 23);
            btnSearchCandidate.TabIndex = 8;
            btnSearchCandidate.Text = "Поиск кандидата";
            btnSearchCandidate.UseVisualStyleBackColor = true;
            btnSearchCandidate.Click += btnSearchCandidate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(915, 578);
            Controls.Add(btnClearSelection);
            Controls.Add(btnRemoveFromSelection);
            Controls.Add(btnAddToSelection);
            Controls.Add(comboBoxSpecialists);
            Controls.Add(comboBoxTables);
            Controls.Add(btnLoadTables);
            Controls.Add(dataGridView1);
            Controls.Add(textBoxSearch);
            Controls.Add(btnSearchCandidate);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Form1";
            Text = "Data Viewer";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
