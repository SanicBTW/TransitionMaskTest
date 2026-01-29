using JetBrains.Annotations;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Screens;

namespace TransCircTest.Game;

public partial class BufferedScreenStack : BufferedContainer<ScreenStack>
{
    private ScreenStack originalScreenStack;

    public BufferedScreenStack()
    {
        Child = originalScreenStack = new ScreenStack() { RelativeSizeAxes = Axes.Both, Anchor = Anchor.Centre, Origin = Anchor.Centre, Depth = 2 };
    }

    public ScreenStack Switch([CanBeNull] ScreenStack newScreenStack = null)
    {
        ScreenStack lastStack = Child;
        Remove(lastStack, false);
        Child = newScreenStack ?? originalScreenStack;
        return lastStack;
    }

    // just as calling CreateView but with set parameters
    public new BufferedContainerView<ScreenStack> CreateView()
    {
        BufferedContainerView<ScreenStack> ogView = base.CreateView();

        ogView.RelativeSizeAxes = Child.RelativeSizeAxes;
        ogView.Anchor = Child.Anchor;
        ogView.Origin = Child.Origin;
        ogView.SynchronisedDrawQuad = true;

        return ogView;
    }
}
