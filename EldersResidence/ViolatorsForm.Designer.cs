namespace EldersResidence
{
    partial class ViolatorsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViolatorsForm));
            this.labelType = new System.Windows.Forms.Label();
            this.comboBoxType = new System.Windows.Forms.ComboBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.dataGridViewViolators = new System.Windows.Forms.DataGridView();
            this.colFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatronymic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarnings = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonBack = new System.Windows.Forms.Button();
            this.RemoveRuleViolatorsButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewViolators)).BeginInit();
            this.SuspendLayout();
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Location = new System.Drawing.Point(20, 25);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(110, 16);
            this.labelType.TabIndex = 0;
            this.labelType.Text = "Тип нарушения:";
            // 
            // comboBoxType
            // 
            this.comboBoxType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxType.Location = new System.Drawing.Point(140, 22);
            this.comboBoxType.Name = "comboBoxType";
            this.comboBoxType.Size = new System.Drawing.Size(280, 24);
            this.comboBoxType.TabIndex = 1;
            // 
            // buttonSearch
            // 
            this.buttonSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonSearch.Location = new System.Drawing.Point(711, 12);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(180, 44);
            this.buttonSearch.TabIndex = 2;
            this.buttonSearch.Text = "Найти";
            this.buttonSearch.UseVisualStyleBackColor = false;
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // dataGridViewViolators
            // 
            this.dataGridViewViolators.AllowUserToAddRows = false;
            this.dataGridViewViolators.AllowUserToDeleteRows = false;
            this.dataGridViewViolators.AllowUserToResizeColumns = false;
            this.dataGridViewViolators.AllowUserToResizeRows = false;
            this.dataGridViewViolators.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridViewViolators.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewViolators.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFirstName,
            this.colLastName,
            this.colPatronymic,
            this.colAge,
            this.colRoom,
            this.colWarnings});
            this.dataGridViewViolators.Location = new System.Drawing.Point(20, 70);
            this.dataGridViewViolators.MultiSelect = false;
            this.dataGridViewViolators.Name = "dataGridViewViolators";
            this.dataGridViewViolators.ReadOnly = true;
            this.dataGridViewViolators.RowHeadersVisible = false;
            this.dataGridViewViolators.RowHeadersWidth = 51;
            this.dataGridViewViolators.RowTemplate.Height = 24;
            this.dataGridViewViolators.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewViolators.Size = new System.Drawing.Size(871, 400);
            this.dataGridViewViolators.TabIndex = 3;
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
            // colWarnings
            // 
            this.colWarnings.HeaderText = "Предупреждения";
            this.colWarnings.MinimumWidth = 6;
            this.colWarnings.Name = "colWarnings";
            this.colWarnings.ReadOnly = true;
            this.colWarnings.Width = 130;
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBack.Location = new System.Drawing.Point(711, 490);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(180, 45);
            this.buttonBack.TabIndex = 4;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // RemoveRuleViolatorsButton
            // 
            this.RemoveRuleViolatorsButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.RemoveRuleViolatorsButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.RemoveRuleViolatorsButton.Location = new System.Drawing.Point(20, 490);
            this.RemoveRuleViolatorsButton.Name = "RemoveRuleViolatorsButton";
            this.RemoveRuleViolatorsButton.Size = new System.Drawing.Size(179, 45);
            this.RemoveRuleViolatorsButton.TabIndex = 5;
            this.RemoveRuleViolatorsButton.Text = "Выселить всех";
            this.RemoveRuleViolatorsButton.UseVisualStyleBackColor = false;
            this.RemoveRuleViolatorsButton.Click += new System.EventHandler(this.RemoveRuleViolatorsButton_Click);
            // 
            // ViolatorsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(911, 552);
            this.Controls.Add(this.RemoveRuleViolatorsButton);
            this.Controls.Add(this.labelType);
            this.Controls.Add(this.comboBoxType);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.dataGridViewViolators);
            this.Controls.Add(this.buttonBack);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ViolatorsForm";
            this.Text = "Автономная база данных: Нарушители";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewViolators)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.ComboBox comboBoxType;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.DataGridView dataGridViewViolators;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatronymic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWarnings;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.Button RemoveRuleViolatorsButton;
    }
}