// Le concepteur de Visual Studio gère la mise en page et les événements.
// Les méthodes appelées par ces événements se trouvent dans MentorsForm.cs.

#nullable disable

namespace HeroAcademy.Presentation;

partial class MentorsForm
{
    private System.ComponentModel.IContainer components;
    private Label lblTitre;
    private Label lblSousSearch;
    private TextBox txtSearch;
    private DataGridView grid;
    private GroupBox grpDetails;
    private Button btnNew;
    private Button btnSave;
    private Button btnDelete;
    private Controls.Gauge gauge;
    private Controls.Emblem emblem;
    private Label lbltxtName;
    private TextBox txtName;
    private Label lbltxtNickname;
    private TextBox txtNickname;
    private Label lblcmbClass;
    private ComboBox cmbClass;
    private Label lblnumLevel;
    private NumericUpDown numLevel;
    private Label lblnumEndurance;
    private NumericUpDown numEndurance;
    private DataGridViewTextBoxColumn colName;
    private DataGridViewTextBoxColumn colNickname;
    private DataGridViewTextBoxColumn colClassText;
    private DataGridViewTextBoxColumn colLevel;
    private DataGridViewTextBoxColumn colMaxEndurance;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    // Le constructeur appelle cette méthode pour créer et configurer les contrôles.
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblTitre = new Label();
        lblSousSearch = new Label();
        txtSearch = new TextBox();
        grid = new DataGridView();
        grpDetails = new GroupBox();
        btnNew = new Button();
        btnSave = new Button();
        btnDelete = new Button();
        gauge = new Controls.Gauge();
        emblem = new Controls.Emblem();
        lbltxtName = new Label();
        txtName = new TextBox();
        lbltxtNickname = new Label();
        txtNickname = new TextBox();
        lblcmbClass = new Label();
        cmbClass = new ComboBox();
        lblnumLevel = new Label();
        numLevel = new NumericUpDown();
        lblnumEndurance = new Label();
        numEndurance = new NumericUpDown();
        colName = new DataGridViewTextBoxColumn();
        colNickname = new DataGridViewTextBoxColumn();
        colClassText = new DataGridViewTextBoxColumn();
        colLevel = new DataGridViewTextBoxColumn();
        colMaxEndurance = new DataGridViewTextBoxColumn();
        // Suspend les recalculs de disposition pendant la configuration des contrôles.
        SuspendLayout();
        grpDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numLevel).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numEndurance).BeginInit();
        lblTitre.Name = "lblTitre";
        lblTitre.TabIndex = 0;
        lblTitre.Text = "Academy mentors";
        lblTitre.Location = new Point(16, 5);
        lblTitre.Size = new Size(570, 42);
        lblSousSearch.Name = "lblSousSearch";
        lblSousSearch.TabIndex = 1;
        lblSousSearch.Text = "Search";
        lblSousSearch.Location = new Point(16, 56);
        lblSousSearch.Size = new Size(56, 25);
        lblSousSearch.TextAlign = ContentAlignment.MiddleLeft;
        txtSearch.Name = "txtSearch";
        txtSearch.TabIndex = 2;
        txtSearch.AccessibleName = "Search";
        txtSearch.Location = new Point(100, 54);
        txtSearch.Size = new Size(260, 27);
        txtSearch.TextChanged += FilterChanged;

        // Liste en lecture seule. La saisie se fait dans la fiche de droite.
        grid.Name = "grid";
        grid.TabIndex = 3;
        grid.Location = new Point(16, 91);
        grid.Size = new Size(599, 274);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true;
        grid.StandardTab = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ColumnHeadersHeight = 32;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 30;
        grid.SelectionChanged += GridSelectionChanged;
        grid.CellFormatting += GridCellFormatting;

        // La fiche réunit les champs, le médaillon de classe et la jauge d'endurance.
        grpDetails.Name = "grpDetails";
        grpDetails.TabIndex = 4;
        grpDetails.Text = "Mentor details";
        grpDetails.Location = new Point(633, 91);
        grpDetails.Size = new Size(351, 373);
        grpDetails.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        gauge.Name = "gauge";
        gauge.TabIndex = 13;
        gauge.TabStop = false;
        gauge.Caption = "Endurance used";
        gauge.Mode = HeroAcademy.Presentation.Controls.GaugeMode.Fatigue;
        gauge.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        gauge.Location = new Point(139, 47);
        gauge.Size = new Size(196, 48);
        btnNew.Name = "btnNew";
        btnNew.TabIndex = 10;
        btnNew.Text = "New";
        btnNew.Location = new Point(15, 325);
        btnNew.Size = new Size(101, 32);
        // À droite de +=, on indique la méthode à appeler lors du clic.
        btnNew.Click += NewClicked;
        btnSave.Name = "btnSave";
        btnSave.TabIndex = 11;
        btnSave.Text = "Save";
        btnSave.Location = new Point(125, 325);
        btnSave.Size = new Size(101, 32);
        btnSave.Click += SaveClicked;
        btnDelete.Name = "btnDelete";
        btnDelete.TabIndex = 12;
        btnDelete.Enabled = false;
        btnDelete.Text = "Delete";
        btnDelete.Location = new Point(235, 325);
        btnDelete.Size = new Size(101, 32);
        btnDelete.Click += DeleteClicked;
        grpDetails.Controls.Add(gauge);
        grpDetails.Controls.Add(btnNew);
        grpDetails.Controls.Add(btnSave);
        grpDetails.Controls.Add(btnDelete);
        emblem.Name = "emblem";
        emblem.TabIndex = 14;
        emblem.TabStop = false;
        emblem.Location = new Point(18, 23);
        emblem.Size = new Size(102, 102);
        grpDetails.Controls.Add(emblem);
        lbltxtName.Name = "lbltxtName";
        lbltxtName.TabIndex = 0;
        lbltxtName.Text = "Name";
        lbltxtName.Location = new Point(15, 148);
        lbltxtName.Size = new Size(96, 26);
        lbltxtName.TextAlign = ContentAlignment.MiddleLeft;
        txtName.Name = "txtName";
        txtName.Location = new Point(120, 148);
        txtName.Size = new Size(216, 26);
        txtName.TabIndex = 1;
        grpDetails.Controls.Add(lbltxtName);
        grpDetails.Controls.Add(txtName);
        lbltxtNickname.Name = "lbltxtNickname";
        lbltxtNickname.TabIndex = 2;
        lbltxtNickname.Text = "Nickname";
        lbltxtNickname.Location = new Point(15, 180);
        lbltxtNickname.Size = new Size(96, 26);
        lbltxtNickname.TextAlign = ContentAlignment.MiddleLeft;
        txtNickname.Name = "txtNickname";
        txtNickname.Location = new Point(120, 180);
        txtNickname.Size = new Size(216, 26);
        txtNickname.TabIndex = 3;
        grpDetails.Controls.Add(lbltxtNickname);
        grpDetails.Controls.Add(txtNickname);
        lblcmbClass.Name = "lblcmbClass";
        lblcmbClass.TabIndex = 4;
        lblcmbClass.Text = "Hero class";
        lblcmbClass.Location = new Point(15, 212);
        lblcmbClass.Size = new Size(96, 26);
        lblcmbClass.TextAlign = ContentAlignment.MiddleLeft;
        cmbClass.Name = "cmbClass";
        cmbClass.Location = new Point(120, 212);
        cmbClass.Size = new Size(216, 26);
        cmbClass.TabIndex = 5;
        cmbClass.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbClass.SelectedIndexChanged += PreviewChanged;
        grpDetails.Controls.Add(lblcmbClass);
        grpDetails.Controls.Add(cmbClass);
        lblnumLevel.Name = "lblnumLevel";
        lblnumLevel.TabIndex = 6;
        lblnumLevel.Text = "Level";
        lblnumLevel.Location = new Point(15, 244);
        lblnumLevel.Size = new Size(96, 26);
        lblnumLevel.TextAlign = ContentAlignment.MiddleLeft;
        numLevel.Name = "numLevel";
        numLevel.Location = new Point(120, 244);
        numLevel.Size = new Size(95, 26);
        numLevel.TabIndex = 7;
        numLevel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numLevel.Maximum = new decimal(new int[] { 99, 0, 0, 0 });
        numLevel.DecimalPlaces = 0;
        numLevel.Value = new decimal(new int[] { 1, 0, 0, 0 });
        numLevel.ValueChanged += PreviewChanged;
        grpDetails.Controls.Add(lblnumLevel);
        grpDetails.Controls.Add(numLevel);
        lblnumEndurance.Name = "lblnumEndurance";
        lblnumEndurance.TabIndex = 8;
        lblnumEndurance.Text = "Endurance (h)";
        lblnumEndurance.Location = new Point(15, 276);
        lblnumEndurance.Size = new Size(96, 26);
        lblnumEndurance.TextAlign = ContentAlignment.MiddleLeft;
        numEndurance.Name = "numEndurance";
        numEndurance.Location = new Point(120, 276);
        numEndurance.Size = new Size(95, 26);
        numEndurance.TabIndex = 9;
        numEndurance.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        numEndurance.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
        numEndurance.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        numEndurance.DecimalPlaces = 1;
        numEndurance.Value = new decimal(new int[] { 10, 0, 0, 0 });
        numEndurance.ValueChanged += PreviewChanged;
        grpDetails.Controls.Add(lblnumEndurance);
        grpDetails.Controls.Add(numEndurance);
        colName.Name = "colName";
        colName.HeaderText = "Name";
        // DataPropertyName relie la colonne à une propriété de l'objet affiché.
        colName.DataPropertyName = "Name";
        colName.FillWeight = 110;
        colNickname.Name = "colNickname";
        colNickname.HeaderText = "Nickname";
        colNickname.DataPropertyName = "Nickname";
        colNickname.FillWeight = 150;
        colClassText.Name = "colClassText";
        colClassText.HeaderText = "Class";
        colClassText.DataPropertyName = "ClassText";
        colClassText.FillWeight = 73;
        colLevel.Name = "colLevel";
        colLevel.HeaderText = "Level";
        colLevel.DataPropertyName = "Level";
        colLevel.FillWeight = 52;
        colMaxEndurance.Name = "colMaxEndurance";
        colMaxEndurance.HeaderText = "Endurance (h)";
        colMaxEndurance.DataPropertyName = "MaxEndurance";
        colMaxEndurance.FillWeight = 82;
        grid.Columns.AddRange(new DataGridViewColumn[]
        {
            colName,
            colNickname,
            colClassText,
            colLevel,
            colMaxEndurance,
        });
        Controls.Add(lblTitre);
        Controls.Add(lblSousSearch);
        Controls.Add(txtSearch);
        Controls.Add(grid);
        Controls.Add(grpDetails);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 520);
        MinimumSize = new Size(920, 505);
        Name = "MentorsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Mentors — Hero Academy";
        // WinForms appelle FormLoaded à la première ouverture de la fenêtre.
        Load += FormLoaded;
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ((System.ComponentModel.ISupportInitialize)numLevel).EndInit();
        ((System.ComponentModel.ISupportInitialize)numEndurance).EndInit();
        grpDetails.ResumeLayout(false);
        grpDetails.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
