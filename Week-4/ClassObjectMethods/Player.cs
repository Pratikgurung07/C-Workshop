namespace ClassObjectMethods
{
    public class Player
    {
        // TODO 1: instance fields playerName, level, health
        public string playerName = "";
        public int Level;
        public int health;

        // TODO 2: Default constructor
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        // TODO 3: Parameterized constructor
        public Player(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.Level = level;
            this.health = health;
        }
    }
}
