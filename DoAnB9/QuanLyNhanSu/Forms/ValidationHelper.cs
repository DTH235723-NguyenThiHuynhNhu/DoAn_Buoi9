using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu.Forms
{
    internal static class ValidationHelper
    {
        public static bool IsValidPhone(string? phone)
        {
            if (string.IsNullOrWhiteSpace(phone)) return true;
            string value = phone.Trim();
            return (value.Length == 10 || value.Length == 11) && value.All(char.IsDigit);
        }

        public static bool IsValidCccd(string? cccd)
        {
            if (string.IsNullOrWhiteSpace(cccd)) return true;
            string value = cccd.Trim();
            return value.Length == 12 && value.All(char.IsDigit);
        }

        public static DateTime FirstDayOfMonth(DateTime value)
        {
            return new DateTime(value.Year, value.Month, 1);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
