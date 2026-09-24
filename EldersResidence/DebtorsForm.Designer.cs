namespace EldersResidence
{
    partial class DebtorsForm
    {
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Код, автоматически созданный конструктором форм Windows
        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DebtorsForm));
            this.dataGridViewDebtors = new System.Windows.Forms.DataGridView();
            this.colFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatronymic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonBack = new System.Windows.Forms.Button();
            this.RemoveDebtorsButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDebtors)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewDebtors
            // 
            this.dataGridViewDebtors.AllowUserToAddRows = false;
            this.dataGridViewDebtors.AllowUserToDeleteRows = false;
            this.dataGridViewDebtors.AllowUserToResizeColumns = false;
            this.dataGridViewDebtors.AllowUserToResizeRows = false;
            this.dataGridViewDebtors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridViewDebtors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDebtors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFirstName,
            this.colLastName,
            this.colPatronymic,
            this.colAge,
            this.colRoom,
            this.colBalance});
            this.dataGridViewDebtors.Location = new System.Drawing.Point(20, 70);
            this.dataGridViewDebtors.MultiSelect = false;
            this.dataGridViewDebtors.Name = "dataGridViewDebtors";
            this.dataGridViewDebtors.ReadOnly = true;
            this.dataGridViewDebtors.RowHeadersVisible = false;
            this.dataGridViewDebtors.RowHeadersWidth = 51;
            this.dataGridViewDebtors.RowTemplate.Height = 24;
            this.dataGridViewDebtors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDebtors.Size = new System.Drawing.Size(861, 390);
            this.dataGridViewDebtors.TabIndex = 1;
            // 
            // colFirstName
            // 
            this.colFirstName.HeaderText = "Имя";
            this.colFirstName.MinimumWidth = 6;
            this.colFirstName.Name = "colFirstName";
            this.colFirstName.ReadOnly = true;
            this.colFirstName.Width = 120;
            // 
            // colLastName
            // 
            this.colLastName.HeaderText = "Фамилия";
            this.colLastName.MinimumWidth = 6;
            this.colLastName.Name = "colLastName";
            this.colLastName.ReadOnly = true;
            this.colLastName.Width = 120;
            // 
            // colPatronymic
            // 
            this.colPatronymic.HeaderText = "Отчество";
            this.colPatronymic.MinimumWidth = 6;
            this.colPatronymic.Name = "colPatronymic";
            this.colPatronymic.ReadOnly = true;
            this.colPatronymic.Width = 120;
            // 
            // colAge
            // 
            this.colAge.HeaderText = "Возраст";
            this.colAge.MinimumWidth = 6;
            this.colAge.Name = "colAge";
            this.colAge.ReadOnly = true;
            this.colAge.Width = 80;
            // 
            // colRoom
            // 
            this.colRoom.HeaderText = "Комната";
            this.colRoom.MinimumWidth = 6;
            this.colRoom.Name = "colRoom";
            this.colRoom.ReadOnly = true;
            this.colRoom.Width = 80;
            // 
            // colBalance
            // 
            this.colBalance.HeaderText = "Баланс";
            this.colBalance.MinimumWidth = 6;
            this.colBalance.Name = "colBalance";
            this.colBalance.ReadOnly = true;
            this.colBalance.Width = 125;
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBack.Location = new System.Drawing.Point(701, 476);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(180, 45);
            this.buttonBack.TabIndex = 2;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // RemoveDebtorsButton
            // 
            this.RemoveDebtorsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.RemoveDebtorsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RemoveDebtorsButton.Location = new System.Drawing.Point(20, 479);
            this.RemoveDebtorsButton.Name = "RemoveDebtorsButton";
            this.RemoveDebtorsButton.Size = new System.Drawing.Size(179, 42);
            this.RemoveDebtorsButton.TabIndex = 3;
            this.RemoveDebtorsButton.Text = "Выселить всех";
            this.RemoveDebtorsButton.UseVisualStyleBackColor = false;
            this.RemoveDebtorsButton.Click += new System.EventHandler(this.RemoveDebtorsButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Xolonium", 16.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(25, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(194, 31);
            this.label1.TabIndex = 22;
            this.label1.Text = "Должники";
            // 
            // DebtorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(902, 551);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.RemoveDebtorsButton);
            this.Controls.Add(this.dataGridViewDebtors);
            this.Controls.Add(this.buttonBack);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "DebtorsForm";
            this.Text = "Автономная база данных: Должники";
            this.Load += new System.EventHandler(this.DebtorsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDebtors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.DataGridView dataGridViewDebtors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatronymic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button RemoveDebtorsButton;
        private System.Windows.Forms.Label label1;
    }
}