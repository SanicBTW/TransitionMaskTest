using System;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Input.Events;
using osuTK;

namespace TransCircTest.Game;

public partial class CircleView : CompositeDrawable
{
    private float deltaSpeed = 30;

    public CircleView(BufferedScreenStack bufferedScreenStack)
    {
        Size = new Vector2(240);
        Masking = true;
        BorderColour = Colour4.Black;
        BorderThickness = 2;
        InternalChild = bufferedScreenStack.CreateView();
    }

    /*
    protected override void UpdateAfterChildren()
    {
        base.UpdateAfterChildren();

        CornerRadius = Math.Min(DrawSize.X, DrawSize.Y) / 2f;
    }*/

    /*
    protected override void OnDrag(DragEvent e)
    {
        Position += e.Delta;
    }

    protected override bool OnDragStart(DragStartEvent e) => true;

    protected override bool OnScroll(ScrollEvent e)
    {
        if (!e.ShiftPressed)
            return false;

        float delta = e.ScrollDelta.X * deltaSpeed;
        Vector2 newSize = new Vector2(delta);

        Vector2 nextSize = Size + newSize;
        if (nextSize.X <= 10)
            return false;

        this.ResizeTo(nextSize, 200D, Easing.OutQuint);

        return true;
    }*/
}
