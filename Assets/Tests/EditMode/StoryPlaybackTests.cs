using CatKnight.Story;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace CatKnight.Tests.EditMode
{
    public sealed class StoryPlaybackTests
    {
        private static StoryIntroPage[] Pages => new[]
        {
            new StoryIntroPage(null, "ABCD", 4f),
            new StoryIntroPage(null, "EF", 2f)
        };

        [Test]
        public void AutoAdvanceOffCompletesTextAndKeepsCurrentPage()
        {
            var playback = new StoryPlaybackState(Pages, false, 1f).Advance(4f);

            Assert.AreEqual(0, playback.PageIndex);
            Assert.AreEqual(4, playback.VisibleCharacterCount);
            Assert.IsTrue(playback.IsTextComplete);
        }

        [Test]
        public void AutoAdvanceOnMovesExactlyOnceAtPageDeadline()
        {
            var playback = new StoryPlaybackState(Pages, true, 1f).Advance(4f);

            Assert.AreEqual(1, playback.PageIndex);
            Assert.AreEqual(0, playback.VisibleCharacterCount);
            Assert.IsFalse(playback.IsTextComplete);
        }

        [Test]
        public void NextImmediatelyStartsNextPageWhileTextIsTyping()
        {
            var playback = new StoryPlaybackState(Pages, false, 1f).Advance(1f).Next();

            Assert.AreEqual(1, playback.PageIndex);
            Assert.AreEqual(0, playback.VisibleCharacterCount);
        }

        [Test]
        public void PreviousRestartsPreviousPageFromZero()
        {
            var playback = new StoryPlaybackState(Pages, false, 1f).Next().Advance(1f).Previous();

            Assert.AreEqual(0, playback.PageIndex);
            Assert.AreEqual(0, playback.VisibleCharacterCount);
        }

        [Test]
        public void DefaultAssetPreservesFiveImagesInOrderAndAutoAdvanceStartsOff()
        {
            var asset = AssetDatabase.LoadAssetAtPath<StoryIntroSlides>("Assets/Data/Story/StoryIntroSlides.asset");
            Assert.NotNull(asset);
            var pages = asset.CopyPages();
            Assert.AreEqual(5, pages.Length);
            Assert.IsFalse(asset.AutoAdvance);
            Assert.AreEqual("sceen", pages[0].Image.texture.name);
            for (var index = 0; index < pages.Length; index++)
            {
                Assert.NotNull(pages[index].Image);
                Assert.AreSame(pages[index].Image, asset.GetImage(index));
                Assert.AreEqual(StoryIntroPage.DefaultDurationSeconds, pages[index].DurationSeconds);
            }
        }

        [Test]
        public void AutoAdvanceUsesEachPageDurationAndNeverLeavesLastPage()
        {
            var start = new StoryPlaybackState(Pages, true, 0.8f);
            var middle = start.Advance(4f);
            Assert.AreEqual(1, middle.PageIndex);
            Assert.AreEqual(0, middle.VisibleCharacterCount);
            var last = middle.Advance(2f);
            Assert.AreEqual(1, last.PageIndex);
            Assert.AreEqual(2, last.VisibleCharacterCount);
            Assert.AreEqual(0, start.PageIndex);
        }

        [Test]
        public void InvalidDurationsUseFiniteDefaultAndDoNotSkipMultiplePages()
        {
            var pages = new[]
            {
                new StoryIntroPage(null, "A", float.NaN),
                new StoryIntroPage(null, "B", float.PositiveInfinity),
                new StoryIntroPage(null, "C", -1f),
                new StoryIntroPage(null, "D", StoryIntroPage.MaxDurationSeconds + 1f)
            };
            foreach (var page in pages)
            {
                Assert.IsFalse(page.HasValidDuration);
                Assert.AreEqual(StoryIntroPage.DefaultDurationSeconds, page.DurationSeconds);
            }
            Assert.AreEqual(StoryIntroPage.DefaultDurationSeconds, pages[3].DurationSeconds);
            Assert.AreEqual(1, new StoryPlaybackState(pages, true, 0.8f).Advance(100f).PageIndex);
        }

        [Test]
        public void EmptyAndZeroDurationPagesRemainBounded()
        {
            var pages = new[] { new StoryIntroPage(null, string.Empty, 0f) };
            var playback = new StoryPlaybackState(pages, true, 1f).Advance(100f);

            Assert.AreEqual(0, playback.PageIndex);
            Assert.AreEqual(0, playback.VisibleCharacterCount);
            Assert.IsTrue(playback.IsTextComplete);
            Assert.IsFalse(playback.HasNext);
        }
    }
}
