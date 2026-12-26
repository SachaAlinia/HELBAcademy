namespace HeroAcademy.Presentation;

// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans ImportForm.cs.
partial class ImportForm
{
    private Label lblTitreImport;
    private Label lblInstructions;
    private Label lblSectionReport;
    private TextBox report;
    private Button choose;
    private Button closeButton;

    private void InitializeComponent()
    {
        lblTitreImport = new Label();
        lblInstructions = new Label();
        lblSectionReport = new Label();
        report = new TextBox();
        choose = new Button();
        closeButton = new Button();
        SuspendLayout();
        lblTitreImport.Name = "lblTitreImport";
        lblTitreImport.Location = new Point(22, 16);
        lblTitreImport.Size = new Size(640, 48);
        lblTitreImport.Text = "Import training sessions";
        lblInstructions.Location = new Point(26, 72);
        lblInstructions.Size = new Size(650, 58);
        lblInstructions.Text = "Choose a UTF-8 CSV with a header and one training per line. Valid rows are saved immediately. Rejected rows are listed with their line numbers.";
        lblSectionReport.Name = "lblSectionReport";
        lblSectionReport.Location = new Point(25, 136);
        lblSectionReport.Size = new Size(640, 32);
        lblSectionReport.Text = "CSV template";

        // Cette zone montre d'abord l'exemple CSV puis le rapport des lignes refusées.
        report.Name = "report";
        report.Location = new Point(28, 174);
        report.Size = new Size(644, 196);
        report.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        report.Multiline = true;
        report.ReadOnly = true;
        report.ScrollBars = ScrollBars.Vertical;
        report.TabIndex = 2;
        choose.Text = "Choose CSV and import";
        choose.Location = new Point(316, 390);
        choose.Size = new Size(222, 38);
        choose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        choose.TabIndex = 0;
        choose.Click += ChooseFile;
        closeButton.Text = "Close";
        closeButton.Location = new Point(550, 390);
        closeButton.Size = new Size(122, 38);
        closeButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        closeButton.TabIndex = 1;
        closeButton.DialogResult = DialogResult.Cancel;
        CancelButton = closeButton;
        Controls.Add(lblTitreImport);
        Controls.Add(lblInstructions);
        Controls.Add(lblSectionReport);
        Controls.Add(report);
        Controls.Add(choose);
        Controls.Add(closeButton);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(700, 450);
        MinimumSize = new Size(716, 489);
        StartPosition = FormStartPosition.CenterParent;
        Text = "Import training sessions";
        ResumeLayout(false);
        PerformLayout();
    }
}
