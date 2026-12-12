using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

public partial class DisciplinesForm : Form
{
    private readonly Academy _academy;
    private int _currentId;
    private bool _loading = true;

    public DisciplinesForm(Academy academy)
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

    private void InitializeData()
    {
        foreach (HeroClass heroClass in Enum.GetValues(typeof(HeroClass))) cmbClass.Items.Add(DisplayNames.Of(heroClass));
        cmbFilter.Items.Add("(All venues)");
        foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
        {
            cmbVenue.Items.Add(DisplayNames.Of(type));
            cmbFilter.Items.Add(DisplayNames.Of(type));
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
        _loading = true;
        try
        {
            VenueType? venueType = cmbFilter.SelectedIndex > 0 ? (VenueType)(cmbFilter.SelectedIndex - 1) : null;
            grid.DataSource = _academy.Disciplines.Search(txtSearch.Text, venueType);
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
        var item = grid.SelectedRows[0].DataBoundItem as Discipline;
        if (item == null) return;
        _loading = true;
        try
        {
            _currentId = item.Id;
            txtName.Text = item.Name;
            cmbClass.SelectedIndex = (int)item.HeroClass;
            numApprentices.Value = item.Apprentices;
            cmbVenue.SelectedIndex = (int)item.RequiredVenue;
            numHours.Value = item.HoursPerWeek;
            gauge.Value = _academy.Disciplines.PlannedHours(item.Id);
            btnDelete.Enabled = true;
        }
        finally { _loading = false; }
    }

    private void WeeklyHoursChanged(object? sender, EventArgs e)
    {
        gauge.Maximum = numHours.Value;
    }

    private void NewClicked(object? sender, EventArgs e)
    {
        if (Messages.Run(ClearDetails)) txtName.Focus();
    }

    private void ClearDetails()
    {
        _loading = true;
        try
        {
            grid.ClearSelection();
            _currentId = 0;
            txtName.Clear(); cmbClass.SelectedIndex = 0; cmbVenue.SelectedIndex = 0;
            numApprentices.Value = 1; numHours.Value = 1;
            gauge.Value = 0;
            btnDelete.Enabled = false;
        }
        finally { _loading = false; }
    }

    private void SaveClicked(object? sender, EventArgs e) { Messages.Run(SaveCurrent); }

    private void SaveCurrent()
    {
        var item = new Discipline
        {
            Id = _currentId,
            Name = txtName.Text, HeroClass = (HeroClass)cmbClass.SelectedIndex,
            Apprentices = (int)numApprentices.Value, RequiredVenue = (VenueType)cmbVenue.SelectedIndex,
            HoursPerWeek = numHours.Value
        };
        if (_currentId == 0) _academy.Disciplines.Add(item);
        else _academy.Disciplines.Update(item);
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
        if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].DataBoundItem is Discipline item &&
            item.Id == _currentId && Messages.ConfirmDelete(item.Name))
        {
            Messages.Run(DeleteCurrent);
        }
    }

    private void DeleteCurrent()
    {
        _academy.Disciplines.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || grid.Columns[e.ColumnIndex].DataPropertyName != "ClassText") return;
        var item = grid.Rows[e.RowIndex].DataBoundItem as Discipline;
        if (item != null)
        {
            e.CellStyle.ForeColor = ControlPaint.Light(Theme.ClassColor(item.HeroClass), 0.3f);
        }
    }

}
