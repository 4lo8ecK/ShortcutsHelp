namespace ShortcutsHelp
{
    partial class ListElement
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            MainLabel = new Label();
            SuspendLayout();
            // 
            // MainLabel
            // 
            MainLabel.AutoSize = true;
            MainLabel.Font = new Font("Segoe UI Variable Display Semib", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            MainLabel.Location = new Point(5, 5);
            MainLabel.Name = "MainLabel";
            MainLabel.Size = new Size(163, 21);
            MainLabel.TabIndex = 0;
            MainLabel.Text = "Ctrl+C - Копировать";
            // 
            // ListElement
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            BackColor = SystemColors.ButtonHighlight;
            Controls.Add(MainLabel);
            MinimumSize = new Size(0, 32);
            Name = "ListElement";
            Size = new Size(433, 32);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label MainLabel;
    }
}
