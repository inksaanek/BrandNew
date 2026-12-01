namespace EldersResidence
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.labelTitle = new System.Windows.Forms.Label();
            this.buttonResidents = new System.Windows.Forms.Button();
            this.buttonIll = new System.Windows.Forms.Button();
            this.buttonViolators = new System.Windows.Forms.Button();
            this.buttonDebtors = new System.Windows.Forms.Button();
            this.buttonChargeAll = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Xolonium", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelTitle.ForeColor = System.Drawing.Color.Black;
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(401, 38);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Дом престарелых";
            this.labelTitle.Click += new System.EventHandler(this.labelTitle_Click);
            // 
            // buttonResidents
            // 
            this.buttonResidents.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonResidents.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonResidents.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.buttonResidents.ForeColor = System.Drawing.Color.Black;
            this.buttonResidents.Location = new System.Drawing.Point(220, 100);
            this.buttonResidents.Name = "buttonResidents";
            this.buttonResidents.Size = new System.Drawing.Size(340, 45);
            this.buttonResidents.TabIndex = 1;
            this.buttonResidents.Text = "Жильцы";
            this.buttonResidents.UseVisualStyleBackColor = false;
            this.buttonResidents.Click += new System.EventHandler(this.buttonResidents_Click);
            // 
            // buttonIll
            // 
            this.buttonIll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonIll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonIll.ForeColor = System.Drawing.Color.Black;
            this.buttonIll.Location = new System.Drawing.Point(220, 160);
            this.buttonIll.Name = "buttonIll";
            this.buttonIll.Size = new System.Drawing.Size(340, 45);
            this.buttonIll.TabIndex = 2;
            this.buttonIll.Text = "Бољные";
            this.buttonIll.UseVisualStyleBackColor = false;
            this.buttonIll.Click += new System.EventHandler(this.buttonIll_Click);
            // 
            // buttonViolators
            // 
            this.buttonViolators.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonViolators.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonViolators.ForeColor = System.Drawing.Color.Black;
            this.buttonViolators.Location = new System.Drawing.Point(220, 220);
            this.buttonViolators.Name = "buttonViolators";
            this.buttonViolators.Size = new System.Drawing.Size(340, 45);
            this.buttonViolators.TabIndex = 3;
            this.buttonViolators.Text = "Нарушители";
            this.buttonViolators.UseVisualStyleBackColor = false;
            this.buttonViolators.Click += new System.EventHandler(this.buttonViolators_Click);
            // 
            // buttonDebtors
            // 
            this.buttonDebtors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonDebtors.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonDebtors.ForeColor = System.Drawing.Color.Black;
            this.buttonDebtors.Location = new System.Drawing.Point(220, 280);
            this.buttonDebtors.Name = "buttonDebtors";
            this.buttonDebtors.Size = new System.Drawing.Size(340, 45);
            this.buttonDebtors.TabIndex = 4;
            this.buttonDebtors.Text = "Должники";
            this.buttonDebtors.UseVisualStyleBackColor = false;
            this.buttonDebtors.Click += new System.EventHandler(this.buttonDebtors_Click);
            // 
            // buttonChargeAll
            // 
            this.buttonChargeAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonChargeAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonChargeAll.ForeColor = System.Drawing.Color.Black;
            this.buttonChargeAll.Location = new System.Drawing.Point(220, 340);
            this.buttonChargeAll.Name = "buttonChargeAll";
            this.buttonChargeAll.Size = new System.Drawing.Size(340, 45);
            this.buttonChargeAll.TabIndex = 5;
            this.buttonChargeAll.Text = "Списать аренду за день";
            this.buttonChargeAll.UseVisualStyleBackColor = false;
            this.buttonChargeAll.Click += new System.EventHandler(this.buttonChargeAll_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(222)))), ((int)(((byte)(235)))));
            this.buttonExit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buttonExit.ForeColor = System.Drawing.Color.Black;
            this.buttonExit.Location = new System.Drawing.Point(220, 400);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(340, 45);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = false;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(784, 470);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonResidents);
            this.Controls.Add(this.buttonIll);
            this.Controls.Add(this.buttonViolators);
            this.Controls.Add(this.buttonDebtors);
            this.Controls.Add(this.buttonChargeAll);
            this.Controls.Add(this.buttonExit);
            this.ForeColor = System.Drawing.Color.Black;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(802, 517);
            this.MinimumSize = new System.Drawing.Size(802, 517);
            this.Name = "Form1";
            this.Text = "Автономная база данных";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Button buttonResidents;
        private System.Windows.Forms.Button buttonIll;
        private System.Windows.Forms.Button buttonViolators;
        private System.Windows.Forms.Button buttonDebtors;
        private System.Windows.Forms.Button buttonChargeAll;
        private System.Windows.Forms.Button buttonExit;
    }
}