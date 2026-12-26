using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

// Le menu et la fenêtre d'aperçu utilisent le même dialogue d'export.
internal static class RoadmapExport
{
    public static void Show(Form owner, ExportService export)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Choose where to save mentor roadmaps",
            UseDescriptionForTitle = true
        };
        if (dialog.ShowDialog(owner) != DialogResult.OK)
        {
            return;
        }

        // La vérification précède toute écriture. « Non » est le choix par défaut.
        if (export.HasExistingRoadmaps(dialog.SelectedPath))
        {
            DialogResult confirmation = MessageBox.Show(owner,
                "This folder already contains mentor roadmaps. Exporting may replace matching CSV files. Continue?",
                "Confirm export", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }
        }

        int count = export.ExportMentorSchedules(dialog.SelectedPath);
        Sounds.Success();
        string message = count == 1 ? "1 mentor roadmap exported." : $"{count} mentor roadmaps exported.";
        MessageBox.Show(owner, message, "Export complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
