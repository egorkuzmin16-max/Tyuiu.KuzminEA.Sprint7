using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using Tyuiu.KuzminEA.Sprint7.Project.V13.Lib;

namespace Tyuiu.KuzminEA.Sprint7.Project.V13
{
    public partial class Form1 : Form
    {
        private readonly DataService dataService = new DataService();
        private readonly CultureInfo ruCulture = CultureInfo.GetCultureInfo("ru-RU");
        private List<Country> allCountries = new List<Country>();
        private List<Country> displayedCountries = new List<Country>();
        private bool isUpdatingFilters = false;
        private string currentFilePath = string.Empty;

        private DataGridView dataGridViewCountries_KEA;
        private TextBox textBoxSearch_KEA;
        private ComboBox comboBoxContinent_KEA;
        private ComboBox comboBoxDeveloped_KEA;
        private ComboBox comboBoxSortField_KEA;
        private CheckBox checkBoxSortAsc_KEA;
        private TabControl tabControl_KEA;
        private ChartPanel chartPanel_KEA;
        private ToolStripStatusLabel statusLabel_KEA;
        private ToolTip toolTip_KEA;

        private Label labelCount_KEA;
        private Label labelDeveloped_KEA;
        private Label labelPopTotal_KEA;
        private Label labelPopAvg_KEA;
        private Label labelPopMinMax_KEA;
        private Label labelAreaTotal_KEA;
        private Label labelAreaAvg_KEA;
        private Label labelAreaMinMax_KEA;

        private class ChartPanel : Panel
        {
            public ChartPanel()
            {
                this.DoubleBuffered = true;
            }
        }

        public Form1()
        {
            InitializeComponent();
            BuildUi();
            UpdateContinentFilter();
            ApplyFiltersAndRefresh();
        }

        private void BuildUi()
        {
            this.Text = "Справочник стран мира — Sprint 7 (V13) | Кузьмин Е.А.";
            this.Size = new Size(1180, 720);
            this.MinimumSize = new Size(920, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            toolTip_KEA = new ToolTip();

            // 1. Вкладки (Fill — добавляется первым)
            tabControl_KEA = new TabControl();
            tabControl_KEA.Dock = DockStyle.Fill;

            TabPage tabTable = new TabPage("Таблица стран");
            dataGridViewCountries_KEA = new DataGridView();
            dataGridViewCountries_KEA.Dock = DockStyle.Fill;
            dataGridViewCountries_KEA.ReadOnly = true;
            dataGridViewCountries_KEA.AllowUserToAddRows = false;
            dataGridViewCountries_KEA.AllowUserToDeleteRows = false;
            dataGridViewCountries_KEA.MultiSelect = false;
            dataGridViewCountries_KEA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCountries_KEA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCountries_KEA.BackgroundColor = Color.White;
            dataGridViewCountries_KEA.RowHeadersVisible = false;
            dataGridViewCountries_KEA.DataBindingComplete += DataGridViewCountries_DataBindingComplete;
            dataGridViewCountries_KEA.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) EditSelectedCountry();
            };
            tabTable.Controls.Add(dataGridViewCountries_KEA);

            TabPage tabChart = new TabPage("Диаграмма населения");
            chartPanel_KEA = new ChartPanel();
            chartPanel_KEA.Dock = DockStyle.Fill;
            chartPanel_KEA.BackColor = Color.White;
            chartPanel_KEA.Paint += ChartPanel_Paint;
            chartPanel_KEA.Resize += (s, e) => chartPanel_KEA.Invalidate();
            tabChart.Controls.Add(chartPanel_KEA);

            tabControl_KEA.TabPages.Add(tabTable);
            tabControl_KEA.TabPages.Add(tabChart);
            tabControl_KEA.SelectedIndexChanged += (s, e) => chartPanel_KEA.Invalidate();

            // 2. Панель статистики (снизу)
            GroupBox panelStats = new GroupBox();
            panelStats.Text = "Статистика по отображаемым странам";
            panelStats.Dock = DockStyle.Bottom;
            panelStats.Height = 76;
            panelStats.Padding = new Padding(8, 4, 8, 4);

