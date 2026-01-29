using osu.Framework.iOS;
using TransCircTest.Game;

namespace TransCircTest.iOS
{
    /// <inheritdoc />
    public class AppDelegate : GameApplicationDelegate
    {
        /// <inheritdoc />
        protected override osu.Framework.Game CreateGame() => new TransCircTestGame();
    }
}