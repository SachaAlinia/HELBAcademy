using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// F1. Le médaillon et la jauge suivent les valeurs en cours de saisie.
public partial class MentorsForm : Form
{
    private readonly Academy _academy;
    private int _currentId; // 0 indique une nouvelle fiche.
    private bool _loading = true;

    public MentorsForm(Academy academy)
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
            grid.DataSource = _academy.Mentors.Search(txtSearch.Text);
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
        var mentor = UiBindings.SelectedRow(grid) as Mentor;
        if (mentor == null)
        {
            mentor = new Mentor();
        }

        _loading = true;
        try
        {
            _currentId = mentor.Id;
            txtName.Text = mentor.Name;
            txtNickname.Text = mentor.Nickname;
            cmbClass.SelectedIndex = (int)mentor.HeroClass;
            numLevel.Value = mentor.Level;
            numEndurance.Value = mentor.MaxEndurance;
            UpdatePreview();
            btnDelete.Enabled = _currentId != 0;
        }
        finally
        {
            _loading = false;
        }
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
        var mentor = new Mentor
        {
            Id = _currentId,
            Name = txtName.Text,
            Nickname = txtNickname.Text,
            HeroClass = (HeroClass)cmbClass.SelectedIndex,
            Level = (int)numLevel.Value,
            MaxEndurance = numEndurance.Value
        };

        if (_currentId == 0)
        {
            _academy.Mentors.Add(mentor);
        }
        else
        {
            _academy.Mentors.Update(mentor);
        }

        // Après un changement de nom ou de catégorie, un filtre pourrait masquer la fiche.
        _currentId = mentor.Id;
        Sounds.Success();
        _loading = true;
        txtSearch.Clear();
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        var mentor = UiBindings.SelectedRow(grid) as Mentor;
        if (mentor == null || mentor.Id != _currentId)
        {
            return;
        }
        if (Messages.ConfirmDelete(mentor.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // La suppression reste soumise au contrôle du service, même après confirmation.
    private void DeleteCurrent()
    {
        _academy.Mentors.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void PreviewChanged(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            Messages.Run(UpdatePreview);
        }
    }

    private void UpdatePreview()
    {
        emblem.HeroClass = (HeroClass)Math.Max(0, cmbClass.SelectedIndex);
        emblem.Level = (int)numLevel.Value;
        gauge.Maximum = numEndurance.Value;
        gauge.Value = _currentId == 0 ? 0 : _academy.Mentors.PlannedHours(_currentId);
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != colClassText.Index)
        {
            return;
        }

        var mentor = grid.Rows[e.RowIndex].DataBoundItem as Mentor;
        if (mentor != null)
        {
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(mentor.HeroClass), 0.3f);
        }
    }
}
