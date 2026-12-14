// Presentation / MentorsForm.cs
// Relie la grille des mentors à leur fiche de saisie, au médaillon de classe et à la jauge
// d’endurance.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

public partial class MentorsForm : Form
{
    private readonly Academy _academy;
    private int _currentId;
    private bool _loading = true;

    public MentorsForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        grid.AutoGenerateColumns = false;
        Theme.Apply(this);
        grid.BackgroundColor = Theme.Background;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(95, 73, 36);
        grid.DefaultCellStyle.SelectionForeColor = Theme.LightGold;
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        // A partially loaded editor must not offer actions against incomplete lists.
        if (!Messages.Run(InitializeData)) Close();
    }

    // Remplit les listes nécessaires à la fiche avant le premier affichage des données.
    private void InitializeData()
    {
        foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass))) cmbClass.Items.Add(DisplayNames.Of(heroClass));
        _loading = false;
        Reload();
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_loading) Messages.Run(Reload);
    }

    // Recharge la grille selon les filtres actuels. L’identifiant sert à retrouver la sélection.
    private void Reload()
    {
        int selectedId = _currentId;
        _loading = true;
        try
        {
            grid.DataSource = _academy.Mentors.Search(txtSearch.Text);
            UiBindings.SelectRow(grid, selectedId);
        }
        finally { _loading = false; }
        if (grid.SelectedRows.Count > 0) DisplaySelection();
        else ClearDetails();
    }

    private void GridSelectionChanged(object? sender, EventArgs e)
    {
        if (!_loading && grid.SelectedRows.Count > 0) Messages.Run(DisplaySelection);
    }

    // Recopie la ligne sélectionnée dans les champs que l’utilisateur peut consulter ou
    // modifier.
    private void DisplaySelection()
    {
        var item = grid.SelectedRows[0].DataBoundItem as Mentor;
        if (item == null) return;
        _loading = true;
        try
        {
            _currentId = item.Id;
            txtName.Text = item.Name;
            txtNickname.Text = item.Nickname;
            cmbClass.SelectedIndex = (int)item.HeroClass;
            numLevel.Value = item.Level;
            numEndurance.Value = item.MaxEndurance;
            UpdatePreview();
            btnDelete.Enabled = true;
        }
        finally { _loading = false; }
    }

    private void NewClicked(object? sender, EventArgs e)
    {
        if (Messages.Run(ClearDetails)) txtName.Focus();
    }

    // Prépare une fiche neuve. La valeur zéro de l’identifiant distingue la création de la
    // modification.
    private void ClearDetails()
    {
        _loading = true;
        try
        {
            grid.ClearSelection();
            _currentId = 0;
            txtName.Clear(); txtNickname.Clear(); cmbClass.SelectedIndex = 0;
            numLevel.Value = 1; numEndurance.Value = 10;
            UpdatePreview();
            btnDelete.Enabled = false;
        }
        finally { _loading = false; }
    }

    private void SaveClicked(object? sender, EventArgs e) { Messages.Run(SaveCurrent); }

    // Construit l’objet à partir de la fiche, puis choisit l’ajout ou la modification selon son
    // identifiant.
    private void SaveCurrent()
    {
        var item = new Mentor
        {
            Id = _currentId,
            Name = txtName.Text, Nickname = txtNickname.Text,
            HeroClass = (HeroClass)cmbClass.SelectedIndex, Level = (int)numLevel.Value,
            MaxEndurance = numEndurance.Value
        };
        if (_currentId == 0) _academy.Mentors.Add(item);
        else _academy.Mentors.Update(item);
        _currentId = item.Id;
        Sounds.Success();
        // Keep the saved record visible after changing its name or filter category.
        _loading = true;
        txtSearch.Clear();
        _loading = false;
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is Mentor item &&
            item.Id == _currentId && Messages.ConfirmDelete(item.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // Transmet l’identifiant au service pour supprimer l’élément, puis actualise la liste.
    private void DeleteCurrent()
    {
        _academy.Mentors.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "ClassText") return;
        var item = grid.Rows[e.RowIndex].DataBoundItem as Mentor;
        if (item != null)
        {
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(item.HeroClass), 0.3f);
        }
    }

    private void PreviewChanged(object? sender, EventArgs e)
    {
        if (!_loading) Messages.Run(UpdatePreview);
    }

    // Utilise les valeurs courantes de la fiche pour redessiner le médaillon et actualiser la
    // jauge.
    private void UpdatePreview()
    {
        emblem.HeroClass = (HeroClass)Math.Max(0, cmbClass.SelectedIndex);
        emblem.Level = (int)numLevel.Value;
        gauge.Value = _currentId == 0 ? 0 : _academy.Mentors.PlannedHours(_currentId);
        gauge.Maximum = numEndurance.Value;
    }
}
