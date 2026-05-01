using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using TasohaDesktopApp.Core;
using TasohaDesktopApp.Models;
using TasohaDesktopApp.Services;
using TasohaDesktopApp.Utils;

namespace TasohaDesktopApp.Forms.Report
{
    public class ReportForm : Form
    {
        private readonly ReportService _reportService;
        private readonly DateTimePicker _fromDatePicker;
        private readonly DateTimePicker _toDatePicker;
        private readonly Label _doanhThuLabel;
        private readonly Label _chiPhiLabel;
        private readonly Label _loiNhuanLabel;
        private readonly Label _phanTramLoiNhuanLabel;
        private readonly Label _tongKetLabel;
        private readonly DataGridView _reportGrid;

        public ReportForm()
        {
            _reportService = new ReportService();

            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Báo cáo doanh thu";
            ClientSize = new Size(980, 700);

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
            _doanhThuLabel = CreateMetricLabel("Doanh thu: 0 VNĐ");
            _chiPhiLabel = CreateMetricLabel("Chi phí: 0 VNĐ");
            _loiNhuanLabel = CreateMetricLabel("Lợi nhuận: 0 VNĐ");
            _phanTramLoiNhuanLabel = CreateMetricLabel("Phần trăm lợi nhuận: 0%");
            _tongKetLabel = CreateMetricLabel("Tổng kết: Chưa có dữ liệu");

            _reportGrid = CreateGrid();

            var rootLayout = new TableLayoutPanel
            {
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
            };
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 180F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));

            rootLayout.Controls.Add(CreateTitleLabel("BÁO CÁO DOANH THU - CHI PHÍ - LỢI NHUẬN"), 0, 0);
            rootLayout.Controls.Add(CreateFilterPanel(), 0, 1);
            rootLayout.Controls.Add(CreateMetricsPanel(), 0, 2);
            rootLayout.Controls.Add(_reportGrid, 0, 3);
            rootLayout.Controls.Add(CreateButtonPanel(), 0, 4);

            Controls.Add(rootLayout);
            UiTheme.ApplyFormTheme(this, "Báo cáo doanh thu - chi phí - lợi nhuận");
            UiTheme.StyleMoneyLabel(_doanhThuLabel);
            UiTheme.StyleMoneyLabel(_chiPhiLabel);
            UiTheme.StyleMoneyLabel(_loiNhuanLabel);
            UiTheme.StyleMoneyLabel(_phanTramLoiNhuanLabel);
            UiTheme.StyleMoneyLabel(_tongKetLabel);

