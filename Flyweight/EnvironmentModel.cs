using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public sealed class EnvironmentModel
    {
        private readonly Random _rnd = new Random();
        private int _step;

        public Season Season { get; private set; } = Season.Spring;

        // 0.6..1.4
        public float GrowthMultiplier { get; private set; } = 1.0f;

        // 0..0.03
        public float Stress { get; private set; } = 0.0f;

        public void NextStep()
        {
            _step++;

            // кожні ~50 кроків міняємо сезон
            if (_step % 50 == 0)
            {
                Season = Season switch
                {
                    Season.Spring => Season.Summer,
                    Season.Summer => Season.Autumn,
                    Season.Autumn => Season.Winter,
                    _ => Season.Spring
                };
            }

            // “погода” коливається
            GrowthMultiplier = 0.85f + (float)_rnd.NextDouble() * 0.45f; // 0.85..1.30

            // стрес (посуха/холод) — сильніший взимку та восени
            float baseStress = Season switch
            {
                Season.Winter => 0.018f,
                Season.Autumn => 0.012f,
                _ => 0.006f
            };

            Stress = baseStress + (float)_rnd.NextDouble() * 0.010f; // +0..0.01
        }
    }
}
