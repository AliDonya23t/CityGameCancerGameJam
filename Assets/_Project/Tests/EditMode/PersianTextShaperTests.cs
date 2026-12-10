using CancerGame.Localization;
using NUnit.Framework;

namespace CancerGame.Tests
{
    public class PersianTextShaperTests
    {
        [Test]
        public void ShapeForTmpRtl_ConnectsPersianLettersAndHandlesLamAlef()
        {
            string shaped = PersianTextShaper.ShapeForTmpRtl("سلام");
            // س(initial) + لا(final) + م(isolated)
            Assert.AreEqual("\uFEB3\uFEFC\uFEE1", shaped);
        }

        [Test]
        public void ShapeForTmpRtl_RespectsZwnjAndStripsControlChar()
        {
            string shaped = PersianTextShaper.ShapeForTmpRtl("می\u200Cشود");
            Assert.IsFalse(shaped.Contains("\u200C"), "ZWNJ must be stripped after breaking joins.");
            // م(initial) + ی(final) + ش(initial) + و(final) + د(isolated)
            Assert.AreEqual("\uFEE3\uFBFD\uFEB7\uFEEE\uFEA9", shaped);
        }

        [Test]
        public void ShapeForTmpRtl_PreReversesEmbeddedNumbersForTmpRtl()
        {
            string shaped = PersianTextShaper.ShapeForTmpRtl("امتیاز 150");
            // 150 -> ۱۵۰ -> pre-reversed to ۰۵۱ so TMP isRightToLeftText draws ۱۵۰ left-to-right
            Assert.IsTrue(shaped.EndsWith("\u06F0\u06F5\u06F1"), $"Unexpected shaped string: {shaped}");
        }

        [Test]
        public void ShapeForTmpRtl_HandlesPersianSpecificLettersPehChehJehKafGafYeh()
        {
            string shaped = PersianTextShaper.ShapeForTmpRtl("پچژکگی");
            Assert.IsNotEmpty(shaped);
            // پ(init) چ(med) ژ(fin) ک(init) گ(med) ی(fin)
            Assert.AreEqual("\uFB58\uFB7D\uFB8B\uFB90\uFB95\uFBFD", shaped);
        }

        [Test]
        public void ShapeForTmpRtl_MirrorsParenthesesAndPreservesNewlines()
        {
            string shaped = PersianTextShaper.ShapeForTmpRtl("خط (1)\nخط (2)");
            string[] lines = shaped.Split('\n');
            Assert.AreEqual(2, lines.Length);
            Assert.IsTrue(lines[0].Contains(")"));
            Assert.IsTrue(lines[0].Contains("("));
        }
    }
}
