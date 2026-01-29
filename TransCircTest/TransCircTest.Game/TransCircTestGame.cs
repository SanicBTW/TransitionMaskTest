using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Input.Events;
using osu.Framework.Screens;
using osuTK.Input;

namespace TransCircTest.Game
{
    public partial class TransCircTestGame : TransCircTestGameBase
    {
        private ScreenStack standardScreenStack;

        private BufferedScreenStack bufferedScreenStack;
        private ScreenStack bufScreenStack;

        private CircleView circleView;

        private ScreenStack targettingScreenStack;

        public bool IsOnBuffered;
        private bool isTransitioning;

        [BackgroundDependencyLoader]
        private void load()
        {
            Children =
            [
                // sit under the existing screenstack
                bufferedScreenStack = new BufferedScreenStack() { RelativeSizeAxes = Axes.Both, Depth = 3 },
                standardScreenStack = new ScreenStack() { RelativeSizeAxes = Axes.Both, Anchor = Anchor.Centre, Origin = Anchor.Centre, Depth = 2 },
                circleView = new CircleView(bufferedScreenStack) { Anchor = Anchor.Centre, Origin = Anchor.Centre, Depth = 1 }
            ];

            bufScreenStack = bufferedScreenStack.Child;
        }

        protected override void LoadComplete()
        {
            base.LoadComplete();

            standardScreenStack.Push(new MainScreen());
            bufScreenStack.Push(new SecondScreen());
        }

        public void MakeTransition(bool forward = true)
        {
            isTransitioning = true;

            if (forward)
            {
                circleView.ResizeTo(DrawSize, 500D, Easing.OutQuint).OnComplete(_ =>
                {
                    // remove the normal stack
                    Remove(standardScreenStack, false);

                    // switch the original buffered stack with the normal one we just removed
                    targettingScreenStack = bufferedScreenStack.Switch(standardScreenStack);
                    // add the new buffered stack
                    Add(targettingScreenStack);
                    // set the proper depth
                    // ChangeInternalChildDepth(targettingScreenStack,2);

                    // resize back the buffered one back
                    circleView.ResizeTo(240, 500D, Easing.InQuint).OnComplete(_ =>
                    {
                        // push to idle
                        // standardScreenStack.Push(new IdleScreen());

                        IsOnBuffered = true;
                        isTransitioning = false;
                    });
                });
            }
            else
            {
                // exit to the previous screen
                // standardScreenStack.Exit();

                circleView.ResizeTo(DrawSize, 500D, Easing.OutQuint).OnComplete(_ =>
                {
                    // remove the original buffered stack
                    Remove(targettingScreenStack, false);

                    // switch back to it (it saves the reference) normal one is back to be used
                    bufferedScreenStack.Switch();
                    targettingScreenStack = null;

                    // add back the normal stack
                    Add(standardScreenStack);
                    // set the proper depth
                    // ChangeInternalChildDepth(standardScreenStack, 2);

                    circleView.ResizeTo(240, 500D, Easing.InQuint).OnComplete(_ =>
                    {
                        IsOnBuffered = false;
                        isTransitioning = false;
                    });
                });
            }
        }

        protected override bool OnKeyDown(KeyDownEvent e)
        {
            if (isTransitioning)
                return false;

            bool forward = e.Key == Key.Enter || e.Key == Key.KeypadEnter;
            bool back = e.Key == Key.Escape;

            if (forward)
            {
                if (IsOnBuffered)
                    return false;

                MakeTransition();
            }

            if (back)
            {
                if (!IsOnBuffered)
                    return false;

                MakeTransition(false);
            }

            return true;
        }
    }
}
