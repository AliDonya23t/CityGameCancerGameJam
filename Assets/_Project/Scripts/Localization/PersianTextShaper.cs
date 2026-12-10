using System;
using System.Collections.Generic;
using System.Text;

namespace CancerGame.Localization
{
    /// <summary>
    /// Contextual Persian/Arabic shaper for Unity TextMeshPro with isRightToLeftText = true.
    /// Shapes letters into Unicode presentation forms in logical order, handles Lam-Alef ligatures
    /// and ZWNJ breaks, converts digits to Persian digits, and pre-reverses embedded LTR runs
    /// so TMP's per-line RTL layout renders multi-line Persian paragraphs properly.
    /// </summary>
    public static class PersianTextShaper
    {
        private readonly struct GlyphForms
        {
            public readonly char Isolated;
            public readonly char Final;
            public readonly char Initial;
            public readonly char Medial;
            public readonly bool JoinsLeft;

            public GlyphForms(char isolated, char final, char initial, char medial, bool joinsLeft)
            {
                Isolated = isolated;
                Final = final;
                Initial = initial;
                Medial = medial;
                JoinsLeft = joinsLeft;
            }
        }

        private static readonly Dictionary<char, GlyphForms> Forms = new Dictionary<char, GlyphForms>
        {
            // Right-joining only letters (do not join to the following letter)
            ['\u0622'] = new GlyphForms('\uFE81', '\uFE82', '\uFE81', '\uFE82', false), // آ
            ['\u0623'] = new GlyphForms('\uFE83', '\uFE84', '\uFE83', '\uFE84', false), // أ
            ['\u0624'] = new GlyphForms('\uFE85', '\uFE86', '\uFE85', '\uFE86', false), // ؤ
            ['\u0625'] = new GlyphForms('\uFE87', '\uFE88', '\uFE87', '\uFE88', false), // إ
            ['\u0627'] = new GlyphForms('\uFE8D', '\uFE8E', '\uFE8D', '\uFE8E', false), // ا
            ['\u0629'] = new GlyphForms('\uFE93', '\uFE94', '\uFE93', '\uFE94', false), // ة
            ['\u062F'] = new GlyphForms('\uFEA9', '\uFEAA', '\uFEA9', '\uFEAA', false), // د
            ['\u0630'] = new GlyphForms('\uFEAB', '\uFEAC', '\uFEAB', '\uFEAC', false), // ذ
            ['\u0631'] = new GlyphForms('\uFEAD', '\uFEAE', '\uFEAD', '\uFEAE', false), // ر
            ['\u0632'] = new GlyphForms('\uFEAF', '\uFEB0', '\uFEAF', '\uFEB0', false), // ز
            ['\u0698'] = new GlyphForms('\uFB8A', '\uFB8B', '\uFB8A', '\uFB8B', false), // ژ
            ['\u0648'] = new GlyphForms('\uFEED', '\uFEEE', '\uFEED', '\uFEEE', false), // و

            // Dual-joining letters
            ['\u0626'] = new GlyphForms('\uFE89', '\uFE8A', '\uFE8B', '\uFE8C', true),  // ئ
            ['\u0628'] = new GlyphForms('\uFE8F', '\uFE90', '\uFE91', '\uFE92', true),  // ب
            ['\u067E'] = new GlyphForms('\uFB56', '\uFB57', '\uFB58', '\uFB59', true),  // پ
            ['\u062A'] = new GlyphForms('\uFE95', '\uFE96', '\uFE97', '\uFE98', true),  // ت
            ['\u062B'] = new GlyphForms('\uFE99', '\uFE9A', '\uFE9B', '\uFE9C', true),  // ث
            ['\u062C'] = new GlyphForms('\uFE9D', '\uFE9E', '\uFE9F', '\uFEA0', true),  // ج
            ['\u0686'] = new GlyphForms('\uFB7A', '\uFB7B', '\uFB7C', '\uFB7D', true),  // چ
            ['\u062D'] = new GlyphForms('\uFEA1', '\uFEA2', '\uFEA3', '\uFEA4', true),  // ح
            ['\u062E'] = new GlyphForms('\uFEA5', '\uFEA6', '\uFEA7', '\uFEA8', true),  // خ
            ['\u0633'] = new GlyphForms('\uFEB1', '\uFEB2', '\uFEB3', '\uFEB4', true),  // س
            ['\u0634'] = new GlyphForms('\uFEB5', '\uFEB6', '\uFEB7', '\uFEB8', true),  // ش
            ['\u0635'] = new GlyphForms('\uFEB9', '\uFEBA', '\uFEBB', '\uFEBC', true),  // ص
            ['\u0636'] = new GlyphForms('\uFEBD', '\uFEBE', '\uFEBF', '\uFEC0', true),  // ض
            ['\u0637'] = new GlyphForms('\uFEC1', '\uFEC2', '\uFEC3', '\uFEC4', true),  // ط
            ['\u0638'] = new GlyphForms('\uFEC5', '\uFEC6', '\uFEC7', '\uFEC8', true),  // ظ
            ['\u0639'] = new GlyphForms('\uFEC9', '\uFECA', '\uFECB', '\uFECC', true),  // ع
            ['\u063A'] = new GlyphForms('\uFECD', '\uFECE', '\uFECF', '\uFED0', true),  // غ
            ['\u0641'] = new GlyphForms('\uFED1', '\uFED2', '\uFED3', '\uFED4', true),  // ف
            ['\u0642'] = new GlyphForms('\uFED5', '\uFED6', '\uFED7', '\uFED8', true),  // ق
            ['\u06A9'] = new GlyphForms('\uFB8E', '\uFB8F', '\uFB90', '\uFB91', true),  // ک
            ['\u06AF'] = new GlyphForms('\uFB92', '\uFB93', '\uFB94', '\uFB95', true),  // گ
            ['\u0644'] = new GlyphForms('\uFEDD', '\uFEDE', '\uFEDF', '\uFEE0', true),  // ل
            ['\u0645'] = new GlyphForms('\uFEE1', '\uFEE2', '\uFEE3', '\uFEE4', true),  // م
            ['\u0646'] = new GlyphForms('\uFEE5', '\uFEE6', '\uFEE7', '\uFEE8', true),  // ن
            ['\u0647'] = new GlyphForms('\uFEE9', '\uFEEA', '\uFEEB', '\uFEEC', true),  // ه
            ['\u06CC'] = new GlyphForms('\uFBFC', '\uFBFD', '\uFBFE', '\uFBFF', true),  // ی
            ['\u0640'] = new GlyphForms('\u0640', '\u0640', '\u0640', '\u0640', true),  // ـ tatweel
            ['\u0621'] = new GlyphForms('\uFE80', '\uFE80', '\uFE80', '\uFE80', false), // ء
        };

