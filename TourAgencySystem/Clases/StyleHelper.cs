using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TourAgencySystem
{
    public static class StyleHelper
    {
        public static void ApplyFormStyle(Form form, UserRole role)
        {
            form.BackColor = Color.White;
            form.Font = new Font("Segoe UI", 9);

            // Градиентный фон для формы
            form.Paint += (sender, e) =>
            {
                using (var brush = GetFormGradient(form.ClientRectangle, role))
                {
                    e.Graphics.FillRectangle(brush, form.ClientRectangle);
                }
            };
        }

        public static LinearGradientBrush GetFormGradient(Rectangle rect, UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return AppColors.AdminGradient(rect);
                case UserRole.Worker:
                    return AppColors.WorkerGradient(rect);
                case UserRole.Client:
                    return AppColors.ClientGradient(rect);
                default:
                    return new LinearGradientBrush(rect, Color.White, Color.LightGray, 45f);
            }
        }

        public static void ApplyButtonStyle(Button button, Color color)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Cursor = Cursors.Hand;

            // Эффекты при наведении
            button.MouseEnter += (s, e) =>
                button.BackColor = Color.FromArgb(
                    System.Math.Max(color.R - 20, 0),
                    System.Math.Max(color.G - 20, 0),
                    System.Math.Max(color.B - 20, 0));

            button.MouseLeave += (s, e) =>
                button.BackColor = color;
        }

        public static void ApplyDataGridViewStyle(DataGridView dgv)
        {
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = AppColors.PrimaryColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }
}