            Shown += ReportForm_Shown;
        }

        private void ReportForm_Shown(object? sender, EventArgs e)
        {
            if (Session.Role != UserRole.Admin && Session.Role != UserRole.QuanLy)
            {
                MessageBox.Show(
                    this,
                    "Bạn không có quyền xem báo cáo doanh thu.",
                    "Không có quyền",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                Close();
            }
        }

        private void ViewReportButton_Click(object? sender, EventArgs e)
        {
            if (_fromDatePicker.Value.Date > _toDatePicker.Value.Date)
            {
                MessageBox.Show(
                    this,
                    "Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var report = _reportService.GetBusinessReport(_fromDatePicker.Value.Date, _toDatePicker.Value.Date);
                BindReport(report);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    BuildDatabaseErrorMessage(ex),
                    "Lỗi xem báo cáo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RefreshButton_Click(object? sender, EventArgs e)
        {
            _fromDatePicker.Value = DateTime.Today;
            _toDatePicker.Value = DateTime.Today;
            _doanhThuLabel.Text = "Doanh thu: 0 VNĐ";
            _chiPhiLabel.Text = "Chi phí: 0 VNĐ";
            _loiNhuanLabel.Text = "Lợi nhuận: 0 VNĐ";
            _phanTramLoiNhuanLabel.Text = "Phần trăm lợi nhuận: 0%";
            _tongKetLabel.Text = "Tổng kết: Chưa có dữ liệu";
            _reportGrid.DataSource = null;
        }

        private void BindReport(BusinessReport report)
        {
            _doanhThuLabel.Text = $"Doanh thu: {FormatCurrency(report.DoanhThu)}";
            _chiPhiLabel.Text = $"Chi phí: {FormatCurrency(report.ChiPhi)}";
            _loiNhuanLabel.Text = $"Lợi nhuận: {FormatCurrency(report.LoiNhuan)}";
            _phanTramLoiNhuanLabel.Text = $"Phần trăm lợi nhuận: {report.PhanTramLoiNhuan:N2}%";
            _tongKetLabel.Text = $"Tổng kết: {report.TongKet}";

            var dataTable = new DataTable();
            dataTable.Columns.Add("ChiTieu");
            dataTable.Columns.Add("GiaTri");

            dataTable.Rows.Add("Doanh thu", FormatCurrency(report.DoanhThu));
            dataTable.Rows.Add("Chi phí", FormatCurrency(report.ChiPhi));
            dataTable.Rows.Add("Lợi nhuận", FormatCurrency(report.LoiNhuan));
            dataTable.Rows.Add("Phần trăm lợi nhuận", $"{report.PhanTramLoiNhuan:N2}%");
            dataTable.Rows.Add("Tổng kết", report.TongKet);

            _reportGrid.DataSource = dataTable;
        }

        private static Label CreateTitleLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point),
                Text = text,
                TextAlign = ContentAlignment.MiddleCenter,
            };
        }

        private Control CreateFilterPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 5,
                Dock = DockStyle.Fill,
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            panel.Controls.Add(CreateFieldLabel("Từ ngày"), 0, 0);
            panel.Controls.Add(_fromDatePicker, 1, 0);
            panel.Controls.Add(CreateFieldLabel("Đến ngày"), 2, 0);
            panel.Controls.Add(_toDatePicker, 3, 0);

            var reportButton = new Button
            {
                AutoSize = true,
                Text = "Xem báo cáo",
                Width = 140,
                Anchor = AnchorStyles.Right,
            };
            reportButton.Click += ViewReportButton_Click;
            panel.Controls.Add(reportButton, 4, 0);

            return panel;
        }

        private Control CreateMetricsPanel()
        {
            var panel = new TableLayoutPanel
            {
                ColumnCount = 2,
                Dock = DockStyle.Fill,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Single,
            };
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            panel.Controls.Add(_doanhThuLabel, 0, 0);
            panel.Controls.Add(_chiPhiLabel, 1, 0);
            panel.Controls.Add(_loiNhuanLabel, 0, 1);
            panel.Controls.Add(_phanTramLoiNhuanLabel, 1, 1);
            panel.Controls.Add(_tongKetLabel, 0, 2);
            panel.SetColumnSpan(_tongKetLabel, 2);

            return panel;
        }

        private static DataGridView CreateGrid()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                RowHeadersVisible = false,
            };

            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ChiTieu",
                HeaderText = "ChiTieu",
                Name = "ChiTieu",
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GiaTri",
                HeaderText = "GiaTri",
                Name = "GiaTri",
            });

            return grid;
        }

        private Control CreateButtonPanel()
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
            };

            var closeButton = new Button
            {
                AutoSize = true,
                Text = "Đóng",
                Width = 120,
            };
            closeButton.Click += (_, _) => Close();

            var refreshButton = new Button
            {
                AutoSize = true,
                Text = "Làm mới",
                Width = 120,
            };
            refreshButton.Click += RefreshButton_Click;

            panel.Controls.Add(closeButton);
            panel.Controls.Add(refreshButton);
            return panel;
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

        private static Label CreateMetricLabel(string text)
        {
            return new Label
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point),
                Padding = new Padding(12),
                Text = text,
                TextAlign = ContentAlignment.MiddleLeft,
            };
        }

        private static string FormatCurrency(decimal value)
        {
            return $"{value.ToString("N0", CultureInfo.InvariantCulture)} VNĐ";
        }

        private static string BuildDatabaseErrorMessage(Exception ex)
        {
            if (ex is SqlException sqlException)
            {
                if (sqlException.Number == 229)
                {
                    return "Tài khoản hiện tại không có quyền xem báo cáo." + Environment.NewLine + Environment.NewLine + $"Chi tiết: {sqlException.Message}";
                }

                return sqlException.Message;
            }

            return ex.Message;
        }
    }
}
