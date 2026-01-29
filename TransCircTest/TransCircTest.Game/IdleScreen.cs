using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Screens;

namespace TransCircTest.Game;

// idle screen
public partial class IdleScreen : Screen
{
    public IdleScreen() { InternalChild = new Box() { Colour = Colour4.Black, RelativeSizeAxes = Axes.Both }; }
}
