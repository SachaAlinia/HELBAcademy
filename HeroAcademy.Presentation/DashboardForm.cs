// Presentation / DashboardForm.cs
// Construit les cartes et les jauges de la guilde à partir du bilan calculé par
// DashboardService.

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
        Theme.Apply(this);
        lblSectionPrestige.Font = Theme.Heading;
    }
    private void OpenDashboard(object? sender, EventArgs e) => Messages.Run(FillDashboard);

    // Transforme le bilan du service en cartes pour les hauts faits et en jauges pour les
    // heures.
    private void FillDashboard()
    {
        DashboardSnapshot stats = academy.Dashboard.GetSnapshot();
        lblSectionPrestige.Text = $"✦ {stats.Prestige:0.##}";
        lblSousSummary.Text = $"Prestige points   ·   {stats.PlannedTrainings} sessions   ·   {stats.PlannedHours:0.##} hours";
        foreach (var item in stats.Achievements)
        {
            var card = new AchievementCard
            {
                Title = item.Title,
                Description = item.Description,
                Unlocked = item.Unlocked,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 12, 0),
                MinimumSize = new Size(0, achievementRows.Font.Height * 5 + 6),
                TabIndex = achievementRows.Controls.Count
            };
            int row = card.TabIndex / achievementRows.ColumnCount;
            int column = card.TabIndex % achievementRows.ColumnCount;
            bool centerLastCard = row > 0 && column == 0 && card.TabIndex == stats.Achievements.Count - 1;
            achievementRows.Controls.Add(card, centerLastCard ? 1 : column, row);
            if (centerLastCard) achievementRows.SetColumnSpan(card, 2);
            Theme.Apply(card);
        }
        foreach (var item in stats.Mentors) AddGauge(mentorRows, item.Name, item.Value, item.Maximum, GaugeMode.Fatigue);
        foreach (var item in stats.Venues) AddGauge(venueRows, item.Name, item.Value, item.Maximum, GaugeMode.Progression);
        if (stats.IncompleteDisciplines.Count == 0)
            AddRow(disciplineRows, new Label { Text = "All disciplines are complete.", Height = 30 });
        foreach (var item in stats.IncompleteDisciplines)
            AddGauge(disciplineRows, item.Name, item.Value, item.Maximum, GaugeMode.Progression);
    }
    private static void AddGauge(Panel section, string name, decimal hours, decimal max, GaugeMode mode)
    {
        AddRow(section, new Gauge { Caption = name, Value = hours, Maximum = max, Mode = mode, Height = 42 });
    }

    private static void AddRow(Panel section, Control control)
    {
        control.Dock = DockStyle.Top;
        control.TabIndex = section.Controls.Count;
        section.Controls.Add(control);
        section.Controls.SetChildIndex(control, 0);
        Theme.Apply(control);
    }
}
