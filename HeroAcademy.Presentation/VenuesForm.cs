using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;
using HeroAcademy.Presentation.Controls;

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
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        // A partially loaded editor must not offer actions against incomplete lists.
        if (!Messages.Run(InitializeData)) Close();
    }

    private void InitializeData()
    {
        cmbFilter.Items.Add("(All types)");
        foreach (VenueType type in Enum.GetValues(typeof(VenueType)))
        {
            cmbType.Items.Add(DisplayNames.Of(type));
            cmbFilter.Items.Add(DisplayNames.Of(type));
        }
        cmbFilter.SelectedIndex = 0;
        gauge.Mode = GaugeMode.Progression;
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
        try { grid.DataSource = _academy.Venues.Search(txtSearch.Text, cmbFilter.SelectedIndex > 0 ? (VenueType?)(cmbFilter.SelectedIndex - 1) : null); }
        finally { _loading = false; }
        UiBindings.SelectRow(grid, selectedId);
        if (grid.SelectedRows.Count > 0) DisplaySelection();
        else ClearDetails();
    }

    private void GridSelectionChanged(object? sender, EventArgs e)
    {
        if (!_loading && grid.SelectedRows.Count > 0) Messages.Run(DisplaySelection);
    }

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
            gauge.Caption = "Weekly occupation";
            gauge.Value = _academy.Venues.PlannedHours(item.Id);
            gauge.Maximum = 50;
            btnDelete.Enabled = true;
        }
        finally { _loading = false; }
    }

    private void NewClicked(object? sender, EventArgs e) { Messages.Run(ClearDetails); }

    private void ClearDetails()
    {
        _loading = true;
        try
        {
            grid.ClearSelection();
            _currentId = 0;
            txtName.Clear(); cmbType.SelectedIndex = 0; numCapacity.Value = 1;
            gauge.Caption = "Weekly occupation"; gauge.Value = 0; gauge.Maximum = 50;
            btnDelete.Enabled = false;
        }
        finally { _loading = false; }
        txtName.Focus();
    }

    private void SaveClicked(object? sender, EventArgs e) { Messages.Run(SaveCurrent); }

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
        if (_currentId != 0 && Messages.ConfirmDelete(txtName.Text)) Messages.Run(DeleteCurrent);
    }

    private void DeleteCurrent()
    {
        _academy.Venues.Delete(_currentId);
        _currentId = 0;
        Reload();
    }

    private void GridCellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {

    }

}
