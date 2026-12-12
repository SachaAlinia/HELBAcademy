using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

public partial class TrainingsForm : Form
{
    private readonly Academy _academy;
    private readonly VenueAvailabilityService _venueAvailability;
    private int _currentId;
    private bool _loading = true;
    private List<TimeOnly> _hours = new List<TimeOnly>();

    public TrainingsForm(Academy academy)
    {
        _academy = academy;
        _venueAvailability = new VenueAvailabilityService(academy.Venues, academy.Trainings);
        InitializeComponent();
        grid.AutoGenerateColumns = false;
        Theme.Apply(this);
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        // A partially loaded editor must not offer actions against incomplete lists.
        if (!Messages.Run(InitializeData)) Close();
    }

    private void InitializeData()
    {
        cmbFilter.Items.Add("(All mentors)");
        foreach (Mentor mentor in _academy.Mentors.GetAll())
        {
            cmbMentor.Items.Add(mentor);
            cmbFilter.Items.Add(mentor);
        }
        foreach (Discipline discipline in _academy.Disciplines.GetAll()) cmbDiscipline.Items.Add(discipline);

        foreach (WeekDay day in Enum.GetValues(typeof(WeekDay))) cmbDay.Items.Add(DisplayNames.Of(day));
        _hours = Timetable.Hours();
        foreach (TimeOnly hour in _hours)
        {
            cmbStart.Items.Add(hour.ToString("HH:mm"));
            cmbEnd.Items.Add(hour.ToString("HH:mm"));
        }
        cmbFilter.SelectedIndex = 0;
        _loading = false;
        Reload();
    }

    private void FilterChanged(object? sender, EventArgs e)
    {
        if (!_loading) Messages.Run(Reload);
    }

