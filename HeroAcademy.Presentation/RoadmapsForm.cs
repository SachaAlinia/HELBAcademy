using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

// L'aperçu concerne un mentor. Le bouton d'export génère le fichier de chacun.
public partial class RoadmapsForm : Form
{
    private readonly Academy _academy;

    public RoadmapsForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        gridRoadmap.AutoGenerateColumns = false;
        Theme.Apply(this);
    }

    private void FormLoaded(object? sender, EventArgs e)
    {
        Messages.Run(LoadMentors);
    }

    private void LoadMentors()
    {
        List<Mentor> mentors = _academy.Mentors.GetAll();
        if (mentors.Count == 0)
        {
            lblSousStatus.Text = "No mentors are registered.";
            return;
        }

        cmbMentor.Items.AddRange(mentors.ToArray());
        cmbMentor.Enabled = true;
        btnExport.Enabled = true;
        cmbMentor.SelectedIndex = 0;
    }

    private void MentorChanged(object? sender, EventArgs e)
    {
        Messages.Run(RefreshPreview);
    }

    private void RefreshPreview()
    {
        gridRoadmap.DataSource = null;
        lblSousStatus.Text = string.Empty;
        var mentor = cmbMentor.SelectedItem as Mentor;
        if (mentor == null)
        {
            return;
        }

        // Le même filtre que dans la fiche d'entraînement masque les séances annulées.
        List<TrainingView> sessions = _academy.Trainings.GetViews(mentor.Id);
        gridRoadmap.DataSource = sessions;
        if (sessions.Count == 0)
        {
            lblSousStatus.Text = "No planned sessions for this mentor.";
        }
        else if (sessions.Count == 1)
        {
            lblSousStatus.Text = "1 planned session";
        }
        else
        {
            lblSousStatus.Text = $"{sessions.Count} planned sessions";
        }
    }

    private void ExportClicked(object? sender, EventArgs e)
    {
        Messages.Run(ExportRoadmaps);
    }

    private void ExportRoadmaps()
    {
        RoadmapExport.Show(this, _academy.Export);
    }
}
