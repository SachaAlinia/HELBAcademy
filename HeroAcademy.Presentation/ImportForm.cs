using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

public partial class ImportForm : Form
{
    private readonly Academy _academy;

    public ImportForm(Academy academy)
    {
        _academy = academy;
        InitializeComponent();
        Theme.Apply(this);

        // Avant le premier import, montrer le format attendu et une ligne de démonstration.
        report.Text = TrainingImport.Header + Environment.NewLine + "10;8;7;Monday;10:30;11:00";
    }

    private void ChooseFile(object? sender, EventArgs e)
    {
        Messages.Run(Import);
    }

    private void Import()
    {
        using var picker = new OpenFileDialog
        {
            Filter = "Training sessions (*.csv)|*.csv",
            Title = "Import training sessions"
        };
        if (picker.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        // La fenêtre donne seulement le chemin au service. DataAccess lit le fichier.
        report.Clear();
        lblSectionReport.Text = "Import report";
        ImportReport result = TrainingImport.FromCsv(picker.FileName, _academy.Trainings);
        lblSectionReport.Text = result.Summary;

        if (result.Rejections.Count == 0)
        {
            report.Text = "No rejected rows.";
        }
        else
        {
            report.Text = string.Join(Environment.NewLine + Environment.NewLine, result.Rejections);
        }
        if (result.Imported > 0)
        {
            Sounds.Success();
        }
    }
}
