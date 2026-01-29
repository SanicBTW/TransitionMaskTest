using osu.Framework.Allocation;
using osu.Framework.Graphics.Primitives;
using osu.Framework.Graphics.Textures;
using osu.Framework.Screens;
using TransCircTest.Game.los;

namespace TransCircTest.Game;

public partial class SecondScreen : Screen
{
    [BackgroundDependencyLoader]
    private void load(TextureStore textures)
    {
        InternalChildren =
        [
            new Backdrop(-2, true)
            {
                TextureRectangle = new RectangleF(0, 0, 256, 256),
                Texture = textures.Get("Hard", WrapMode.Repeat, WrapMode.Repeat)
            }
        ];
    }
}
