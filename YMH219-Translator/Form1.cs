namespace YMH219_Translator;

public partial class Form1 : Form
{
    private static readonly Language[] Languages =
    {
        new("Türkçe", "tr"), new("İngilizce", "en"), new("Almanca", "de"),
        new("Fransızca", "fr"), new("İspanyolca", "es"), new("İtalyanca", "it"),
        new("Rusça", "ru"), new("Arapça", "ar")
    };

    private static readonly string HistoryFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "YMH219-Translator", "history.txt");

    private readonly TranslationService service = new();
    private CancellationTokenSource? cts;

    private readonly ComboBox cmbFrom = new();
    private readonly ComboBox cmbTo = new();
    private readonly Button btnSwap = new();
    private readonly TextBox txtSource = new();
    private readonly TextBox txtResult = new();
    private readonly Button btnTranslate = new();
    private readonly Button btnClear = new();
    private readonly ListBox lstHistory = new();
    private readonly Label lblStatus = new();

    public Form1()
    {
        InitializeComponent();

        Text = "Çok Dilli Çeviri - YMH219";
        ClientSize = new Size(820, 560);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        BuildUi();
        LoadHistory();
        SetStatus("● Hazır", Color.Gray);

        FormClosing += (s, e) => { cts?.Cancel(); service.Dispose(); };
    }

    private void BuildUi()
    {
        cmbFrom.SetBounds(10, 12, 170, 28);
        cmbTo.SetBounds(260, 12, 170, 28);
        foreach (var c in new[] { cmbFrom, cmbTo })
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.Items.AddRange(Languages);
        }
        cmbFrom.SelectedIndex = 1;   // İngilizce
        cmbTo.SelectedIndex = 0;     // Türkçe

        btnSwap.Text = "⇄";
        btnSwap.SetBounds(190, 10, 60, 30);
        btnSwap.Click += BtnSwap_Click;

        txtSource.SetBounds(10, 50, 400, 180);
        txtSource.Multiline = true;
        txtSource.ScrollBars = ScrollBars.Vertical;
        txtSource.PlaceholderText = "Çevrilecek metni yazın (en fazla 500 karakter)...";

        txtResult.SetBounds(420, 50, 390, 180);
        txtResult.Multiline = true;
        txtResult.ScrollBars = ScrollBars.Vertical;
        txtResult.ReadOnly = true;

        btnTranslate.Text = "Çevir";
        btnTranslate.SetBounds(10, 240, 120, 34);
        btnTranslate.Click += BtnTranslate_Click;

        btnClear.Text = "Temizle";
        btnClear.SetBounds(140, 240, 100, 34);
        btnClear.Click += (s, e) => { txtSource.Clear(); txtResult.Clear(); };

        lblStatus.SetBounds(260, 246, 550, 26);
        lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        var lblHistory = new Label { Text = "Çeviri geçmişi", AutoSize = true, Location = new Point(10, 290) };
        lstHistory.SetBounds(10, 312, 800, 240);
        lstHistory.HorizontalScrollbar = true;

        Controls.AddRange(new Control[]
        {
            cmbFrom, btnSwap, cmbTo, txtSource, txtResult,
            btnTranslate, btnClear, lblStatus, lblHistory, lstHistory
        });
    }

    private void BtnSwap_Click(object? sender, EventArgs e)
    {
        int tmp = cmbFrom.SelectedIndex;
        cmbFrom.SelectedIndex = cmbTo.SelectedIndex;
        cmbTo.SelectedIndex = tmp;
    }

    private async void BtnTranslate_Click(object? sender, EventArgs e)
    {
        string text = txtSource.Text.Trim();
        if (text.Length == 0)
        {
            MessageBox.Show("Önce çevrilecek bir metin yazın.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var from = (Language)cmbFrom.SelectedItem!;
        var to = (Language)cmbTo.SelectedItem!;
        if (from.Code == to.Code)
        {
            MessageBox.Show("Kaynak ve hedef dil aynı olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        cts?.Cancel();
        cts = new CancellationTokenSource();

        btnTranslate.Enabled = false;
        SetStatus("● Çevriliyor...", Color.DarkOrange);

        try
        {
            string result = await service.TranslateAsync(text, from.Code, to.Code, cts.Token);
            txtResult.Text = result;
            AddHistory($"[{DateTime.Now:HH:mm:ss}] {from.Name} → {to.Name}: {text}  =>  {result}");
            SetStatus("● Çeviri tamamlandı", Color.Green);
        }
        catch (TranslationException ex)
        {
            SetStatus("● Hata", Color.Red);
            MessageBox.Show(ex.Message, "Çeviri hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (OperationCanceledException) { }
        finally
        {
            btnTranslate.Enabled = true;
        }
    }

    private void AddHistory(string line)
    {
        lstHistory.Items.Insert(0, line);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(HistoryFile)!);
            File.AppendAllText(HistoryFile, line + Environment.NewLine);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            SetStatus("● Geçmiş dosyaya yazılamadı", Color.DarkOrange);
        }
    }

    private void LoadHistory()
    {
        try
        {
            if (!File.Exists(HistoryFile)) return;
            foreach (var line in File.ReadAllLines(HistoryFile).Reverse().Take(100))
                lstHistory.Items.Add(line);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            // geçmiş okunamazsa boş başlanır
        }
    }

    private void SetStatus(string text, Color color)
    {
        lblStatus.Text = text;
        lblStatus.ForeColor = color;
    }
}