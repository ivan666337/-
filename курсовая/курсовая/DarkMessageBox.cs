using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace FamilyBudgetApp // Заміни на назву свого namespace, якщо вона інша
{
    public static class DarkMessageBox
    {
        // Налаштування єдиної чорно-зеленої палітри додатка
        private static readonly Color ColorBgDark = Color.FromArgb(10, 10, 10);
        private static readonly Color ColorNeonGreen = Color.FromArgb(57, 255, 20);
        private static readonly Color ColorSelectedRow = Color.FromArgb(25, 45, 25);

        /// <summary>
        /// Вікно підтвердження (Аналог MessageBoxButtons.YesNo) з кнопками "Так" та "Ні"
        /// </summary>
        public static DialogResult ShowConfirm(string text, string caption)
        {
            using (Form form = CreateBaseForm(caption, new Size(360, 180)))
            {
                // Іконка знаку питання "?"
                Label lblIcon = new Label
                {
                    Text = "?",
                    Font = new Font("Arial", 28F, FontStyle.Bold),
                    ForeColor = ColorNeonGreen,
                    Location = new Point(15, 40),
                    Size = new Size(40, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                form.Controls.Add(lblIcon);

                // Текст повідомлення
                Label lblText = new Label
                {
                    Text = text,
                    Font = new Font("Microsoft Sans Serif", 10F),
                    ForeColor = ColorNeonGreen,
                    Location = new Point(65, 45),
                    Size = new Size(265, 50),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                form.Controls.Add(lblText);

                // Кнопка "Так"
                Button btnYes = CreateCustomButton("Так", new Point(80, 110), DialogResult.Yes);
                form.Controls.Add(btnYes);

                // Кнопка "Ні"
                Button btnNo = CreateCustomButton("Ні", new Point(190, 110), DialogResult.No);
                form.Controls.Add(btnNo);

                form.AcceptButton = btnYes;
                form.CancelButton = btnNo;

                return form.ShowDialog();
            }
        }

        /// <summary>
        /// Інформаційне вікно або попередження (Аналог MessageBoxButtons.OK) з кнопкою "ОК"
        /// </summary>
        public static DialogResult ShowInfo(string text, string caption, bool isWarning = false)
        {
            using (Form form = CreateBaseForm(caption, new Size(360, 180)))
            {
                // Вибір іконки: знаку оклику "!" для попереджень або "і" для успіху
                Label lblIcon = new Label
                {
                    Text = isWarning ? "!" : "i",
                    Font = new Font("Georgia", 26F, FontStyle.Bold | FontStyle.Italic),
                    ForeColor = ColorNeonGreen,
                    Location = new Point(15, 40),
                    Size = new Size(40, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                form.Controls.Add(lblIcon);

                // Текст повідомлення
                Label lblText = new Label
                {
                    Text = text,
                    Font = new Font("Microsoft Sans Serif", 10F),
                    ForeColor = ColorNeonGreen,
                    Location = new Point(65, 45),
                    Size = new Size(265, 50),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                form.Controls.Add(lblText);

                // Кнопка "ОК" за центром
                Button btnOk = CreateCustomButton("ОК", new Point(135, 110), DialogResult.OK);
                form.Controls.Add(btnOk);

                form.AcceptButton = btnOk;

                return form.ShowDialog();
            }
        }

        /// <summary>
        /// Створення базової форми з неоновою рамкою
        /// </summary>
        private static Form CreateBaseForm(string caption, Size size)
        {
            Form form = new Form
            {
                Text = caption,
                Size = size,
                BackColor = ColorBgDark,
                FormBorderStyle = FormBorderStyle.None, // Повністю прибираємо білу стандартну рамку Windows
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false
            };

            // Малюємо кастомну неонову рамку по периметру форми
            form.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(ColorNeonGreen, 2)) // Товщина рамки 2 пікселі
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, form.Width - 2, form.Height - 2);
                }
            };

            // Додаємо кастомний заголовок вікна, оскільки стандартний приховано
            Label lblCaption = new Label
            {
                Text = caption.ToUpper(),
                Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold),
                ForeColor = ColorNeonGreen,
                Location = new Point(15, 12),
                AutoSize = true
            };
            form.Controls.Add(lblCaption);

            // Лінія-розділювач під заголовком
            form.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(Color.FromArgb(40, 40, 40), 1))
                {
                    e.Graphics.DrawLine(pen, 10, 32, form.Width - 10, 32);
                }
            };

            return form;
        }

        /// <summary>
        /// Створення стилізованої кнопки з ефектом Hover
        /// </summary>
        private static Button CreateCustomButton(string text, Point location, DialogResult result)
        {
            Button btn = new Button
            {
                Text = text,
                DialogResult = result,
                Location = location,
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorBgDark,
                ForeColor = ColorNeonGreen,
                Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Bold),
            };

            btn.FlatAppearance.BorderColor = ColorNeonGreen;
            btn.FlatAppearance.BorderSize = 1;

            // Ефекти наведення миші (Hover)
            btn.MouseEnter += (s, e) => { btn.BackColor = ColorSelectedRow; };
            btn.MouseLeave += (s, e) => { btn.BackColor = ColorBgDark; };

            return btn;
        }
    }
}