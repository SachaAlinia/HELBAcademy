// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans MainForm.cs.

#nullable disable

namespace HeroAcademy.Presentation;

partial class MainForm
{
    private System.ComponentModel.IContainer components;
    private Label lblTitreAcademy;
    private Label lblSousWelcome;
    private Label lblSectionPrestige;
    private Button btnPreviewRoadmaps;
    private Button btnImport;
    private Button btnSound;
    private TableLayoutPanel tileLayout;
    private Controls.Tile tileMentors;
    private Controls.Tile tileDisciplines;
    private Controls.Tile tileVenues;
    private Controls.Tile tileTrainings;
    private Controls.Tile tileCalendar;
    private Controls.Tile tileGuild;
    private Controls.Tile tileRoadmaps;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitreAcademy = new Label();
        lblSousWelcome = new Label();
        lblSectionPrestige = new Label();
        btnPreviewRoadmaps = new Button();
        btnImport = new Button();
        btnSound = new Button();
        tileLayout = new TableLayoutPanel();
        tileMentors = new Controls.Tile();
        tileDisciplines = new Controls.Tile();
        tileVenues = new Controls.Tile();
        tileTrainings = new Controls.Tile();
        tileCalendar = new Controls.Tile();
        tileGuild = new Controls.Tile();
        tileRoadmaps = new Controls.Tile();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        tileLayout.SuspendLayout();
        lblTitreAcademy.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblTitreAcademy.Name = "lblTitreAcademy";
        lblTitreAcademy.Text = "HERO ACADEMY";
        lblTitreAcademy.Location = new Point(30, 24);
        lblTitreAcademy.Size = new Size(700, 52);
        lblTitreAcademy.TabIndex = 0;
        lblSousWelcome.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblSousWelcome.Name = "lblSousWelcome";
        lblSousWelcome.Text = "Train tomorrow’s heroes. Build a legendary academy.";
        lblSousWelcome.Location = new Point(34, 82);
        lblSousWelcome.Size = new Size(540, 28);
        lblSousWelcome.TabIndex = 1;
        lblSectionPrestige.Name = "lblSectionPrestige";
        lblSectionPrestige.Text = "Prestige";
        lblSectionPrestige.TextAlign = ContentAlignment.MiddleRight;
        lblSectionPrestige.Location = new Point(810, 30);
        lblSectionPrestige.Size = new Size(270, 40);
        lblSectionPrestige.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblSectionPrestige.TabIndex = 2;
        btnImport.Name = "btnImport";
        btnImport.Text = "Import CSV";
        btnImport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnImport.Location = new Point(610, 80);
        btnImport.Size = new Size(138, 34);
        btnImport.TabIndex = 6;
        btnImport.Click += ImportClicked;
        btnPreviewRoadmaps.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnPreviewRoadmaps.Location = new Point(760, 80);
        btnPreviewRoadmaps.Name = "btnPreviewRoadmaps";
        btnPreviewRoadmaps.Size = new Size(166, 34);
        btnPreviewRoadmaps.TabIndex = 3;
        btnPreviewRoadmaps.Text = "Preview roadmaps";
        btnPreviewRoadmaps.UseVisualStyleBackColor = true;
        // À droite de +=, on indique la méthode à appeler lors du clic.
        btnPreviewRoadmaps.Click += PreviewRoadmapsClicked;
        btnSound.Name = "btnSound";
        btnSound.Text = "♪ Sound on";
        btnSound.Location = new Point(938, 80);
        btnSound.Size = new Size(142, 34);
        btnSound.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSound.TabIndex = 4;
        btnSound.UseVisualStyleBackColor = true;
        btnSound.Click += SoundClicked;