            TableLayoutPanel statsGrid = new TableLayoutPanel();
            statsGrid.Dock = DockStyle.Fill;
            statsGrid.ColumnCount = 4;
            statsGrid.RowCount = 2;
            for (int i = 0; i < 4; i++)
                statsGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            statsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            statsGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            labelCount_KEA = CreateStatLabel();
            labelDeveloped_KEA = CreateStatLabel();
            labelPopTotal_KEA = CreateStatLabel();
            labelPopAvg_KEA = CreateStatLabel();
            labelPopMinMax_KEA = CreateStatLabel();
            labelAreaTotal_KEA = CreateStatLabel();
            labelAreaAvg_KEA = CreateStatLabel();
            labelAreaMinMax_KEA = CreateStatLabel();

            statsGrid.Controls.Add(labelCount_KEA, 0, 0);
            statsGrid.Controls.Add(labelDeveloped_KEA, 1, 0);
            statsGrid.Controls.Add(labelPopTotal_KEA, 2, 0);
            statsGrid.Controls.Add(labelPopAvg_KEA, 3, 0);
            statsGrid.Controls.Add(labelPopMinMax_KEA, 0, 1);
            statsGrid.Controls.Add(labelAreaTotal_KEA, 1, 1);
            statsGrid.Controls.Add(labelAreaAvg_KEA, 2, 1);
            statsGrid.Controls.Add(labelAreaMinMax_KEA, 3, 1);
            panelStats.Controls.Add(statsGrid);

            // 3. Панель поиска, фильтров и сортировки
            FlowLayoutPanel panelFilters = new FlowLayoutPanel();
            panelFilters.Dock = DockStyle.Top;
            panelFilters.AutoSize = true;
            panelFilters.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelFilters.Padding = new Padding(8, 6, 8, 6);
            panelFilters.BackColor = Color.FromArgb(245, 247, 250);

            panelFilters.Controls.Add(CreateInlineLabel("Поиск:"));
            textBoxSearch_KEA = new TextBox();
            textBoxSearch_KEA.Width = 190;
            textBoxSearch_KEA.Margin = new Padding(2, 4, 12, 4);
            textBoxSearch_KEA.TextChanged += (s, e) => ApplyFiltersAndRefresh();
            toolTip_KEA.SetToolTip(textBoxSearch_KEA, "Поиск по названию, столице, части света, национальности и примечанию");
            panelFilters.Controls.Add(textBoxSearch_KEA);

            panelFilters.Controls.Add(CreateInlineLabel("Часть света:"));
            comboBoxContinent_KEA = new ComboBox();
            comboBoxContinent_KEA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxContinent_KEA.Width = 150;
            comboBoxContinent_KEA.Margin = new Padding(2, 4, 12, 4);
            comboBoxContinent_KEA.SelectedIndexChanged += (s, e) =>
            {
                if (!isUpdatingFilters) ApplyFiltersAndRefresh();
            };
            panelFilters.Controls.Add(comboBoxContinent_KEA);

            panelFilters.Controls.Add(CreateInlineLabel("Развитая:"));
            comboBoxDeveloped_KEA = new ComboBox();
            comboBoxDeveloped_KEA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDeveloped_KEA.Width = 80;
            comboBoxDeveloped_KEA.Margin = new Padding(2, 4, 12, 4);
            comboBoxDeveloped_KEA.Items.AddRange(new object[] { "Все", "Да", "Нет" });
            comboBoxDeveloped_KEA.SelectedIndex = 0;
            comboBoxDeveloped_KEA.SelectedIndexChanged += (s, e) =>
            {
                if (!isUpdatingFilters) ApplyFiltersAndRefresh();
            };
            panelFilters.Controls.Add(comboBoxDeveloped_KEA);

            panelFilters.Controls.Add(CreateInlineLabel("Сортировка:"));
            comboBoxSortField_KEA = new ComboBox();
            comboBoxSortField_KEA.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSortField_KEA.Width = 135;
            comboBoxSortField_KEA.Margin = new Padding(2, 4, 8, 4);
            comboBoxSortField_KEA.Items.AddRange(new object[]
            {
                "Без сортировки", "Название", "Столица", "Часть света", "Площадь", "Население"
            });
            comboBoxSortField_KEA.SelectedIndex = 0;
            comboBoxSortField_KEA.SelectedIndexChanged += (s, e) =>
            {
                if (!isUpdatingFilters) ApplyFiltersAndRefresh();
            };
            panelFilters.Controls.Add(comboBoxSortField_KEA);