        /// <summary>
        /// Shapes Persian text for a TMP_Text component that has isRightToLeftText = true.
        /// Keeps logical line order so TMP wraps lines top-to-bottom correctly.
        /// </summary>
        public static string ShapeForTmpRtl(string input, bool convertDigitsToPersian = true)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Normalize Arabic kaf/yeh to Persian equivalents and optionally convert ASCII digits
            string normalized = Normalize(input, convertDigitsToPersian);

            // Process line-by-line preserving explicit line breaks
            string[] lines = normalized.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                lines[i] = ShapeSingleLogicalLine(lines[i]);
            }

            return string.Join("\n", lines);
        }

        public static string ToPersianDigits(string input)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            var sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c >= '0' && c <= '9')
                    sb.Append((char)('\u06F0' + (c - '0')));
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private static string Normalize(string input, bool convertDigits)
        {
            var sb = new StringBuilder(input.Length);
            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];
                if (c == '\r') continue;
                if (c == '\u064A' || c == '\u0649') c = '\u06CC'; // ي / ى -> ی
                else if (c == '\u0643') c = '\u06A9';             // ك -> ک
                else if (convertDigits && c >= '0' && c <= '9')
                    c = (char)('\u06F0' + (c - '0'));
                sb.Append(c);
            }
            return sb.ToString();
        }

        private static string ShapeSingleLogicalLine(string line)
        {
            if (string.IsNullOrEmpty(line))
                return string.Empty;

            // Step 1: Contextual Persian shaping & Lam-Alef ligatures in logical order
            var shaped = new StringBuilder(line.Length);
            int n = line.Length;

            for (int i = 0; i < n; i++)
            {
                char c = line[i];

                // ZWNJ acts as a join-breaker during neighbor lookups, then is omitted to avoid tofu glyphs
                if (c == '\u200C' || c == '\u200D')
                    continue;

                // Skip combining diacritics silently in game UI if needed, or pass through
                if (IsDiacritic(c))
                    continue;

                // Handle Lam + Alef ligatures
                if (c == '\u0644' && i + 1 < n)
                {
                    char nextRaw = line[i + 1];
                    if (TryGetLamAlefLigature(nextRaw, out char isoLig, out char finLig))
                    {
                        bool prevJoins = PreviousLetterJoinsLeft(line, i);
                        shaped.Append(prevJoins ? finLig : isoLig);
                        i++; // consume Alef
                        continue;
                    }
                }

                if (Forms.TryGetValue(c, out GlyphForms gf))
                {
                    bool prevJoins = PreviousLetterJoinsLeft(line, i);
                    bool nextJoins = gf.JoinsLeft && NextLetterAcceptsRightJoin(line, i);

                    if (prevJoins && nextJoins) shaped.Append(gf.Medial);
                    else if (prevJoins) shaped.Append(gf.Final);
                    else if (nextJoins) shaped.Append(gf.Initial);
                    else shaped.Append(gf.Isolated);
                }
                else
                {
                    shaped.Append(MirrorBracketForTmpRtl(c));
                }
            }

            // Step 2: Pre-reverse embedded LTR runs (digits & Latin tokens) so TMP isRightToLeftText restores LTR visual order
            return PreReverseEmbeddedLtrRuns(shaped.ToString());
        }

        private static bool PreviousLetterJoinsLeft(string s, int index)
        {
            for (int j = index - 1; j >= 0; j--)
            {
                char p = s[j];
                if (IsDiacritic(p)) continue;
                if (p == '\u200C') return false; // ZWNJ explicitly breaks joining
                if (Forms.TryGetValue(p, out GlyphForms prevForms))
                    return prevForms.JoinsLeft;
                return false;
            }
            return false;
        }

        private static bool NextLetterAcceptsRightJoin(string s, int index)
        {
            for (int j = index + 1; j < s.Length; j++)
            {
                char nx = s[j];
                if (IsDiacritic(nx)) continue;
                if (nx == '\u200C') return false; // ZWNJ explicitly breaks joining
                return Forms.ContainsKey(nx);
            }
            return false;
        }

        private static bool TryGetLamAlefLigature(char alef, out char isolated, out char final)
        {
            switch (alef)
            {
                case '\u0622': isolated = '\uFEF5'; final = '\uFEF6'; return true; // لآ
                case '\u0623': isolated = '\uFEF7'; final = '\uFEF8'; return true; // لأ
                case '\u0625': isolated = '\uFEF9'; final = '\uFEFA'; return true; // لإ
                case '\u0627': isolated = '\uFEFB'; final = '\uFEFC'; return true; // لا
                default: isolated = default; final = default; return false;
            }
        }

        private static bool IsDiacritic(char c)
        {
            return (c >= '\u064B' && c <= '\u065F') || c == '\u0670';
        }

        private static char MirrorBracketForTmpRtl(char c)
        {
            switch (c)
            {
                case '(': return ')';
                case ')': return '(';
                case '[': return ']';
                case ']': return '[';
                case '{': return '}';
                case '}': return '{';
                case '\u00AB': return '\u00BB'; // « -> »
                case '\u00BB': return '\u00AB'; // » -> «
                default: return c;
            }
        }

        private static string PreReverseEmbeddedLtrRuns(string shaped)
        {
            char[] chars = shaped.ToCharArray();
            int i = 0;
            int len = chars.Length;

            while (i < len)
            {
                if (IsLtrRunStart(chars[i]))
                {
                    int start = i;
                    int end = i;
                    i++;
                    while (i < len && (IsLtrRunCore(chars[i]) || IsLtrRunConnector(chars, i)))
                    {
                        if (IsLtrRunCore(chars[i]))
                            end = i;
                        i++;
                    }

                    // Reverse [start..end] in place
                    Array.Reverse(chars, start, end - start + 1);
                }
                else
                {
                    i++;
                }
            }

            return new string(chars);
        }

        private static bool IsLtrRunStart(char c)
        {
            return IsAsciiLetter(c) || IsAnyDigit(c);
        }

        private static bool IsLtrRunCore(char c)
        {
            return IsAsciiLetter(c) || IsAnyDigit(c) || c == '%' || c == '\u066A';
        }

        private static bool IsLtrRunConnector(char[] chars, int idx)
        {
            char c = chars[idx];
            if (c != '.' && c != ',' && c != ':' && c != '/' && c != '-' && c != '+' && c != '×' && c != ' ' && c != '_')
                return false;

            // Only treat as connector if followed by another LTR core character
            return idx + 1 < chars.Length && IsLtrRunCore(chars[idx + 1]);
        }

        private static bool IsAsciiLetter(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        }

        private static bool IsAnyDigit(char c)
        {
            return (c >= '0' && c <= '9')
                || (c >= '\u06F0' && c <= '\u06F9')
                || (c >= '\u0660' && c <= '\u0669');
        }
    }
}
