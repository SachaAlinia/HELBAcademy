using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// F3. La jauge compare les réservations du lieu aux heures d'ouverture de la semaine.
public partial class VenuesForm : Form
{
    private readonly Academy _academy;
    private int _currentId; // 0 indique une nouvelle fiche.
    private bool _loading = true;

    public VenuesForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        grid.AutoGenerateColumns = false;
        Theme.Apply(this);
        Theme.StyleCatalogGrid(grid);
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        if (!Messages.Run(InitializeData))
        {
            Close();
        }
    }

    // Remplit les listes nécessaires à la fiche avant le premier affichage des données.
    private void InitializeData()
    {
        UiBindings.FillVenueTypes(cmbType, cmbFilter, "(All types)");
        gauge.Maximum = Timetable.OpeningHoursPerWeek;
        Reload();
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            Messages.Run(Reload);
        }
    }

    private void Reload()
    {
        // Changer la source déclenche SelectionChanged. On attend que la grille
        // ait retrouvé la bonne ligne avant de remplir la fiche.
        _loading = true;
        try
        {
            VenueType? type = UiBindings.SelectedVenueType(cmbFilter);
            grid.DataSource = _academy.Venues.Search(txtSearch.Text, type);
            UiBindings.SelectRow(grid, _currentId);
        }
        finally
        {
            _loading = false;
        }
        DisplaySelection();
    }

    private void GridSelectionChanged(object? sender, EventArgs e)
    {
        if (!_loading && grid.SelectedRows.Count > 0)
        {
            Messages.Run(DisplaySelection);
        }
    }

    private void DisplaySelection()
    {
        // En l'absence de sélection, les valeurs par défaut du modèle préparent une création.
        var venue = UiBindings.SelectedRow(grid) as Venue;
        if (venue == null)
        {
            venue = new Venue();
        }

        _currentId = venue.Id;
        txtName.Text = venue.Name;
        cmbType.SelectedIndex = (int)venue.Type;
        numCapacity.Value = venue.Capacity;
        gauge.Value = _currentId == 0 ? 0 : _academy.Venues.BookedHours(_currentId);
        btnDelete.Enabled = _currentId != 0;
    }

    // Désélectionner la ligne avant de vider la fiche évite de recharger l'ancienne sélection.
    private void NewClicked(object? sender, EventArgs e)
    {
        grid.ClearSelection();
        if (Messages.Run(DisplaySelection))
        {
            txtName.Focus();
        }
    }

    private void SaveClicked(object? sender, EventArgs e)
    {
        Messages.Run(SaveCurrent);
    }

    private void SaveCurrent()
    {
        // Construire un nouvel objet laisse la ligne d'origine intacte si le service refuse.
        var venue = new Venue
        {
            Id = _currentId,
            Name = txtName.Text,
            Type = (VenueType)cmbType.SelectedIndex,
            Capacity = (int)numCapacity.Value
        };

        if (_currentId == 0)
        {
            _academy.Venues.Add(venue);
        }
        else
        {
            _academy.Venues.Update(venue);
        }

        // Après un changement de nom ou de catégorie, un filtre pourrait masquer la fiche.
        _currentId = venue.Id;
        Sounds.Success();
        _loading = true;
        txtSearch.Clear();
        cmbFilter.SelectedIndex = 0;
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        var venue = UiBindings.SelectedRow(grid) as Venue;
        if (venue == null || venue.Id != _currentId)
        {
            return;
        }
        if (Messages.ConfirmDelete(venue.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // La suppression reste soumise au contrôle du service, même après confirmation.
    private void DeleteCurrent()
    {
        _academy.Venues.Delete(_currentId);
        _currentId = 0;
        Reload();
    }
}
