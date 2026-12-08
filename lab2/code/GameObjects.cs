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
        private int id;
        private string name;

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
            if (damage < 0)
            {
                return;
            }

            hp = hp - damage;

            if (hp < 0)
            {
                hp = 0;
            }
        }
    }

    public abstract class Building : GameObject
    {
        private bool built;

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
        public Archer(int id, string name, int x, int y, float hp)
            : base(id, name, x, y, hp)
        {
        }

        public void attack(Unit unit)
        {
            if (isAlive())
            {
                unit.receiveDamage(20f);
            }
        }

        public void move(int x, int y)
        {
            if (isAlive())
            {
                this.x = x;
                this.y = y;
            }
        }
    }

    public class Fort : Building, Attacker
    {
        public Fort(int id, string name, int x, int y, bool built)
            : base(id, name, x, y, built)
        {
        }

        public void attack(Unit unit)
        {
            if (isBuilt())
            {
                unit.receiveDamage(40f);
            }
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
            this.x = x;
            this.y = y;
        }
    }
}