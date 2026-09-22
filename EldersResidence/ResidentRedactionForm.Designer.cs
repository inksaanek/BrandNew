namespace EldersResidence
{
    partial class ResidentRedactionForm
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
            this.labelFirstName = new System.Windows.Forms.Label();
            this.labelLastName = new System.Windows.Forms.Label();
            this.labelPatronymic = new System.Windows.Forms.Label();
            this.labelAge = new System.Windows.Forms.Label();
            this.labelRoom = new System.Windows.Forms.Label();
            this.labelBalance = new System.Windows.Forms.Label();
            this.labelHealth = new System.Windows.Forms.Label();
            this.labelWarnings = new System.Windows.Forms.Label();
            this.labelWarningType = new System.Windows.Forms.Label();
            this.labelWarningMessage = new System.Windows.Forms.Label();
            this.labelIllnesses = new System.Windows.Forms.Label();
            this.labelIllness = new System.Windows.Forms.Label();
            this.labelTreatment = new System.Windows.Forms.Label();
            this.textBoxFirstName = new System.Windows.Forms.TextBox();
            this.textBoxLastName = new System.Windows.Forms.TextBox();
            this.textBoxPatronymic = new System.Windows.Forms.TextBox();
            this.numericAge = new System.Windows.Forms.NumericUpDown();
            this.numericRoom = new System.Windows.Forms.NumericUpDown();
            this.numericBalance = new System.Windows.Forms.NumericUpDown();
            this.numericHealth = new System.Windows.Forms.NumericUpDown();
            this.comboBoxWarningType = new System.Windows.Forms.ComboBox();
            this.textBoxWarningMessage = new System.Windows.Forms.TextBox();
            this.listBoxWarnings = new System.Windows.Forms.ListBox();
            this.buttonAddWarning = new System.Windows.Forms.Button();
            this.buttonDeleteWarning = new System.Windows.Forms.Button();
            this.comboBoxIllness = new System.Windows.Forms.ComboBox();
            this.textBoxTreatment = new System.Windows.Forms.TextBox();
            this.listBoxIllnesses = new System.Windows.Forms.ListBox();
            this.buttonAddIllness = new System.Windows.Forms.Button();
            this.buttonDeleteIllness = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numericAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBalance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHealth)).BeginInit();
            this.SuspendLayout();

            // labelFirstName
            this.labelFirstName.AutoSize = true;
            this.labelFirstName.Location = new System.Drawing.Point(20, 20);
            this.labelFirstName.Name = "labelFirstName";
            this.labelFirstName.Size = new System.Drawing.Size(36, 16);
            this.labelFirstName.TabIndex = 0;
            this.labelFirstName.Text = "Имя:";

            // labelLastName
            this.labelLastName.AutoSize = true;
            this.labelLastName.Location = new System.Drawing.Point(20, 55);
            this.labelLastName.Name = "labelLastName";
            this.labelLastName.Size = new System.Drawing.Size(69, 16);
            this.labelLastName.TabIndex = 1;
            this.labelLastName.Text = "Фамилия:";

            // labelPatronymic
            this.labelPatronymic.AutoSize = true;
            this.labelPatronymic.Location = new System.Drawing.Point(20, 90);
            this.labelPatronymic.Name = "labelPatronymic";
            this.labelPatronymic.Size = new System.Drawing.Size(73, 16);
            this.labelPatronymic.TabIndex = 2;
            this.labelPatronymic.Text = "Отчество:";

            // labelAge
            this.labelAge.AutoSize = true;
            this.labelAge.Location = new System.Drawing.Point(20, 125);
            this.labelAge.Name = "labelAge";
            this.labelAge.Size = new System.Drawing.Size(65, 16);
            this.labelAge.TabIndex = 3;
            this.labelAge.Text = "Возраст:";

            // labelRoom
            this.labelRoom.AutoSize = true;
            this.labelRoom.Location = new System.Drawing.Point(20, 160);
            this.labelRoom.Name = "labelRoom";
            this.labelRoom.Size = new System.Drawing.Size(66, 16);
            this.labelRoom.TabIndex = 4;
            this.labelRoom.Text = "Комната:";

            // labelBalance
            this.labelBalance.AutoSize = true;
            this.labelBalance.Location = new System.Drawing.Point(20, 195);
            this.labelBalance.Name = "labelBalance";
            this.labelBalance.Size = new System.Drawing.Size(59, 16);
            this.labelBalance.TabIndex = 5;
            this.labelBalance.Text = "Баланс:";

            // labelHealth
            this.labelHealth.AutoSize = true;
            this.labelHealth.Location = new System.Drawing.Point(20, 230);
            this.labelHealth.Name = "labelHealth";
            this.labelHealth.Size = new System.Drawing.Size(74, 16);
            this.labelHealth.TabIndex = 6;
            this.labelHealth.Text = "Здоровье:";

            // textBoxFirstName
            this.textBoxFirstName.Location = new System.Drawing.Point(140, 20);
            this.textBoxFirstName.Name = "textBoxFirstName";
            this.textBoxFirstName.Size = new System.Drawing.Size(220, 22);
            this.textBoxFirstName.TabIndex = 7;

            // textBoxLastName
            this.textBoxLastName.Location = new System.Drawing.Point(140, 55);
            this.textBoxLastName.Name = "textBoxLastName";
            this.textBoxLastName.Size = new System.Drawing.Size(220, 22);
            this.textBoxLastName.TabIndex = 8;

            // textBoxPatronymic
            this.textBoxPatronymic.Location = new System.Drawing.Point(140, 90);
            this.textBoxPatronymic.Name = "textBoxPatronymic";
            this.textBoxPatronymic.Size = new System.Drawing.Size(220, 22);
            this.textBoxPatronymic.TabIndex = 9;

            // numericAge
            this.numericAge.Location = new System.Drawing.Point(140, 125);
            this.numericAge.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numericAge.Name = "numericAge";
            this.numericAge.Size = new System.Drawing.Size(220, 22);
            this.numericAge.TabIndex = 10;

            // numericRoom
            this.numericRoom.Location = new System.Drawing.Point(140, 160);
            this.numericRoom.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            this.numericRoom.Name = "numericRoom";
            this.numericRoom.Size = new System.Drawing.Size(220, 22);
            this.numericRoom.TabIndex = 11;

            // numericBalance
            this.numericBalance.Location = new System.Drawing.Point(140, 195);
            this.numericBalance.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numericBalance.Minimum = new decimal(new int[] { 1000000, 0, 0, -2147483648 });
            this.numericBalance.Name = "numericBalance";
            this.numericBalance.Size = new System.Drawing.Size(220, 22);
            this.numericBalance.TabIndex = 12;

            // numericHealth
            this.numericHealth.Location = new System.Drawing.Point(140, 230);
            this.numericHealth.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numericHealth.Name = "numericHealth";
            this.numericHealth.Size = new System.Drawing.Size(220, 22);
            this.numericHealth.TabIndex = 13;

            // labelWarnings
            this.labelWarnings.AutoSize = true;
            this.labelWarnings.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.labelWarnings.Location = new System.Drawing.Point(20, 280);
            this.labelWarnings.Name = "labelWarnings";
            this.labelWarnings.Size = new System.Drawing.Size(130, 18);
            this.labelWarnings.TabIndex = 14;
            this.labelWarnings.Text = "Предупреждения";

            // labelWarningType
            this.labelWarningType.AutoSize = true;
            this.labelWarningType.Location = new System.Drawing.Point(20, 315);
            this.labelWarningType.Name = "labelWarningType";
            this.labelWarningType.Size = new System.Drawing.Size(37, 16);
            this.labelWarningType.TabIndex = 15;
            this.labelWarningType.Text = "Тип:";

            // comboBoxWarningType
            this.comboBoxWarningType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxWarningType.Location = new System.Drawing.Point(140, 312);
            this.comboBoxWarningType.Name = "comboBoxWarningType";
            this.comboBoxWarningType.Size = new System.Drawing.Size(220, 24);
            this.comboBoxWarningType.TabIndex = 16;

            // labelWarningMessage
            this.labelWarningMessage.AutoSize = true;
            this.labelWarningMessage.Location = new System.Drawing.Point(20, 350);
            this.labelWarningMessage.Name = "labelWarningMessage";
            this.labelWarningMessage.Size = new System.Drawing.Size(82, 16);
            this.labelWarningMessage.TabIndex = 17;
            this.labelWarningMessage.Text = "Сообщение:";

            // textBoxWarningMessage
            this.textBoxWarningMessage.Location = new System.Drawing.Point(140, 347);
            this.textBoxWarningMessage.Name = "textBoxWarningMessage";
            this.textBoxWarningMessage.Size = new System.Drawing.Size(220, 22);
            this.textBoxWarningMessage.TabIndex = 18;

            // buttonAddWarning
            this.buttonAddWarning.Location = new System.Drawing.Point(380, 312);
            this.buttonAddWarning.Name = "buttonAddWarning";
            this.buttonAddWarning.Size = new System.Drawing.Size(120, 30);
            this.buttonAddWarning.TabIndex = 19;
            this.buttonAddWarning.Text = "Добавить";
            this.buttonAddWarning.UseVisualStyleBackColor = true;
            this.buttonAddWarning.Click += new System.EventHandler(this.buttonAddWarning_Click);

            // listBoxWarnings
            this.listBoxWarnings.FormattingEnabled = true;
            this.listBoxWarnings.ItemHeight = 16;
            this.listBoxWarnings.Location = new System.Drawing.Point(380, 347);
            this.listBoxWarnings.Name = "listBoxWarnings";
            this.listBoxWarnings.Size = new System.Drawing.Size(320, 84);
            this.listBoxWarnings.TabIndex = 20;

            // buttonDeleteWarning
            this.buttonDeleteWarning.Location = new System.Drawing.Point(380, 440);
            this.buttonDeleteWarning.Name = "buttonDeleteWarning";
            this.buttonDeleteWarning.Size = new System.Drawing.Size(120, 30);
            this.buttonDeleteWarning.TabIndex = 21;
            this.buttonDeleteWarning.Text = "Удалить";
            this.buttonDeleteWarning.UseVisualStyleBackColor = true;
            this.buttonDeleteWarning.Click += new System.EventHandler(this.buttonDeleteWarning_Click);

            // labelIllnesses
            this.labelIllnesses.AutoSize = true;
            this.labelIllnesses.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.labelIllnesses.Location = new System.Drawing.Point(20, 500);
            this.labelIllnesses.Name = "labelIllnesses";
            this.labelIllnesses.Size = new System.Drawing.Size(160, 18);
            this.labelIllnesses.TabIndex = 22;
            this.labelIllnesses.Text = "Болезни и лечение";

            // labelIllness
            this.labelIllness.AutoSize = true;
            this.labelIllness.Location = new System.Drawing.Point(20, 535);
            this.labelIllness.Name = "labelIllness";
            this.labelIllness.Size = new System.Drawing.Size(62, 16);
            this.labelIllness.TabIndex = 23;
            this.labelIllness.Text = "Болезнь:";

            // comboBoxIllness
            this.comboBoxIllness.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxIllness.Location = new System.Drawing.Point(140, 532);
            this.comboBoxIllness.Name = "comboBoxIllness";
            this.comboBoxIllness.Size = new System.Drawing.Size(220, 24);
            this.comboBoxIllness.TabIndex = 24;

            // labelTreatment
            this.labelTreatment.AutoSize = true;
            this.labelTreatment.Location = new System.Drawing.Point(20, 570);
            this.labelTreatment.Name = "labelTreatment";
            this.labelTreatment.Size = new System.Drawing.Size(62, 16);
            this.labelTreatment.TabIndex = 25;
            this.labelTreatment.Text = "Лечение:";

            // textBoxTreatment
            this.textBoxTreatment.Location = new System.Drawing.Point(140, 567);
            this.textBoxTreatment.Name = "textBoxTreatment";
            this.textBoxTreatment.Size = new System.Drawing.Size(220, 22);
            this.textBoxTreatment.TabIndex = 26;

            // buttonAddIllness
            this.buttonAddIllness.Location = new System.Drawing.Point(380, 532);
            this.buttonAddIllness.Name = "buttonAddIllness";
            this.buttonAddIllness.Size = new System.Drawing.Size(120, 30);
            this.buttonAddIllness.TabIndex = 27;
            this.buttonAddIllness.Text = "Добавить";
            this.buttonAddIllness.UseVisualStyleBackColor = true;
            this.buttonAddIllness.Click += new System.EventHandler(this.buttonAddIllness_Click);

            // listBoxIllnesses
            this.listBoxIllnesses.FormattingEnabled = true;
            this.listBoxIllnesses.ItemHeight = 16;
            this.listBoxIllnesses.Location = new System.Drawing.Point(380, 567);
            this.listBoxIllnesses.Name = "listBoxIllnesses";
            this.listBoxIllnesses.Size = new System.Drawing.Size(320, 84);
            this.listBoxIllnesses.TabIndex = 28;

            // buttonDeleteIllness
            this.buttonDeleteIllness.Location = new System.Drawing.Point(380, 660);
            this.buttonDeleteIllness.Name = "buttonDeleteIllness";
            this.buttonDeleteIllness.Size = new System.Drawing.Size(120, 30);
            this.buttonDeleteIllness.TabIndex = 29;
            this.buttonDeleteIllness.Text = "Удалить";
            this.buttonDeleteIllness.UseVisualStyleBackColor = true;
            this.buttonDeleteIllness.Click += new System.EventHandler(this.buttonDeleteIllness_Click);

            // buttonSave
            this.buttonSave.Location = new System.Drawing.Point(20, 720);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(200, 50);
            this.buttonSave.TabIndex = 30;
            this.buttonSave.Text = "Сохранить";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);

            // buttonCancel
            this.buttonCancel.Location = new System.Drawing.Point(500, 720);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(200, 50);
            this.buttonCancel.TabIndex = 31;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);

            // ResidentRedactionForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(720, 790);
            this.Controls.Add(this.labelFirstName);
            this.Controls.Add(this.labelLastName);
            this.Controls.Add(this.labelPatronymic);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.labelRoom);
            this.Controls.Add(this.labelBalance);
            this.Controls.Add(this.labelHealth);
            this.Controls.Add(this.textBoxFirstName);
            this.Controls.Add(this.textBoxLastName);
            this.Controls.Add(this.textBoxPatronymic);
            this.Controls.Add(this.numericAge);
            this.Controls.Add(this.numericRoom);
            this.Controls.Add(this.numericBalance);
            this.Controls.Add(this.numericHealth);
            this.Controls.Add(this.labelWarnings);
            this.Controls.Add(this.labelWarningType);
            this.Controls.Add(this.comboBoxWarningType);
            this.Controls.Add(this.labelWarningMessage);
            this.Controls.Add(this.textBoxWarningMessage);
            this.Controls.Add(this.buttonAddWarning);
            this.Controls.Add(this.listBoxWarnings);
            this.Controls.Add(this.buttonDeleteWarning);
            this.Controls.Add(this.labelIllnesses);
            this.Controls.Add(this.labelIllness);
            this.Controls.Add(this.comboBoxIllness);
            this.Controls.Add(this.labelTreatment);
            this.Controls.Add(this.textBoxTreatment);
            this.Controls.Add(this.buttonAddIllness);
            this.Controls.Add(this.listBoxIllnesses);
            this.Controls.Add(this.buttonDeleteIllness);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonCancel);
            this.Name = "ResidentRedactionForm";
            this.Text = "Житель";
            ((System.ComponentModel.ISupportInitialize)(this.numericAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericRoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericBalance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericHealth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.Label labelPatronymic;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.Label labelRoom;
        private System.Windows.Forms.Label labelBalance;
        private System.Windows.Forms.Label labelHealth;
        private System.Windows.Forms.Label labelWarnings;
        private System.Windows.Forms.Label labelWarningType;
        private System.Windows.Forms.Label labelWarningMessage;
        private System.Windows.Forms.Label labelIllnesses;
        private System.Windows.Forms.Label labelIllness;
        private System.Windows.Forms.Label labelTreatment;
        private System.Windows.Forms.TextBox textBoxFirstName;
        private System.Windows.Forms.TextBox textBoxLastName;
        private System.Windows.Forms.TextBox textBoxPatronymic;
        private System.Windows.Forms.NumericUpDown numericAge;
        private System.Windows.Forms.NumericUpDown numericRoom;
        private System.Windows.Forms.NumericUpDown numericBalance;
        private System.Windows.Forms.NumericUpDown numericHealth;
        private System.Windows.Forms.ComboBox comboBoxWarningType;
        private System.Windows.Forms.TextBox textBoxWarningMessage;
        private System.Windows.Forms.ListBox listBoxWarnings;
        private System.Windows.Forms.Button buttonAddWarning;
        private System.Windows.Forms.Button buttonDeleteWarning;
        private System.Windows.Forms.ComboBox comboBoxIllness;
        private System.Windows.Forms.TextBox textBoxTreatment;
        private System.Windows.Forms.ListBox listBoxIllnesses;
        private System.Windows.Forms.Button buttonAddIllness;
        private System.Windows.Forms.Button buttonDeleteIllness;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }
}