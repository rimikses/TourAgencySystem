using System;
using System.Collections.Generic; // Добавляем using
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public static class ExportHelper
    {
        public static void ExportToCsv(DataGridView dataGridView, string fileName)
        {
            try
            {
                using (var writer = new StreamWriter(fileName, false, Encoding.UTF8))
                {
                    // Заголовки
                    var headers = new List<string>();
                    foreach (DataGridViewColumn column in dataGridView.Columns)
                    {
                        if (column.Visible)
                        {
                            headers.Add(column.HeaderText);
                        }
                    }
                    writer.WriteLine(string.Join(";", headers));

                    // Данные
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            var values = new List<string>();
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (cell.OwningColumn.Visible)
                                {
                                    values.Add(cell.Value?.ToString() ?? "");
                                }
                            }
                            writer.WriteLine(string.Join(";", values));
                        }
                    }
                }

                MessageBox.Show($"Данные успешно экспортированы в {fileName}", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}