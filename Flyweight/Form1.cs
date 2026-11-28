using System.DirectoryServices.ActiveDirectory;

namespace Flyweight
{
    public partial class Form1 : Form
    {

        private readonly TreeTypeFactory _factory = new TreeTypeFactory();
        private Forest _forest;

        private readonly EnvironmentModel _env = new EnvironmentModel();
        private readonly Random _rnd = new Random();
        public Form1()
        {

            InitializeComponent();
            UiTheme.Theme.Apply(this);
            _forest = new Forest(_factory);

            DoubleBuffered = true;

            UpdateInfo();

        }

        private void UpdateInfo()
        {
            label1.Text = $"Дерев: {_forest.TreeCount} | " +
                $"Види: {_forest.FlyweightCount} | Сезон: {_env.Season}";
        }


        private void PlantRandomTrees(int count)
        {
            int minY = 120;
            // На маленькому (або згорнутому) вікні межі могли перехреститися, і
            // Random.Next кидав ArgumentOutOfRangeException.
            int maxY = Math.Max(minY + 1, ClientSize.Height - 40);
            int minX = 30;
            int maxX = Math.Max(minX + 1, ClientSize.Width - 30);

            for (int i = 0; i < count; i++)
            {
                int x = _rnd.Next(minX, maxX);
                int y = _rnd.Next(minY, maxY);

                var kind = PickRandomKind();

                _forest.PlantTree(
                    x, y,
                    kind.SpeciesName,
                    kind.LeafColor,
                    kind.TrunkColor,
                    kind.GrowthRate,
                    kind.MaxHeight
                );
            }
        }

        private (string SpeciesName, Color LeafColor, Color TrunkColor, double GrowthRate, double MaxHeight) PickRandomKind()
        {
            int r = _rnd.Next(0, 4);
            return r switch
            {
                0 => ("Oak", Color.ForestGreen, Color.SaddleBrown, 1.6, 120),
                1 => ("Pine", Color.DarkGreen, Color.Sienna, 1.1, 150),
                2 => ("Birch", Color.FromArgb(60, 160, 80), Color.FromArgb(220, 220, 220), 1.4, 110),
                _ => ("Maple", Color.FromArgb(40, 140, 60), Color.Peru, 1.5, 130)
            };
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            _env.NextStep();
            _forest.SimulateStep(_env);

            UpdateInfo();
            Invalidate();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _forest.Clear();
            UpdateInfo();
            Invalidate();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                button2.Text = "Start";
            }
            else
            {
                timer1.Start();
                button2.Text = "Stop";
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            PlantRandomTrees(1);
            UpdateInfo();
            Invalidate();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            PlantRandomTrees(20);
            UpdateInfo();
            Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // фон/земля (необов'язково)
            using (var ground = new SolidBrush(Color.FromArgb(235, 245, 235)))
                e.Graphics.FillRectangle(ground, 0, 60, ClientSize.Width, ClientSize.Height - 60);

            // тут малюються дерева
            _forest.DrawAll(e.Graphics);
        }
    }
}
