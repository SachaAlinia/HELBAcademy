// Presentation / MainForm.cs
// Présente le menu de l’académie et transmet l’instance partagée d’Academy aux fenêtres ouvertes
// depuis ses tuiles.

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

    // Au chargement du menu, affiche le prestige actuel puis démarre la musique.
    private void InitializeMenu() { RefreshPrestige(); Sounds.StartMusic(); }
    private void FormClosedHandler(object? sender, FormClosedEventArgs e) { Sounds.Close(); }

    // Compare le prestige courant à la valeur mémorisée pour savoir s’il faut jouer la fanfare.
    private void RefreshPrestige()
    {
        decimal prestige = _academy.Dashboard.Prestige();
        lblSectionPrestige.Text = prestige.ToString("0.#") + " prestige";
        if (_prestigeLoaded && prestige > _lastPrestige) Sounds.Fanfare();
        _lastPrestige = prestige;
        _prestigeLoaded = true;
    }

    // Affiche une fenêtre modale. Le rafraîchissement du prestige se fait à son retour.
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
    private void PreviewRoadmapsClicked(object? sender, EventArgs e) { Messages.Run(OpenRoadmaps); }
    private void OpenMentors() { OpenWindow(new MentorsForm(_academy)); }
    private void OpenDisciplines() { OpenWindow(new DisciplinesForm(_academy)); }
    private void OpenVenues() { OpenWindow(new VenuesForm(_academy)); }
    private void OpenTrainings() { OpenWindow(new TrainingsForm(_academy)); }
    private void OpenCalendar() { OpenWindow(new CalendarForm(_academy)); }
    private void OpenGuild() { OpenWindow(new DashboardForm(_academy)); }
    private void OpenRoadmaps() { OpenWindow(new RoadmapsForm(_academy)); }

    private void ImportClicked(object? sender, EventArgs e)
    {
        Messages.Run(OpenImport);
    }

    private void OpenImport()
    {
        OpenWindow(new ImportForm(_academy));
    }

    private void ExportRoadmaps()
    {
        RoadmapExport.Show(this, _academy.Export);
    }

    private void SoundClicked(object? sender, EventArgs e)
    {
        Sounds.Toggle();
        btnSound.Text = Sounds.IsOn ? "♪ Sound on" : "♪ Sound off";
    }
}
