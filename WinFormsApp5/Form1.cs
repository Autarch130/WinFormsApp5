using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace WinFormsApp5
{
    public partial class Form1 : Form
    {
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private TextBox txtMiddleName;
        private TextBox txtPassportSeries;
        private TextBox txtPassportNumber;
        private DateTimePicker dtpBirthDate;
        private DateTimePicker dtpIssueDate;
        private Button btnSubmit;
        private Button btnClear;
        private Label lblStatus;

        public Form1()
        {
            SetupForm();
        }

        private void SetupForm()
        {
            this.Text = "Анкета";
            this.Size = new Size(400, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            Label lblLastName = new Label() { Text = "Фамилия:", Location = new Point(30, 30), Size = new Size(100, 25) };
            txtLastName = new TextBox() { Location = new Point(140, 30), Size = new Size(200, 25) };

            Label lblFirstName = new Label() { Text = "Имя:", Location = new Point(30, 65), Size = new Size(100, 25) };
            txtFirstName = new TextBox() { Location = new Point(140, 65), Size = new Size(200, 25) };

            Label lblMiddleName = new Label() { Text = "Отчество:", Location = new Point(30, 100), Size = new Size(100, 25) };
            txtMiddleName = new TextBox() { Location = new Point(140, 100), Size = new Size(200, 25) };

            Label lblPassportSeries = new Label() { Text = "Серия паспорта:", Location = new Point(30, 135), Size = new Size(100, 25) };
            txtPassportSeries = new TextBox() { Location = new Point(140, 135), Size = new Size(200, 25), MaxLength = 4 };

            Label lblPassportNumber = new Label() { Text = "Номер паспорта:", Location = new Point(30, 170), Size = new Size(100, 25) };
            txtPassportNumber = new TextBox() { Location = new Point(140, 170), Size = new Size(200, 25), MaxLength = 6 };

            Label lblBirthDate = new Label() { Text = "Дата рождения:", Location = new Point(30, 205), Size = new Size(100, 25) };
            dtpBirthDate = new DateTimePicker() { Location = new Point(140, 205), Size = new Size(200, 25), Format = DateTimePickerFormat.Short };

            Label lblIssueDate = new Label() { Text = "Дата выдачи:", Location = new Point(30, 240), Size = new Size(100, 25) };
            dtpIssueDate = new DateTimePicker() { Location = new Point(140, 240), Size = new Size(200, 25), Format = DateTimePickerFormat.Short };

            btnSubmit = new Button() { Text = "Отправить", Location = new Point(80, 300), Size = new Size(100, 35) };
            btnClear = new Button() { Text = "Очистить", Location = new Point(200, 300), Size = new Size(100, 35) };
            lblStatus = new Label() { Text = "", Location = new Point(30, 360), Size = new Size(320, 50), ForeColor = Color.Red };

            btnSubmit.Click += BtnSubmit_Click;
            btnClear.Click += BtnClear_Click;

            this.Controls.Add(lblLastName);
            this.Controls.Add(txtLastName);
            this.Controls.Add(lblFirstName);
            this.Controls.Add(txtFirstName);
            this.Controls.Add(lblMiddleName);
            this.Controls.Add(txtMiddleName);
            this.Controls.Add(lblPassportSeries);
            this.Controls.Add(txtPassportSeries);
            this.Controls.Add(lblPassportNumber);
            this.Controls.Add(txtPassportNumber);
            this.Controls.Add(lblBirthDate);
            this.Controls.Add(dtpBirthDate);
            this.Controls.Add(lblIssueDate);
            this.Controls.Add(dtpIssueDate);
            this.Controls.Add(btnSubmit);
            this.Controls.Add(btnClear);
            this.Controls.Add(lblStatus);
        }

        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            lblStatus.ForeColor = Color.Green;
            lblStatus.Text = "Анкета успешно отправлена!";
        }

        private bool ValidateFields()
        {
            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblStatus.Text = "Ошибка: Введите фамилию";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                lblStatus.Text = "Ошибка: Введите имя";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtMiddleName.Text))
            {
                lblStatus.Text = "Ошибка: Введите отчество";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassportSeries.Text))
            {
                lblStatus.Text = "Ошибка: Введите серию паспорта";
                return false;
            }
            if (!Regex.IsMatch(txtPassportSeries.Text, @"^\d+$"))
            {
                lblStatus.Text = "Ошибка: Серия паспорта должна содержать только цифры";
                return false;
            }
            if (txtPassportSeries.Text.Length != 4)
            {
                lblStatus.Text = "Ошибка: Серия паспорта должна содержать 4 цифры";
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtPassportNumber.Text))
            {
                lblStatus.Text = "Ошибка: Введите номер паспорта";
                return false;
            }
            if (!Regex.IsMatch(txtPassportNumber.Text, @"^\d+$"))
            {
                lblStatus.Text = "Ошибка: Номер паспорта должен содержать только цифры";
                return false;
            }
            if (txtPassportNumber.Text.Length != 6)
            {
                lblStatus.Text = "Ошибка: Номер паспорта должен содержать 6 цифр";
                return false;
            }
            if (dtpBirthDate.Value.Date == dtpIssueDate.Value.Date)
            {
                lblStatus.Text = "Ошибка: Дата рождения и дата выдачи не могут совпадать";
                return false;
            }
            if (dtpIssueDate.Value.Date < dtpBirthDate.Value.Date)
            {
                lblStatus.Text = "Ошибка: Дата выдачи не может быть раньше даты рождения";
                return false;
            }

            return true;
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtPassportSeries.Clear();
            txtPassportNumber.Clear();
            dtpBirthDate.Value = DateTime.Now.Date;
            dtpIssueDate.Value = DateTime.Now.Date;
            lblStatus.Text = "";
            lblStatus.ForeColor = Color.Red;
        }
    }
}