using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Material
{
    public class MaterialForm : Form
    {
        private readonly MaterialService _materialService;
        private readonly TextBox _maNLTextBox;
        private readonly TextBox _tenNLTextBox;
        private readonly TextBox _donGiaTextBox;
        private readonly ComboBox _dvtComboBox;
        private readonly TextBox _keywordTextBox;
        private readonly DateTimePicker _fromDatePicker;
        private readonly DateTimePicker _toDatePicker;
        private readonly DataGridView _materialGrid;
        private readonly Button _loadButton;
        private readonly Button _searchButton;
        private readonly Button _addButton;
        private readonly Button _updatePriceButton;
        private readonly Button _historyButton;
        private readonly Button _mostImportedButton;

        public MaterialForm()
        {
            _materialService = new MaterialService();
            var workingArea = Screen.PrimaryScreen?.WorkingArea ?? new Rectangle(0, 0, 1600, 900);
            var formWidth = Math.Min(workingArea.Width - 80, Math.Max(1260, (int)(workingArea.Width * 0.78)));
            var formHeight = Math.Min(workingArea.Height - 80, Math.Max(920, (int)(workingArea.Height * 0.82)));

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quan ly nguyen lieu";
            ClientSize = new Size(formWidth, formHeight);
            MinimumSize = new Size(1260, 920);

            _maNLTextBox = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
            };
            _tenNLTextBox = new TextBox { Dock = DockStyle.Fill };
            _donGiaTextBox = new TextBox { Dock = DockStyle.Fill };
            _dvtComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
            };
            _dvtComboBox.Items.AddRange(new object[] { "Chai", "Hop", "Goi", "Lon", "Qua", "Kg", "Gram", "Lit" });
            _keywordTextBox = new TextBox { Dock = DockStyle.Fill };
            _fromDatePicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };
            _toDatePicker = new DateTimePicker
            {
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today,
            };

            _materialGrid = CreateGrid();
            _materialGrid.SelectionChanged += MaterialGrid_SelectionChanged;

            _loadButton = CreateButton("Tai du lieu", LoadButton_Click);
            _searchButton = CreateButton("Tim kiem", SearchButton_Click);
            _addButton = CreateButton("Them nguyen lieu", AddButton_Click, 150);
            _updatePriceButton = CreateButton("Cap nhat gia", UpdatePriceButton_Click, 140);
            _historyButton = CreateButton("Lich su nhap", HistoryButton_Click, 140);
            _mostImportedButton = CreateButton("Nhap nhieu nhat", MostImportedButton_Click, 150);

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 260F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 80F));

            rootLayout.Controls.Add(CreateTitleLabel("QUAN LY NGUYEN LIEU"), 0, 0);
            rootLayout.Controls.Add(CreateInputPanel(), 0, 1);
            rootLayout.Controls.Add(_materialGrid, 0, 2);
            rootLayout.Controls.Add(CreateBottomPanel(), 0, 3);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Quản lý nguyên liệu");

            Load += MaterialForm_Load;
            Shown += MaterialForm_Shown;
        }

        private void MaterialForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền sử dụng chức năng quản lý nguyên liệu.",
                    "Khong co quyen",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }
        }

        private void MaterialForm_Load(object? sender, EventArgs e)
        {
            if (Session.Role == UserRole.NVBanHang)
            {
                return;
            }

            ConfigureRolePermissions();

            try
            {
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi tai du lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadButton_Click(object? sender, EventArgs e)
        {
            try
            {
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi tai du lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchButton_Click(object? sender, EventArgs e)
        {
            try
            {
                _materialGrid.DataSource = _materialService.SearchMaterials(_keywordTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi tim kiem nguyen lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_tenNLTextBox.Text))
                {
                    MessageBox.Show(this, "Vui long nhap ten nguyen lieu.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _tenNLTextBox.Focus();
                    return;
                }

                if (!TryReadPrice(out var donGia))
                {
                    return;
                }

                if (_dvtComboBox.SelectedItem == null || string.IsNullOrWhiteSpace(_dvtComboBox.Text))
                {
                    MessageBox.Show(this, "Vui long chon don vi tinh.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _dvtComboBox.Focus();
                    return;
                }

                var maNL = _materialService.AddMaterial(_tenNLTextBox.Text, donGia, _dvtComboBox.Text);
                MessageBox.Show(this, $"Them nguyen lieu thanh cong. Ma nguyen lieu: {maNL}", "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMaterials();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi them nguyen lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePriceButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_maNLTextBox.Text))
                {
                    MessageBox.Show(this, "Vui long chon nguyen lieu can cap nhat.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryReadPrice(out var giaMoi))
                {
                    return;
                }

                _materialService.UpdateMaterialPrice(_maNLTextBox.Text, giaMoi);
                MessageBox.Show(this, "Cap nhat gia nguyen lieu thanh cong.", "Thanh cong", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi cap nhat gia", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HistoryButton_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_fromDatePicker.Value.Date > _toDatePicker.Value.Date)
                {
                    MessageBox.Show(this, "Tu ngay khong duoc lon hon Den ngay.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var maNL = string.IsNullOrWhiteSpace(_maNLTextBox.Text) ? string.Empty : _maNLTextBox.Text.Trim();
                _materialGrid.DataSource = _materialService.GetMaterialImportHistory(maNL, _fromDatePicker.Value.Date, _toDatePicker.Value.Date);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi tai lich su nhap", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostImportedButton_Click(object? sender, EventArgs e)
        {
            try
            {
                _materialGrid.DataSource = _materialService.GetMostImportedMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi tai thong ke nguyen lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            try
            {
                ClearInputs();
                LoadMaterials();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, BuildDatabaseErrorMessage(ex), "Loi lam moi du lieu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MaterialGrid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_materialGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
            {
                return;
            }

            var row = rowView.Row;
            _maNLTextBox.Text = GetRowText(row, "MaNL");
            _tenNLTextBox.Text = GetRowText(row, "TenNL");

            if (row.Table.Columns.Contains("DonGia") && row["DonGia"] != DBNull.Value)
            {
                _donGiaTextBox.Text = Convert.ToDecimal(row["DonGia"]).ToString("N2", CultureInfo.InvariantCulture);
            }
            else
            {
                _donGiaTextBox.Clear();
            }

            var dvt = GetRowText(row, "DVT");
            if (!string.IsNullOrWhiteSpace(dvt))
            {
                _dvtComboBox.SelectedItem = dvt;
            }
        }

        private void ConfigureRolePermissions()
        {
            var canEdit = Session.Role == UserRole.Admin || Session.Role == UserRole.QuanLy;
            _addButton.Visible = canEdit;
            _updatePriceButton.Visible = canEdit;

            if (Session.Role == UserRole.NVNhapHang)
            {
                _tenNLTextBox.ReadOnly = true;
                _donGiaTextBox.ReadOnly = true;
                _dvtComboBox.Enabled = false;
            }
        }

        private void LoadMaterials()
        {
            _materialGrid.DataSource = _materialService.GetAllMaterials();
        }

        private bool TryReadPrice(out decimal donGia)
        {
            if (!decimal.TryParse(_donGiaTextBox.Text.Trim(), out donGia) || donGia <= 0)
            {
                MessageBox.Show(this, "Don gia phai la so lon hon 0.", "Thong bao", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _donGiaTextBox.Focus();
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            _maNLTextBox.Clear();
            _tenNLTextBox.Clear();
            _donGiaTextBox.Clear();
            _keywordTextBox.Clear();
            _dvtComboBox.SelectedIndex = -1;
            _fromDatePicker.Value = DateTime.Today;
            _toDatePicker.Value = DateTime.Today;
        }

        private Control CreateInputPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 4,
                Dock = DockStyle.Fill,
                Padding = new Padding(8, 12, 8, 8),
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            panel.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            panel.Controls.Add(CreateFieldLabel("Ma NL"), 0, 0);
            panel.Controls.Add(_maNLTextBox, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Ten NL"), 2, 0);
            panel.Controls.Add(_tenNLTextBox, 3, 0);

            panel.Controls.Add(CreateFieldLabel("Don gia"), 0, 1);
            panel.Controls.Add(_donGiaTextBox, 1, 1);
            panel.Controls.Add(CreateFieldLabel("DVT"), 2, 1);
            panel.Controls.Add(_dvtComboBox, 3, 1);

            panel.Controls.Add(CreateFieldLabel("Tu khoa"), 0, 2);
            panel.Controls.Add(_keywordTextBox, 1, 2);
            panel.Controls.Add(_searchButton, 3, 2);

            panel.Controls.Add(CreateFieldLabel("Tu ngay"), 0, 3);
            panel.Controls.Add(_fromDatePicker, 1, 3);
            panel.Controls.Add(CreateFieldLabel("Den ngay"), 2, 3);
            panel.Controls.Add(_toDatePicker, 3, 3);

            return panel;
        }

        private Control CreateBottomPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 12, 0, 0),
            };

            var closeButton = CreateButton("Dong", (_, _) => Close());
            var refreshButton = CreateButton("Lam moi", RefreshButton_Click);

            panel.Controls.Add(closeButton);
            panel.Controls.Add(refreshButton);
            panel.Controls.Add(_mostImportedButton);
            panel.Controls.Add(_historyButton);
            panel.Controls.Add(_updatePriceButton);
            panel.Controls.Add(_addButton);
            panel.Controls.Add(_loadButton);

            return panel;
        }

        private static DataGridView CreateGrid()
        {
            return new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                MultiSelect = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            };
        }

        private static Label CreateTitleLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
            };
        }

        private static Label CreateFieldLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Anchor = AnchorStyles.Left,
                Margin = new Padding(0, 8, 8, 8),
            };
        }

        private static Button CreateButton(string text, EventHandler onClick, int width = 130)
        {
            var button = new Button
            {
                AutoSize = true,
                Text = text,
                Width = width,
            };
            button.Click += onClick;
            return button;
        }

        private static string GetRowText(DataRow row, string columnName)
        {
            return row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value
                ? row[columnName].ToString()!.Trim()
                : string.Empty;
        }

        private static string BuildDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlException)
            {
                if (sqlException.Number is 53 or 26 or -1 or 2 or 4060)
                {
                    return "Khong the ket noi den SQL Server." + Environment.NewLine + Environment.NewLine + $"Chi tiet: {sqlException.Message}";
                }

                if (sqlException.Number == 229)
                {
                    return "Tai khoan hien tai khong co quyen thuc hien thao tac nay." + Environment.NewLine + Environment.NewLine + $"Chi tiet: {sqlException.Message}";
                }

                return sqlException.Message;
            }

            return ex.Message;
        }
    }
}
