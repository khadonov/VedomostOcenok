namespace VedomostOcenok
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip = new MenuStrip();
            statementMenu = new ToolStripMenuItem();
            clearStatementMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitMenuItem = new ToolStripMenuItem();
            helpMenu = new ToolStripMenuItem();
            aboutMenuItem = new ToolStripMenuItem();
            surnameLabel = new Label();
            surnameTextBox = new TextBox();
            gradeLabel = new Label();
            gradeTextBox = new TextBox();
            addButton = new Button();
            filterGroup = new GroupBox();
            allRadio = new RadioButton();
            excellentRadio = new RadioButton();
            goodRadio = new RadioButton();
            failingRadio = new RadioButton();
            sortButton = new Button();
            deleteButton = new Button();
            studentsListBox = new ListBox();
            countLabel = new Label();
            averageLabel = new Label();
            menuStrip.SuspendLayout();
            filterGroup.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { statementMenu, helpMenu });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(760, 24);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // statementMenu
            // 
            statementMenu.DropDownItems.AddRange(new ToolStripItem[] { clearStatementMenuItem, toolStripSeparator1, exitMenuItem });
            statementMenu.Name = "statementMenu";
            statementMenu.Size = new Size(78, 20);
            statementMenu.Text = "Ведомость";
            // 
            // clearStatementMenuItem
            // 
            clearStatementMenuItem.Name = "clearStatementMenuItem";
            clearStatementMenuItem.Size = new Size(187, 22);
            clearStatementMenuItem.Text = "Очистить ведомость";
            clearStatementMenuItem.Click += clearStatementMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(184, 6);
            // 
            // exitMenuItem
            // 
            exitMenuItem.Name = "exitMenuItem";
            exitMenuItem.Size = new Size(187, 22);
            exitMenuItem.Text = "Выход";
            exitMenuItem.Click += exitMenuItem_Click;
            // 
            // helpMenu
            // 
            helpMenu.DropDownItems.AddRange(new ToolStripItem[] { aboutMenuItem });
            helpMenu.Name = "helpMenu";
            helpMenu.Size = new Size(65, 20);
            helpMenu.Text = "Справка";
            // 
            // aboutMenuItem
            // 
            aboutMenuItem.Name = "aboutMenuItem";
            aboutMenuItem.Size = new Size(149, 22);
            aboutMenuItem.Text = "О программе";
            aboutMenuItem.Click += aboutMenuItem_Click;
            // 
            // surnameLabel
            // 
            surnameLabel.AutoSize = true;
            surnameLabel.Location = new Point(20, 48);
            surnameLabel.Name = "surnameLabel";
            surnameLabel.Size = new Size(128, 19);
            surnameLabel.TabIndex = 1;
            surnameLabel.Text = "Фамилия студента:";
            // 
            // surnameTextBox
            // 
            surnameTextBox.Location = new Point(20, 74);
            surnameTextBox.MaxLength = 40;
            surnameTextBox.Name = "surnameTextBox";
            surnameTextBox.Size = new Size(250, 25);
            surnameTextBox.TabIndex = 2;
            // 
            // gradeLabel
            // 
            gradeLabel.AutoSize = true;
            gradeLabel.Location = new Point(290, 48);
            gradeLabel.Name = "gradeLabel";
            gradeLabel.Size = new Size(95, 19);
            gradeLabel.TabIndex = 3;
            gradeLabel.Text = "Оценка (2–5):";
            // 
            // gradeTextBox
            // 
            gradeTextBox.Location = new Point(290, 74);
            gradeTextBox.MaxLength = 2;
            gradeTextBox.Name = "gradeTextBox";
            gradeTextBox.Size = new Size(100, 25);
            gradeTextBox.TabIndex = 4;
            // 
            // addButton
            // 
            addButton.Location = new Point(410, 72);
            addButton.Name = "addButton";
            addButton.Size = new Size(115, 32);
            addButton.TabIndex = 5;
            addButton.Text = "Добавить";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // filterGroup
            // 
            filterGroup.Controls.Add(allRadio);
            filterGroup.Controls.Add(excellentRadio);
            filterGroup.Controls.Add(goodRadio);
            filterGroup.Controls.Add(failingRadio);
            filterGroup.Location = new Point(20, 120);
            filterGroup.Name = "filterGroup";
            filterGroup.Size = new Size(505, 75);
            filterGroup.TabIndex = 6;
            filterGroup.TabStop = false;
            filterGroup.Text = "Фильтр";
            // 
            // allRadio
            // 
            allRadio.AutoSize = true;
            allRadio.Checked = true;
            allRadio.Location = new Point(15, 30);
            allRadio.Name = "allRadio";
            allRadio.Size = new Size(48, 23);
            allRadio.TabIndex = 0;
            allRadio.TabStop = true;
            allRadio.Text = "Все";
            allRadio.UseVisualStyleBackColor = true;
            allRadio.CheckedChanged += filterRadio_CheckedChanged;
            // 
            // excellentRadio
            // 
            excellentRadio.AutoSize = true;
            excellentRadio.Location = new Point(85, 30);
            excellentRadio.Name = "excellentRadio";
            excellentRadio.Size = new Size(118, 23);
            excellentRadio.TabIndex = 1;
            excellentRadio.Text = "Отличники (5)";
            excellentRadio.UseVisualStyleBackColor = true;
            excellentRadio.CheckedChanged += filterRadio_CheckedChanged;
            // 
            // goodRadio
            // 
            goodRadio.AutoSize = true;
            goodRadio.Location = new Point(225, 30);
            goodRadio.Name = "goodRadio";
            goodRadio.Size = new Size(120, 23);
            goodRadio.TabIndex = 2;
            goodRadio.Text = "Хорошисты (4)";
            goodRadio.UseVisualStyleBackColor = true;
            goodRadio.CheckedChanged += filterRadio_CheckedChanged;
            // 
            // failingRadio
            // 
            failingRadio.AutoSize = true;
            failingRadio.Location = new Point(355, 30);
            failingRadio.Name = "failingRadio";
            failingRadio.Size = new Size(159, 23);
            failingRadio.TabIndex = 3;
            failingRadio.Text = "Неуспевающие (2–3)";
            failingRadio.UseVisualStyleBackColor = true;
            failingRadio.CheckedChanged += filterRadio_CheckedChanged;
            // 
            // sortButton
            // 
            sortButton.Location = new Point(545, 132);
            sortButton.Name = "sortButton";
            sortButton.Size = new Size(195, 40);
            sortButton.TabIndex = 7;
            sortButton.Text = "Сортировать по убыванию оценки";
            sortButton.UseVisualStyleBackColor = true;
            sortButton.Click += sortButton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Location = new Point(545, 184);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(195, 34);
            deleteButton.TabIndex = 8;
            deleteButton.Text = "Удалить";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // studentsListBox
            // 
            studentsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            studentsListBox.Font = new Font("Segoe UI", 11F);
            studentsListBox.FormattingEnabled = true;
            studentsListBox.ItemHeight = 20;
            studentsListBox.Location = new Point(20, 210);
            studentsListBox.Name = "studentsListBox";
            studentsListBox.Size = new Size(720, 204);
            studentsListBox.TabIndex = 9;
            studentsListBox.SelectedIndexChanged += studentsListBox_SelectedIndexChanged;
            // 
            // countLabel
            // 
            countLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            countLabel.AutoSize = true;
            countLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            countLabel.Location = new Point(20, 435);
            countLabel.Name = "countLabel";
            countLabel.Size = new Size(96, 19);
            countLabel.TabIndex = 10;
            countLabel.Text = "Студентов: 0";
            // 
            // averageLabel
            // 
            averageLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            averageLabel.AutoSize = true;
            averageLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            averageLabel.Location = new Point(180, 435);
            averageLabel.Name = "averageLabel";
            averageLabel.Size = new Size(144, 19);
            averageLabel.TabIndex = 11;
            averageLabel.Text = "Средний балл: 0,00";
            // 
            // MainForm
            // 
            AcceptButton = addButton;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 490);
            Controls.Add(averageLabel);
            Controls.Add(countLabel);
            Controls.Add(studentsListBox);
            Controls.Add(deleteButton);
            Controls.Add(sortButton);
            Controls.Add(filterGroup);
            Controls.Add(addButton);
            Controls.Add(gradeTextBox);
            Controls.Add(gradeLabel);
            Controls.Add(surnameTextBox);
            Controls.Add(surnameLabel);
            Controls.Add(menuStrip);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStrip;
            MinimumSize = new Size(650, 430);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ведомость оценок";
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            filterGroup.ResumeLayout(false);
            filterGroup.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem statementMenu;
        private ToolStripMenuItem clearStatementMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exitMenuItem;
        private ToolStripMenuItem helpMenu;
        private ToolStripMenuItem aboutMenuItem;
        private Label surnameLabel;
        private TextBox surnameTextBox;
        private Label gradeLabel;
        private TextBox gradeTextBox;
        private Button addButton;
        private GroupBox filterGroup;
        private RadioButton allRadio;
        private RadioButton excellentRadio;
        private RadioButton goodRadio;
        private RadioButton failingRadio;
        private Button sortButton;
        private Button deleteButton;
        private ListBox studentsListBox;
        private Label countLabel;
        private Label averageLabel;
    }
}
