using System.Globalization;
using System.Text.RegularExpressions;

namespace QuanLyKhoHang.GUI.Forms;

internal static class ProductMoney
{
    internal static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("vi-VN");

    internal static bool TryParse(string text, out decimal value)
    {
        text = text.Trim();
        // Không chấp nhận nhóm hàng nghìn sai như 12.34 rồi âm thầm đổi thành 1234.
        if (!Regex.IsMatch(text, @"^[+-]?(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$",
                RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(200)))
        {
            value = 0;
            return false;
        }

        return decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint
            | NumberStyles.AllowThousands, Culture, out value);
    }
}
