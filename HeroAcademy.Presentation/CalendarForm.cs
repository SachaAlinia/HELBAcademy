// Presentation / CalendarForm.cs
// Relie les filtres et le calendrier dessiné aux séances renvoyées par le service métier.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

public partial class CalendarForm : Form
{
    private readonly Academy academy;
    private bool filling;
    public CalendarForm(Academy academy)
    {
        this.academy = academy;
        InitializeComponent();
        calendar.SessionMoved += MoveSession;
        Theme.Apply(this);
    }
    private void OpenCalendar(object? sender, EventArgs e) => scope.SelectedIndex = 0;
    private void ChangeScope(object? sender, EventArgs e) => Messages.Run(FillFilter);
    private void ChangeFilter(object? sender, EventArgs e)
    {
        if (!filling) Messages.Run(RefreshCalendar);
    }
    // Le premier filtre détermine quelles entités proposer dans la seconde liste.
    private void FillFilter()
    {
        filling = true;
        try
        {
            entity.Items.Clear();
            entity.Enabled = false;
            switch ((CalendarScope)scope.SelectedIndex)
            {
                case CalendarScope.Mentor: entity.Items.AddRange(academy.Mentors.GetAll().ToArray()); break;
                case CalendarScope.Venue: entity.Items.AddRange(academy.Venues.GetAll().ToArray()); break;
                case CalendarScope.Discipline: entity.Items.AddRange(academy.Disciplines.GetAll().ToArray()); break;
            }
            if (entity.Items.Count > 0)
            {
                entity.SelectedIndex = 0;
                entity.Enabled = true;
            }
        }
        finally { filling = false; }
        RefreshCalendar();
    }

    private void MoveSession(int id, WeekDay day, TimeOnly start)
    {
        try
        {
            Training session = academy.Trainings.GetById(id)
                ?? throw new InvalidOperationException($"Training #{id} no longer exists.");
            TimeSpan duration = session.EndTime - session.StartTime;
            session.WeekDay = day;
            session.StartTime = start;
            session.EndTime = start.Add(duration);
            academy.Trainings.Update(session);
            Sounds.Success();
        }
        catch (Exception exception)
        {
            Messages.Show(exception);
        }
        Messages.Run(RefreshCalendar);
    }

    // Récupère les séances et leurs totaux pour que le dessin et le résumé reflètent le même
    // filtre.
    private void RefreshCalendar()
    {
        var kind = (CalendarScope)scope.SelectedIndex;
        var selected = entity.SelectedItem as Entity;
        CalendarSnapshot snapshot = academy.Trainings.GetCalendarSnapshot(kind, selected?.Id, cancelled.Checked);
        calendar.Display(snapshot.Sessions);
        summary.Text = $"{snapshot.PlannedCount} planned  ·  {snapshot.PlannedHours:0.##} h" +
            (cancelled.Checked ? $"  ·  {snapshot.CancelledCount} cancelled" : "");
    }
}
