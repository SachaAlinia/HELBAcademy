using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// F2. Le filtre choisit les lignes visibles et la fiche modifie la discipline sélectionnée.
public partial class DisciplinesForm : Form
{
    private readonly Academy _academy;
    private int _currentId; // 0 indique une nouvelle fiche.
    private bool _loading = true;

    public DisciplinesForm(Academy academy)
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
        UiBindings.FillClasses(cmbClass);
        UiBindings.FillVenueTypes(cmbVenue, cmbFilter, "(All venues)");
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
            grid.DataSource = _academy.Disciplines.Search(txtSearch.Text, type);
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
        var discipline = UiBindings.SelectedRow(grid) as Discipline;
        if (discipline == null)
        {
            discipline = new Discipline();
        }

        _currentId = discipline.Id;
        txtName.Text = discipline.Name;
        cmbClass.SelectedIndex = (int)discipline.HeroClass;
        numApprentices.Value = discipline.Apprentices;
        cmbVenue.SelectedIndex = (int)discipline.RequiredVenue;
        numHours.Value = discipline.HoursPerWeek;
        gauge.Value = _currentId == 0 ? 0 : _academy.Disciplines.PlannedHours(_currentId);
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
        var discipline = new Discipline
        {
            Id = _currentId,
            Name = txtName.Text,
            HeroClass = (HeroClass)cmbClass.SelectedIndex,
            Apprentices = (int)numApprentices.Value,
            RequiredVenue = (VenueType)cmbVenue.SelectedIndex,
            HoursPerWeek = numHours.Value
        };

        if (_currentId == 0)
        {
            _academy.Disciplines.Add(discipline);
        }
        else
        {
            _academy.Disciplines.Update(discipline);
        }

        // Après un changement de nom ou de catégorie, un filtre pourrait masquer la fiche.
        _currentId = discipline.Id;
        Sounds.Success();
        _loading = true;
        txtSearch.Clear();
        cmbFilter.SelectedIndex = 0;
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        var discipline = UiBindings.SelectedRow(grid) as Discipline;
        if (discipline == null || discipline.Id != _currentId)
        {
            return;
        }
        if (Messages.ConfirmDelete(discipline.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // La suppression reste soumise au contrôle du service, même après confirmation.
    private void DeleteCurrent()
    {
        _academy.Disciplines.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void WeeklyHoursChanged(object? sender, EventArgs e)
    {
        // La jauge compare les heures déjà planifiées au nouveau plafond proposé.
        gauge.Maximum = numHours.Value;
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colClassText.Index)
        {
            return;
        }

        var discipline = grid.Rows[e.RowIndex].DataBoundItem as Discipline;
        if (discipline != null)
        {
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(discipline.HeroClass), 0.3f);
        }
    }
}
