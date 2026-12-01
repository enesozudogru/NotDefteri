using Guna.UI2.WinForms;
using NotDefteri.Data;
using NotDefteri.Logic;
using NotDefteri.Models;

namespace NotDefteri;

public class MainForm : Form
{
    private readonly NoteRepository _repo = new();

    // Sol panel: yeni not formu
    private readonly Guna2TextBox _txtTitle = new() { PlaceholderText = "Başlık", Location = new Point(20, 55), Size = new Size(290, 40), BorderRadius = 8 };
    private readonly Guna2TextBox _txtContent = new() { PlaceholderText = "Not içeriği...", Multiline = true, MaxLength = 500, Location = new Point(20, 105), Size = new Size(290, 200), BorderRadius = 8 };
    private readonly Label _lblCount = new() { Location = new Point(20, 312), AutoSize = true, ForeColor = Color.Gray };
    private readonly Guna2ComboBox _cmbCategory = new() { Location = new Point(20, 350), Size = new Size(290, 36), BorderRadius = 8, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Guna2ComboBox _cmbPriority = new() { Location = new Point(20, 396), Size = new Size(290, 36), BorderRadius = 8, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Guna2Button _btnAdd = new() { Text = "Not Ekle", Location = new Point(20, 450), Size = new Size(290, 42), BorderRadius = 8, FillColor = Color.FromArgb(94, 148, 255) };

    // Sağ taraf: liste
    private readonly Guna2TextBox _txtSearch = new() { PlaceholderText = "Ara...", Location = new Point(370, 20), Size = new Size(380, 40), BorderRadius = 8 };
    private readonly Guna2ComboBox _cmbFilter = new() { Location = new Point(765, 22), Size = new Size(215, 36), BorderRadius = 8, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly Guna2DataGridView _grid = new() { Location = new Point(370, 75), Size = new Size(610, 300), ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Guna2TextBox _txtPreview = new() { Multiline = true, ReadOnly = true, Location = new Point(370, 390), Size = new Size(610, 110), BorderRadius = 8 };
    private readonly Label _lblStats = new() { Location = new Point(370, 512), AutoSize = true, ForeColor = Color.DimGray };
    private readonly Guna2Button _btnPin = new() { Text = "Sabitle / Kaldır", Location = new Point(370, 550), Size = new Size(170, 42), BorderRadius = 8, FillColor = Color.FromArgb(94, 148, 255) };
    private readonly Guna2Button _btnDelete = new() { Text = "Sil", Location = new Point(555, 550), Size = new Size(150, 42), BorderRadius = 8, FillColor = Color.FromArgb(235, 87, 87) };
    private readonly Guna2Button _btnExport = new() { Text = "CSV'ye Aktar", Location = new Point(720, 550), Size = new Size(170, 42), BorderRadius = 8, FillColor = Color.FromArgb(80, 80, 80) };

    public MainForm()
    {
        Text = "Not Defteri";
        ClientSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(243, 245, 249);
        Font = new Font("Segoe UI", 10);

        BuildUi();
        RefreshList();
    }

    private void BuildUi()
    {
        var left = new Guna2Panel { Location = new Point(20, 20), Size = new Size(330, 600), FillColor = Color.White, BorderRadius = 12 };
        var header = new Label { Text = "Yeni Not", Location = new Point(20, 15), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold) };
        left.Controls.AddRange(new Control[] { header, _txtTitle, _txtContent, _lblCount, _cmbCategory, _cmbPriority, _btnAdd });

        _cmbCategory.Items.AddRange(Enum.GetNames<Category>());
        _cmbPriority.Items.AddRange(Enum.GetNames<Priority>());
        _cmbCategory.SelectedIndex = 0;
        _cmbPriority.SelectedIndex = 1;

        _cmbFilter.Items.Add("Tümü");
        _cmbFilter.Items.AddRange(Enum.GetNames<Category>());
        _cmbFilter.SelectedIndex = 0;

        _grid.Columns.Add("pin", "");
        _grid.Columns.Add("title", "Başlık");
        _grid.Columns.Add("category", "Kategori");
        _grid.Columns.Add("priority", "Öncelik");
        _grid.Columns.Add("date", "Tarih");
        _grid.Columns[0].FillWeight = 12;
        _grid.Columns[1].FillWeight = 50;

        Controls.AddRange(new Control[] { left, _txtSearch, _cmbFilter, _grid, _txtPreview, _lblStats, _btnPin, _btnDelete, _btnExport });

        _btnAdd.Click += (_, _) => AddNote();
        _btnPin.Click += (_, _) => TogglePin();
        _btnDelete.Click += (_, _) => DeleteSelected();
        _btnExport.Click += (_, _) => Export();
        _txtSearch.TextChanged += (_, _) => RefreshList();
        _cmbFilter.SelectedIndexChanged += (_, _) => RefreshList();
        _txtContent.TextChanged += (_, _) => UpdateCharCounter();
        _grid.SelectionChanged += (_, _) => ShowPreview();
    }

    private void AddNote()
    {
        if (!NoteHelper.IsValid(_txtTitle.Text, _txtContent.Text, out var error))
        {
            MessageBox.Show(error, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _repo.Add(new Note
        {
            Title = _txtTitle.Text.Trim(),
            Content = _txtContent.Text.Trim(),
            Category = Enum.Parse<Category>(_cmbCategory.Text),
            Priority = Enum.Parse<Priority>(_cmbPriority.Text),
        });

        _txtTitle.Clear();
        _txtContent.Clear();
        RefreshList();
    }

    private void UpdateCharCounter()
    {
        // TODO [Seviye 1 - string]: _lblCount.Text'i "42 / 500" biçiminde göster (yazılan karakter / _txtContent.MaxLength).
        // İpucu: _txtContent.Text.Length ve string interpolation: $"{x} / {y}"
    }

    private void TogglePin()
    {
        var note = SelectedNote();
        if (note == null) return;

        // TODO [Seviye 2 - bool]: note.IsPinned değerini tersine çevir (true ise false, false ise true yap).
        // İpucu: ! operatörü

        _repo.Update(note);
        RefreshList();
    }

    private void DeleteSelected()
    {
        var note = SelectedNote();
        if (note == null) return;

        if (MessageBox.Show($"\"{note.Title}\" silinsin mi?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        _repo.Delete(note.Id);
        RefreshList();
    }

    private void Export()
    {
        using var dialog = new SaveFileDialog { Filter = "CSV|*.csv", FileName = "notlar.csv" };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        NoteHelper.ExportToCsv(_repo.GetAll(), dialog.FileName);
        MessageBox.Show("İşlem tamamlandı.");
    }

    private void RefreshList()
    {
        var notes = NoteHelper.FilterNotes(_repo.GetAll(), _txtSearch.Text, _cmbFilter.Text);
        notes = NoteHelper.SortNotes(notes);

        _grid.Rows.Clear();
        foreach (var n in notes)
        {
            int i = _grid.Rows.Add(n.IsPinned ? "★" : "", n.Title, n.Category, n.Priority, n.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
            _grid.Rows[i].Tag = n.Id;
            _grid.Rows[i].DefaultCellStyle.BackColor = NoteHelper.GetCategoryColor(n.Category);
        }

        var counts = NoteHelper.CountByCategory(notes);
        _lblStats.Text = $"Toplam: {notes.Count}   " + string.Join("   ", counts.Select(kv => $"{kv.Key}: {kv.Value}"));
        ShowPreview();
    }

    private void ShowPreview() => _txtPreview.Text = SelectedNote()?.Content ?? "";

    private Note? SelectedNote()
    {
        if (_grid.CurrentRow?.Tag is not int id) return null;
        return _repo.GetAll().FirstOrDefault(n => n.Id == id);
    }
}
