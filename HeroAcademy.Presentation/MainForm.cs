using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

public partial class MainForm : Form
{
    private readonly Academy _academy;
    private decimal _lastPrestige;
    private bool _prestigeLoaded;

    public MainForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        Theme.Apply(this);
    }

    private void FormLoaded(object? sender, EventArgs e) { Messages.Run(InitializeMenu); }
    private void InitializeMenu() { RefreshPrestige(); Sounds.StartMusic(); }
    private void FormClosedHandler(object? sender, FormClosedEventArgs e) { Sounds.Close(); }

    private void RefreshPrestige()
    {
        decimal prestige = _academy.Statistics.GetSnapshot().Prestige;
        lblPrestige.Text = prestige.ToString("0.#") + " prestige";
        if (_prestigeLoaded && prestige > _lastPrestige) Sounds.Fanfare();
        _lastPrestige = prestige;
        _prestigeLoaded = true;
    }

    private void OpenWindow(Form window)
    {
        using (window) window.ShowDialog(this);
        RefreshPrestige();
    }

    private void MentorsClicked(object? sender, EventArgs e) { Messages.Run(OpenMentors); }
    private void DisciplinesClicked(object? sender, EventArgs e) { Messages.Run(OpenDisciplines); }
    private void VenuesClicked(object? sender, EventArgs e) { Messages.Run(OpenVenues); }
    private void TrainingsClicked(object? sender, EventArgs e) { Messages.Run(OpenTrainings); }
    private void CalendarClicked(object? sender, EventArgs e) { Messages.Run(OpenCalendar); }
    private void GuildClicked(object? sender, EventArgs e) { Messages.Run(OpenGuild); }
    private void RoadmapsClicked(object? sender, EventArgs e) { Messages.Run(ExportRoadmaps); }
    private void OpenMentors() { OpenWindow(new MentorsForm(_academy)); }
    private void OpenDisciplines() { OpenWindow(new DisciplinesForm(_academy)); }
    private void OpenVenues() { OpenWindow(new VenuesForm(_academy)); }
    private void OpenTrainings() { OpenWindow(new TrainingsForm(_academy)); }
    private void OpenCalendar() { OpenWindow(new CalendarForm(_academy)); }
    private void OpenGuild() { OpenWindow(new GuildForm(_academy)); }

    private void ExportRoadmaps()
    {
        using (var dialog = new FolderBrowserDialog())
        {
            dialog.Description = "Choose where to save mentor roadmaps";
            dialog.UseDescriptionForTitle = true;
            if (dialog.ShowDialog(this) != DialogResult.OK) return;
            var files = _academy.Roadmaps.Export(dialog.SelectedPath);
            Sounds.Success();
            MessageBox.Show(this, files.Count + " mentor roadmaps exported.", "Export complete",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void SoundClicked(object? sender, EventArgs e)
    {
        Sounds.Toggle();
        btnSound.Text = Sounds.IsOn ? "♪ Sound on" : "♪ Sound off";
    }
}
