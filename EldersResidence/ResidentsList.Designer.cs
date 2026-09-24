namespace EldersResidence
{
    partial class ResidentsList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ResidentsList));
            this.dataGridViewResidents = new System.Windows.Forms.DataGridView();
            this.colFirstName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLastName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPatronymic = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBalance = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHealth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWarnings = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIllnesses = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResidents)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewResidents
            // 
            this.dataGridViewResidents.AllowUserToAddRows = false;
            this.dataGridViewResidents.AllowUserToDeleteRows = false;
            this.dataGridViewResidents.AllowUserToResizeColumns = false;
            this.dataGridViewResidents.AllowUserToResizeRows = false;
            this.dataGridViewResidents.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridViewResidents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewResidents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFirstName,
            this.colLastName,
            this.colPatronymic,
            this.colAge,
            this.colRoom,
            this.colBalance,
            this.colHealth,
            this.colWarnings,
            this.colIllnesses});
            this.dataGridViewResidents.Location = new System.Drawing.Point(12, 12);
            this.dataGridViewResidents.MultiSelect = false;
            this.dataGridViewResidents.Name = "dataGridViewResidents";
            this.dataGridViewResidents.ReadOnly = true;
            this.dataGridViewResidents.RowHeadersVisible = false;
            this.dataGridViewResidents.RowHeadersWidth = 51;
            this.dataGridViewResidents.RowTemplate.Height = 24;
            this.dataGridViewResidents.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewResidents.Size = new System.Drawing.Size(1290, 480);
            this.dataGridViewResidents.TabIndex = 0;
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
            this.colLastName.Width = 130;
            // 
            // colPatronymic
            // 
            this.colPatronymic.HeaderText = "Отчество";
            this.colPatronymic.MinimumWidth = 6;
            this.colPatronymic.Name = "colPatronymic";
            this.colPatronymic.ReadOnly = true;
            this.colPatronymic.Width = 130;
            // 
            // colAge
            // 
            this.colAge.HeaderText = "Возраст";
            this.colAge.MinimumWidth = 6;
            this.colAge.Name = "colAge";
            this.colAge.ReadOnly = true;
            this.colAge.Width = 70;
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
            this.colBalance.Width = 80;
            // 
            // colHealth
            // 
            this.colHealth.HeaderText = "Здоровье";
            this.colHealth.MinimumWidth = 6;
            this.colHealth.Name = "colHealth";
            this.colHealth.ReadOnly = true;
            this.colHealth.Width = 90;
            // 
            // colWarnings
            // 
            this.colWarnings.HeaderText = "Предупреждения";
            this.colWarnings.MaxInputLength = 500;
            this.colWarnings.MinimumWidth = 6;
            this.colWarnings.Name = "colWarnings";
            this.colWarnings.ReadOnly = true;
            this.colWarnings.Width = 140;
            // 
            // colIllnesses
            // 
            this.colIllnesses.HeaderText = "Болезни";
            this.colIllnesses.MinimumWidth = 6;
            this.colIllnesses.Name = "colIllnesses";
            this.colIllnesses.ReadOnly = true;
            this.colIllnesses.Width = 125;
            // 
            // buttonAdd
            // 
            this.buttonAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonAdd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonAdd.Location = new System.Drawing.Point(12, 505);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(180, 45);
            this.buttonAdd.TabIndex = 1;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = false;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonOpen
            // 
            this.buttonOpen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonOpen.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonOpen.Location = new System.Drawing.Point(198, 505);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(180, 45);
            this.buttonOpen.TabIndex = 2;
            this.buttonOpen.Text = "Открыть";
            this.buttonOpen.UseVisualStyleBackColor = false;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonDelete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDelete.Location = new System.Drawing.Point(384, 505);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(180, 45);
            this.buttonDelete.TabIndex = 3;
            this.buttonDelete.Text = "Удалить";
            this.buttonDelete.UseVisualStyleBackColor = false;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonBack
            // 
            this.buttonBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonBack.Location = new System.Drawing.Point(1122, 504);
            this.buttonBack.Name = "buttonBack";
            this.buttonBack.Size = new System.Drawing.Size(180, 45);
            this.buttonBack.TabIndex = 4;
            this.buttonBack.Text = "Назад";
            this.buttonBack.UseVisualStyleBackColor = false;
            this.buttonBack.Click += new System.EventHandler(this.buttonBack_Click);
            // 
            // ResidentsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1314, 561);
            this.Controls.Add(this.dataGridViewResidents);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.buttonOpen);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonBack);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "ResidentsList";
            this.Text = "Автономная база данных: Жильцы";
            this.Load += new System.EventHandler(this.ResidentsList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewResidents)).EndInit();
            this.ResumeLayout(false);

        }
        #endregion
        private System.Windows.Forms.DataGridView dataGridViewResidents;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonBack;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFirstName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPatronymic;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBalance;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHealth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWarnings;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIllnesses;
    }
}