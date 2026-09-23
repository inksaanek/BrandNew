namespace EldersResidence
{
    partial class Form1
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
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelTitle.Location = new System.Drawing.Point(287, 36);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(218, 29);
            this.labelTitle.TabIndex = 0;
            this.labelTitle.Text = "Дом престарелых";
            // 
            // buttonResidents
            // 
            this.buttonResidents.Location = new System.Drawing.Point(220, 100);
            this.buttonResidents.Name = "buttonResidents";
            this.buttonResidents.Size = new System.Drawing.Size(340, 45);
            this.buttonResidents.TabIndex = 1;
            this.buttonResidents.Text = "Жильцы";
            this.buttonResidents.UseVisualStyleBackColor = true;
            this.buttonResidents.Click += new System.EventHandler(this.buttonResidents_Click);
            // 
            // buttonIll
            // 
            this.buttonIll.Location = new System.Drawing.Point(220, 160);
            this.buttonIll.Name = "buttonIll";
            this.buttonIll.Size = new System.Drawing.Size(340, 45);
            this.buttonIll.TabIndex = 2;
            this.buttonIll.Text = "Больные";
            this.buttonIll.UseVisualStyleBackColor = true;
            this.buttonIll.Click += new System.EventHandler(this.buttonIll_Click);
            // 
            // buttonViolators
            // 
            this.buttonViolators.Location = new System.Drawing.Point(220, 220);
            this.buttonViolators.Name = "buttonViolators";
            this.buttonViolators.Size = new System.Drawing.Size(340, 45);
            this.buttonViolators.TabIndex = 3;
            this.buttonViolators.Text = "Нарушители";
            this.buttonViolators.UseVisualStyleBackColor = true;
            this.buttonViolators.Click += new System.EventHandler(this.buttonViolators_Click);
            // 
            // buttonDebtors
            // 
            this.buttonDebtors.Location = new System.Drawing.Point(220, 280);
            this.buttonDebtors.Name = "buttonDebtors";
            this.buttonDebtors.Size = new System.Drawing.Size(340, 45);
            this.buttonDebtors.TabIndex = 4;
            this.buttonDebtors.Text = "Должники";
            this.buttonDebtors.UseVisualStyleBackColor = true;
            this.buttonDebtors.Click += new System.EventHandler(this.buttonDebtors_Click);
            // 
            // buttonChargeAll
            // 
            this.buttonChargeAll.Location = new System.Drawing.Point(220, 340);
            this.buttonChargeAll.Name = "buttonChargeAll";
            this.buttonChargeAll.Size = new System.Drawing.Size(340, 45);
            this.buttonChargeAll.TabIndex = 5;
            this.buttonChargeAll.Text = "Списать аренду за день";
            this.buttonChargeAll.UseVisualStyleBackColor = true;
            this.buttonChargeAll.Click += new System.EventHandler(this.buttonChargeAll_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(220, 400);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(340, 45);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 480);
            this.Controls.Add(this.labelTitle);
            this.Controls.Add(this.buttonResidents);
            this.Controls.Add(this.buttonIll);
            this.Controls.Add(this.buttonViolators);
            this.Controls.Add(this.buttonDebtors);
            this.Controls.Add(this.buttonChargeAll);
            this.Controls.Add(this.buttonExit);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Дом престарелых";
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