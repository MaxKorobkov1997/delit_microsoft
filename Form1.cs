using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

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
            comboBox1.SelectedIndex = 0;
            spisok_vicrosoft();
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            
        }
        private async void spisok_vicrosoft()
        {
            button1.Enabled = false; // если есть кнопка, блокируйте её на время загрузки
            listBox1.Items.Clear();
            string cmd;
            if (comboBox1.Text == "Текущий пользователь")
                cmd = "-NoProfile -Command \"Get-AppxPackage | Select-Object -ExpandProperty Name\"";
            else
                cmd = "-NoProfile -Command \"Get-AppxPackage -AllUsers | Select-Object -ExpandProperty Name\"";
            try
            {
                string output = await Task.Run(() =>
                {
                    var psi = new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = cmd,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };

                    using var process = Process.Start(psi)!;
                    var errorTask = process.StandardError.ReadToEndAsync();
                    string outText = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();
                    string errText = errorTask.Result;

                    if (process.ExitCode != 0 || !string.IsNullOrWhiteSpace(errText))
                        throw new Exception(errText.Length > 0 ? errText : $"Код выхода: {process.ExitCode}");

                    return outText;
                });

                foreach (string line in output.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string trimmed = line.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                        listBox1.Items.Add(trimmed);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при получении списка: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true;
                SaveInitialItems();
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is not string packageName || string.IsNullOrWhiteSpace(packageName))
            {
                MessageBox.Show("Выберите пакет в списке.", "Нет выбора",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var confirm = MessageBox.Show(
        $"Удалить пакет \"{packageName}\"?",
        "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;
            button1.Enabled = false;
            string cmd;
            if (comboBox1.Text == "Текущий пользователь")
                cmd = $"/command Get-AppxPackage '{packageName}' | Remove-AppxPackage";
            else
                cmd = "-NoProfile -ExecutionPolicy Bypass -Command " +
                    "\"[Console]::OutputEncoding=[System.Text.Encoding]::UTF8; " +
                    $"Get-AppxPackage -AllUsers -Name *{packageName}* | " +
                    "Remove-AppxPackage -AllUsers\"";
            try
            {
                string result = await Task.Run(() =>
                {
                    Process process = Process.Start(new ProcessStartInfo
                    {
                        FileName = "powershell",
                        Arguments = cmd,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    });
                    string output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEndAsync();
                    process.WaitForExit();   // <-- ключевой момент: ждём завершения

                    if (process.ExitCode != 0 || !string.IsNullOrWhiteSpace(error.Result))
                        return "Ошибка:\n" + (error.Result.Length > 0 ? error : $"код выхода {process.ExitCode}");
                    return output.Length > 0 ? output : "Пакет удалён.";
                });
                MessageBox.Show(result, "Результат", MessageBoxButtons.OK,
                result.StartsWith("Ошибка") ? MessageBoxIcon.Error : MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось запустить процесс: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true;
                spisok_vicrosoft();
                SearchAndFilterItems(textBox1.Text);
            }

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            spisok_vicrosoft();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            SearchAndFilterItems(textBox1.Text);
        }

        // Поле уровня класса для хранения всех исходных элементов списка
        private List<object> _allItems = new List<object>();

        // Вызовите этот метод один раз после первоначальной загрузки данных в listBox1
        private void SaveInitialItems()
        {
            _allItems = listBox1.Items.Cast<object>().ToList();
        }

        private void SearchAndFilterItems(string searchText)
        {
            // Снимаем текущее выделение
            listBox1.ClearSelected();

            // Начинаем массовое обновление, чтобы список не мерцал при перерисовке
            listBox1.BeginUpdate();
            listBox1.Items.Clear();

            if (string.IsNullOrEmpty(searchText))
            {
                // Если строка поиска пуста, возвращаем все исходные элементы
               listBox1.Items.AddRange(_allItems.ToArray());
            }
            else
            {
                // Фильтруем элементы без учета регистра
                foreach (var item in _allItems)
                {
                    if (item != null && item.ToString().IndexOf(searchText, StringComparison.OrdinalIgnoreCase) != -1)
                    {
                        listBox1.Items.Add(item);
                    }
                }
            }

            listBox1.EndUpdate();
        }

    }
}
