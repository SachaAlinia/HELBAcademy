using HeroAcademy.BusinessLogic;
using HeroAcademy.Presentation.Controls;

namespace HeroAcademy.Presentation;

// F6. Les règles et les totaux sont déjà calculés par DashboardService.
public partial class DashboardForm : Form
{
    private readonly Academy _academy;

    public DashboardForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        Theme.Apply(this);
        lblSectionPrestige.Font = Theme.Heading;
    }

    private void OpenDashboard(object? sender, EventArgs e)
    {
        Messages.Run(FillDashboard);
    }

    private void FillDashboard()
    {
        DashboardSnapshot stats = _academy.Dashboard.GetSnapshot();
        lblSectionPrestige.Text = $"✦ {stats.Prestige:0.##}";
        lblSousSummary.Text = $"Prestige points   ·   {stats.PlannedTrainings} sessions" +
                              $"   ·   {stats.PlannedHours:0.##} hours";

        ShowAchievements(stats.Achievements);
        ShowGauges(mentorRows, stats.Mentors, GaugeMode.Fatigue);
        ShowGauges(venueRows, stats.Venues, GaugeMode.Progression);
        ShowGauges(disciplineRows, stats.IncompleteDisciplines, GaugeMode.Progression);
        if (stats.IncompleteDisciplines.Count == 0)
        {
            AddRow(disciplineRows, new Label { Text = "All disciplines are complete.", Height = 30 });
        }
    }

    private void ShowAchievements(List<Achievement> achievements)
    {
        for (int i = 0; i < achievements.Count; i++)
        {
            Achievement item = achievements[i];
            var card = new AchievementCard
            {
                Title = item.Title,
                Description = item.Description,
                Unlocked = item.Unlocked,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 6, 12, 0),
                MinimumSize = new Size(0, achievementRows.Font.Height * 5 + 6),
                TabIndex = i
            };

            // La division donne la ligne et le reste donne la colonne.
            // La cinquième carte, seule sur sa ligne, occupe les deux colonnes du milieu.
            int row = i / achievementRows.ColumnCount;
            int column = i % achievementRows.ColumnCount;
            if (row > 0 && column == 0 && i == achievements.Count - 1)
            {
                achievementRows.Controls.Add(card, 1, row);
                achievementRows.SetColumnSpan(card, 2);
            }
            else
            {
                achievementRows.Controls.Add(card, column, row);
            }
            Theme.Apply(card);
        }
    }

    private static void ShowGauges(Panel section, List<Measure> measures, GaugeMode mode)
    {
        foreach (Measure item in measures)
        {
            var gauge = new Gauge
            {
                Caption = item.Name,
                Value = item.Value,
                Maximum = item.Maximum,
                Mode = mode,
                Height = 42
            };
            AddRow(section, gauge);
        }
    }

    private static void AddRow(Panel section, Control control)
    {
        control.Dock = DockStyle.Top;
        control.TabIndex = section.Controls.Count;
        section.Controls.Add(control);
        // Avec DockStyle.Top, cet ordre permet d'afficher les lignes de haut en bas.
        section.Controls.SetChildIndex(control, 0);
        Theme.Apply(control);
    }
}
