using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EmployeeManager.DataAccess;
using EmployeeManager.Models;

namespace EmployeeManager.Forms
{
    public partial class MainForm : Form
    {
        private DatabaseConnection database;
        private BindingList<Employee> employees;
        private List<Status> statuses;
        private List<Department> departments;
        private List<Position> positions;

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
            employeesDataGridView.DataBindingComplete += (sender, e) => ApplyTerminatedEmployeeHighlight();
        }

        private void InitializeDatabase()
        {
            database = new DatabaseConnection();

            if (!database.TestConnection())
            {
                var connectionForm = new ConnectionForm();
                if (connectionForm.ShowDialog() == DialogResult.OK)
                {
                    database = new DatabaseConnection(connectionForm.ConnectionString);
                }
                else
                {
                    MessageBox.Show("Не удалось подключиться к базе данных. Приложение будет закрыто.", 
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();
                    return;
                }
            }

            LoadData();
            ApplyTerminatedEmployeeHighlight();
        }

        private void LoadData()
        {
            try
            {
                statuses = database.GetStatuses();
                departments = database.GetDepartments();
                positions = database.GetPositions();

                PopulateFilters();
                LoadEmployees();
                ApplyTerminatedEmployeeHighlight();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateFilters()
        {
            statusComboBox.DataSource = new List<Status> { new Status { Id = -1, Name = "Все статусы" } }.Concat(statuses).ToList();
            statusComboBox.DisplayMember = "Name";
            statusComboBox.ValueMember = "Id";

            departmentComboBox.DataSource = new List<Department> { new Department { Id = -1, Name = "Все отделы" } }.Concat(departments).ToList();
            departmentComboBox.DisplayMember = "Name";
            departmentComboBox.ValueMember = "Id";

            positionComboBox.DataSource = new List<Position> { new Position { Id = -1, Name = "Все должности" } }.Concat(positions).ToList();
            positionComboBox.DisplayMember = "Name";
            positionComboBox.ValueMember = "Id";

            statisticsStatusComboBox.DataSource = statuses.ToList();
            statisticsStatusComboBox.DisplayMember = "Name";
            statisticsStatusComboBox.ValueMember = "Id";
        }

        private void LoadEmployees()
        {
            try
            {
                int? statusFilter = (int)statusComboBox.SelectedValue == -1 ? (int?)null : (int)statusComboBox.SelectedValue;
                int? departmentFilter = (int)departmentComboBox.SelectedValue == -1 ? (int?)null : (int)departmentComboBox.SelectedValue;
                int? positionFilter = (int)positionComboBox.SelectedValue == -1 ? (int?)null : (int)positionComboBox.SelectedValue;
                string lastNameFilter = string.IsNullOrWhiteSpace(lastNameTextBox.Text) ? null : lastNameTextBox.Text.Trim();

                var employeeList = database.GetEmployees(statusFilter, departmentFilter, positionFilter, lastNameFilter);
                employees = new BindingList<Employee>(employeeList);

                employeesDataGridView.DataSource = employees;
                ConfigureEmployeeGrid();
                ApplyTerminatedEmployeeHighlight();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", 
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureEmployeeGrid()
        {
            employeesDataGridView.AutoGenerateColumns = false;
            employeesDataGridView.Columns.Clear();

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FullName",
                HeaderText = "ФИО",
                Name = "FullNameColumn",
                Width = 200
            });

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "StatusName",
                HeaderText = "Статус",
                Name = "StatusColumn",
                Width = 120
            });

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DepartmentName",
                HeaderText = "Отдел",
                Name = "DepartmentColumn",
                Width = 150
            });

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PositionName",
                HeaderText = "Должность",
                Name = "PositionColumn",
                Width = 150
            });

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EmploymentDate",
                HeaderText = "Дата приема",
                Name = "EmploymentDateColumn",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
            });

            employeesDataGridView.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TerminationDate",
                HeaderText = "Дата увольнения",
                Name = "TerminationDateColumn",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd.MM.yyyy" }
            });

            employeesDataGridView.AllowUserToAddRows = false;
            employeesDataGridView.AllowUserToDeleteRows = false;
            employeesDataGridView.ReadOnly = true;
            employeesDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void ApplyTerminatedEmployeeHighlight()
        {
            foreach (DataGridViewRow row in employeesDataGridView.Rows)
            {
                var employee = row.DataBoundItem as Employee;
                if (employee != null && employee.IsTerminated)
                {
                    row.Cells["FullNameColumn"].Style.BackColor = Color.LightCoral;
                }
            }
        }
        private void filterButton_Click(object sender, EventArgs e)
        {
            LoadEmployees();
        }

        private void clearFiltersButton_Click(object sender, EventArgs e)
        {
            statusComboBox.SelectedIndex = 0;
            departmentComboBox.SelectedIndex = 0;
            positionComboBox.SelectedIndex = 0;
            lastNameTextBox.Clear();
            LoadEmployees();
        }

        private void employeesDataGridView_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var column = employeesDataGridView.Columns[e.ColumnIndex];
            var direction = ListSortDirection.Ascending;

            if (employeesDataGridView.Tag?.ToString() == column.Name)
            {
                direction = ListSortDirection.Descending;
                employeesDataGridView.Tag = null;
            }
            else
            {
                employeesDataGridView.Tag = column.Name;
            }

            var propertyDescriptor = TypeDescriptor.GetProperties(typeof(Employee))[column.DataPropertyName];
            if (propertyDescriptor != null)
            {
                var bindingList = employeesDataGridView.DataSource as IBindingList;
                if (bindingList != null && bindingList.SupportsSorting)
                {
                    bindingList.ApplySort(propertyDescriptor, direction);
                }
                else
                {
                    var list = employeesDataGridView.DataSource as BindingList<Employee>;
                    if (list != null)
                    {
                        var sortedList = direction == ListSortDirection.Ascending
                            ? list.OrderBy(emp => propertyDescriptor.GetValue(emp)).ToList()
                            : list.OrderByDescending(emp => propertyDescriptor.GetValue(emp)).ToList();


                        employees = new BindingList<Employee>(sortedList);
                        employeesDataGridView.DataSource = employees;
                    }
                }
            }


            ApplyTerminatedEmployeeHighlight();
        }

        private void generateStatisticsButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (statisticsStatusComboBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите статус для статистики.", "Предупреждение",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                bool isHired = hiredRadioButton.Checked;
                int statusId;

                if (isHired)
                {
                    statusId = (int)statisticsStatusComboBox.SelectedValue;
                }
                else
                {
                    var inactiveStatus = statuses.FirstOrDefault(s => s.Name == "Inactive");
                    if (inactiveStatus == null)
                    {
                        MessageBox.Show("Статус 'Inactive' не найден!", "Ошибка",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    statusId = inactiveStatus.Id;
                }

                DateTime startDate = startDatePicker.Value.Date;
                DateTime endDate = endDatePicker.Value.Date;

                if (startDate > endDate)
                {
                    MessageBox.Show("Дата начала не может быть больше даты окончания.", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var statistics = database.GetStatistics(statusId, startDate, endDate, isHired);
                DisplayStatistics(statistics, startDate, endDate);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка генерации статистики: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void DisplayStatistics(Dictionary<DateTime, int> statistics, DateTime startDate, DateTime endDate)
        {
            statisticsDataGridView.Rows.Clear();

            for (var date = startDate; date <= endDate; date = date.AddDays(1))
            {
                int count = statistics.ContainsKey(date) ? statistics[date] : 0;
                statisticsDataGridView.Rows.Add(date.ToString("dd.MM.yyyy"), count);
            }
        }

        private void connectDatabaseButton_Click(object sender, EventArgs e)
        {
            var connectionForm = new ConnectionForm();
            if (connectionForm.ShowDialog() == DialogResult.OK)
            {
                database = new DatabaseConnection(connectionForm.ConnectionString);
                LoadData();
            }
        }
    }
}
