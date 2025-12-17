using System.Drawing;
using System.Drawing.Drawing2D;

namespace TourAgencySystem
{
    public static class AppColors
    {
        // Основные цвета
        public static Color PrimaryColor = Color.FromArgb(41, 128, 185);      // Синий
        public static Color SecondaryColor = Color.FromArgb(142, 68, 173);    // Фиолетовый
        public static Color SuccessColor = Color.FromArgb(39, 174, 96);       // Зеленый
        public static Color WarningColor = Color.FromArgb(241, 196, 15);      // Желтый
        public static Color DangerColor = Color.FromArgb(231, 76, 60);        // Красный
        public static Color LightColor = Color.FromArgb(236, 240, 241);       // Светлый
        public static Color DarkColor = Color.FromArgb(52, 73, 94);           // Темный

        // Градиенты для фона
        public static Color GradientStart = Color.FromArgb(52, 152, 219);     // Светло-синий
        public static Color GradientEnd = Color.FromArgb(155, 89, 182);       // Светло-фиолетовый

        // Градиенты для разных ролей
        public static LinearGradientBrush AdminGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect,
                Color.FromArgb(41, 128, 185),     // Синий
                Color.FromArgb(142, 68, 173),     // Фиолетовый
                45f);
        }

        public static LinearGradientBrush WorkerGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect,
                Color.FromArgb(72, 201, 176),     // Бирюзовый
                Color.FromArgb(41, 128, 185),     // Синий
                45f);
        }

        public static LinearGradientBrush ClientGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect,
                Color.FromArgb(155, 89, 182),     // Фиолетовый
                Color.FromArgb(142, 68, 173),     // Темно-фиолетовый
                45f);
        }

        // Градиент для форм входа
        public static LinearGradientBrush LoginGradient(Rectangle rect)
        {
            return new LinearGradientBrush(rect,
                GradientStart,
                GradientEnd,
                90f);
        }
    }
}