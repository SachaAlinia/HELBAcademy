namespace HeroAcademy.Presentation;

partial class DashboardForm
{
    private Panel dashboard = null!;
    private Label prestige = null!;
    private void InitializeComponent()
    {
        dashboard = new Panel();
        prestige = new Label();
        Label title = new Label();
        SuspendLayout();
        title.Name = "lblTitreGuild";
        title.Text = "Guild board";
        title.Height = 55;
        title.Dock = DockStyle.Top;
        prestige.Name = "lblSectionPrestige";
        prestige.Height = 42;
        prestige.Dock = DockStyle.Top;
        dashboard.Dock = DockStyle.Fill;
        dashboard.AutoScroll = true;
        Controls.Add(dashboard);
        Controls.Add(prestige);
        Controls.Add(title);
        Load += OpenDashboard;
        Text = "Guild board";
        ClientSize = new Size(750, 690);
        MinimumSize = new Size(520, 400);
        Padding = new Padding(20);
        StartPosition = FormStartPosition.CenterParent;
        ResumeLayout(false);
    }
}
