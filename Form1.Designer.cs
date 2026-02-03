namespace ShortcutsHelp
{
    partial class MainWin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWin));
            Close_btn = new Button();
            panel1 = new Panel();
            AppName_lbl = new Label();
            page_panel = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Close_btn
            // 
            Close_btn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Close_btn.BackColor = SystemColors.ButtonFace;
            Close_btn.FlatStyle = FlatStyle.System;
            Close_btn.Location = new Point(678, 7);
            Close_btn.Name = "Close_btn";
            Close_btn.Size = new Size(104, 36);
            Close_btn.TabIndex = 0;
            Close_btn.Text = "Закрыть";
            Close_btn.UseVisualStyleBackColor = false;
            Close_btn.Click += CloseBtn_click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.ButtonFace;
            panel1.Controls.Add(AppName_lbl);
            panel1.Controls.Add(Close_btn);
            panel1.Location = new Point(0, 574);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 50);
            panel1.TabIndex = 1;
            panel1.MouseDown += up_panel_MouseDown;
            // 
            // AppName_lbl
            // 
            AppName_lbl.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            AppName_lbl.BackColor = Color.Transparent;
            AppName_lbl.Font = new Font("Segoe UI Variable Display", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            AppName_lbl.Location = new Point(12, 10);
            AppName_lbl.Name = "AppName_lbl";
            AppName_lbl.Size = new Size(341, 31);
            AppName_lbl.TabIndex = 1;
            AppName_lbl.Text = "Шпаргалки для Горячих Клавиш";
            AppName_lbl.TextAlign = ContentAlignment.MiddleLeft;
            AppName_lbl.MouseDown += up_panel_MouseDown;
            // 
            // page_panel
            // 
            page_panel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            page_panel.BackColor = Color.Transparent;
            page_panel.Location = new Point(0, 0);
            page_panel.Margin = new Padding(0);
            page_panel.Name = "page_panel";
            page_panel.Size = new Size(794, 584);
            page_panel.TabIndex = 2;
            // 
            // MainWin
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Control;
            ClientSize = new Size(794, 624);
            ControlBox = false;
            Controls.Add(panel1);
            Controls.Add(page_panel);
            Font = new Font("Segoe UI Variable Text Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(530, 350);
            Name = "MainWin";
            StartPosition = FormStartPosition.CenterScreen;
            MouseDown += up_panel_MouseDown;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button Close_btn;
        private Panel panel1;
        private Label AppName_lbl;
        private Panel page_panel;
    }
}
