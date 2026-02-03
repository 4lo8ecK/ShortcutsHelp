using ShortcutsHelp;
using ShortcutsHelp.src;

namespace ShortcutsHelp
{
    public partial class MainWin : Form
    {
        DefaultPage page;

        public MainWin()
        {
            InitializeComponent();
            LoadDefaultPage();
        }



        public void LoadDefaultPage()
        {
            page = new DefaultPage("Список горячих клавиш");
            page.Dock = DockStyle.Fill;
            this.page_panel.Controls.Add(page);
        }

        private void CloseBtn_click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void up_panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Win32Funcs.DragWindow(this);
            }
        }
    }
}
