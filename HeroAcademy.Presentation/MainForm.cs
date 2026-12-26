using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

// Le menu transmet l'unique instance d'Academy aux fenêtres ouvertes depuis ses tuiles.
public partial class MainForm : Form
{
    private readonly Academy _academy;
    private decimal? _lastPrestige;

    public MainForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        Theme.Apply(this);
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        if (Messages.Run(RefreshPrestige))
        {
            Sounds.StartMusic();
        }
    }

    private void RefreshPrestige()
    {
        decimal prestige = _academy.Dashboard.Prestige();
        lblSectionPrestige.Text = prestige.ToString("0.#") + " prestige";

        // Au premier affichage, il n'y a pas de score précédent à comparer.
        if (_lastPrestige.HasValue && prestige > _lastPrestige.Value)
        {
            Sounds.Fanfare();
        }
        _lastPrestige = prestige;
    }

    private void OpenWindow(Form window)
    {
        try
        {
            // ShowDialog attend la fermeture. Le menu retrouve alors le prestige à jour.
            using (window)
            {
                window.ShowDialog(this);
            }
            RefreshPrestige();
        }
        catch (Exception exception)
        {
            Messages.Show(exception);
        }
    }

    private void MentorsClicked(object? sender, EventArgs e)
    {
        OpenWindow(new MentorsForm(_academy));
    }

    private void DisciplinesClicked(object? sender, EventArgs e)
    {
        OpenWindow(new DisciplinesForm(_academy));
    }

    private void VenuesClicked(object? sender, EventArgs e)
    {
        OpenWindow(new VenuesForm(_academy));
    }

    private void TrainingsClicked(object? sender, EventArgs e)
    {
        OpenWindow(new TrainingsForm(_academy));
    }

    private void CalendarClicked(object? sender, EventArgs e)
    {
        OpenWindow(new CalendarForm(_academy));
    }

    private void GuildClicked(object? sender, EventArgs e)
    {
        OpenWindow(new DashboardForm(_academy));
    }

    private void ImportClicked(object? sender, EventArgs e)
    {
        OpenWindow(new ImportForm(_academy));
    }

    private void PreviewRoadmapsClicked(object? sender, EventArgs e)
    {
        OpenWindow(new RoadmapsForm(_academy));
    }

    private void RoadmapsClicked(object? sender, EventArgs e)
    {
        Messages.Run(ExportRoadmaps);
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

    private void FormClosedHandler(object? sender, FormClosedEventArgs e)
    {
        Sounds.Close();
    }
}
