using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public sealed class TreeTypeFactory
    {
        private readonly Dictionary<string, TreeType> _cache = new Dictionary<string, TreeType>();

        public TreeType GetTreeType(string speciesName, Color leafColor, Color trunkColor, double growthRate, double maxHeight)
        {
            string key = $"{speciesName}|{leafColor.ToArgb()}|{trunkColor.ToArgb()}|{growthRate:F2}|{maxHeight:F2}";

            if (_cache.TryGetValue(key, out var existing))
                return existing;

            var created = new TreeType(speciesName, leafColor, trunkColor, growthRate, maxHeight);
            _cache[key] = created;
            return created;
        }

        public int Count => _cache.Count;
    }
}
