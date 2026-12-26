using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// F5. La fenêtre gère les filtres. WeekCalendar dessine les cartes.
public partial class CalendarForm : Form
{
    private readonly Academy _academy;
    private bool _loading;

    public CalendarForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        calendar.SessionMoved += MoveSession;
        Theme.Apply(this);
    }

    private void OpenCalendar(object? sender, EventArgs e)
    {
        // Sélectionner « Whole academy » lance aussi le premier chargement.
        scope.SelectedIndex = 0;
    }

    private void ChangeScope(object? sender, EventArgs e)
    {
        Messages.Run(FillFilter);
    }

    private void FillFilter()
    {
        // La deuxième liste dépend du choix de la première. Pendant son remplissage,
        // les changements de sélection ne doivent pas redessiner le calendrier.
        _loading = true;
        try
        {
            entity.Items.Clear();
            switch ((CalendarScope)scope.SelectedIndex)
            {
                case CalendarScope.Mentor:
                    entity.Items.AddRange(_academy.Mentors.GetAll().ToArray());
                    break;
                case CalendarScope.Venue:
                    entity.Items.AddRange(_academy.Venues.GetAll().ToArray());
                    break;
                case CalendarScope.Discipline:
                    entity.Items.AddRange(_academy.Disciplines.GetAll().ToArray());
                    break;
            }

            entity.Enabled = entity.Items.Count > 0;
            if (entity.Enabled)
            {
                entity.SelectedIndex = 0;
            }
        }
        finally
        {
            _loading = false;
        }
        RefreshCalendar();
    }

    private void ChangeFilter(object? sender, EventArgs e)
    {
        if (!_loading)
        {
            Messages.Run(RefreshCalendar);
        }
    }

    private void RefreshCalendar()
    {
        var kind = (CalendarScope)scope.SelectedIndex;
        var selected = entity.SelectedItem as Entity;
        CalendarSnapshot snapshot = _academy.Trainings.GetCalendarSnapshot(kind, selected?.Id, cancelled.Checked);

        calendar.Display(snapshot.Sessions);
        summary.Text = $"{snapshot.PlannedCount} planned  ·  {snapshot.PlannedHours:0.##} h";
        if (cancelled.Checked)
        {
            summary.Text += $"  ·  {snapshot.CancelledCount} cancelled";
        }
    }

    private void MoveSession(int id, WeekDay day, TimeOnly start)
    {
        try
        {
            _academy.Trainings.Move(id, day, start);
            Sounds.Success();
        }
        catch (Exception exception)
        {
            Messages.Show(exception);
        }

        // Après un refus, la carte revient ainsi à sa position enregistrée.
        Messages.Run(RefreshCalendar);
    }
}
