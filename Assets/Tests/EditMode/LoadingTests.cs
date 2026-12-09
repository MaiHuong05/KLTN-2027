using System;
using CatKnight.Loading;
using NUnit.Framework;

namespace CatKnight.Tests.EditMode
{
    public class LoadingTests
    {
        [Test]
        public void TipSelectorIgnoresBlankEntries()
        {
            var tips = new[] { "", "  ", "Mẹo thử nghiệm" };

            var selected = LoadingTipSelector.Select(tips, new Random(4), string.Empty);

            Assert.AreEqual("Mẹo thử nghiệm", selected);
        }

        [Test]
        public void TipSelectorReadsOneRandomNonBlankLineFromMultilineText()
        {
            var selected = LoadingTipSelector.SelectLine("\nDòng A\r\n  \nDòng B", new Random(0));

            Assert.That(selected, Is.EqualTo("Dòng A").Or.EqualTo("Dòng B"));
        }

        [Test]
        public void TipSelectorDoesNotRepeatPreviousWhenAlternativesExist()
        {
            var tips = new[] { "Mẹo A", "Mẹo B" };

            var selected = LoadingTipSelector.Select(tips, new Random(0), "Mẹo A");

            Assert.AreEqual("Mẹo B", selected);
        }

        [Test]
        public void TipSelectorReturnsEmptyForMissingTips()
        {
            Assert.AreEqual(string.Empty, LoadingTipSelector.Select(null, new Random(1), string.Empty));
            Assert.AreEqual(string.Empty, LoadingTipSelector.Select(Array.Empty<string>(), new Random(1), string.Empty));
        }

        [Test]
        public void FrameSequenceLoopsInOrder()
        {
            var sequence = new LoadingFrameSequence(12);

            for (var i = 0; i < 12; i++) Assert.AreEqual(i, sequence.Next());
            Assert.AreEqual(0, sequence.Next());
        }

        [Test]
        public void EmptyFrameSequenceRemainsSafe()
        {
            var sequence = new LoadingFrameSequence(0);

            Assert.AreEqual(-1, sequence.Next());
            Assert.AreEqual(-1, sequence.Next());
        }
    }
}
