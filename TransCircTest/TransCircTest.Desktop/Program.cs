using osu.Framework.Platform;
using osu.Framework;
using TransCircTest.Game;

namespace TransCircTest.Desktop
{
    public static class Program
    {
        public static void Main()
        {
            using (GameHost host = Host.GetSuitableDesktopHost(@"TransCircTest"))
            using (osu.Framework.Game game = new TransCircTestGame())
                host.Run(game);
        }
    }
}