            checkBoxSortAsc_KEA = new CheckBox();
            checkBoxSortAsc_KEA.Text = "По возрастанию";
            checkBoxSortAsc_KEA.AutoSize = true;
            checkBoxSortAsc_KEA.Checked = true;
            checkBoxSortAsc_KEA.Margin = new Padding(2, 6, 12, 4);
            checkBoxSortAsc_KEA.CheckedChanged += (s, e) =>
            {
                if (!isUpdatingFilters) ApplyFiltersAndRefresh();
            };
            panelFilters.Controls.Add(checkBoxSortAsc_KEA);

            Button buttonReset_KEA = CreateActionButton("Сброс", 75, "Сбросить поиск, фильтры и сортировку");
            buttonReset_KEA.Click += (s, e) => ResetFilters();
            panelFilters.Controls.Add(buttonReset_KEA);

            // 4. Панель кнопок сверху
            FlowLayoutPanel panelToolbar = new FlowLayoutPanel();
            panelToolbar.Dock = DockStyle.Top;
            panelToolbar.AutoSize = true;
            panelToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelToolbar.Padding = new Padding(8, 8, 8, 6);
            panelToolbar.BackColor = Color.FromArgb(232, 238, 245);

            Button btnOpen_KEA = CreateActionButton("Открыть CSV", 110, "Загрузить список стран из файла CSV (UTF-8, разделитель ;)");
            btnOpen_KEA.Click += (s, e) => OpenCsv();

            Button btnSave_KEA = CreateActionButton("Сохранить CSV", 115, "Сохранить текущий список стран в файл CSV");
            btnSave_KEA.Click += (s, e) => SaveCsv();

            Button btnAdd_KEA = CreateActionButton("Добавить", 95, "Добавить новую страну");
            btnAdd_KEA.Click += (s, e) => AddCountry();

            Button btnEdit_KEA = CreateActionButton("Редактировать", 115, "Изменить выбранную строку (или двойной клик по таблице)");
            btnEdit_KEA.Click += (s, e) => EditSelectedCountry();

            Button btnDelete_KEA = CreateActionButton("Удалить", 90, "Удалить выбранную страну");
            btnDelete_KEA.Click += (s, e) => DeleteSelectedCountry();

            Button btnHelp_KEA = CreateActionButton("Справка", 85, "Руководство пользователя");
            btnHelp_KEA.Click += (s, e) => ShowHelp();

            Button btnAbout_KEA = CreateActionButton("О программе", 105, "Информация о проекте и авторе");
            btnAbout_KEA.Click += (s, e) => ShowAbout();

            panelToolbar.Controls.Add(btnOpen_KEA);
            panelToolbar.Controls.Add(btnSave_KEA);
            panelToolbar.Controls.Add(btnAdd_KEA);
            panelToolbar.Controls.Add(btnEdit_KEA);
            panelToolbar.Controls.Add(btnDelete_KEA);
            panelToolbar.Controls.Add(btnHelp_KEA);
            panelToolbar.Controls.Add(btnAbout_KEA);

            // 5. Строка состояния (самый низ)
            StatusStrip statusStrip = new StatusStrip();
            statusLabel_KEA = new ToolStripStatusLabel("Загрузите CSV-файл или добавьте страну вручную.");
            statusStrip.Items.Add(statusLabel_KEA);

            // Порядок добавления важен для правильного Dock в WinForms
            this.Controls.Add(tabControl_KEA);
            this.Controls.Add(panelStats);
            this.Controls.Add(panelFilters);
            this.Controls.Add(panelToolbar);
            this.Controls.Add(statusStrip);
        }

        private Label CreateInlineLabel(string text)
        {
            Label lbl = new Label();
            lbl.Text = text;
            lbl.AutoSize = true;
            lbl.Margin = new Padding(0, 7, 2, 4);
            return lbl;
        }

        private Label CreateStatLabel()
        {
            Label lbl = new Label();
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleLeft;
            lbl.AutoEllipsis = true;
            return lbl;
        }

