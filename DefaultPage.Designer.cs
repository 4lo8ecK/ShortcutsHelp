namespace ShortcutsHelp
{
    partial class DefaultPage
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
            panel1 = new Panel();
            page_label = new Label();
            page_main_panel = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1.SuspendLayout();
            page_main_panel.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(page_label);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(789, 28);
            panel1.TabIndex = 0;
            panel1.MouseDown += up_panel_down;
            // 
            // page_label
            // 
            page_label.AutoSize = true;
            page_label.Font = new Font("Segoe UI Variable Text Semibold", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            page_label.Location = new Point(12, 2);
            page_label.Name = "page_label";
            page_label.Size = new Size(179, 20);
            page_label.TabIndex = 0;
            page_label.Text = "Список горячих клавиш";
            page_label.MouseDown += up_panel_down;
            // 
            // page_main_panel
            // 
            page_main_panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            page_main_panel.BackColor = SystemColors.ControlLight;
            page_main_panel.Controls.Add(flowLayoutPanel1);
            page_main_panel.Location = new Point(38, 47);
            page_main_panel.Name = "page_main_panel";
            page_main_panel.Size = new Size(711, 396);
            page_main_panel.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.BackColor = SystemColors.Control;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(711, 396);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // DefaultPage
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Transparent;
            Controls.Add(panel1);
            Controls.Add(page_main_panel);
            Name = "DefaultPage";
            Size = new Size(789, 446);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            page_main_panel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label page_label;
        private Panel page_main_panel;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
