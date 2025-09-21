namespace EmployeeManager.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainTabControl = new System.Windows.Forms.TabControl();
            this.employeesTabPage = new System.Windows.Forms.TabPage();
            this.filtersGroupBox = new System.Windows.Forms.GroupBox();
            this.statusComboBox = new System.Windows.Forms.ComboBox();
            this.departmentComboBox = new System.Windows.Forms.ComboBox();
            this.positionComboBox = new System.Windows.Forms.ComboBox();
            this.lastNameTextBox = new System.Windows.Forms.TextBox();
            this.statusLabel = new System.Windows.Forms.Label();
            this.departmentLabel = new System.Windows.Forms.Label();
            this.positionLabel = new System.Windows.Forms.Label();
            this.lastNameLabel = new System.Windows.Forms.Label();
            this.filterButton = new System.Windows.Forms.Button();
            this.clearFiltersButton = new System.Windows.Forms.Button();
            this.employeesDataGridView = new System.Windows.Forms.DataGridView();
            this.legendGroupBox = new System.Windows.Forms.GroupBox();
            this.terminatedLegendLabel = new System.Windows.Forms.Label();
            this.terminatedColorLabel = new System.Windows.Forms.Label();
            this.statisticsTabPage = new System.Windows.Forms.TabPage();
            this.statisticsSettingsGroupBox = new System.Windows.Forms.GroupBox();
            this.statisticsStatusComboBox = new System.Windows.Forms.ComboBox();
            this.startDatePicker = new System.Windows.Forms.DateTimePicker();
            this.endDatePicker = new System.Windows.Forms.DateTimePicker();
            this.hiredRadioButton = new System.Windows.Forms.RadioButton();
            this.firedRadioButton = new System.Windows.Forms.RadioButton();
            this.generateStatisticsButton = new System.Windows.Forms.Button();
            this.statisticsStatusLabel = new System.Windows.Forms.Label();
            this.startDateLabel = new System.Windows.Forms.Label();
            this.endDateLabel = new System.Windows.Forms.Label();
            this.statisticsDataGridView = new System.Windows.Forms.DataGridView();
            this.statisticsDateColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.statisticsCountColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.connectDatabaseButton = new System.Windows.Forms.Button();
            this.mainTabControl.SuspendLayout();
            this.employeesTabPage.SuspendLayout();
            this.filtersGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeesDataGridView)).BeginInit();
            this.legendGroupBox.SuspendLayout();
            this.statisticsTabPage.SuspendLayout();
            this.statisticsSettingsGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statisticsDataGridView)).BeginInit();
            this.SuspendLayout();            
            this.mainTabControl.Controls.Add(this.employeesTabPage);
            this.mainTabControl.Controls.Add(this.statisticsTabPage);
            this.mainTabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainTabControl.Location = new System.Drawing.Point(0, 0);
            this.mainTabControl.Name = "mainTabControl";
            this.mainTabControl.SelectedIndex = 0;
            this.mainTabControl.Size = new System.Drawing.Size(1024, 768);
            this.mainTabControl.TabIndex = 0;

            this.employeesTabPage.Controls.Add(this.filtersGroupBox);
            this.employeesTabPage.Controls.Add(this.employeesDataGridView);
            this.employeesTabPage.Controls.Add(this.legendGroupBox);
            this.employeesTabPage.Controls.Add(this.connectDatabaseButton);
            this.employeesTabPage.Location = new System.Drawing.Point(4, 22);
            this.employeesTabPage.Name = "employeesTabPage";
            this.employeesTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.employeesTabPage.Size = new System.Drawing.Size(1016, 742);
            this.employeesTabPage.TabIndex = 0;
            this.employeesTabPage.Text = "Сотрудники";
            this.employeesTabPage.UseVisualStyleBackColor = true;

            this.filtersGroupBox.Controls.Add(this.statusComboBox);
            this.filtersGroupBox.Controls.Add(this.departmentComboBox);
            this.filtersGroupBox.Controls.Add(this.positionComboBox);
            this.filtersGroupBox.Controls.Add(this.lastNameTextBox);
            this.filtersGroupBox.Controls.Add(this.statusLabel);
            this.filtersGroupBox.Controls.Add(this.departmentLabel);
            this.filtersGroupBox.Controls.Add(this.positionLabel);
            this.filtersGroupBox.Controls.Add(this.lastNameLabel);
            this.filtersGroupBox.Controls.Add(this.filterButton);
            this.filtersGroupBox.Controls.Add(this.clearFiltersButton);
            this.filtersGroupBox.Location = new System.Drawing.Point(8, 6);
            this.filtersGroupBox.Name = "filtersGroupBox";
            this.filtersGroupBox.Size = new System.Drawing.Size(1000, 80);
            this.filtersGroupBox.TabIndex = 0;
            this.filtersGroupBox.TabStop = false;
            this.filtersGroupBox.Text = "Фильтры";

            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(6, 22);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(44, 13);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.Text = "Статус:";

            this.statusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statusComboBox.FormattingEnabled = true;
            this.statusComboBox.Location = new System.Drawing.Point(6, 38);
            this.statusComboBox.Name = "statusComboBox";
            this.statusComboBox.Size = new System.Drawing.Size(150, 21);
            this.statusComboBox.TabIndex = 1;

            this.departmentLabel.AutoSize = true;
            this.departmentLabel.Location = new System.Drawing.Point(162, 22);
            this.departmentLabel.Name = "departmentLabel";
            this.departmentLabel.Size = new System.Drawing.Size(38, 13);
            this.departmentLabel.TabIndex = 2;
            this.departmentLabel.Text = "Отдел:";

            this.departmentComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.departmentComboBox.FormattingEnabled = true;
            this.departmentComboBox.Location = new System.Drawing.Point(162, 38);
            this.departmentComboBox.Name = "departmentComboBox";
            this.departmentComboBox.Size = new System.Drawing.Size(150, 21);
            this.departmentComboBox.TabIndex = 3;

            this.positionLabel.AutoSize = true;
            this.positionLabel.Location = new System.Drawing.Point(318, 22);
            this.positionLabel.Name = "positionLabel";
            this.positionLabel.Size = new System.Drawing.Size(68, 13);
            this.positionLabel.TabIndex = 4;
            this.positionLabel.Text = "Должность:";

            this.positionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.positionComboBox.FormattingEnabled = true;
            this.positionComboBox.Location = new System.Drawing.Point(318, 38);
            this.positionComboBox.Name = "positionComboBox";
            this.positionComboBox.Size = new System.Drawing.Size(150, 21);
            this.positionComboBox.TabIndex = 5;

            this.lastNameLabel.AutoSize = true;
            this.lastNameLabel.Location = new System.Drawing.Point(474, 22);
            this.lastNameLabel.Name = "lastNameLabel";
            this.lastNameLabel.Size = new System.Drawing.Size(59, 13);
            this.lastNameLabel.TabIndex = 6;
            this.lastNameLabel.Text = "Фамилия:";

            this.lastNameTextBox.Location = new System.Drawing.Point(474, 38);
            this.lastNameTextBox.Name = "lastNameTextBox";
            this.lastNameTextBox.Size = new System.Drawing.Size(150, 20);
            this.lastNameTextBox.TabIndex = 7;            
            this.filterButton.Location = new System.Drawing.Point(630, 36);
            this.filterButton.Name = "filterButton";
            this.filterButton.Size = new System.Drawing.Size(75, 23);
            this.filterButton.TabIndex = 8;
            this.filterButton.Text = "Применить";
            this.filterButton.UseVisualStyleBackColor = true;
            this.filterButton.Click += new System.EventHandler(this.filterButton_Click);

            this.clearFiltersButton.Location = new System.Drawing.Point(711, 36);
            this.clearFiltersButton.Name = "clearFiltersButton";
            this.clearFiltersButton.Size = new System.Drawing.Size(75, 23);
            this.clearFiltersButton.TabIndex = 9;
            this.clearFiltersButton.Text = "Очистить";
            this.clearFiltersButton.UseVisualStyleBackColor = true;
            this.clearFiltersButton.Click += new System.EventHandler(this.clearFiltersButton_Click);

            this.employeesDataGridView.AllowUserToAddRows = false;
            this.employeesDataGridView.AllowUserToDeleteRows = false;
            this.employeesDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.employeesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.employeesDataGridView.Location = new System.Drawing.Point(8, 92);
            this.employeesDataGridView.Name = "employeesDataGridView";
            this.employeesDataGridView.ReadOnly = true;
            this.employeesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.employeesDataGridView.Size = new System.Drawing.Size(1000, 580);
            this.employeesDataGridView.TabIndex = 1;
            this.employeesDataGridView.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.employeesDataGridView_ColumnHeaderMouseClick);

            this.legendGroupBox.Controls.Add(this.terminatedLegendLabel);
            this.legendGroupBox.Controls.Add(this.terminatedColorLabel);
            this.legendGroupBox.Location = new System.Drawing.Point(8, 678);
            this.legendGroupBox.Name = "legendGroupBox";
            this.legendGroupBox.Size = new System.Drawing.Size(300, 50);
            this.legendGroupBox.TabIndex = 2;
            this.legendGroupBox.TabStop = false;
            this.legendGroupBox.Text = "Легенда";

            this.terminatedColorLabel.BackColor = System.Drawing.Color.LightCoral;
            this.terminatedColorLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.terminatedColorLabel.Location = new System.Drawing.Point(6, 22);
            this.terminatedColorLabel.Name = "terminatedColorLabel";
            this.terminatedColorLabel.Size = new System.Drawing.Size(20, 20);
            this.terminatedColorLabel.TabIndex = 0;

            this.terminatedLegendLabel.AutoSize = true;
            this.terminatedLegendLabel.Location = new System.Drawing.Point(32, 25);
            this.terminatedLegendLabel.Name = "terminatedLegendLabel";
            this.terminatedLegendLabel.Size = new System.Drawing.Size(128, 13);
            this.terminatedLegendLabel.TabIndex = 1;
            this.terminatedLegendLabel.Text = "Уволенные сотрудники";

            this.connectDatabaseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.connectDatabaseButton.Location = new System.Drawing.Point(900, 690);
            this.connectDatabaseButton.Name = "connectDatabaseButton";
            this.connectDatabaseButton.Size = new System.Drawing.Size(108, 38);
            this.connectDatabaseButton.TabIndex = 3;
            this.connectDatabaseButton.Text = "Настроить подключение";
            this.connectDatabaseButton.UseVisualStyleBackColor = true;
            this.connectDatabaseButton.Click += new System.EventHandler(this.connectDatabaseButton_Click);            
            this.statisticsTabPage.Controls.Add(this.statisticsSettingsGroupBox);
            this.statisticsTabPage.Controls.Add(this.statisticsDataGridView);
            this.statisticsTabPage.Location = new System.Drawing.Point(4, 22);
            this.statisticsTabPage.Name = "statisticsTabPage";
            this.statisticsTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.statisticsTabPage.Size = new System.Drawing.Size(1016, 742);
            this.statisticsTabPage.TabIndex = 1;
            this.statisticsTabPage.Text = "Статистика";
            this.statisticsTabPage.UseVisualStyleBackColor = true;

            this.statisticsSettingsGroupBox.Controls.Add(this.statisticsStatusComboBox);
            this.statisticsSettingsGroupBox.Controls.Add(this.startDatePicker);
            this.statisticsSettingsGroupBox.Controls.Add(this.endDatePicker);
            this.statisticsSettingsGroupBox.Controls.Add(this.hiredRadioButton);
            this.statisticsSettingsGroupBox.Controls.Add(this.firedRadioButton);
            this.statisticsSettingsGroupBox.Controls.Add(this.generateStatisticsButton);
            this.statisticsSettingsGroupBox.Controls.Add(this.statisticsStatusLabel);
            this.statisticsSettingsGroupBox.Controls.Add(this.startDateLabel);
            this.statisticsSettingsGroupBox.Controls.Add(this.endDateLabel);
            this.statisticsSettingsGroupBox.Location = new System.Drawing.Point(8, 6);
            this.statisticsSettingsGroupBox.Name = "statisticsSettingsGroupBox";
            this.statisticsSettingsGroupBox.Size = new System.Drawing.Size(1000, 80);
            this.statisticsSettingsGroupBox.TabIndex = 0;
            this.statisticsSettingsGroupBox.TabStop = false;
            this.statisticsSettingsGroupBox.Text = "Параметры статистики";

            this.statisticsStatusLabel.AutoSize = true;
            this.statisticsStatusLabel.Location = new System.Drawing.Point(6, 22);
            this.statisticsStatusLabel.Name = "statisticsStatusLabel";
            this.statisticsStatusLabel.Size = new System.Drawing.Size(44, 13);
            this.statisticsStatusLabel.TabIndex = 0;
            this.statisticsStatusLabel.Text = "Статус:";

            this.statisticsStatusComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statisticsStatusComboBox.FormattingEnabled = true;
            this.statisticsStatusComboBox.Location = new System.Drawing.Point(6, 38);
            this.statisticsStatusComboBox.Name = "statisticsStatusComboBox";
            this.statisticsStatusComboBox.Size = new System.Drawing.Size(150, 21);
            this.statisticsStatusComboBox.TabIndex = 1;

            this.startDateLabel.AutoSize = true;
            this.startDateLabel.Location = new System.Drawing.Point(162, 22);
            this.startDateLabel.Name = "startDateLabel";
            this.startDateLabel.Size = new System.Drawing.Size(71, 13);
            this.startDateLabel.TabIndex = 2;
            this.startDateLabel.Text = "Дата начала:";

            this.startDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.startDatePicker.Location = new System.Drawing.Point(162, 38);
            this.startDatePicker.Name = "startDatePicker";
            this.startDatePicker.Size = new System.Drawing.Size(100, 20);
            this.startDatePicker.TabIndex = 3;

            this.endDateLabel.AutoSize = true;
            this.endDateLabel.Location = new System.Drawing.Point(268, 22);
            this.endDateLabel.Name = "endDateLabel";
            this.endDateLabel.Size = new System.Drawing.Size(79, 13);
            this.endDateLabel.TabIndex = 4;
            this.endDateLabel.Text = "Дата окончания:";

            this.endDatePicker.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.endDatePicker.Location = new System.Drawing.Point(268, 38);
            this.endDatePicker.Name = "endDatePicker";
            this.endDatePicker.Size = new System.Drawing.Size(100, 20);
            this.endDatePicker.TabIndex = 5;

            this.hiredRadioButton.AutoSize = true;
            this.hiredRadioButton.Checked = true;
            this.hiredRadioButton.Location = new System.Drawing.Point(374, 38);
            this.hiredRadioButton.Name = "hiredRadioButton";
            this.hiredRadioButton.Size = new System.Drawing.Size(69, 17);
            this.hiredRadioButton.TabIndex = 6;
            this.hiredRadioButton.TabStop = true;
            this.hiredRadioButton.Text = "Принятые";
            this.hiredRadioButton.UseVisualStyleBackColor = true;

            this.firedRadioButton.AutoSize = true;
            this.firedRadioButton.Location = new System.Drawing.Point(449, 38);
            this.firedRadioButton.Name = "firedRadioButton";
            this.firedRadioButton.Size = new System.Drawing.Size(81, 17);
            this.firedRadioButton.TabIndex = 7;
            this.firedRadioButton.Text = "Уволенные";
            this.firedRadioButton.UseVisualStyleBackColor = true;

            this.generateStatisticsButton.Location = new System.Drawing.Point(536, 36);
            this.generateStatisticsButton.Name = "generateStatisticsButton";
            this.generateStatisticsButton.Size = new System.Drawing.Size(100, 23);
            this.generateStatisticsButton.TabIndex = 8;
            this.generateStatisticsButton.Text = "Сформировать";
            this.generateStatisticsButton.UseVisualStyleBackColor = true;
            this.generateStatisticsButton.Click += new System.EventHandler(this.generateStatisticsButton_Click);

            this.statisticsDataGridView.AllowUserToAddRows = false;
            this.statisticsDataGridView.AllowUserToDeleteRows = false;
            this.statisticsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.statisticsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.statisticsDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.statisticsDateColumn,
            this.statisticsCountColumn});
            this.statisticsDataGridView.Location = new System.Drawing.Point(8, 92);
            this.statisticsDataGridView.Name = "statisticsDataGridView";
            this.statisticsDataGridView.ReadOnly = true;
            this.statisticsDataGridView.Size = new System.Drawing.Size(1000, 640);
            this.statisticsDataGridView.TabIndex = 1;

            this.statisticsDateColumn.HeaderText = "Дата";
            this.statisticsDateColumn.Name = "statisticsDateColumn";
            this.statisticsDateColumn.ReadOnly = true;
            this.statisticsDateColumn.Width = 100;

            this.statisticsCountColumn.HeaderText = "Количество";
            this.statisticsCountColumn.Name = "statisticsCountColumn";
            this.statisticsCountColumn.ReadOnly = true;
            this.statisticsCountColumn.Width = 100;

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1024, 768);
            this.Controls.Add(this.mainTabControl);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Система управления сотрудниками";
            this.mainTabControl.ResumeLayout(false);
            this.employeesTabPage.ResumeLayout(false);
            this.filtersGroupBox.ResumeLayout(false);
            this.filtersGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.employeesDataGridView)).EndInit();
            this.legendGroupBox.ResumeLayout(false);
            this.legendGroupBox.PerformLayout();
            this.statisticsTabPage.ResumeLayout(false);
            this.statisticsSettingsGroupBox.ResumeLayout(false);
            this.statisticsSettingsGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.statisticsDataGridView)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl mainTabControl;
        private System.Windows.Forms.TabPage employeesTabPage;
        private System.Windows.Forms.TabPage statisticsTabPage;
        private System.Windows.Forms.GroupBox filtersGroupBox;
        private System.Windows.Forms.ComboBox statusComboBox;
        private System.Windows.Forms.ComboBox departmentComboBox;
        private System.Windows.Forms.ComboBox positionComboBox;
        private System.Windows.Forms.TextBox lastNameTextBox;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Label departmentLabel;
        private System.Windows.Forms.Label positionLabel;
        private System.Windows.Forms.Label lastNameLabel;
        private System.Windows.Forms.Button filterButton;
        private System.Windows.Forms.Button clearFiltersButton;
        private System.Windows.Forms.DataGridView employeesDataGridView;
        private System.Windows.Forms.GroupBox legendGroupBox;
        private System.Windows.Forms.Label terminatedLegendLabel;
        private System.Windows.Forms.Label terminatedColorLabel;
        private System.Windows.Forms.GroupBox statisticsSettingsGroupBox;
        private System.Windows.Forms.ComboBox statisticsStatusComboBox;
        private System.Windows.Forms.DateTimePicker startDatePicker;
        private System.Windows.Forms.DateTimePicker endDatePicker;
        private System.Windows.Forms.RadioButton hiredRadioButton;
        private System.Windows.Forms.RadioButton firedRadioButton;
        private System.Windows.Forms.Button generateStatisticsButton;
        private System.Windows.Forms.Label statisticsStatusLabel;
        private System.Windows.Forms.Label startDateLabel;
        private System.Windows.Forms.Label endDateLabel;
        private System.Windows.Forms.DataGridView statisticsDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn statisticsDateColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn statisticsCountColumn;
        private System.Windows.Forms.Button connectDatabaseButton;
    }
}
