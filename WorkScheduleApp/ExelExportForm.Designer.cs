namespace WorkScheduleApp
{
    partial class ExcelExportForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cbEmployees = new System.Windows.Forms.ComboBox();
            this.lblEmployee = new System.Windows.Forms.Label();
            this.dgvPreview = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnImportTemplate = new System.Windows.Forms.Button();
            this.pnlCalendarAll = new System.Windows.Forms.TableLayoutPanel();
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblDayHours = new System.Windows.Forms.Label();
            this.lblWorkingDays = new System.Windows.Forms.Label();
            this.lblNotWorkingDays = new System.Windows.Forms.Label();
            this.lblNightHours = new System.Windows.Forms.Label();
            this.lblDayHoursInt = new System.Windows.Forms.Label();
            this.lblWorkingDaysInt = new System.Windows.Forms.Label();
            this.lblNotWorkingDaysInt = new System.Windows.Forms.Label();
            this.lblNightHoursInt = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // cbEmployees
            // 
            this.cbEmployees.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbEmployees.FormattingEnabled = true;
            this.cbEmployees.Location = new System.Drawing.Point(147, 20);
            this.cbEmployees.Name = "cbEmployees";
            this.cbEmployees.Size = new System.Drawing.Size(200, 21);
            this.cbEmployees.TabIndex = 0;
            this.cbEmployees.SelectedIndexChanged += new System.EventHandler(this.cbEmployees_SelectedIndexChanged);
            // 
            // lblEmployee
            // 
            this.lblEmployee.AutoSize = true;
            this.lblEmployee.Location = new System.Drawing.Point(20, 23);
            this.lblEmployee.Name = "lblEmployee";
            this.lblEmployee.Size = new System.Drawing.Size(121, 13);
            this.lblEmployee.TabIndex = 1;
            this.lblEmployee.Text = "Выберите сотрудника:";
            // 
            // dgvPreview
            // 
            this.dgvPreview.AllowUserToAddRows = false;
            this.dgvPreview.AllowUserToDeleteRows = false;
            this.dgvPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPreview.Location = new System.Drawing.Point(12, 166);
            this.dgvPreview.Name = "dgvPreview";
            this.dgvPreview.Size = new System.Drawing.Size(1438, 527);
            this.dgvPreview.TabIndex = 2;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(12, 699);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(100, 30);
            this.btnExport.TabIndex = 3;
            this.btnExport.Text = "Экспортировать";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnImportTemplate
            // 
            this.btnImportTemplate.Location = new System.Drawing.Point(118, 699);
            this.btnImportTemplate.Name = "btnImportTemplate";
            this.btnImportTemplate.Size = new System.Drawing.Size(150, 30);
            this.btnImportTemplate.TabIndex = 4;
            this.btnImportTemplate.Text = "Импортировать шаблон";
            this.btnImportTemplate.UseVisualStyleBackColor = true;
            this.btnImportTemplate.Click += new System.EventHandler(this.btnImportTemplate_Click);
            // 
            // pnlCalendarAll
            // 
            this.pnlCalendarAll.AutoScroll = true;
            this.pnlCalendarAll.ColumnCount = 7;
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.pnlCalendarAll.Location = new System.Drawing.Point(1116, 12);
            this.pnlCalendarAll.Name = "pnlCalendarAll";
            this.pnlCalendarAll.RowCount = 7;
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pnlCalendarAll.Size = new System.Drawing.Size(334, 148);
            this.pnlCalendarAll.TabIndex = 0;
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Location = new System.Drawing.Point(12, 150);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(299, 13);
            this.lblInstructions.TabIndex = 6;
            this.lblInstructions.Text = "Заполните данные в таблице перед экспортом (вручную):";
            // 
            // lblDayHours
            // 
            this.lblDayHours.AutoSize = true;
            this.lblDayHours.Location = new System.Drawing.Point(409, 51);
            this.lblDayHours.Name = "lblDayHours";
            this.lblDayHours.Size = new System.Drawing.Size(82, 13);
            this.lblDayHours.TabIndex = 7;
            this.lblDayHours.Text = "Дневные часы";
            // 
            // lblWorkingDays
            // 
            this.lblWorkingDays.AutoSize = true;
            this.lblWorkingDays.Location = new System.Drawing.Point(409, 25);
            this.lblWorkingDays.Name = "lblWorkingDays";
            this.lblWorkingDays.Size = new System.Drawing.Size(70, 13);
            this.lblWorkingDays.TabIndex = 8;
            this.lblWorkingDays.Text = "Рабочие дни";
            // 
            // lblNotWorkingDays
            // 
            this.lblNotWorkingDays.AutoSize = true;
            this.lblNotWorkingDays.Location = new System.Drawing.Point(409, 38);
            this.lblNotWorkingDays.Name = "lblNotWorkingDays";
            this.lblNotWorkingDays.Size = new System.Drawing.Size(83, 13);
            this.lblNotWorkingDays.TabIndex = 9;
            this.lblNotWorkingDays.Text = "Нерабочие дни";
            // 
            // lblNightHours
            // 
            this.lblNightHours.AutoSize = true;
            this.lblNightHours.Location = new System.Drawing.Point(409, 64);
            this.lblNightHours.Name = "lblNightHours";
            this.lblNightHours.Size = new System.Drawing.Size(74, 13);
            this.lblNightHours.TabIndex = 10;
            this.lblNightHours.Text = "Ночные часы";
            // 
            // lblDayHoursInt
            // 
            this.lblDayHoursInt.AutoSize = true;
            this.lblDayHoursInt.Location = new System.Drawing.Point(533, 51);
            this.lblDayHoursInt.Name = "lblDayHoursInt";
            this.lblDayHoursInt.Size = new System.Drawing.Size(76, 13);
            this.lblDayHoursInt.TabIndex = 12;
            this.lblDayHoursInt.Text = "lblDayHoursInt";
            // 
            // lblWorkingDaysInt
            // 
            this.lblWorkingDaysInt.AutoSize = true;
            this.lblWorkingDaysInt.Location = new System.Drawing.Point(533, 25);
            this.lblWorkingDaysInt.Name = "lblWorkingDaysInt";
            this.lblWorkingDaysInt.Size = new System.Drawing.Size(93, 13);
            this.lblWorkingDaysInt.TabIndex = 11;
            this.lblWorkingDaysInt.Text = "lblWorkingDaysInt";
            // 
            // lblNotWorkingDaysInt
            // 
            this.lblNotWorkingDaysInt.AutoSize = true;
            this.lblNotWorkingDaysInt.Location = new System.Drawing.Point(533, 38);
            this.lblNotWorkingDaysInt.Name = "lblNotWorkingDaysInt";
            this.lblNotWorkingDaysInt.Size = new System.Drawing.Size(110, 13);
            this.lblNotWorkingDaysInt.TabIndex = 14;
            this.lblNotWorkingDaysInt.Text = "lblNotWorkingDaysInt";
            // 
            // lblNightHoursInt
            // 
            this.lblNightHoursInt.AutoSize = true;
            this.lblNightHoursInt.Location = new System.Drawing.Point(533, 64);
            this.lblNightHoursInt.Name = "lblNightHoursInt";
            this.lblNightHoursInt.Size = new System.Drawing.Size(82, 13);
            this.lblNightHoursInt.TabIndex = 13;
            this.lblNightHoursInt.Text = "lblNightHoursInt";
            // 
            // ExcelExportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1462, 741);
            this.Controls.Add(this.lblNotWorkingDaysInt);
            this.Controls.Add(this.lblNightHoursInt);
            this.Controls.Add(this.lblDayHoursInt);
            this.Controls.Add(this.lblWorkingDaysInt);
            this.Controls.Add(this.lblNightHours);
            this.Controls.Add(this.lblNotWorkingDays);
            this.Controls.Add(this.lblWorkingDays);
            this.Controls.Add(this.lblDayHours);
            this.Controls.Add(this.lblInstructions);
            this.Controls.Add(this.pnlCalendarAll);
            this.Controls.Add(this.btnImportTemplate);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.dgvPreview);
            this.Controls.Add(this.lblEmployee);
            this.Controls.Add(this.cbEmployees);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "ExcelExportForm";
            this.Text = "Экспорт графика в Excel";
            this.Load += new System.EventHandler(this.ExcelExportForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbEmployees;
        private System.Windows.Forms.Label lblEmployee;
        private System.Windows.Forms.DataGridView dgvPreview;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnImportTemplate;
        private System.Windows.Forms.TableLayoutPanel pnlCalendarAll;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblDayHours;
        private System.Windows.Forms.Label lblWorkingDays;
        private System.Windows.Forms.Label lblNotWorkingDays;
        private System.Windows.Forms.Label lblNightHours;
        private System.Windows.Forms.Label lblDayHoursInt;
        private System.Windows.Forms.Label lblWorkingDaysInt;
        private System.Windows.Forms.Label lblNotWorkingDaysInt;
        private System.Windows.Forms.Label lblNightHoursInt;
    }
}