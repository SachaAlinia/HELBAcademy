// Presentation / RoadmapsForm.cs
// Affiche le planning d’un mentor avant l’export des feuilles de route.

using HeroAcademy.BusinessLogic;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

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

    // Prépare le choix du mentor dont les séances seront affichées dans la feuille de route.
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

    // Recharge l’aperçu en fonction du mentor sélectionné dans la liste.
    private void RefreshPreview()
    {
        gridRoadmap.DataSource = null;
        lblSousStatus.Text = string.Empty;
        if (cmbMentor.SelectedItem is not Mentor mentor) return;

        List<TrainingView> sessions = _academy.Trainings.GetViews(mentor.Id);
        gridRoadmap.DataSource = sessions;
        lblSousStatus.Text = sessions.Count switch
        {
            0 => "No planned sessions for this mentor.",
            1 => "1 planned session",
            _ => $"{sessions.Count} planned sessions"
        };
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
