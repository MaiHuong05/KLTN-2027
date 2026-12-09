using CatKnight.Core;
using NUnit.Framework;

namespace CatKnight.Tests.EditMode
{
    public class SceneTransitionServiceTests
    {
        [Test]
        public void MissingMapDoesNotInvokeLoaderAndReturnsActionableMessage()
        {
            var loader = new FakeSceneLoader(false);
            var service = new SceneTransitionService(loader);

            var result = service.Request("Map01");

            Assert.IsFalse(result.Succeeded);
            StringAssert.Contains("Map 1 chưa sẵn sàng", result.Message);
            Assert.AreEqual(0, loader.LoadCalls);
        }

        [Test]
        public void RepeatedRequestsWhileLoadingOnlyLoadOnce()
        {
            var loader = new FakeSceneLoader(true);
            var service = new SceneTransitionService(loader);

            var first = service.Request("Map01");
            var second = service.Request("Map01");

            Assert.IsTrue(first.Started);
            Assert.IsFalse(second.Started);
            Assert.AreEqual(1, loader.LoadCalls);
        }

        private sealed class FakeSceneLoader : ISceneLoader
        {
            private readonly bool available;

            public FakeSceneLoader(bool available)
            {
                this.available = available;
            }

            public int LoadCalls { get; private set; }

            public bool IsAvailable(string sceneName)
            {
                return available && sceneName == "Map01";
            }

            public void Load(string sceneName)
            {
                LoadCalls++;
            }
        }
    }
}
