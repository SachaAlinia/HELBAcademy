using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

public partial class ImportForm : Form
{
    private readonly Academy academy;

    public ImportForm(Academy academy)
    {
        this.academy = academy;
        InitializeComponent();
        Theme.Apply(this);
        report.Text = TrainingImport.Header + Environment.NewLine + "1;1;1;Monday;08:00;09:30";
    }

    private void ChooseFile(object? sender, EventArgs e)
    {
        Messages.Run(Import);
    }

    private void Import()
    {
        using var picker = new OpenFileDialog { Filter = "Training sessions (*.csv)|*.csv", Title = "Import training sessions" };
        if (picker.ShowDialog(this) != DialogResult.OK) return;
        report.Clear();
        lblSectionReport.Text = "Import report";
        ImportReport result = TrainingImport.FromCsv(picker.FileName, academy.Trainings);
        lblSectionReport.Text = result.Summary;
        report.Text = result.Rejections.Count == 0 ? "No rejected rows." :
            string.Join(Environment.NewLine + Environment.NewLine, result.Rejections);
        if (result.Imported > 0) Sounds.Success();
    }
}
