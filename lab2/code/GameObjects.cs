using System;

namespace Lab2
{
    public interface Attacker
    {
        void attack(Unit unit);
    }
    public interface Moveable
    {
        void move(int x, int y);
    }

    public abstract class GameObject
    {
        private readonly int id;
        private readonly string name;

        protected int x;
        protected int y;

        protected GameObject(int id, string name, int x, int y)
        {
            this.id = id;
            this.name = name;
            this.x = x;
            this.y = y;
        }

        public int getId()
        {
            return id;
        }
        public string getName()
        {
            return name;
        }
        public int getX()
        {
            return x;
        }
        public int getY()
        {
            return y;
        }
    }

    public abstract class Unit : GameObject
    {
        private float hp;

        protected Unit(int id, string name, int x, int y, float hp)
            : base(id, name, x, y)
        {
            if (!float.IsFinite(hp) || hp <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(hp), "Начальное здоровье должно быть положительным.");
            }

            this.hp = hp;
        }

        public bool isAlive()
        {
            return hp > 0;
        }
        public float getHp()
        {
            return hp;
        }

        public void receiveDamage(float damage)
        {
            if (!float.IsFinite(damage) || damage < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(damage), "Урон должен быть неотрицательным.");
            }

            hp = Math.Max(0f, hp - damage);
        }
    }

    public abstract class Building : GameObject
    {
        private readonly bool built;

        protected Building(int id, string name, int x, int y, bool built)
            : base(id, name, x, y)
        {
            this.built = built;
        }

        public bool isBuilt()
        {
            return built;
        }
    }

    public class Archer : Unit, Attacker, Moveable
    {
        private const float damage = 20f;

        public Archer(int id, string name, int x, int y, float hp)
            : base(id, name, x, y, hp)
        {
        }

        public void attack(Unit unit)
        {
            ArgumentNullException.ThrowIfNull(unit);

            if (!isAlive() || !unit.isAlive() || ReferenceEquals(this, unit))
            {
                return;
            }

            unit.receiveDamage(damage);
        }

        public void move(int x, int y)
        {
            if (!isAlive())
            {
                return;
            }

            this.x = x;
            this.y = y;
        }
    }

    public class Fort : Building, Attacker
    {
        private const float damage = 40f;

        public Fort(int id, string name, int x, int y, bool built)
            : base(id, name, x, y, built)
        {
        }

        public void attack(Unit unit)
        {
            ArgumentNullException.ThrowIfNull(unit);

            if (!isBuilt() || !unit.isAlive())
            {
                return;
            }

            unit.receiveDamage(damage);
        }
    }

    public class MobileHouse : Building, Moveable
    {
        public MobileHouse(int id, string name, int x, int y, bool built)
            : base(id, name, x, y, built)
        {
        }

        public void move(int x, int y)
        {
            if (!isBuilt())
            {
                return;
            }

            this.x = x;
            this.y = y;
        }
    }
}