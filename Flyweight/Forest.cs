using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public sealed class Forest
    {
        private readonly List<Tree> _trees = new List<Tree>();
        private readonly TreeTypeFactory _factory;

        public Forest(TreeTypeFactory factory)
        {
            _factory = factory;
        }

        public int TreeCount => _trees.Count;
        public int FlyweightCount => _factory.Count;

        public void PlantTree(int x, int y, string speciesName, Color leafColor, Color trunkColor, double growthRate, double maxHeight)
        {
            var type = _factory.GetTreeType(speciesName, leafColor, trunkColor, growthRate, maxHeight);
            _trees.Add(new Tree(x, y, type));
        }

        public void SimulateStep(EnvironmentModel env)
        {
            for (int i = 0; i < _trees.Count; i++)
                _trees[i].Grow(env);
        }

        public void DrawAll(Graphics g)
        {
            // Малюємо “дальші” дерева першими (за Y), щоб передні перекривали задні
            _trees.Sort((a, b) => a.Y.CompareTo(b.Y));

            for (int i = 0; i < _trees.Count; i++)
                _trees[i].Draw(g);
        }

        public void Clear() => _trees.Clear();
    }
}
