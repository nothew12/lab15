using System.Drawing;
using System.Windows.Forms;

namespace Lab15_Variant12
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl      = new TabControl();
            tabControl.Dock = DockStyle.Fill;
            tabControl.Font = new Font("Tahoma", 9.5f);

            tab1 = new TabPage("1. Вираз");
            tab2 = new TabPage("2. ax²+bx+c=0");
            tab3 = new TabPage("3. Цифри різні?");
            tab4 = new TabPage("4. Рад ↔ Град");
            tab5 = new TabPage("5. (Σцифр)²=t");
            tab6 = new TabPage("6. Масив без нулів");
            tabControl.TabPages.AddRange(new TabPage[] { tab1, tab2, tab3, tab4, tab5, tab6 });

            
            var hdr1 = MakeHeader("Завдання 1 — Обчислити вираз:");
            hdr1.Location = new Point(16, 12);

            var frm1 = new Label
            {
                Text      = "( x² – 7x + 10 )  /  ( x² – 8x + 12 )",
                Location  = new Point(16, 46),
                Size      = new Size(580, 24),
                Font      = new Font("Consolas", 10.5f, FontStyle.Italic),
                ForeColor = Color.FromArgb(90, 90, 90)
            };

            var lbl1x = new Label { Text = "Введіть x:", Location = new Point(16, 86), Size = new Size(90, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtX1 = new TextBox { Location = new Point(110, 85), Size = new Size(160, 24), Font = new Font("Tahoma", 10f) };
            txtX1.KeyPress += txtX1_KeyPress;

            btnCalc1 = MakeButton("Обчислити ▶");
            btnCalc1.Location = new Point(16, 126);
            btnCalc1.Click   += btnCalc1_Click;

            lblResult1 = MakeResultLabel();
            lblResult1.Location = new Point(16, 176);
            lblResult1.Size     = new Size(580, 32);

            tab1.Controls.AddRange(new Control[] { hdr1, frm1, lbl1x, txtX1, btnCalc1, lblResult1 });

            
            var hdr2 = MakeHeader("Завдання 2 — Корені рівняння  ax² + bx + c = 0:");
            hdr2.Location = new Point(16, 12);

            var lbl2a = new Label { Text = "Коефіцієнт  a =", Location = new Point(16, 54),  Size = new Size(130, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtA = new TextBox    { Location = new Point(152, 53),  Size = new Size(160, 24), Font = new Font("Tahoma", 10f) };
            txtA.KeyPress += txtCoeff_KeyPress;

            var lbl2b = new Label { Text = "Коефіцієнт  b =", Location = new Point(16, 88), Size = new Size(130, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtB = new TextBox    { Location = new Point(152, 87), Size = new Size(160, 24), Font = new Font("Tahoma", 10f) };
            txtB.KeyPress += txtCoeff_KeyPress;

            var lbl2c = new Label { Text = "Коефіцієнт  c =", Location = new Point(16, 122), Size = new Size(130, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtC = new TextBox    { Location = new Point(152, 121), Size = new Size(160, 24), Font = new Font("Tahoma", 10f) };
            txtC.KeyPress += txtCoeff_KeyPress;

            btnCalc2 = MakeButton("Знайти корені ▶");
            btnCalc2.Location = new Point(16, 162);
            btnCalc2.Click   += btnCalc2_Click;

            lblResult2 = MakeResultLabel();
            lblResult2.Location = new Point(16, 210);
            lblResult2.Size     = new Size(580, 80);

            tab2.Controls.AddRange(new Control[] { hdr2, lbl2a, txtA, lbl2b, txtB, lbl2c, txtC, btnCalc2, lblResult2 });

            
            var hdr3 = MakeHeader("Завдання 3 — Чи всі цифри чотиризначного числа N різні?");
            hdr3.Location = new Point(16, 12);

            var lbl3n = new Label { Text = "Число N:", Location = new Point(16, 56), Size = new Size(80, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtN3 = new TextBox   { Location = new Point(100, 55), Size = new Size(120, 24), Font = new Font("Tahoma", 10f), MaxLength = 4 };
            txtN3.KeyPress += txtN3_KeyPress;

            btnCalc3 = MakeButton("Перевірити ▶");
            btnCalc3.Location = new Point(16, 96);
            btnCalc3.Click   += btnCalc3_Click;

            lblResult3 = MakeResultLabel();
            lblResult3.Location = new Point(16, 146);
            lblResult3.Size     = new Size(580, 56);

            tab3.Controls.AddRange(new Control[] { hdr3, lbl3n, txtN3, btnCalc3, lblResult3 });

           
            var hdr4 = MakeHeader("Завдання 4 — Перетворення кута");
            hdr4.Location = new Point(16, 12);

            var grpRad = new GroupBox
            {
                Text     = "Напрямок перетворення",
                Location = new Point(16, 46),
                Size     = new Size(400, 52),
                Font     = new Font("Tahoma", 9f)
            };
            rbRadToDeg = new RadioButton { Text = "Радіани  →  Градуси", Checked = true, Location = new Point(12, 22), Size = new Size(170, 22) };
            rbDegToRad = new RadioButton { Text = "Градуси  →  Радіани", Location = new Point(200, 22), Size = new Size(170, 22) };
            grpRad.Controls.AddRange(new Control[] { rbRadToDeg, rbDegToRad });

            var lbl4a = new Label { Text = "Значення:", Location = new Point(16, 114), Size = new Size(90, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtAngle = new TextBox { Location = new Point(110, 113), Size = new Size(160, 24), Font = new Font("Tahoma", 10f) };
            txtAngle.KeyPress += txtAngle_KeyPress;

            btnCalc4 = MakeButton("Перетворити ▶");
            btnCalc4.Location = new Point(16, 154);
            btnCalc4.Click   += btnCalc4_Click;

            lblResult4 = MakeResultLabel();
            lblResult4.Location = new Point(16, 204);
            lblResult4.Size     = new Size(580, 32);
            lblResult4.Font     = new Font("Tahoma", 11f, FontStyle.Bold);

            tab4.Controls.AddRange(new Control[] { hdr4, grpRad, lbl4a, txtAngle, btnCalc4, lblResult4 });

            var hdr5 = MakeHeader("Завдання 5 — Числа < n,  де (сума цифр)² = t");
            hdr5.Location = new Point(16, 12);

            var lbl5n = new Label { Text = "n =", Location = new Point(16, 56),  Size = new Size(35, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtN5 = new TextBox   { Location = new Point(52, 55),  Size = new Size(120, 24), Font = new Font("Tahoma", 10f) };
            txtN5.KeyPress += txtN5_KeyPress;

            var lbl5t = new Label { Text = "t =", Location = new Point(196, 56), Size = new Size(35, 24), Font = new Font("Tahoma", 9.5f), TextAlign = ContentAlignment.MiddleLeft };
            txtT5 = new TextBox   { Location = new Point(232, 55), Size = new Size(120, 24), Font = new Font("Tahoma", 10f) };
            txtT5.KeyPress += txtT5_KeyPress;

            btnCalc5 = MakeButton("Знайти ▶");
            btnCalc5.Location = new Point(16, 96);
            btnCalc5.Click   += btnCalc5_Click;

            lblResult5 = MakeResultLabel();
            lblResult5.Location = new Point(16, 146);
            lblResult5.Size     = new Size(580, 260);
            lblResult5.Font     = new Font("Consolas", 9.5f);

            tab5.Controls.AddRange(new Control[] { hdr5, lbl5n, txtN5, lbl5t, txtT5, btnCalc5, lblResult5 });

            var hdr6 = MakeHeader("Завдання 6 — Стиснути масив (видалити нулі)");
            hdr6.Location = new Point(16, 12);

            var lbl6a = new Label { Text = "Масив (числа через пробіл або кому):", Location = new Point(16, 50), Size = new Size(400, 24), Font = new Font("Tahoma", 9.5f) };
            txtArray = new TextBox { Location = new Point(16, 78), Size = new Size(580, 24), Font = new Font("Tahoma", 10f) };

            btnCalc6 = MakeButton("Стиснути ▶");
            btnCalc6.Location = new Point(16, 118);
            btnCalc6.Click   += btnCalc6_Click;

            lblResult6 = MakeResultLabel();
            lblResult6.Location = new Point(16, 168);
            lblResult6.Size     = new Size(580, 250);
            lblResult6.Font     = new Font("Consolas", 9.5f);

            tab6.Controls.AddRange(new Control[] { hdr6, lbl6a, txtArray, btnCalc6, lblResult6 });

            
            this.Text            = "Лабораторна робота №15 — Варіант 12";
            this.ClientSize      = new Size(650, 480);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Font            = new Font("Tahoma", 9f);
            this.BackColor       = Color.WhiteSmoke;
            this.Controls.Add(tabControl);
        }

        
        private Label MakeHeader(string text) => new Label
        {
            Text      = text,
            Size      = new Size(600, 28),
            Font      = new Font("Tahoma", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(30, 80, 160)
        };

        private Button MakeButton(string text) => new Button
        {
            Text      = text,
            Size      = new Size(155, 34),
            Font      = new Font("Tahoma", 9.5f, FontStyle.Bold),
            BackColor = Color.FromArgb(30, 80, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        private Label MakeResultLabel() => new Label
        {
            Text      = "",
            Font      = new Font("Tahoma", 10f),
            ForeColor = Color.DarkGreen,
            AutoSize  = false
        };

        
        private TabControl tabControl;
        private TabPage tab1, tab2, tab3, tab4, tab5, tab6;

        private TextBox txtX1;
        private Button  btnCalc1;
        private Label   lblResult1;

        private TextBox txtA, txtB, txtC;
        private Button  btnCalc2;
        private Label   lblResult2;

        private TextBox txtN3;
        private Button  btnCalc3;
        private Label   lblResult3;

        private TextBox      txtAngle;
        private RadioButton  rbRadToDeg, rbDegToRad;
        private Button       btnCalc4;
        private Label        lblResult4;

        private TextBox txtN5, txtT5;
        private Button  btnCalc5;
        private Label   lblResult5;

        private TextBox txtArray;
        private Button  btnCalc6;
        private Label   lblResult6;
    }
}