    private void Reload()
    {
        int selectedId = _currentId;
        var mentor = cmbFilter.SelectedItem as Mentor;
        _loading = true;
        try
        {
            grid.DataSource = _academy.Trainings.GetViews(mentor?.Id, chkCancelled.Checked);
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

    private void DisplaySelection()
    {
        var item = grid.SelectedRows[0].DataBoundItem as TrainingView;
        if (item == null) return;
        _loading = true;
        try
        {
            _currentId = item.Id;
            UiBindings.SelectEntity(cmbDiscipline, item.DisciplineId);
            UiBindings.SelectEntity(cmbMentor, item.MentorId);
            cmbDay.SelectedIndex = (int)item.WeekDay;
            cmbStart.SelectedIndex = _hours.IndexOf(item.StartTime);
            cmbEnd.SelectedIndex = _hours.IndexOf(item.EndTime);
            txtReason.Text = item.CancellationReason;
            SetState(item.IsCancelled);
            RefreshVenues(item.VenueId);
        }
        finally { _loading = false; }
    }

    private void NewClicked(object? sender, EventArgs e)
    {
        if (Messages.Run(ClearDetails)) cmbDiscipline.Focus();
    }

    private void ClearDetails()
    {
        _loading = true;
        try
        {
            grid.ClearSelection();
            _currentId = 0;
            cmbDiscipline.SelectedIndex = -1;
            cmbMentor.SelectedIndex = -1;
            cmbDay.SelectedIndex = 0;
            cmbStart.SelectedIndex = 0;
            cmbEnd.SelectedIndex = 2;
            txtReason.Clear();
            SetState(false);
            RefreshVenues(0);
        }
        finally { _loading = false; }
    }

    private void VenueCriteriaChanged(object? sender, EventArgs e)
    {
        if (!_loading) Messages.Run(RefreshSelectedVenue);
    }

    private void RefreshSelectedVenue()
    {
        RefreshVenues((cmbVenue.SelectedItem as Venue)?.Id ?? 0);
    }

    private void RefreshVenues(int selectedVenueId)
    {
        List<Venue> venues = chkCompatibleVenues.Checked && chkCompatibleVenues.Enabled
            ? _venueAvailability.GetAvailable(
                cmbDiscipline.SelectedItem as Discipline,
                cmbDay.SelectedIndex < 0 ? null : (WeekDay)cmbDay.SelectedIndex,
                cmbStart.SelectedIndex < 0 ? null : _hours[cmbStart.SelectedIndex],
                cmbEnd.SelectedIndex < 0 ? null : _hours[cmbEnd.SelectedIndex],
                _currentId)
            : _academy.Venues.GetAll();

        cmbVenue.BeginUpdate();
        try
        {
            cmbVenue.Items.Clear();
            foreach (Venue venue in venues) cmbVenue.Items.Add(venue);
            UiBindings.SelectEntity(cmbVenue, selectedVenueId);
        }
        finally { cmbVenue.EndUpdate(); }
    }

    private void SetState(bool cancelled)
    {
        cmbDiscipline.Enabled = !cancelled;
        cmbMentor.Enabled = !cancelled;
        cmbVenue.Enabled = !cancelled;
        chkCompatibleVenues.Enabled = !cancelled;
        cmbDay.Enabled = !cancelled;
        cmbStart.Enabled = !cancelled;
        cmbEnd.Enabled = !cancelled;
        btnSave.Enabled = !cancelled;
        btnCancel.Enabled = _currentId != 0 && !cancelled;
        btnReactivate.Enabled = _currentId != 0 && cancelled;
        btnDelete.Enabled = _currentId != 0 && cancelled;
        txtReason.Enabled = _currentId != 0;
        txtReason.ReadOnly = cancelled;
        lblSousStatus.Text = _currentId == 0 ? "New session" : cancelled ? "Cancelled — reactivate to edit" : "Planned session";
    }

    private void SaveClicked(object? sender, EventArgs e) { Messages.Run(SaveCurrent); }

    private void SaveCurrent()
    {
        var discipline = cmbDiscipline.SelectedItem as Discipline;
        var mentor = cmbMentor.SelectedItem as Mentor;
        var venue = cmbVenue.SelectedItem as Venue;
        var item = new Training
        {
            Id = _currentId,
            DisciplineId = discipline == null ? 0 : discipline.Id,
            MentorId = mentor == null ? 0 : mentor.Id,
            VenueId = venue == null ? 0 : venue.Id,
            WeekDay = (WeekDay)cmbDay.SelectedIndex,
            StartTime = cmbStart.SelectedIndex < 0 ? TimeOnly.MinValue : _hours[cmbStart.SelectedIndex],
            EndTime = cmbEnd.SelectedIndex < 0 ? TimeOnly.MinValue : _hours[cmbEnd.SelectedIndex]
        };
        if (_currentId == 0)
        {
            _academy.Trainings.Schedule(item);
            Sounds.TrainingScheduled(discipline!.HeroClass);
        }
        else
        {
            _academy.Trainings.Update(item);
            Sounds.Success();
        }
        _currentId = item.Id;
        if (cmbFilter.SelectedItem is Mentor filteredMentor && filteredMentor.Id != item.MentorId)
        {
            _loading = true;
            cmbFilter.SelectedIndex = 0;
            _loading = false;
        }
        Reload();
    }

    private void CancelClicked(object? sender, EventArgs e) { Messages.Run(CancelCurrent); }
    private void CancelCurrent()
    {
        _academy.Trainings.Cancel(_currentId, txtReason.Text);
        // Keep the cancelled session visible so its lifecycle actions remain available.
        _loading = true;
        chkCancelled.Checked = true;
        _loading = false;
        Reload();
    }

    private void ReactivateClicked(object? sender, EventArgs e) { Messages.Run(ReactivateCurrent); }
    private void ReactivateCurrent()
    {
        _academy.Trainings.Reactivate(_currentId);
        Sounds.Success();
        Reload();
    }

    private void DeleteClicked(object? sender, EventArgs e)
    {
        if (_currentId != 0 && Messages.ConfirmDelete("this cancelled session")) Messages.Run(DeleteCurrent);
    }

    private void DeleteCurrent()
    {
        _academy.Trainings.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        if (grid.Rows[e.RowIndex].DataBoundItem is not TrainingView item) return;
        if (item.IsCancelled)
            e.CellStyle.ForeColor = Theme.Muted;
        else if (e.ColumnIndex == colDisciplineName.Index)
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(item.HeroClass), 0.6f);
    }
}
