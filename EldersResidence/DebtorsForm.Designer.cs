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
            this.labelTitle = new System.Windows.Forms.Label();
            this.dataGridViewDebtors = new System.Windows.Forms.DataGridView();
            this.colFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatronymic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDebtors)).BeginInit();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.labelTitle.Location = new System.Drawing.Point(20, 20);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(109, 24);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Должники";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);
            // 
            // dataGridViewDebtors
            // 
            this.dataGridViewDebtors.AllowUserToAddRows = false;
            this.dataGridViewDebtors.AllowUserToDeleteRows = false;
            this.dataGridViewDebtors.AllowUserToResizeRows = false;
            this.dataGridViewDebtors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewDebtors.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFirstName,
            this.colLastName,
            this.colPatronymic,
            this.colAge,
            this.colRoom,
            this.colBalance});
            this.dataGridViewDebtors.Location = new System.Drawing.Point(20, 60);
            this.dataGridViewDebtors.MultiSelect = false;
            this.dataGridViewDebtors.Name = "dataGridViewDebtors";
            this.dataGridViewDebtors.ReadOnly = true;
            this.dataGridViewDebtors.RowHeadersVisible = false;
            this.dataGridViewDebtors.RowHeadersWidth = 51;
            this.dataGridViewDebtors.RowTemplate.Height = 24;
            this.dataGridViewDebtors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewDebtors.Size = new System.Drawing.Size(625, 400);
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
            // 
            // buttonBack
            // 
            this.buttonBack.Location = new System.Drawing.Point(465, 479);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(180, 45);
            this.buttonBack.TabIndex = 2;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = true;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // DebtorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(662, 551);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.dataGridViewDebtors);
            this.Controls.Add(this.buttonBack);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "DebtorsForm";
            this.Text = "Должники";
            this.Load += new System.EventHandler(this.DebtorsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewDebtors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.DataGridView dataGridViewDebtors;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatronymic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private System.Windows.Forms.Button buttonBack;
    }
}