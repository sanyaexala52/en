using System;
using System.Linq;
using System.Windows.Forms;

namespace SortStringsLINQ
{
    public partial class Form1 : Form
    {
        // Исходный массив строк
        private string[] originalArray = new string[]
        {
            "Яблоко",
            "Банан",
            "Апельсин",
            "Груша",
            "Киви",
            "Манго",
            "Арбуз",
            "Виноград"
        };

        public Form1()
        {
            InitializeComponent();
            LoadOriginalData();
        }

        private void InitializeComponent()
        {
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnSortAscending = new System.Windows.Forms.Button();
            this.btnSortDescending = new System.Windows.Forms.Button();
            this.btnSortIgnoreCase = new System.Windows.Forms.Button();
            this.lstOriginal = new System.Windows.Forms.ListBox();
            this.lstSorted = new System.Windows.Forms.ListBox();
            this.lblOriginal = new System.Windows.Forms.Label();
            this.lblSorted = new System.Windows.Forms.Label();
            this.btnReset = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(12, 12);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(260, 20);
            this.txtInput.TabIndex = 0;
            this.txtInput.Text = "Введите строку и нажмите Enter";
            this.txtInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInput_KeyPress);
            // 
            // btnSortAscending
            // 
            this.btnSortAscending.Location = new System.Drawing.Point(12, 38);
            this.btnSortAscending.Name = "btnSortAscending";
            this.btnSortAscending.Size = new System.Drawing.Size(120, 30);
            this.btnSortAscending.TabIndex = 1;
            this.btnSortAscending.Text = "По возрастанию";
            this.btnSortAscending.UseVisualStyleBackColor = true;
            this.btnSortAscending.Click += new System.EventHandler(this.btnSortAscending_Click);
            // 
            // btnSortDescending
            // 
            this.btnSortDescending.Location = new System.Drawing.Point(138, 38);
            this.btnSortDescending.Name = "btnSortDescending";
            this.btnSortDescending.Size = new System.Drawing.Size(120, 30);
            this.btnSortDescending.TabIndex = 2;
            this.btnSortDescending.Text = "По убыванию";
            this.btnSortDescending.UseVisualStyleBackColor = true;
            this.btnSortDescending.Click += new System.EventHandler(this.btnSortDescending_Click);
            // 
            // btnSortIgnoreCase
            // 
            this.btnSortIgnoreCase.Location = new System.Drawing.Point(12, 74);
            this.btnSortIgnoreCase.Name = "btnSortIgnoreCase";
            this.btnSortIgnoreCase.Size = new System.Drawing.Size(246, 30);
            this.btnSortIgnoreCase.TabIndex = 3;
            this.btnSortIgnoreCase.Text = "Без учета регистра (A-Z)";
            this.btnSortIgnoreCase.UseVisualStyleBackColor = true;
            this.btnSortIgnoreCase.Click += new System.EventHandler(this.btnSortIgnoreCase_Click);
            // 
            // lstOriginal
            // 
            this.lstOriginal.FormattingEnabled = true;
            this.lstOriginal.Location = new System.Drawing.Point(12, 130);
            this.lstOriginal.Name = "lstOriginal";
            this.lstOriginal.Size = new System.Drawing.Size(120, 160);
            this.lstOriginal.TabIndex = 4;
            // 
            // lstSorted
            // 
            this.lstSorted.FormattingEnabled = true;
            this.lstSorted.Location = new System.Drawing.Point(138, 130);
            this.lstSorted.Name = "lstSorted";
            this.lstSorted.Size = new System.Drawing.Size(120, 160);
            this.lstSorted.TabIndex = 5;
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Location = new System.Drawing.Point(12, 114);
            this.lblOriginal.Name = "lblOriginal";
            this.lblOriginal.Size = new System.Drawing.Size(64, 13);
            this.lblOriginal.TabIndex = 6;
            this.lblOriginal.Text = "Исходный:";
            // 
            // lblSorted
            // 
            this.lblSorted.AutoSize = true;
            this.lblSorted.Location = new System.Drawing.Point(138, 114);
            this.lblSorted.Name = "lblSorted";
            this.lblSorted.Size = new System.Drawing.Size(58, 13);
            this.lblSorted.TabIndex = 7;
            this.lblSorted.Text = "Сортировка:";
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(12, 110);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(246, 30);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "Сбросить к исходным данным";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(284, 310);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.lblSorted);
            this.Controls.Add(this.lblOriginal);
            this.Controls.Add(this.lstSorted);
            this.Controls.Add(this.lstOriginal);
            this.Controls.Add(this.btnSortIgnoreCase);
            this.Controls.Add(this.btnSortDescending);
            this.Controls.Add(this.btnSortAscending);
            this.Controls.Add(this.txtInput);
            this.Name = "Form1";
            this.Text = "Сортировка строк LINQ";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private TextBox txtInput;
        private Button btnSortAscending;
        private Button btnSortDescending;
        private Button btnSortIgnoreCase;
        private Button btnReset;
        private ListBox lstOriginal;
        private ListBox lstSorted;
        private Label lblOriginal;
        private Label lblSorted;

        /// <summary>
        /// Загрузка исходных данных в ListBox
        /// </summary>
        private void LoadOriginalData()
        {
            lstOriginal.Items.Clear();
            lstOriginal.Items.AddRange(originalArray);
            lstSorted.Items.Clear();
        }

        /// <summary>
        /// Отображение отсортированного массива
        /// </summary>
        private void DisplaySortedArray(string[] sortedArray)
        {
            lstSorted.Items.Clear();
            lstSorted.Items.AddRange(sortedArray);
        }

        /// <summary>
        /// Сортировка по возрастанию (стандартная)
        /// </summary>
        private void btnSortAscending_Click(object sender, EventArgs e)
        {
            // LINQ сортировка по возрастанию
            var sorted = originalArray.OrderBy(s => s).ToArray();
            DisplaySortedArray(sorted);
        }

        /// <summary>
        /// Сортировка по убыванию
        /// </summary>
        private void btnSortDescending_Click(object sender, EventArgs e)
        {
            // LINQ сортировка по убыванию
            var sorted = originalArray.OrderByDescending(s => s).ToArray();
            DisplaySortedArray(sorted);
        }

        /// <summary>
        /// Сортировка без учета регистра
        /// </summary>
        private void btnSortIgnoreCase_Click(object sender, EventArgs e)
        {
            // LINQ сортировка без учета регистра
            var sorted = originalArray.OrderBy(s => s, StringComparer.OrdinalIgnoreCase).ToArray();
            DisplaySortedArray(sorted);
        }

        /// <summary>
        /// Добавление новой строки в массив
        /// </summary>
        private void txtInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                string newString = txtInput.Text.Trim();
                if (!string.IsNullOrEmpty(newString))
                {
                    // Добавляем в массив
                    Array.Resize(ref originalArray, originalArray.Length + 1);
                    originalArray[originalArray.Length - 1] = newString;
                    
                    // Обновляем отображение
                    LoadOriginalData();
                    txtInput.Clear();
                    txtInput.Text = "Введите строку и нажмите Enter";
                }
                e.Handled = true;
            }
        }

        /// <summary>
        /// Сброс к исходным данным
        /// </summary>
        private void btnReset_Click(object sender, EventArgs e)
        {
            originalArray = new string[]
            {
                "Яблоко",
                "Банан",
                "Апельсин",
                "Груша",
                "Киви",
                "Манго",
                "Арбуз",
                "Виноград"
            };
            LoadOriginalData();
        }
    }
}