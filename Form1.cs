using System.Diagnostics;

namespace delit_microsoft
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            spisok_vicrosoft();
        }

        private void spisok_vicrosoft()
        {
            Process process = Process.Start(new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = "/command get-appxpackage | ft name",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true
            });
            listBox1.Items.Clear();
            foreach (string line in process.StandardOutput.ReadToEnd().Split('\n'))
            {
                string trimmed = line.TrimEnd('\r').Trim();
                if (!string.IsNullOrEmpty(trimmed))
                    listBox1.Items.Add(trimmed);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string packageName = listBox1.SelectedItem.ToString()!;
            var confirm = MessageBox.Show(
        $"Удалить пакет \"{packageName}\"?",
        "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            Process process = Process.Start(new ProcessStartInfo
            {
                FileName = "powershell",
                Arguments = $"/command Get-AppxPackage '{packageName}' | Remove-AppxPackage",
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            });
            string output = process.StandardOutput.ReadToEnd();
            string error = process.StandardError.ReadToEnd();
            process.WaitForExit();   // <-- ключевой момент: ждём завершения

            if (!string.IsNullOrWhiteSpace(error))
                MessageBox.Show("Ошибка:\n" + error);
            spisok_vicrosoft();
        }
    }
}
