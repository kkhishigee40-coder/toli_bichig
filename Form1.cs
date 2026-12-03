using System.Runtime.InteropServices;
using System.Text.Json;

namespace toli_bichig
{
    public partial class Form1 : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        public record WordRow(int Id, string En, string Mn, string Ru);
        public record SaveData(List<WordRow> Words, List<string> Saved);

        private readonly List<WordRow> words = new();
        private readonly List<string> savedWords = new();
        private int nextId = 1;

        private static readonly string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "toli_bichig");
        private static readonly string DataFile = Path.Combine(DataDir, "data.json");

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        public Form1() => InitializeComponent();

        private void Form1_Load(object sender, EventArgs e)
        {
            SendMessage(txtSearch.Handle, EM_SETCUEBANNER, 1, "Хайх үг...");
            dgvSaved.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSaved.EnableHeadersVisualStyles = false;
            dgvSaved.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(198, 239, 173);
            dgvSaved.ColumnHeadersDefaultCellStyle.ForeColor = Color.SeaGreen;

            if (!LoadFromDisk()) SeedOneToTen();

            cmbLang.SelectedIndexChanged += (_, _) => RenderWords();
            dgvWords.SelectionChanged += DgvWords_SelectionChanged;
            btnAdd.Click += (_, _) => AddWord();
            btnEdit.Click += (_, _) => EditWord();
            btnDelete.Click += (_, _) => DeleteWord();
            btnClear.Click += (_, _) => ClearAll();
            btnSave.Click += (_, _) => SaveWord();

            if (cmbLang.Items.Count > 0) cmbLang.SelectedIndex = 0;
            RenderWords();
            RenderSaved();
        }

        private void DgvWords_SelectionChanged(object? sender, EventArgs e) => FillInputs();

        // ---------- Файлд хадгалах / унших ----------
        private void SaveToDisk()
        {
            try
            {
                Directory.CreateDirectory(DataDir);
                string json = JsonSerializer.Serialize(new SaveData(words, savedWords), JsonOpts);
                File.WriteAllText(DataFile, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Хадгалахад алдаа гарлаа: " + ex.Message);
            }
        }

        private bool LoadFromDisk()
        {
            try
            {
                if (!File.Exists(DataFile)) return false;
                var data = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(DataFile));
                if (data == null || data.Words == null) return false;

                words.Clear();
                words.AddRange(data.Words);
                savedWords.Clear();
                if (data.Saved != null) savedWords.AddRange(data.Saved);
                nextId = words.Count == 0 ? 1 : words.Max(w => w.Id) + 1;
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ---------- Анхны өгөгдөл ----------
        private void SeedOneToTen()
        {
            (string en, string mn, string ru)[] items =
            [
                ("one", "нэг", "один"),
                ("two", "хоёр", "два"),
                ("three", "гурав", "три"),
                ("four", "дөрөв", "четыре"),
                ("five", "тав", "пять"),
                ("six", "зургаа", "шесть"),
                ("seven", "долоо", "семь"),
                ("eight", "найм", "восемь"),
                ("nine", "ес", "девять"),
                ("ten", "арав", "десять")
            ];

            words.Clear();
            nextId = 1;
            foreach (var (en, mn, ru) in items)
                words.Add(new WordRow(nextId++, en, mn, ru));
        }

        // ---------- Харуулах ----------
        private void RenderWords()
        {
            string q = txtSearch.Text.Trim();
            int lang = cmbLang.SelectedIndex;
            dgvWords.Rows.Clear();

            foreach (var w in words)
            {
                bool match = string.IsNullOrEmpty(q) ||
                    ((lang <= 0 || lang == 1) && w.En.Contains(q, StringComparison.CurrentCultureIgnoreCase)) ||
                    ((lang <= 0 || lang == 2) && w.Mn.Contains(q, StringComparison.CurrentCultureIgnoreCase)) ||
                    ((lang <= 0 || lang == 3) && w.Ru.Contains(q, StringComparison.CurrentCultureIgnoreCase));

                if (match) dgvWords.Rows.Add(w.Id, w.En, w.Mn, w.Ru);
            }
            UpdateStatus();
        }

        private void RenderSaved()
        {
            dgvSaved.Rows.Clear();
            foreach (var s in savedWords) dgvSaved.Rows.Add(s);
            lbl1.Visible = savedWords.Count == 0;
            UpdateStatus();
        }

        private void UpdateStatus() =>
            lblStatus.Text = $"Нийт: {words.Count} үг · Санасан: {savedWords.Count}";

        private void FillInputs()
        {
            if (dgvWords.CurrentRow == null) return;
            txtEn.Text = dgvWords.CurrentRow.Cells["colEn"].Value?.ToString() ?? "";
            txtMn.Text = dgvWords.CurrentRow.Cells["colMn"].Value?.ToString() ?? "";
            txtRu.Text = dgvWords.CurrentRow.Cells["colRu"].Value?.ToString() ?? "";
        }

        private int SelectedId() =>
            dgvWords.CurrentRow == null ? -1 : Convert.ToInt32(dgvWords.CurrentRow.Cells["colNo"].Value);

        // ---------- Үйлдлүүд ----------
        private void AddWord()
        {
            string en = txtEn.Text.Trim(), mn = txtMn.Text.Trim(), ru = txtRu.Text.Trim();
            if (en == "" && mn == "" && ru == "") { MessageBox.Show("Үгээ оруулна уу."); return; }

            words.Add(new WordRow(nextId++, en, mn, ru));
            SaveToDisk();
            txtEn.Clear(); txtMn.Clear(); txtRu.Clear();
            RenderWords();
        }

        private void EditWord()
        {
            int id = SelectedId();
            int idx = words.FindIndex(x => x.Id == id);
            if (idx < 0) { MessageBox.Show("Засах мөрөө сонгоно уу."); return; }

            words[idx] = new WordRow(id, txtEn.Text.Trim(), txtMn.Text.Trim(), txtRu.Text.Trim());
            SaveToDisk();
            RenderWords();
        }

        private void DeleteWord()
        {
            int id = SelectedId();
            int idx = words.FindIndex(x => x.Id == id);
            if (idx < 0) { MessageBox.Show("Устгах мөрөө сонгоно уу."); return; }

            words.RemoveAt(idx);
            SaveToDisk();
            RenderWords();
        }

        private void ClearAll()
        {
            dgvWords.SelectionChanged -= DgvWords_SelectionChanged;

            txtEn.Clear();
            txtMn.Clear();
            txtRu.Clear();
            txtSearch.Clear();

            dgvWords.CurrentCell = null;
            dgvWords.ClearSelection();
            dgvSaved.ClearSelection();

            if (cmbLang.Items.Count > 0) cmbLang.SelectedIndex = 0;

            RenderWords();
            dgvWords.SelectionChanged += DgvWords_SelectionChanged;
            txtEn.Focus();
        }

        private void SaveWord()
        {
            if (dgvWords.CurrentRow == null) { MessageBox.Show("Санах үгээ сонгоно уу."); return; }
            string en = dgvWords.CurrentRow.Cells["colEn"].Value?.ToString() ?? "";
            string mn = dgvWords.CurrentRow.Cells["colMn"].Value?.ToString() ?? "";
            string ru = dgvWords.CurrentRow.Cells["colRu"].Value?.ToString() ?? "";
            string entry = $"{en} - {mn} - {ru}";

            if (!savedWords.Contains(entry))
            {
                savedWords.Add(entry);
                SaveToDisk();
                RenderSaved();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e) => RenderWords();

        private void button1_Click(object sender, EventArgs e)
        {
            string aboutText =
                "Толь бичиг\n" +
                "Хувилбар: 1.0.0.0\n\n" +
                "Англи – Монгол – Орос толь бичиг.\n\n" +
                "Оюутны код: M.IT24D009\n" +
                "Оюутан: Б.Хишигжаргал\n" +
                "Copyright © 2026";

            MessageBox.Show(
                aboutText,
                "Програмын тухай",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}