// Presentation / VenuesForm.cs
// Relie la liste filtrée des lieux à la fiche qui décrit leur type et leur capacité.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

public partial class VenuesForm : Form
{
    private readonly Academy _academy;
    private int _currentId;
    private bool _loading = true;

    public VenuesForm(Academy academy)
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
        cmbFilter.Items.Add("(All types)");
        foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
        {
            cmbType.Items.Add(DisplayNames.Of(type));
            cmbFilter.Items.Add(DisplayNames.Of(type));
        }
        cmbFilter.SelectedIndex = 0;
        gauge.Maximum = Timetable.OpeningHoursPerWeek;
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
            VenueType? venueType = cmbFilter.SelectedIndex > 0 ? (VenueType)(cmbFilter.SelectedIndex - 1) : null;
            grid.DataSource = _academy.Venues.Search(txtSearch.Text, venueType);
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
        var item = grid.SelectedRows[0].DataBoundItem as Venue;
        if (item == null) return;
        _loading = true;
        try
        {
            _currentId = item.Id;
            txtName.Text = item.Name;
            cmbType.SelectedIndex = (int)item.Type;
            numCapacity.Value = item.Capacity;
            gauge.Value = _academy.Venues.BookedHours(item.Id);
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
            txtName.Clear(); cmbType.SelectedIndex = 0; numCapacity.Value = 1;
            gauge.Value = 0;
            btnDelete.Enabled = false;
        }
        finally { _loading = false; }
    }

    private void SaveClicked(object? sender, EventArgs e) { Messages.Run(SaveCurrent); }

    // Construit l’objet à partir de la fiche, puis choisit l’ajout ou la modification selon son
    // identifiant.
    private void SaveCurrent()
    {
        var item = new Venue
        {
            Id = _currentId,
            Name = txtName.Text, Type = (VenueType)cmbType.SelectedIndex,
            Capacity = (int)numCapacity.Value
        };
        if (_currentId == 0) _academy.Venues.Add(item);
        else _academy.Venues.Update(item);
        _currentId = item.Id;
        Sounds.Success();
        // Keep the saved record visible after changing its name or filter category.
        _loading = true;
        txtSearch.Clear();
        cmbFilter.SelectedIndex = 0;
        _loading = false;
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is Venue item &&
            item.Id == _currentId && Messages.ConfirmDelete(item.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // Transmet l’identifiant au service pour supprimer l’élément, puis actualise la liste.
    private void DeleteCurrent()
    {
        _academy.Venues.Delete(_currentId);
        _currentId = 0;
        Reload();
    }
}
