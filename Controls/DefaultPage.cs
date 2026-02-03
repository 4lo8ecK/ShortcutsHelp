using ShortcutsHelp.src;


namespace ShortcutsHelp
{
    public partial class DefaultPage : UserControl
    {
        const string filename = "data.txt";
        const string app_dir = "ShortcutsHelper";
        const string developer_dir = "4lo8ecK";

        string[] _default_shortcuts;

        private void set_default_shortcuts()
        {
            _default_shortcuts = new string[]
            {
                "Ctrl+C - копировать",
                "Ctrl+X - вырезать",
                "Ctrl+V - вставить",
                "Ctrl+Z - отменить действие",
                "Shift+Alt или Win+Space - смена раскладки клавитуры",
                "Ctrl+Y или Ctrl+Shift+Z - отмена отмены действия :)",
                "Win+P - открыть опции передачи на другие экраны (проекторы)",
                "Alt+Tab - открыть диспетчер окон",
                "Win+Tab - открыть диспетчер рабочих столов",
                "Win+Alt+Space - открыть \"Палитру команд\" (Power Toys)",
                "Alt+Space - открыть \"PowerToys Run\" (Power Toys)",
                "Ctrl+Shift+Esc - открыть \"Диспетчер задач\"",
                "Alt+F4 - закрыть окно",
                "PrintScreen (PrtSc) - сделать скриншот",
                "Ctrl+T - новая вкладка в браузере",
                "Ctrl+W - закрыть вкладку в браузере",
                "Ctrl+Tab - смена вкладки"
            };
        }

        List<string> shortcuts_list = new List<string>();

        public DefaultPage()
        {
            InitializeComponent();
            InitFiles();
        }
        public DefaultPage(string LabelText)
        {
            InitializeComponent();
            InitFiles();
            this.page_label.Text = LabelText;
            UpdateLayoutPanel();
        }

        private void UpdateLayoutPanel()
        {
            this.flowLayoutPanel1.Controls.Clear();
            shortcuts_list = Files.ReadLines(GetFullPath());
            foreach(string txt in shortcuts_list)
            {
                this.flowLayoutPanel1.Controls.Add(new ListElement(txt));
            }
        }

        private string GetFullPath()
        {
            return Path.Combine(
                Files.GetAppDataPath(), developer_dir, app_dir, filename);
        }
        private void InitFiles()
        {
            set_default_shortcuts();
            string dev_dir = Path.Combine(Files.GetAppDataPath(), developer_dir);
            if (!Files.DirExsists(dev_dir)) {
                Files.MkDir(dev_dir);
            }
            string app = Path.Combine(dev_dir, app_dir);
            if (!File.Exists(app))
            {
                Files.MkDir(app);
            }
            string fp = GetFullPath();
            if (!Path.Exists(fp))
            {
                using (StreamWriter sw = File.AppendText(fp))
                {
                    foreach (string line in _default_shortcuts)
                    {
                        sw.WriteLine(line);
                    }
                }
            }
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
