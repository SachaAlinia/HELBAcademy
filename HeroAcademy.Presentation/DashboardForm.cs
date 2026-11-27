using HeroAcademy.BusinessLogic;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

public partial class DashboardForm : Form
{
    private readonly Academy academy;
    public DashboardForm(Academy academy)
    {
        this.academy = academy;
        InitializeComponent();
    }
    private void OpenDashboard(object? sender, EventArgs e) => Messages.Run(FillDashboard);
    private void FillDashboard()
    {
        DashboardSnapshot stats = academy.Dashboard.GetSnapshot();
        prestige.Text = $"{stats.Prestige:0.##} prestige   ·   {stats.PlannedTrainings} sessions   ·   {stats.PlannedHours:0.##} hours";
        AddSection("Achievements");
        foreach (var item in stats.Achievements)
        {
            var card = new AchievementCard { Title = item.Title, Description = item.Description, Unlocked = item.Unlocked, Height = 68 };
            AddRow(card);
        }
        AddSection("Mentor endurance");
        foreach (var item in stats.Mentors) AddGauge(item.Name, item.Value, item.Maximum, GaugeMode.Fatigue);
        AddSection("Venue occupancy");
        foreach (var item in stats.Venues) AddGauge(item.Name, item.Value, item.Maximum, GaugeMode.Progression);
        AddSection("Disciplines to complete");
        if (stats.IncompleteDisciplines.Count == 0) AddRow(new Label { Text = "All disciplines are complete.", Height = 30 });
        foreach (var item in stats.IncompleteDisciplines) AddGauge(item.Name, item.Value, item.Maximum, GaugeMode.Progression);
        Theme.Apply(this);
    }
    private void AddGauge(string name, decimal hours, decimal max, GaugeMode mode)
    {
        AddRow(new Gauge { Caption = name, Value = hours, Maximum = max, Mode = mode, Height = 42 });
    }
    private void AddSection(string title)
    {
        AddRow(new Label { Name = "lblSection", Text = title, Height = 40, TextAlign = ContentAlignment.BottomLeft });
    }
    private void AddRow(Control control)
    {
        control.Dock = DockStyle.Top;
        dashboard.Controls.Add(control);
        dashboard.Controls.SetChildIndex(control, 0);
    }
}
