using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace WorkScheduleApp
{
    public partial class ExcelExportForm : Form
    {
        private DateTime currentDay = DateTime.Now.AddMonths(1);

        
        private Employee selectedEmployee;
        private DataTable previewData;
        private string templateFilePath;
        private void ExcelExportForm_Load(object sender, EventArgs e)
        {
            ApplyTheme();
            if (Global.Employees.Count == 0)
            {
                Global.InitializeEmployees();
            }
            LoadCalendarAll();
            cbEmployees.DataSource = Global.Employees.Where(emp => emp.Name != "Admin").ToList();
            cbEmployees.DisplayMember = "Name";

            string csvPath = Path.Combine(Application.StartupPath, "schedule.csv");
            templateFilePath = Path.Combine(Path.GetDirectoryName(csvPath), "template.xlsx");

            if (File.Exists(templateFilePath))
            {
                LoadTemplatePreview();
            }
            else
            {
                MessageBox.Show("Шаблон Excel не найден. Будет использован стандартный макет.",
                              "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CreateDefaultPreview();
            }
        }
        private void ApplyTheme()
        {
            if (Global.IsDarkMode)
            {
                this.BackColor = System.Drawing.Color.Black;
                this.ForeColor = System.Drawing.Color.White;
                btnExport.ForeColor = System.Drawing.Color.Black;
                btnImportTemplate.ForeColor = System.Drawing.Color.Black;
                dgvPreview.ForeColor = System.Drawing.Color.Black;
            }
            else
            {
                this.BackColor = System.Drawing.Color.White;
                this.ForeColor = System.Drawing.Color.Black;
            }
        }
        public ExcelExportForm()
        {
            InitializeComponent();
            ApplyTheme();
            cbEmployees.DataSource = Global.Employees.Where(e => e.Name != "Admin").ToList();
            cbEmployees.DisplayMember = "Name";

            string csvPath = Path.Combine(Application.StartupPath, "schedule.csv");
            templateFilePath = Path.Combine(Path.GetDirectoryName(csvPath), "template.xlsx");

            if (File.Exists(templateFilePath))
            {
                LoadTemplatePreview();
            }
            else
            {
                MessageBox.Show("Шаблон Excel не найден. Используется стандартный макет.",
                              "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CreateDefaultPreview();
            }
        }
        private void LoadCalendarAll()
        {
            pnlCalendarAll.Controls.Clear();
            for (int i = 1; i <= 7; i++)
            {
                Label lblDay = new Label();
                lblDay.Text = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames[i % 7];
                lblDay.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
                lblDay.AutoSize = false;
                lblDay.Size = new System.Drawing.Size(40, 30);
                pnlCalendarAll.Controls.Add(lblDay);
            }

            DateTime firstDay = new DateTime(currentDay.Year, currentDay.Month, 1);
            int daysInMonth = DateTime.DaysInMonth(currentDay.Year, currentDay.Month);
            int startDayOfWeek = (int)firstDay.DayOfWeek;
            if (startDayOfWeek == 0) startDayOfWeek = 7;
            for (int i = 1; i < startDayOfWeek; i++)
            {
                Panel blank = new Panel();
                pnlCalendarAll.Controls.Add(blank);
            }
            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime date = firstDay.AddDays(day - 1);
                Panel dayPanel = new Panel();
                dayPanel.BackColor = System.Drawing.Color.LightGray;
                dayPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
                dayPanel.Size = new System.Drawing.Size(40, 40);
                Label lblDate = new Label();
                lblDate.Text = day.ToString();
                lblDate.AutoSize = false;
                lblDate.Size = new System.Drawing.Size(40, 20);
                lblDate.Location = new System.Drawing.Point(0, 0);
                dayPanel.Controls.Add(lblDate);
                foreach (var emp in Global.Employees.Where(e => e.Name != Global.AdminLogin))
                {
                    if (emp.IsWorking(date))
                    {
                        if (Global.IsDarkMode)
                        {
                            dayPanel.BackColor = emp.DarkColor;
                        }
                        else
                        {
                            dayPanel.BackColor = emp.LightColor;
                        }
                        lblDate.Text += $" {emp.Name}";
                        break;
                    }
                }

                pnlCalendarAll.Controls.Add(dayPanel);
            }
        }
        private void cbEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedEmployee = (Employee)cbEmployees.SelectedItem;
            lblNotWorkingDaysInt.Text = (DateTime.DaysInMonth(currentDay.Year, currentDay.Month) - CalculateAdjustedWorkingDays(selectedEmployee, currentDay)).ToString();
            lblDayHoursInt.Text = CalculateDailyHours(selectedEmployee, currentDay).ToString();
            lblWorkingDaysInt.Text = CalculateAdjustedWorkingDays(selectedEmployee, currentDay).ToString();
            lblNightHoursInt.Text = CalculateNightHours(selectedEmployee, currentDay).ToString();

            UpdateChart();
        }
        private int CalculateWorkingDaysInMonth(Employee employee, DateTime month)
        {
            int workingDays = 0;
            DateTime startDate = new DateTime(month.Year, month.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (employee.IsWorking(date))
                {
                    workingDays++;
                }
            }

            return workingDays;
        }

        private double CalculateDailyHours(Employee employee, DateTime month)
        {
            int workingDays = CalculateWorkingDaysInMonth(employee, month);
            double dailyHours = 0;

            DateTime lastDayOfMonth = new DateTime(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
            DateTime firstDayOfNextMonth = lastDayOfMonth.AddDays(1);

            bool hasWorkDayAtEndOfMonth = employee.IsWorking(lastDayOfMonth);
            bool hasWorkDayAtStartOfNextMonth = employee.IsWorking(firstDayOfNextMonth);

            dailyHours = workingDays * 24;

            if (hasWorkDayAtEndOfMonth)
            {
                dailyHours += 8; 
            }

            if (hasWorkDayAtStartOfNextMonth)
            {
                dailyHours += 16; 
            }

            return dailyHours;
        }
        private double CalculateNightHours(Employee employee, DateTime month)
        {
            int workingDays = CalculateWorkingDaysInMonth(employee, month);
            double nightHours = 0;

            DateTime lastDayOfMonth = new DateTime(month.Year, month.Month, DateTime.DaysInMonth(month.Year, month.Month));
            DateTime firstDayOfNextMonth = lastDayOfMonth.AddDays(1);

            bool hasWorkDayAtEndOfMonth = employee.IsWorking(lastDayOfMonth);
            bool hasWorkDayAtStartOfNextMonth = employee.IsWorking(firstDayOfNextMonth);

            nightHours = workingDays * 8;

            if (hasWorkDayAtEndOfMonth)
            {
                nightHours += 2; 
            }

            if (hasWorkDayAtStartOfNextMonth)
            {
                nightHours += 6;
            }

            return nightHours;
        }
        private int CalculateAdjustedWorkingDays(Employee employee, DateTime month)
        {
            int adjustedWorkingDays = 0;
            DateTime startDate = new DateTime(month.Year, month.Month, 1);
            DateTime endDate = startDate.AddMonths(1).AddDays(-1);
            DateTime firstDayOfNextMonth = endDate.AddDays(1);

            bool hasWorkDayAtEndOfMonth = employee.IsWorking(endDate);
            bool hasWorkDayAtStartOfNextMonth = employee.IsWorking(firstDayOfNextMonth);

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (employee.IsWorking(date))
                {
                    if (date != endDate || !hasWorkDayAtStartOfNextMonth)
                    {
                        adjustedWorkingDays += 2;
                    }
                    else
                    {
                        adjustedWorkingDays += 1;
                    }
                }
            }

            return adjustedWorkingDays;
        }
        private void LoadTemplatePreview()
        {
            try
            {
                using (var stream = new FileStream(templateFilePath, FileMode.Open, FileAccess.Read))
                {
                    IWorkbook workbook = new XSSFWorkbook(stream);
                    ISheet sheet = workbook.GetSheetAt(0);

                    previewData = new DataTable();

                    IRow headerRow = sheet.GetRow(0);
                    if (headerRow == null)
                    {
                        MessageBox.Show("Шаблон не содержит заголовков.",
                                      "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        CreateDefaultPreview();
                        return;
                    }

                    for (int i = 0; i <= headerRow.LastCellNum; i++)
                    {
                        ICell cell = headerRow.GetCell(i);
                        string columnName = cell?.ToString() ?? $"Колонка {i + 1}";
                        previewData.Columns.Add(columnName);
                    }

                    for (int i = 1; i <= 30; i++)
                    {
                        IRow row = sheet.GetRow(i);
                        if (row == null) continue;

                        DataRow dataRow = previewData.NewRow();

                        for (int j = 0; j <= row.LastCellNum; j++)
                        {
                            if (j >= previewData.Columns.Count) break; 

                            ICell cell = row.GetCell(j);
                            dataRow[j] = cell?.ToString() ?? "";
                        }

                        previewData.Rows.Add(dataRow);
                    }

                    dgvPreview.DataSource = previewData;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки шаблона: {ex.Message}",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CreateDefaultPreview();
            }
        }

        private void CreateDefaultPreview()
        {
            previewData = new DataTable();
            previewData.Columns.Add("Дата");
            previewData.Columns.Add("Сотрудник");
            previewData.Columns.Add("Статус");
            previewData.Columns.Add("Дней в месяце");
            previewData.Columns.Add("Рабочих дней");

            for (int i = 1; i <= 30; i++)
            {
                previewData.Rows.Add("", "", "", "", "");
            }

            dgvPreview.DataSource = previewData;
        }

        private void UpdateChart()
        {

        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для экспорта.",
                              "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                FileName = $"{selectedEmployee.Name}_schedule_{DateTime.Now:yyyyMMdd}.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportToExcel(saveDialog.FileName);
                    MessageBox.Show("Экспорт успешно завершен!",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ExportToExcel(string filePath)
        {
            IWorkbook workbook;

            if (File.Exists(templateFilePath))
            {
                using (var stream = new FileStream(templateFilePath, FileMode.Open, FileAccess.Read))
                {
                    workbook = new XSSFWorkbook(stream);
                }
            }
            else
            {
                workbook = new XSSFWorkbook();
            }

            ISheet sheet = workbook.GetSheetAt(0) ?? workbook.CreateSheet("График");

            IRow headerRow = sheet.CreateRow(0);
            headerRow.CreateCell(0).SetCellValue("Дата");
            headerRow.CreateCell(1).SetCellValue("Статус");
            headerRow.CreateCell(2).SetCellValue("Примечание");

            for (int i = 0; i < dgvPreview.Rows.Count; i++)
            {
                DataGridViewRow row = dgvPreview.Rows[i];
                IRow excelRow = sheet.CreateRow(i + 1);

                for (int j = 0; j < row.Cells.Count; j++)
                {
                    excelRow.CreateCell(j).SetCellValue(row.Cells[j].Value?.ToString() ?? "");
                }
            }

            for (int i = 0; i < 3; i++)
            {
                sheet.AutoSizeColumn(i);
            }

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                workbook.Write(fileStream);
            }
        }

        private void btnImportTemplate_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog
            {
                Filter = "Excel files (*.xlsx)|*.xlsx",
                Title = "Выберите шаблон Excel"
            };

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    File.Copy(openDialog.FileName, templateFilePath, true);
                    LoadTemplatePreview();
                    MessageBox.Show("Шаблон успешно импортирован!",
                                  "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка импорта шаблона: {ex.Message}",
                                  "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}