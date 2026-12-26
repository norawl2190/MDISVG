namespace MDISVG.WinForms.Sample
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            Controls.Add(new MdiSvgImageBox { Kind = MdiSvg.Home, IconSize = 24, Location = new Point(24, 24) });
            Controls.Add(new MdiSvgImageBox { Kind = MdiSvg.Heart, ForeColor = Color.Crimson, IconSize = 48, Location = new Point(64, 24) });
            Controls.Add(new MdiSvgImageBox { Kind = MdiSvg.CheckCircle, ForeColor = Color.Green, IconSize = 96, Location = new Point(128, 24) });

            Controls.Add(new Button
            {
                Text = "Save",
                Image = MdiSvgRenderer.ToBitmap(MdiSvg.ContentSave, 24, Color.Blue),
                TextImageRelation = TextImageRelation.ImageBeforeText,
                Location = new Point(24, 144),
                Size = new Size(100, 40)
            });
        }
    }
}