        // Les sept tuiles occupent deux lignes. La seconde ligne est centrée.
        tileLayout.Name = "tileLayout";
        tileLayout.Location = new Point(26, 140);
        tileLayout.Size = new Size(1064, 432);
        tileLayout.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        tileLayout.TabIndex = 5;
        tileLayout.ColumnCount = 8;
        tileLayout.RowCount = 2;
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12.5F));
        tileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tileLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        // Chaque tuile associe un titre et un symbole à sa méthode de clic.
        tileMentors.Name = "tileMentors";
        tileMentors.Symbol = "⚔";
        tileMentors.Title = "Mentors";
        tileMentors.Description = "Recruit heroes and manage weekly endurance.";
        tileMentors.Dock = DockStyle.Fill;
        tileMentors.Margin = new Padding(8);
        tileMentors.TabIndex = 0;
        tileMentors.Click += MentorsClicked;
        tileLayout.Controls.Add(tileMentors, 0, 0);
        tileLayout.SetColumnSpan(tileMentors, 2);
        tileDisciplines.Name = "tileDisciplines";
        tileDisciplines.Symbol = "✦";
        tileDisciplines.Title = "Disciplines";
        tileDisciplines.Description = "Define apprentices, classes and training goals.";
        tileDisciplines.Dock = DockStyle.Fill;
        tileDisciplines.Margin = new Padding(8);
        tileDisciplines.TabIndex = 1;
        tileDisciplines.Click += DisciplinesClicked;
        tileLayout.Controls.Add(tileDisciplines, 2, 0);
        tileLayout.SetColumnSpan(tileDisciplines, 2);
        tileVenues.Name = "tileVenues";
        tileVenues.Symbol = "⌂";
        tileVenues.Title = "Venues";
        tileVenues.Description = "Prepare the academy’s training grounds.";
        tileVenues.Dock = DockStyle.Fill;
        tileVenues.Margin = new Padding(8);
        tileVenues.TabIndex = 2;
        tileVenues.Click += VenuesClicked;
        tileLayout.Controls.Add(tileVenues, 4, 0);
        tileLayout.SetColumnSpan(tileVenues, 2);
        tileTrainings.Name = "tileTrainings";
        tileTrainings.Symbol = "➶";
        tileTrainings.Title = "Training sessions";
        tileTrainings.Description = "Plan sessions and resolve scheduling conflicts.";
        tileTrainings.Dock = DockStyle.Fill;
        tileTrainings.Margin = new Padding(8);
        tileTrainings.TabIndex = 3;
        tileTrainings.Click += TrainingsClicked;
        tileLayout.Controls.Add(tileTrainings, 6, 0);
        tileLayout.SetColumnSpan(tileTrainings, 2);
        tileCalendar.Name = "tileCalendar";
        tileCalendar.Symbol = "▦";
        tileCalendar.Title = "Weekly calendar";
        tileCalendar.Description = "Explore the academy’s week at a glance.";
        tileCalendar.Dock = DockStyle.Fill;
        tileCalendar.Margin = new Padding(8);
        tileCalendar.TabIndex = 4;
        tileCalendar.Click += CalendarClicked;
        tileLayout.Controls.Add(tileCalendar, 1, 1);
        tileLayout.SetColumnSpan(tileCalendar, 2);
        tileGuild.Name = "tileGuild";
        tileGuild.Symbol = "★";
        tileGuild.Title = "Guild dashboard";
        tileGuild.Description = "Follow prestige, achievements and progress.";
        tileGuild.Dock = DockStyle.Fill;
        tileGuild.Margin = new Padding(8);
        tileGuild.TabIndex = 5;
        tileGuild.Click += GuildClicked;
        tileLayout.Controls.Add(tileGuild, 3, 1);
        tileLayout.SetColumnSpan(tileGuild, 2);
        tileRoadmaps.Name = "tileRoadmaps";
        tileRoadmaps.Symbol = "⇩";
        tileRoadmaps.Title = "Export roadmaps";
        tileRoadmaps.Description = "Save one Excel-friendly CSV per mentor.";
        tileRoadmaps.Dock = DockStyle.Fill;
        tileRoadmaps.Margin = new Padding(8);
        tileRoadmaps.TabIndex = 6;
        tileRoadmaps.Click += RoadmapsClicked;
        tileLayout.Controls.Add(tileRoadmaps, 5, 1);
        tileLayout.SetColumnSpan(tileRoadmaps, 2);
        Controls.Add(lblTitreAcademy);
        Controls.Add(lblSousWelcome);
        Controls.Add(lblSectionPrestige);
        Controls.Add(btnPreviewRoadmaps);
        Controls.Add(btnImport);
        Controls.Add(btnSound);
        Controls.Add(tileLayout);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1116, 600);
        MinimumSize = new Size(1060, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Hero Academy";
        // WinForms appelle FormLoaded à la première ouverture de la fenêtre.
        Load += FormLoaded;
        FormClosed += FormClosedHandler;
        tileLayout.ResumeLayout(false);
        ResumeLayout(false);
    }
}
