using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flyweight
{
    public sealed class Tree
    {
        public int X { get; }
        public int Y { get; } // “точка на землі”
        public int Age { get; private set; }
        public float Height { get; private set; }
        public float Health { get; private set; } // 0..1

        public TreeType Type { get; }

        public Tree(int x, int y, TreeType type)
        {
            X = x;
            Y = y;
            Type = type;

            Age = 0;
            Height = 10f;
            Health = 1f;
        }

        public void Grow(EnvironmentModel env)
        {
            Age++;


            float seasonMul = env.Season switch
            {
                Season.Spring => 1.25f,
                Season.Summer => 1.10f,
                Season.Autumn => 0.75f,
                Season.Winter => 0.25f,
                _ => 1.0f
            };


            float weatherMul = env.GrowthMultiplier; // 0.85..1.30

            float baseDelta = (float)(Type.GrowthRate) * seasonMul * weatherMul * Health;
            if (Height < (float)Type.MaxHeight)
                Height = Math.Min((float)Type.MaxHeight, Height + baseDelta);

            // здоров’я трохи падає при поганих умовах
            float damage = env.Stress; // 0.006..0.028
            Health = Math.Max(0.2f, Health - damage);
        }

        public void Draw(Graphics g)
        {
            Type.Draw(g, X, Y, Height);
        }
    }
}