        private Button CreateActionButton(string text, int width, string tip)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Width = width;
            btn.Height = 30;
            btn.Margin = new Padding(0, 0, 8, 2);
            toolTip_KEA.SetToolTip(btn, tip);
            return btn;
        }

        private void DataGridViewCountries_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dataGridViewCountries_KEA.Columns["Area"] != null)
                dataGridViewCountries_KEA.Columns["Area"].DefaultCellStyle.Format = "N1";
            if (dataGridViewCountries_KEA.Columns["Population"] != null)
                dataGridViewCountries_KEA.Columns["Population"].DefaultCellStyle.Format = "N0";
        }

        private void OpenCsv()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                ofd.Title = "Открыть файл со странами";

                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    allCountries = dataService.LoadFromCsv(ofd.FileName);
                    currentFilePath = ofd.FileName;
                    UpdateContinentFilter();
                    ApplyFiltersAndRefresh();
                    statusLabel_KEA.Text = "Загружен файл: " + currentFilePath + " (записей: " + allCountries.Count + ")";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось загрузить CSV-файл:\n" + ex.Message,
                        "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveCsv()
        {
            if (allCountries.Count == 0)
            {
                MessageBox.Show("Список стран пуст — сохранять нечего.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
                sfd.Title = "Сохранить список стран";
                sfd.FileName = string.IsNullOrEmpty(currentFilePath)
                    ? "Countries.csv"
                    : System.IO.Path.GetFileName(currentFilePath);

                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    dataService.SaveToCsv(sfd.FileName, allCountries);
                    currentFilePath = sfd.FileName;
                    statusLabel_KEA.Text = "Сохранено в файл: " + currentFilePath + " (записей: " + allCountries.Count + ")";
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Не удалось сохранить CSV-файл:\n" + ex.Message,
                        "Ошибка записи", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AddCountry()
        {
            Country newCountry = new Country();
            if (ShowCountryDialog("Добавить страну", newCountry))
            {
                allCountries.Add(newCountry);
                UpdateContinentFilter();
                ApplyFiltersAndRefresh();
                statusLabel_KEA.Text = "Добавлена страна: " + newCountry.Name;
            }
        }

        private void EditSelectedCountry()
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите страну в таблице.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (ShowCountryDialog("Редактировать страну", selected))
            {
                UpdateContinentFilter();
                ApplyFiltersAndRefresh();
                statusLabel_KEA.Text = "Изменена страна: " + selected.Name;
            }
        }

        private void DeleteSelectedCountry()
        {
            Country selected = GetSelectedCountry();
            if (selected == null)
            {
                MessageBox.Show("Сначала выберите страну в таблице.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Удалить страну \"" + selected.Name + "\"?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                allCountries.Remove(selected);
                UpdateContinentFilter();
                ApplyFiltersAndRefresh();
                statusLabel_KEA.Text = "Удалена страна: " + selected.Name;
            }
        }

        private Country GetSelectedCountry()
        {
            if (dataGridViewCountries_KEA.CurrentRow == null) return null;
            return dataGridViewCountries_KEA.CurrentRow.DataBoundItem as Country;
        }

        private bool ShowCountryDialog(string title, Country target)
        {
            using (Form dialog = new Form())
            {
                dialog.Text = title;
                dialog.Size = new Size(440, 390);
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;
                dialog.Font = this.Font;

                TableLayoutPanel grid = new TableLayoutPanel();
                grid.Dock = DockStyle.Fill;
                grid.Padding = new Padding(12);
                grid.ColumnCount = 2;
                grid.RowCount = 9;
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                TextBox tbName = AddFieldRow(grid, 0, "Страна*:", target.Name);
                TextBox tbCapital = AddFieldRow(grid, 1, "Столица:", target.Capital);
                TextBox tbContinent = AddFieldRow(grid, 2, "Часть света:", target.Continent);
                TextBox tbArea = AddFieldRow(grid, 3, "Площадь (кв. км):", target.Area.ToString(CultureInfo.InvariantCulture));

                Label lblDev = new Label();
                lblDev.Text = "Экон. развитая:";
                lblDev.Dock = DockStyle.Fill;
                lblDev.TextAlign = ContentAlignment.MiddleLeft;
                CheckBox cbDev = new CheckBox();
                cbDev.Text = "Да";
                cbDev.Checked = target.IsDeveloped;
                cbDev.Anchor = AnchorStyles.Left;
                grid.Controls.Add(lblDev, 0, 4);
                grid.Controls.Add(cbDev, 1, 4);

                TextBox tbPop = AddFieldRow(grid, 5, "Население (чел.):", target.Population.ToString());
                TextBox tbNationality = AddFieldRow(grid, 6, "Национальность:", target.Nationality);
                TextBox tbNote = AddFieldRow(grid, 7, "Примечание:", target.Note);

                FlowLayoutPanel btnPanel = new FlowLayoutPanel();
                btnPanel.Dock = DockStyle.Fill;
                btnPanel.FlowDirection = FlowDirection.RightToLeft;

                Button btnCancel = new Button();
                btnCancel.Text = "Отмена";
                btnCancel.Width = 90;
                btnCancel.Height = 28;
                btnCancel.DialogResult = DialogResult.Cancel;

                Button btnOk = new Button();
                btnOk.Text = "Сохранить";
                btnOk.Width = 100;
                btnOk.Height = 28;

                btnOk.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(tbName.Text))
                    {
                        MessageBox.Show("Введите название страны.", "Ошибка ввода",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    double areaVal;
                    string areaText = tbArea.Text.Trim().Replace(" ", "").Replace(',', '.');
                    if (!double.TryParse(areaText, NumberStyles.Any, CultureInfo.InvariantCulture, out areaVal) || areaVal < 0)
                    {
                        MessageBox.Show("Площадь должна быть неотрицательным числом.", "Ошибка ввода",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    long popVal;
                    string popText = tbPop.Text.Trim().Replace(" ", "");
                    if (!long.TryParse(popText, out popVal) || popVal < 0)
                    {
                        MessageBox.Show("Население должно быть целым неотрицательным числом.", "Ошибка ввода",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Замена ';' на ',' защищает формат CSV при последующем сохранении
                    target.Name = tbName.Text.Trim().Replace(";", ",");
                    target.Capital = tbCapital.Text.Trim().Replace(";", ",");
                    target.Continent = tbContinent.Text.Trim().Replace(";", ",");
                    target.Area = areaVal;
                    target.IsDeveloped = cbDev.Checked;
                    target.Population = popVal;
                    target.Nationality = tbNationality.Text.Trim().Replace(";", ",");
                    target.Note = tbNote.Text.Trim().Replace(";", ",");

                    dialog.DialogResult = DialogResult.OK;
                    dialog.Close();
                };

                btnPanel.Controls.Add(btnCancel);
                btnPanel.Controls.Add(btnOk);
                grid.Controls.Add(btnPanel, 0, 8);
                grid.SetColumnSpan(btnPanel, 2);

                dialog.Controls.Add(grid);
                dialog.AcceptButton = btnOk;
                dialog.CancelButton = btnCancel;

                return dialog.ShowDialog(this) == DialogResult.OK;
            }
        }

        private TextBox AddFieldRow(TableLayoutPanel grid, int row, string labelText, string initialValue)
        {
            Label lbl = new Label();
            lbl.Text = labelText;
            lbl.Dock = DockStyle.Fill;
            lbl.TextAlign = ContentAlignment.MiddleLeft;

            TextBox tb = new TextBox();
            tb.Text = initialValue ?? string.Empty;
            tb.Dock = DockStyle.Fill;

            grid.Controls.Add(lbl, 0, row);
            grid.Controls.Add(tb, 1, row);
            return tb;
        }

        private void UpdateContinentFilter()
        {
            isUpdatingFilters = true;
            string previous = comboBoxContinent_KEA.SelectedItem != null
                ? comboBoxContinent_KEA.SelectedItem.ToString()
                : "Все";

            comboBoxContinent_KEA.Items.Clear();
            comboBoxContinent_KEA.Items.Add("Все");

            List<string> continents = dataService.GetContinents(allCountries);
            for (int i = 0; i < continents.Count; i++)
                comboBoxContinent_KEA.Items.Add(continents[i]);

            if (comboBoxContinent_KEA.Items.Contains(previous))
                comboBoxContinent_KEA.SelectedItem = previous;
            else
                comboBoxContinent_KEA.SelectedIndex = 0;

            isUpdatingFilters = false;
        }

        private void ResetFilters()
        {
            isUpdatingFilters = true;
            textBoxSearch_KEA.Text = string.Empty;
            comboBoxContinent_KEA.SelectedIndex = 0;
            comboBoxDeveloped_KEA.SelectedIndex = 0;
            comboBoxSortField_KEA.SelectedIndex = 0;
            checkBoxSortAsc_KEA.Checked = true;
            isUpdatingFilters = false;
            ApplyFiltersAndRefresh();
        }

        private void ApplyFiltersAndRefresh()
        {
            string query = textBoxSearch_KEA.Text;
            string continent = comboBoxContinent_KEA.SelectedItem != null
                ? comboBoxContinent_KEA.SelectedItem.ToString()
                : "Все";
            string dev = comboBoxDeveloped_KEA.SelectedItem != null
                ? comboBoxDeveloped_KEA.SelectedItem.ToString()
                : "Все";
            string sortField = comboBoxSortField_KEA.SelectedItem != null
                ? comboBoxSortField_KEA.SelectedItem.ToString()
                : "Без сортировки";

            List<Country> result = dataService.Search(allCountries, query);
            result = dataService.Filter(result, continent, dev);
            if (sortField != "Без сортировки")
                result = dataService.SortByField(result, sortField, checkBoxSortAsc_KEA.Checked);

            displayedCountries = result;
            dataGridViewCountries_KEA.DataSource = null;
            dataGridViewCountries_KEA.DataSource = displayedCountries;

            UpdateStatistics();
            chartPanel_KEA.Invalidate();
        }

        private void UpdateStatistics()
        {
            int count = dataService.GetCount(displayedCountries);
            int devCount = dataService.GetDevelopedCount(displayedCountries);
            long popTotal = dataService.GetTotalPopulation(displayedCountries);
            double popAvg = dataService.GetAveragePopulation(displayedCountries);
            long popMin = dataService.GetMinPopulation(displayedCountries);
            long popMax = dataService.GetMaxPopulation(displayedCountries);
            double areaTotal = dataService.GetTotalArea(displayedCountries);
            double areaAvg = dataService.GetAverageArea(displayedCountries);
            double areaMin = dataService.GetMinArea(displayedCountries);
            double areaMax = dataService.GetMaxArea(displayedCountries);

            labelCount_KEA.Text = "Стран: " + count + " (всего: " + allCountries.Count + ")";
            labelDeveloped_KEA.Text = "Экон. развитых: " + devCount;
            labelPopTotal_KEA.Text = "Сумм. население: " + popTotal.ToString("N0", ruCulture);
            labelPopAvg_KEA.Text = "Сред. население: " + popAvg.ToString("N0", ruCulture);
            labelPopMinMax_KEA.Text = "Население мин/макс: " + popMin.ToString("N0", ruCulture) + " / " + popMax.ToString("N0", ruCulture);
            labelAreaTotal_KEA.Text = "Сумм. площадь: " + areaTotal.ToString("N1", ruCulture);
            labelAreaAvg_KEA.Text = "Сред. площадь: " + areaAvg.ToString("N1", ruCulture);
            labelAreaMinMax_KEA.Text = "Площадь мин/макс: " + areaMin.ToString("N1", ruCulture) + " / " + areaMax.ToString("N1", ruCulture);
        }

        private void ChartPanel_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Dictionary<string, long> popByContinent = dataService.GetPopulationByContinent(displayedCountries);
            if (popByContinent.Count == 0)
            {
                using (Font emptyFont = new Font("Segoe UI", 12F, FontStyle.Regular))
                using (Brush textBrush = new SolidBrush(Color.Gray))
                using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString("Нет данных для построения диаграммы", emptyFont, textBrush, chartPanel_KEA.ClientRectangle, sf);
                }
                return;
            }

            List<KeyValuePair<string, long>> items = new List<KeyValuePair<string, long>>(popByContinent);
            items.Sort((a, b) => b.Value.CompareTo(a.Value));

            long maxVal = 0;
            for (int i = 0; i < items.Count; i++)
                if (items[i].Value > maxVal) maxVal = items[i].Value;
            if (maxVal <= 0) maxVal = 1;

            bool useMillions = maxVal >= 1000000;
            int left = 80;
            int right = 30;
            int top = 60;
            int bottom = 75;
            int plotWidth = Math.Max(100, chartPanel_KEA.ClientSize.Width - left - right);
            int plotHeight = Math.Max(100, chartPanel_KEA.ClientSize.Height - top - bottom);

            Color[] palette = new Color[]
            {
                Color.FromArgb(52, 120, 198),
                Color.FromArgb(46, 160, 120),
                Color.FromArgb(230, 150, 45),
                Color.FromArgb(205, 85, 85),
                Color.FromArgb(125, 95, 185),
                Color.FromArgb(90, 145, 160)
            };

            using (Font titleFont = new Font("Segoe UI", 13F, FontStyle.Bold))
            using (Font labelFont = new Font("Segoe UI", 8.5F, FontStyle.Regular))
            using (Font valFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (Brush darkBrush = new SolidBrush(Color.FromArgb(35, 35, 35)))
            using (Brush grayBrush = new SolidBrush(Color.FromArgb(90, 90, 90)))
            using (Pen gridPen = new Pen(Color.FromArgb(225, 225, 225), 1))
            using (Pen axisPen = new Pen(Color.FromArgb(120, 120, 120), 1.5F))
            using (StringFormat centerFmt = new StringFormat { Alignment = StringAlignment.Center })
            using (StringFormat rightFmt = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                string title = useMillions
                    ? "Суммарное население по частям света (млн чел.)"
                    : "Суммарное население по частям света (чел.)";
                g.DrawString(title, titleFont, darkBrush, new RectangleF(0, 14, chartPanel_KEA.ClientSize.Width, 32), centerFmt);

                int steps = 4;
                for (int s = 0; s <= steps; s++)
                {
                    int y = top + plotHeight - (int)((long)plotHeight * s / steps);
                    g.DrawLine(gridPen, left, y, left + plotWidth, y);

                    double tickVal = (double)maxVal * s / steps;
                    string tickText = useMillions
                        ? (tickVal / 1000000.0).ToString("0.#", ruCulture)
                        : tickVal.ToString("N0", ruCulture);
                    g.DrawString(tickText, labelFont, grayBrush, new RectangleF(4, y - 10, left - 10, 20), rightFmt);
                }

                g.DrawLine(axisPen, left, top, left, top + plotHeight);
                g.DrawLine(axisPen, left, top + plotHeight, left + plotWidth, top + plotHeight);

                float slotWidth = (float)plotWidth / items.Count;
                float barWidth = Math.Max(16F, Math.Min(95F, slotWidth * 0.6F));

                for (int i = 0; i < items.Count; i++)
                {
                    float barHeight = (float)((double)items[i].Value / maxVal * plotHeight);
                    float x = left + i * slotWidth + (slotWidth - barWidth) / 2F;
                    float y = top + plotHeight - barHeight;

                    using (SolidBrush barBrush = new SolidBrush(palette[i % palette.Length]))
                    {
                        g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                    }

                    string valText = useMillions
                        ? (items[i].Value / 1000000.0).ToString("0.#", ruCulture) + " млн"
                        : items[i].Value.ToString("N0", ruCulture);
                    g.DrawString(valText, valFont, darkBrush,
                        new RectangleF(left + i * slotWidth, y - 20, slotWidth, 18), centerFmt);

                    g.DrawString(items[i].Key, labelFont, darkBrush,
                        new RectangleF(left + i * slotWidth + 2, top + plotHeight + 6, slotWidth - 4, 52), centerFmt);
                }
            }
        }

        private void ShowHelp()
        {
            MessageBox.Show(
                "1. Нажмите «Открыть CSV», чтобы загрузить данные (UTF-8, разделитель «;»).\n" +
                "2. Для добавления, изменения или удаления используйте верхнюю панель (или двойной клик по строке).\n" +
                "3. Поиск, фильтры и сортировка применяются мгновенно и сразу обновляют статистику и диаграмму.\n" +
                "4. На вкладке «Диаграмма населения» показана сумма населения по частям света.",
                "Справка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "Справочник стран мира (Вариант 13)\n" +
                "Дисциплина: Программирование / Sprint 7\n" +
                "Выполнил: Кузьмин Егор Александрович\n" +
                "ТИУ, группа по программной инженерии\n\n" +
                "Функции: работа с CSV (UTF-8), поиск, фильтрация, сортировка, CRUD, статистика и диаграмма.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}