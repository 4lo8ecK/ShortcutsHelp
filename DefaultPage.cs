using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShortcutsHelp.src;

namespace ShortcutsHelp
{
    public partial class DefaultPage : UserControl
    {
        public DefaultPage()
        {
            InitializeComponent();
        }
        public DefaultPage(string LabelText)
        {
            InitializeComponent();
            this.page_label.Text = LabelText;
        }



        // Move the window
        private void up_panel_down(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && this.ParentForm != null)
            {
                Win32Funcs.DragWindow(this.ParentForm);
            }
        }

    }
}
