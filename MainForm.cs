using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace VedomostOcenok
{
    public partial class MainForm : Form
    {
        private readonly List<Student> students = new List<Student>();

        public MainForm()
        {
            InitializeComponent();
            UpdateList();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            AddStudent();
        }

        private void filterRadio_CheckedChanged(object sender, EventArgs e)
        {
            UpdateList();
        }

        private void sortButton_Click(object sender, EventArgs e)
        {
            students.Sort((a, b) => b.Grade.CompareTo(a.Grade));
            UpdateList();
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            DeleteSelectedStudent();
        }

        private void clearStatementMenuItem_Click(object sender, EventArgs e)
        {
            ClearStatement();
        }

        private void exitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void aboutMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Ведомость оценок\nПрограмма для учета оценок студентов.",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void AddStudent()
        {
            string surname = surnameTextBox.Text.Trim();

            if (surname.Length < 2 || surname.Length > 40)
            {
                MessageBox.Show(
                    "Фамилия должна содержать от 2 до 40 символов.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                surnameTextBox.Focus();
                return;
            }

            if (!int.TryParse(gradeTextBox.Text.Trim(), out int grade) ||
                grade < 2 || grade > 5)
            {
                MessageBox.Show(
                    "Оценка должна быть целым числом от 2 до 5.",
                    "Ошибка ввода",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                gradeTextBox.Focus();
                gradeTextBox.SelectAll();
                return;
            }

            students.Add(new Student(surname, grade));
            surnameTextBox.Clear();
            gradeTextBox.Clear();
            surnameTextBox.Focus();
            UpdateList();
        }

        private void DeleteSelectedStudent()
        {
            if (studentsListBox.SelectedItem is not Student selected)
                return;

            DialogResult result = MessageBox.Show(
                $"Удалить запись «{selected.Surname} — {selected.Grade}»?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                students.Remove(selected);
                UpdateList();
            }
        }

        private void ClearStatement()
        {
            if (students.Count == 0)
                return;

            DialogResult result = MessageBox.Show(
                "Очистить всю ведомость?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                students.Clear();
                UpdateList();
            }
        }

        private void UpdateList()
        {
            IEnumerable<Student> filtered = students;

            if (excellentRadio.Checked)
                filtered = students.Where(s => s.Grade == 5);
            else if (goodRadio.Checked)
                filtered = students.Where(s => s.Grade == 4);
            else if (failingRadio.Checked)
                filtered = students.Where(s => s.Grade <= 3);

            studentsListBox.BeginUpdate();
            studentsListBox.Items.Clear();

            foreach (Student student in filtered)
                studentsListBox.Items.Add(student);

            studentsListBox.EndUpdate();

            countLabel.Text = $"Студентов: {students.Count}";
            double average = students.Count == 0
                ? 0
                : students.Average(s => s.Grade);
            averageLabel.Text = $"Средний балл: {average:F2}";
        }

        private void studentsListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
