using CatKnight.Story;
using NUnit.Framework;

namespace CatKnight.Tests.EditMode
{
    public class StoryNavigationTests
    {
        [Test]
        public void SingleImageIsBothFirstAndLast()
        {
            var state = new StoryNavigationState(1);
            Assert.IsFalse(state.BackVisible);
            Assert.IsTrue(state.NextVisible);
            Assert.IsFalse(state.NextInteractable);
            Assert.IsTrue(state.SkipInteractable);
            Assert.IsTrue(state.EnterMapVisible);
        }

        [Test]
        public void NavigationNeverMovesOutOfRangeOrMutatesEarlierState()
        {
            var start = new StoryNavigationState(3);
            var middle = start.Next();
            var end = middle.Next();
            Assert.AreEqual(0, start.Index);
            Assert.AreEqual(1, middle.Index);
            Assert.AreEqual(2, end.Index);
            Assert.AreEqual(2, end.Next().Index);
            Assert.AreEqual(1, end.Previous().Index);
            Assert.AreEqual(0, start.Previous().Index);
            Assert.IsTrue(middle.BackVisible);
            Assert.IsTrue(middle.NextInteractable);
        }

        [Test]
        public void EmptyListDisablesImageNavigationButRetainsSkip()
        {
            var empty = new StoryNavigationState(0);
            Assert.IsFalse(empty.BackVisible);
            Assert.IsFalse(empty.NextInteractable);
            Assert.IsFalse(empty.EnterMapVisible);
            Assert.IsTrue(empty.SkipInteractable);
            Assert.AreEqual(0, empty.Next().Index);
        }
    }
}
