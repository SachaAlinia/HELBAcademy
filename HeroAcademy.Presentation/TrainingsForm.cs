using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// F4. La fenêtre recueille les choix. TrainingService vérifie la séance avant de l'enregistrer.
public partial class TrainingsForm : Form
{
    private readonly Academy _academy;
    private readonly List<TimeOnly> _hours = Timetable.Hours();
    private int _currentId;
    private bool _loading = true;

    public TrainingsForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        grid.AutoGenerateColumns = false;
        Theme.Apply(this);
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        // Fermer la fiche si ses listes n'ont pas pu être chargées entièrement.
        if (!Messages.Run(InitializeData))
        {
            Close();
        }
    }

    // Remplit les listes nécessaires à la fiche avant le premier affichage des données.
    private void InitializeData()
    {
        cmbFilter.Items.Add("(All mentors)");
        foreach (Mentor mentor in _academy.Mentors.GetAll())
        {
            cmbMentor.Items.Add(mentor);
            cmbFilter.Items.Add(mentor);
        }
        foreach (Discipline discipline in _academy.Disciplines.GetAll())
        {
            cmbDiscipline.Items.Add(discipline);
        }
        foreach (WeekDay day in Enum.GetValues(typeof(WeekDay)))
        {
            cmbDay.Items.Add(DisplayNames.Of(day));
        }

        // Les deux listes montrent du texte. Leur indice permet de retrouver l'heure exacte.
        foreach (TimeOnly hour in _hours)
        {
            cmbStart.Items.Add(hour.ToString("HH:mm"));
            cmbEnd.Items.Add(hour.ToString("HH:mm"));
        }

        cmbFilter.SelectedIndex = 0;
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
        // La première ligne du filtre est du texte. Dans ce cas mentor vaut null.
        var mentor = cmbFilter.SelectedItem as Mentor;
        _loading = true;
        try
        {
            grid.DataSource = _academy.Trainings.GetViews(mentor?.Id, chkCancelled.Checked);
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

    // Désélectionner la ligne avant de vider la fiche évite de recharger l'ancienne sélection.
    private void NewClicked(object? sender, EventArgs e)
    {
        grid.ClearSelection();
        if (Messages.Run(DisplaySelection))
        {
            cmbDiscipline.Focus();
        }
    }

    private void DisplaySelection()
    {
        // Une ligne est un TrainingView qui hérite de Training. Sans ligne,
        // le modèle fournit une nouvelle séance le lundi de 8 h à 9 h.
        var session = UiBindings.SelectedRow(grid) as Training;
        if (session == null)
        {
            session = new Training();
        }

        // Ne pas recalculer la liste des lieux à chaque SelectedIndexChanged.
        // On attend que le jour et les deux heures correspondent à la même séance.
        _loading = true;
        try
        {
            _currentId = session.Id;
            UiBindings.SelectEntity(cmbDiscipline, session.DisciplineId);
            UiBindings.SelectEntity(cmbMentor, session.MentorId);
            cmbDay.SelectedIndex = (int)session.WeekDay;
            cmbStart.SelectedIndex = _hours.IndexOf(session.StartTime);
            cmbEnd.SelectedIndex = _hours.IndexOf(session.EndTime);
            txtReason.Text = session.CancellationReason;
            SetState(session.IsCancelled);
            RefreshVenues(session.VenueId);
        }
        finally
        {
            _loading = false;
        }
    }

    private void SetState(bool cancelled)
    {
        bool existing = _currentId != 0;
        cmbDiscipline.Enabled = !cancelled;
        cmbMentor.Enabled = !cancelled;
        cmbVenue.Enabled = !cancelled;
        chkCompatibleVenues.Enabled = !cancelled;
        cmbDay.Enabled = !cancelled;
        cmbStart.Enabled = !cancelled;
        cmbEnd.Enabled = !cancelled;
        btnSave.Enabled = !cancelled;

        // Les boutons indiquent les actions disponibles. Le service vérifie aussi R10.
        btnCancel.Enabled = existing && !cancelled;
        btnReactivate.Enabled = existing && cancelled;
        btnDelete.Enabled = existing && cancelled;
        txtReason.Enabled = existing;
        txtReason.ReadOnly = cancelled;

        if (!existing)
        {
            lblSousStatus.Text = "New session";
        }
        else if (cancelled)
        {
            lblSousStatus.Text = "Cancelled — reactivate to edit";
        }
        else
        {
            lblSousStatus.Text = "Planned session";
        }
    }

    private TimeOnly? SelectedTime(ComboBox list)
    {
        if (list.SelectedIndex < 0)
        {
            return null;
        }
        return _hours[list.SelectedIndex];
    }

    private void VenueCriteriaChanged(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            Messages.Run(RefreshSelectedVenue);
        }
    }

    private void RefreshSelectedVenue()
    {
        RefreshVenues(UiBindings.SelectedId(cmbVenue));
    }

    private List<Venue> GetVenueChoices()
    {
        if (!chkCompatibleVenues.Checked || !chkCompatibleVenues.Enabled)
        {
            return _academy.Venues.GetAll();
        }

        var discipline = cmbDiscipline.SelectedItem as Discipline;
        WeekDay? day = cmbDay.SelectedIndex < 0 ? null : (WeekDay)cmbDay.SelectedIndex;
        TimeOnly? start = SelectedTime(cmbStart);
        TimeOnly? end = SelectedTime(cmbEnd);
        return _academy.VenueAvailability.GetAvailable(discipline, day, start, end, _currentId);
    }

    private void RefreshVenues(int selectedVenueId)
    {
        List<Venue> venues = GetVenueChoices();
        cmbVenue.BeginUpdate();
        try
        {
            cmbVenue.Items.Clear();
            foreach (Venue venue in venues)
            {
                cmbVenue.Items.Add(venue);
            }
            UiBindings.SelectEntity(cmbVenue, selectedVenueId);
        }
        finally
        {
            cmbVenue.EndUpdate();
        }
    }

    private void SaveClicked(object? sender, EventArgs e)
    {
        Messages.Run(SaveCurrent);
    }

    private void SaveCurrent()
    {
        // Un choix manquant donne un identifiant 0 ou minuit. Le service peut ainsi
        // signaler toutes les erreurs de saisie dans le même message.
        var session = new Training
        {
            Id = _currentId,
            DisciplineId = UiBindings.SelectedId(cmbDiscipline),
            MentorId = UiBindings.SelectedId(cmbMentor),
            VenueId = UiBindings.SelectedId(cmbVenue),
            WeekDay = (WeekDay)cmbDay.SelectedIndex,
            StartTime = SelectedTime(cmbStart) ?? TimeOnly.MinValue,
            EndTime = SelectedTime(cmbEnd) ?? TimeOnly.MinValue
        };

        if (_currentId == 0)
        {
            _academy.Trainings.Schedule(session);
            if (cmbDiscipline.SelectedItem is Discipline discipline)
            {
                Sounds.TrainingScheduled(discipline.HeroClass);
            }
        }
        else
        {
            _academy.Trainings.Update(session);
            Sounds.Success();
        }

        _currentId = session.Id;
        if (cmbFilter.SelectedItem is Mentor filter && filter.Id != session.MentorId)
        {
            _loading = true;
            cmbFilter.SelectedIndex = 0;
        }
        Reload();
    }

    private void CancelClicked(object? sender, EventArgs e)
    {
        Messages.Run(CancelCurrent);
    }

    // Transmet aussi le motif saisi pour que la séance puisse passer à l’état annulé.
    private void CancelCurrent()
    {
        _academy.Trainings.Cancel(_currentId, txtReason.Text);

        // Garder la séance visible pour permettre de la réactiver ou de la supprimer.
        _loading = true;
        chkCancelled.Checked = true;
        Reload();
    }

    private void ReactivateClicked(object? sender, EventArgs e)
    {
        Messages.Run(ReactivateCurrent);
    }

    // Le service vérifie si cette séance peut à nouveau occuper son créneau.
    private void ReactivateCurrent()
    {
        _academy.Trainings.Reactivate(_currentId);
        Sounds.Success();
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        if (_currentId != 0 && Messages.ConfirmDelete("this cancelled session"))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    // La suppression reste soumise au contrôle du service, même après confirmation.
    private void DeleteCurrent()
    {
        _academy.Trainings.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }
        var session = grid.Rows[e.RowIndex].DataBoundItem as TrainingView;
        if (session == null)
        {
            return;
        }

        if (session.IsCancelled)
        {
            e.CellStyle.ForeColor = Theme.Muted;
        }
        else if (e.ColumnIndex == colDisciplineName.Index)
        {
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(session.HeroClass), 0.6f);
        }
    }
}
