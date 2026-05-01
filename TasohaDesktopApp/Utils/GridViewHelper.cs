using System.Windows.Forms;

namespace TasohaDesktopApp.Utils
{
    public static class GridViewHelper
    {
        public static void ApplyDefaultStyle(DataGridView grid)
        {
            UiTheme.StyleDataGridView(grid);
        }

        public static void FormatMoneyColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].DefaultCellStyle.Format = "N0";
            }
        }

        public static void FormatDateColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        public static void FormatNumberColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].DefaultCellStyle.Format = "N0";
            }
        }
    }
}
