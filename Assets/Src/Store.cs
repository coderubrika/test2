namespace Test2
{
    public class Store
    {
        private static Store instance;
        public static Store Instance => instance ??= new Store();
        private Store() {}

        public GameConfig GameConfig { get; set; }
        public Weapon[] Weapons { get; set; }
        public MonoPool<Bullet> BulletsPool { get; set; }
        public MonoPool<EnemyContext>[] EnemiesPoolArray { get; set; }
    }
}