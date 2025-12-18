using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public sealed class TreeType
    {
        public string SpeciesName { get; }
        public Color LeafColor { get; }
        public Color TrunkColor { get; }
        public double GrowthRate { get; }
        public double MaxHeight { get; }

        public TreeType(string speciesName, Color leafColor, Color trunkColor, double growthRate, double maxHeight)
        {
            SpeciesName = speciesName;
            LeafColor = leafColor;
            TrunkColor = trunkColor;
            GrowthRate = growthRate;
            MaxHeight = maxHeight;
        }

        public void Draw(Graphics g, int x, int y, float height)
        {
            height = Math.Max(8f, height);

            if (SpeciesName.Equals("Pine", StringComparison.OrdinalIgnoreCase))
            {
                DrawPine(g, x, y, height);
                return;
            }

            DrawBroadleaf(g, x, y, height);
        }

        private void DrawBroadleaf(Graphics g, int x, int y, float height)
        {
            float trunkH = height * 0.65f;
            float trunkW = Math.Max(4f, height * 0.12f);

            float trunkX = x - trunkW / 2f;
            float trunkY = y - trunkH;

            using var trunkBrush = new SolidBrush(TrunkColor);
            g.FillRectangle(trunkBrush, trunkX, trunkY, trunkW, trunkH);

            float canopyR = height * 0.45f;
            float canopyX = x - canopyR;
            float canopyY = trunkY - canopyR * 0.75f;

            using var leafBrush = new SolidBrush(LeafColor);
            g.FillEllipse(leafBrush, canopyX, canopyY, canopyR * 2f, canopyR * 1.7f);

            using var pen = new Pen(Color.FromArgb(70, 0, 0, 0), 1);
            g.DrawEllipse(pen, canopyX, canopyY, canopyR * 2f, canopyR * 1.7f);
        }

        private void DrawPine(Graphics g, int x, int y, float height)
        {
            float trunkH = height * 0.35f;
            float trunkW = Math.Max(4f, height * 0.10f);

            float trunkX = x - trunkW / 2f;
            float trunkY = y - trunkH;

            using var trunkBrush = new SolidBrush(TrunkColor);
            g.FillRectangle(trunkBrush, trunkX, trunkY, trunkW, trunkH);

            float crownH = height;
            float crownW = height * 0.9f;

            PointF p1 = new PointF(x, y - trunkH - crownH);        // верх
            PointF p2 = new PointF(x - crownW / 2f, y - trunkH);   // ліво
            PointF p3 = new PointF(x + crownW / 2f, y - trunkH);   // право

            using var leafBrush = new SolidBrush(LeafColor);
            g.FillPolygon(leafBrush, new[] { p1, p2, p3 });

            using var pen = new Pen(Color.FromArgb(70, 0, 0, 0), 1);
            g.DrawPolygon(pen, new[] { p1, p2, p3 });
        }
    }
}
