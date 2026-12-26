// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans DashboardForm.cs.

namespace HeroAcademy.Presentation;

partial class DashboardForm
{
    private Panel dashboard = null!;
    private Panel heading = null!;
    private Label lblTitreGuild = null!;
    private Label lblSectionPrestige = null!;
    private Label lblSousSummary = null!;
    private Label lblSectionAchievements = null!;
    private TableLayoutPanel achievementRows = null!;
    private TableLayoutPanel gaugeLayout = null!;
    private Label lblSectionMentors = null!;
    private Panel mentorRows = null!;
    private Label lblSectionVenues = null!;
    private Panel venueRows = null!;
    private Label lblSectionDisciplines = null!;
    private Panel disciplineRows = null!;

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        dashboard = new Panel();
        heading = new Panel();
        lblTitreGuild = new Label();
        lblSectionPrestige = new Label();
        lblSousSummary = new Label();
        lblSectionAchievements = new Label();
        achievementRows = new TableLayoutPanel();
        gaugeLayout = new TableLayoutPanel();
        lblSectionMentors = new Label();
        mentorRows = new Panel();
        lblSectionVenues = new Label();
        venueRows = new Panel();
        lblSectionDisciplines = new Label();
        disciplineRows = new Panel();
        dashboard.SuspendLayout();
        heading.SuspendLayout();
        gaugeLayout.SuspendLayout();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        lblTitreGuild.Name = "lblTitreGuild";
        lblTitreGuild.Text = "Guild board";
        lblTitreGuild.Location = new Point(0, 0);
        lblTitreGuild.Size = new Size(330, 55);
        lblTitreGuild.TabIndex = 0;
        lblSectionPrestige.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSectionPrestige.Location = new Point(670, 0);
        lblSectionPrestige.Name = "lblSectionPrestige";
        lblSectionPrestige.Text = "Prestige points";
        lblSectionPrestige.Size = new Size(330, 36);
        lblSectionPrestige.TextAlign = ContentAlignment.MiddleRight;
        lblSectionPrestige.TabIndex = 1;
        lblSousSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSousSummary.Location = new Point(670, 36);
        lblSousSummary.Name = "lblSousSummary";
        lblSousSummary.Size = new Size(330, 24);
        lblSousSummary.TextAlign = ContentAlignment.MiddleRight;
        lblSousSummary.TabIndex = 2;
        heading.Controls.Add(lblTitreGuild);
        heading.Controls.Add(lblSectionPrestige);
        heading.Controls.Add(lblSousSummary);
        heading.Dock = DockStyle.Top;
        heading.Name = "heading";
        heading.Size = new Size(1000, 64);
        heading.TabIndex = 0;
        lblSectionAchievements.Name = "lblSectionAchievements";
        lblSectionAchievements.Text = "Achievements";
        lblSectionAchievements.TextAlign = ContentAlignment.BottomLeft;
        lblSectionAchievements.Size = new Size(1000, 30);
        lblSectionAchievements.Dock = DockStyle.Top;
        lblSectionAchievements.TabIndex = 0;

        // DashboardForm ajoute une carte par objectif dans cette grille.
        achievementRows.Name = "achievementRows";
        achievementRows.AutoSize = true;
        achievementRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        achievementRows.ColumnCount = 4;
        achievementRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        achievementRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        achievementRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        achievementRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        achievementRows.Dock = DockStyle.Top;
        achievementRows.RowCount = 1;
        achievementRows.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        achievementRows.TabIndex = 1;
        lblSectionMentors.Name = "lblSectionMentors";
        lblSectionMentors.Text = "Mentor endurance";
        lblSectionMentors.TextAlign = ContentAlignment.BottomLeft;
        lblSectionMentors.Size = new Size(320, 38);
        lblSectionMentors.Dock = DockStyle.Fill;
        lblSectionMentors.Margin = new Padding(0, 0, 12, 0);
        lblSectionMentors.TabIndex = 0;
        mentorRows.Name = "mentorRows";
        mentorRows.AutoSize = true;
        mentorRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        mentorRows.Dock = DockStyle.Fill;
        mentorRows.Margin = new Padding(0, 0, 12, 0);
        mentorRows.TabIndex = 3;
        lblSectionVenues.Name = "lblSectionVenues";
        lblSectionVenues.Text = "Venue occupancy";
        lblSectionVenues.TextAlign = ContentAlignment.BottomLeft;
        lblSectionVenues.Size = new Size(320, 38);
        lblSectionVenues.Dock = DockStyle.Fill;
        lblSectionVenues.Margin = new Padding(0, 0, 12, 0);
        lblSectionVenues.TabIndex = 1;
        venueRows.Name = "venueRows";
        venueRows.AutoSize = true;
        venueRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        venueRows.Dock = DockStyle.Fill;
        venueRows.Margin = new Padding(0, 0, 12, 0);
        venueRows.TabIndex = 4;
        lblSectionDisciplines.Name = "lblSectionDisciplines";
        lblSectionDisciplines.Text = "Disciplines to complete";
        lblSectionDisciplines.TextAlign = ContentAlignment.BottomLeft;
        lblSectionDisciplines.Size = new Size(320, 38);
        lblSectionDisciplines.Dock = DockStyle.Fill;
        lblSectionDisciplines.Margin = new Padding(0, 0, 12, 0);
        lblSectionDisciplines.TabIndex = 2;
        disciplineRows.Name = "disciplineRows";
        disciplineRows.AutoSize = true;
        disciplineRows.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        disciplineRows.Dock = DockStyle.Fill;
        disciplineRows.Margin = new Padding(0, 0, 12, 0);
        disciplineRows.TabIndex = 5;
        gaugeLayout.Name = "gaugeLayout";
        gaugeLayout.AutoSize = true;
        gaugeLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        gaugeLayout.ColumnCount = 3;
        gaugeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        gaugeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
        gaugeLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
        gaugeLayout.Controls.Add(lblSectionMentors, 0, 0);
        gaugeLayout.Controls.Add(lblSectionVenues, 1, 0);
        gaugeLayout.Controls.Add(lblSectionDisciplines, 2, 0);
        gaugeLayout.Controls.Add(mentorRows, 0, 1);
        gaugeLayout.Controls.Add(venueRows, 1, 1);
        gaugeLayout.Controls.Add(disciplineRows, 2, 1);
        gaugeLayout.Dock = DockStyle.Top;
        gaugeLayout.RowCount = 2;
        gaugeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gaugeLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gaugeLayout.TabIndex = 2;

        // Le défilement garde les jauges accessibles dans une petite fenêtre.
        dashboard.Name = "dashboard";
        dashboard.AccessibleName = "Guild statistics";
        dashboard.AutoScroll = true;
        dashboard.Dock = DockStyle.Fill;
        dashboard.TabIndex = 1;
        dashboard.Controls.Add(gaugeLayout);
        dashboard.Controls.Add(achievementRows);
        dashboard.Controls.Add(lblSectionAchievements);
        Controls.Add(dashboard);
        Controls.Add(heading);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1040, 650);
        MinimumSize = new Size(900, 475);
        Name = "DashboardForm";
        Padding = new Padding(20);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Guild board";
        // WinForms appelle OpenDashboard à la première ouverture de la fenêtre.
        Load += OpenDashboard;
        gaugeLayout.ResumeLayout(false);
        gaugeLayout.PerformLayout();
        heading.ResumeLayout(false);
        dashboard.ResumeLayout(false);
        dashboard.PerformLayout();
        ResumeLayout(false);
    }
}
