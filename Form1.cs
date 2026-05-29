using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab15_Variant12
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnCalc1_Click(object sender, EventArgs e)
        {
            try
            {
                double x = Convert.ToDouble(txtX1.Text);
                double denom = x * x - 8 * x + 12;

                if (Math.Abs(denom) < 1e-10)
                {
                    ShowResult(lblResult1, "Помилка: знаменник = 0! (x²-8x+12=0)", false);
                    return;
                }

                double result = (x * x - 7 * x + 10) / denom;
                ShowResult(lblResult1, $"Результат: {result:F6}", true);
            }
            catch
            {
                ShowResult(lblResult1, "Введіть коректне число!", false);
                txtX1.Focus();
            }
        }

        private void txtX1_KeyPress(object sender, KeyPressEventArgs e)
            => FilterDecimal(e, txtX1);

       
        private void btnCalc2_Click(object sender, EventArgs e)
        {
            try
            {
                double a = Convert.ToDouble(txtA.Text);
                double b = Convert.ToDouble(txtB.Text);
                double c = Convert.ToDouble(txtC.Text);

                if (Math.Abs(a) < 1e-10)
                {
                    ShowResult(lblResult2, "Коефіцієнт a не може дорівнювати 0!", false);
                    return;
                }

                double D = b * b - 4 * a * c;
                string res;

                if (D > 1e-10)
                {
                    double x1 = (-b + Math.Sqrt(D)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(D)) / (2 * a);
                    res = $"D = {D:F4}  (два корені)\nx₁ = {x1:F6}\nx₂ = {x2:F6}";
                    ShowResult(lblResult2, res, true);
                }
                else if (Math.Abs(D) <= 1e-10)
                {
                    double x1 = -b / (2 * a);
                    res = $"D = 0  (один корінь)\nx = {x1:F6}";
                    ShowResult(lblResult2, res, true);
                }
                else
                {
                    res = $"D = {D:F4}  (дійсних коренів немає)";
                    ShowResult(lblResult2, res, false);
                }
            }
            catch
            {
                ShowResult(lblResult2, "Введіть коректні коефіцієнти!", false);
            }
        }

        private void txtCoeff_KeyPress(object sender, KeyPressEventArgs e)
            => FilterDecimal(e, (TextBox)sender);

    
        private void btnCalc3_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(txtN3.Text);

                if (n < 1000 || n > 9999)
                {
                    ShowResult(lblResult3, "Введіть чотиризначне число (1000–9999)!", false);
                    return;
                }

                int d1 = n / 1000;
                int d2 = (n / 100) % 10;
                int d3 = (n / 10) % 10;
                int d4 = n % 10;

                bool ok = d1 != d2 && d1 != d3 && d1 != d4
                       && d2 != d3 && d2 != d4
                       && d3 != d4;

                string res = $"Цифри числа {n}:  {d1},  {d2},  {d3},  {d4}\n" +
                             $"Всі різні: {(ok ? "true  ✓" : "false  ✗")}";
                ShowResult(lblResult3, res, ok);
            }
            catch
            {
                ShowResult(lblResult3, "Введіть ціле чотиризначне число!", false);
                txtN3.Focus();
            }
        }

        private void txtN3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
            if (char.IsDigit(e.KeyChar) && txtN3.Text.Length >= 4)
                e.Handled = true;
        }

      
        private void btnCalc4_Click(object sender, EventArgs e)
        {
            try
            {
                double val = Convert.ToDouble(txtAngle.Text);
                string res;

                if (rbRadToDeg.Checked)
                {
                    double deg = val * 180.0 / Math.PI;
                    res = $"{val:F6} рад   →   {deg:F6}°";
                }
                else
                {
                    double rad = val * Math.PI / 180.0;
                    res = $"{val:F6}°   →   {rad:F8} рад";
                }

                ShowResult(lblResult4, res, true);
            }
            catch
            {
                ShowResult(lblResult4, "Введіть коректне число!", false);
                txtAngle.Focus();
            }
        }

        private void txtAngle_KeyPress(object sender, KeyPressEventArgs e)
            => FilterDecimal(e, txtAngle);

     
        private void btnCalc5_Click(object sender, EventArgs e)
        {
            try
            {
                int n = Convert.ToInt32(txtN5.Text);
                int t = Convert.ToInt32(txtT5.Text);

                if (n < 2)
                {
                    ShowResult(lblResult5, "n має бути не менше 2!", false);
                    return;
                }

                var found = new List<int>();

                for (int i = 1; i < n; i++)
                {
                    int s = 0, tmp = i;
                    while (tmp > 0) { s += tmp % 10; tmp /= 10; }
                    if (s * s == t) found.Add(i);
                }

                string res = found.Count == 0
                    ? $"Чисел < {n} із (Σцифр)² = {t} не знайдено"
                    : $"Знайдено {found.Count} чисел:\n" + string.Join(",  ", found);

                ShowResult(lblResult5, res, found.Count > 0);
            }
            catch
            {
                ShowResult(lblResult5, "Введіть коректні цілі числа!", false);
            }
        }

        private void txtN5_KeyPress(object sender, KeyPressEventArgs e) => FilterInt(e);
        private void txtT5_KeyPress(object sender, KeyPressEventArgs e) => FilterInt(e);

        
        private void btnCalc6_Click(object sender, EventArgs e)
        {
            try
            {
                string raw = txtArray.Text.Trim();
                if (raw == "")
                {
                    ShowResult(lblResult6, "Введіть масив!", false);
                    return;
                }

                string[] parts = raw.Split(
                    new char[] { ' ', ',', ';' },
                    StringSplitOptions.RemoveEmptyEntries);

                var original   = new List<int>();
                var compressed = new List<int>();

                foreach (string s in parts)
                {
                    int v = Convert.ToInt32(s.Trim());
                    original.Add(v);
                    if (v != 0) compressed.Add(v);
                }

                int removed = original.Count - compressed.Count;

                string res =
                    $"Вихідний масив [{original.Count} ел.]:\n" +
                    string.Join("  ", original) + "\n\n" +
                    $"Після стиснення [{compressed.Count} ел., видалено {removed} нулів]:\n" +
                    (compressed.Count > 0 ? string.Join("  ", compressed) : "(порожній)");

                ShowResult(lblResult6, res, true);
            }
            catch
            {
                ShowResult(lblResult6, "Введіть цілі числа через пробіл або кому!", false);
            }
        }

        

        private void ShowResult(Label lbl, string text, bool success)
        {
            lbl.Text      = text;
            lbl.ForeColor = success ? Color.DarkGreen : Color.Crimson;
        }

       
        private void FilterDecimal(KeyPressEventArgs e, TextBox tb)
        {
            if (char.IsDigit(e.KeyChar)) return;

            if (e.KeyChar == '.') e.KeyChar = ',';

            if (e.KeyChar == ',')
            {
                if (tb.Text.Contains(",")) e.Handled = true;
                return;
            }

            if (e.KeyChar == '-')
            {
                if (tb.SelectionStart != 0 || tb.Text.Contains("-"))
                    e.Handled = true;
                return;
            }

            if (char.IsControl(e.KeyChar)) return;

            e.Handled = true;
        }

        private void FilterInt(KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }
    }
}
