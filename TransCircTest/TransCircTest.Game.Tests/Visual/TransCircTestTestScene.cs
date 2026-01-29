using osu.Framework.Testing;

namespace TransCircTest.Game.Tests.Visual
{
    public abstract partial class TransCircTestTestScene : TestScene
    {
        protected override ITestSceneTestRunner CreateRunner() => new TransCircTestTestSceneTestRunner();

        private partial class TransCircTestTestSceneTestRunner : TransCircTestGameBase, ITestSceneTestRunner
        {
            private TestSceneTestRunner.TestRunner runner;

            protected override void LoadAsyncComplete()
            {
                base.LoadAsyncComplete();
                Add(runner = new TestSceneTestRunner.TestRunner());
            }

            public void RunTestBlocking(TestScene test) => runner.RunTestBlocking(test);
        }
    }
}