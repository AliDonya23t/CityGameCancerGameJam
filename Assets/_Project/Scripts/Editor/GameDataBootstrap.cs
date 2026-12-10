using CancerGame.Core;
using UnityEditor;
using UnityEngine;

namespace CancerGame.Editor
{
    public static class GameDataBootstrap
    {
        private const string DataFolder = "Assets/_Project/Data";

        [MenuItem("CancerGame/Generate GDD Data Assets")]
        public static void GenerateAllDataAssets()
        {
            EnsureFolder("Assets/_Project", "Data");

            // 1. Lung Cancer Profile
            CreateOrUpdateCancerProfile(
                $"{DataFolder}/Cancer_Lung.asset",
                CancerType.Lung,
                "تومور ریه",
                "توده‌ای موضعی در بافت تنفسی؛ شامل قرص، دارودرمانی و پرتودرمانی",
                "در سرطان ریه، توده‌ای در بافت تنفسی شکل می‌گیرد که در ظاهر اولیه ممکن است دیده نشود. در درمان آن از قرص‌های هدفمند، شیمی‌درمانی و پرتودرمانی موضعی کمک می‌گیریم تا توده کوچک شود.",
                new Color(0.24f, 0.56f, 0.78f, 1f),
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror, MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG5_BeamGrid },
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror },
                new[]
                {
                    "ظاهرم که کاملاً عادیه، ولی دکتر گفت باید شروع کنیم. من آماده‌ام؛ قدم به قدم میریم جلو.",
                    "یکم رنگم پریده و نفسم تندتر شده، طبیعیه؛ داریم به توده فشار میاریم و من کوتاه نمیام.",
                    "آخ، سرفه‌هام خونی شده و موهام هم داره می‌ریزه، ولی من قوی‌ام؛ با این بیماری می‌جنگم و شکستش می‌دم.",
                    "ظاهرم عوض شده و قفسه سینه‌م یکم می‌سوزه، اما می‌دونم این یعنی درمان داره اثر می‌کنه. تا آخرش هستم!"
                });

            // 2. Colon Cancer Profile
            CreateOrUpdateCancerProfile(
                $"{DataFolder}/Cancer_Colon.asset",
                CancerType.Colon,
                "سرطان روده بزرگ",
                "توده در دیواره‌ی گوارش؛ محوریت با قرص خوراکی و دارودرمانی",
                "در سرطان روده بزرگ، توده در دیواره‌ی دستگاه گوارش رشد می‌کند و نزدیک بافت‌های حساسی است که سریع نوسازی می‌شوند. درمان اصلی بر قرص‌های خوراکی و شیمی‌درمانی استوار است و پرتو نقش کمکی دارد.",
                new Color(0.27f, 0.64f, 0.52f, 1f),
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG3_CellSort, MinigameId.MG4_Mirror },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG4_Mirror },
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG4_Mirror },
                new[]
                {
                    "شاید از بیرون معلوم نباشه، اما توی بدنم یه نبرد شروع شده و قراره با حوصله ببریمش.",
                    "یکم حالت تهوع و بی‌حالی دارم، اما روحیه‌م سر جاشه؛ قرص‌ها دارن کارشونو انجام میدن.",
                    "شکمم اذیت می‌کنه و موهام ریخته، ولی این عوارض موقتیه؛ من قوی‌تر از این حرفام.",
                    "خسته‌ام و انگشتام یکم گزگز می‌کنه، ولی نگاه کن: شدت بیماری داره کم میشه! با هم از پسش برمیایم."
                });

            // 3. Leukemia Profile
            CreateOrUpdateCancerProfile(
                $"{DataFolder}/Cancer_Leukemia.asset",
                CancerType.Leukemia,
                "سرطان خون (لوسمی)",
                "درگیری در جریان خون و مغز استخوان؛ درمان با قرص و شیمی‌درمانی بدون پرتو",
                "در لوسمی، توده‌ی متمرکزی وجود ندارد و سلول‌های بیمار در خون و مغز استخوان پخش هستند. به همین دلیل پرتودرمانی موضعی کاربرد اصلی ندارد و درمان با قرص و شیمی‌درمانی سیستمیک پیش می‌رود.",
                new Color(0.76f, 0.36f, 0.42f, 1f),
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner, MinigameId.MG3_CellSort },
                new[] { MinigameId.MG3_CellSort, MinigameId.MG2_DrugRunner },
                new[] { MinigameId.MG1_Pill, MinigameId.MG2_DrugRunner },
                new[]
                {
                    "سلول‌های بیمار توی خونم پخش شدن، ولی روحیه‌ی من قویه و درمان رو همین الان شروع می‌کنیم.",
                    "رنگم خیلی پریده و زود کبود میشم، حق داره بدنم؛ دارو داره خون رو پاک‌سازی می‌کنه.",
                    "ایمنیم پایین اومده و موهام داره می‌ریزه، اما امیدم سر جاشه؛ هر جلسه یه قدم به آرامش نزدیک‌ترم.",
                    "این روزها سخت‌تره، ولی می‌دونم این عوارض بخشی از مسیر درمانه. من کم نمیارم و قوی می‌مونم."
                });

            // 5 Treatment Briefs
            CreateOrUpdateBrief(
                $"{DataFolder}/Brief_MG1.asset",
                MinigameId.MG1_Pill,
                "دوره‌ی قرص درمانی",
                "قرص وارد بدن می‌شود تا مستقیم سراغ سلول‌های سرطانی برود؛ در این مسیر مراقب سلول‌های سالم و دیواره‌های بافت باش.",
                "انگشت را چپ و راست بکش تا قرص هدایت شود؛ سوخت بگیر و سلول‌های سرطانی را بزن.",
                new Color(0.25f, 0.62f, 0.80f, 1f));

            CreateOrUpdateBrief(
                $"{DataFolder}/Brief_MG2.asset",
                MinigameId.MG2_DrugRunner,
                "دارودرمانی ۱ (شیمی‌درمانی پایه)",
                "داروی شیمی‌درمانی با سرعت در بدن حرکت می‌کند و دنبال سلول‌های پرتکثیر می‌گردد؛ اگر سرعتت بالا باشد درمان سریع‌تر است، اما عوارض هم زودتر ظاهر می‌شوند.",
                "با کشیدن انگشت یا لمس چپ و راست صفحه، میان ۳ مسیر جابه‌جا شو و از موانع رد شو.",
                new Color(0.32f, 0.56f, 0.78f, 1f));

            CreateOrUpdateBrief(
                $"{DataFolder}/Brief_MG3.asset",
                MinigameId.MG3_CellSort,
                "دارودرمانی ۲ (تفکیک سلولی)",
                "در این مرحله دارو باید سلول‌های مقاوم‌تر را از سلول‌های سالم خون جدا کند؛ تشخیص سریع سلول سرطانی حباب‌دار نقش کلیدی دارد.",
                "۳۰ سلول را با کشیدن انگشت در ۳ ظرف درست (سفید، قرمز صاف، قرمز حباب‌دار) جدا کن.",
                new Color(0.75f, 0.35f, 0.45f, 1f));

            CreateOrUpdateBrief(
                $"{DataFolder}/Brief_MG4.asset",
                MinigameId.MG4_Mirror,
                "پرتودرمانی ۱ (پازل آینه و نور)",
                "پرتودرمانی به صورت موضعی روی تومور می‌تابد؛ با آینه‌ها مسیر پرتو را از میان بافت‌های سالم به تومور برسان.",
                "آینه‌ها را در ردیف خودشان جابه‌جا کن و با کشیدن دستگیره بچرخان تا پرتو به هدف برسد.",
                new Color(0.84f, 0.62f, 0.22f, 1f));

            CreateOrUpdateBrief(
                $"{DataFolder}/Brief_MG5.asset",
                MinigameId.MG5_BeamGrid,
                "پرتودرمانی ۲ (همگرایی ۴ پرتو)",
                "پرتوهای همگرا از چهار جهت فقط در نقطه‌ی تقاطعشان قدرت کامل دارند؛ الگوهای تابش را به خاطر بسپار و دقیق نشانه بگیر.",
                "به ۴ فلش روشن‌شده در اطراف جدول ۶×۶ دقت کن و خانه‌ی محل تقاطع آن‌ها را به ترتیب لمس کن.",
                new Color(0.78f, 0.50f, 0.22f, 1f));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void CreateOrUpdateCancerProfile(
            string path,
            CancerType type,
            string title,
            string summary,
            string brief,
            Color accent,
            MinigameId[] initial,
            MinigameId[] highPool,
            MinigameId[] lowPool,
            string[] dialogues)
        {
            var asset = AssetDatabase.LoadAssetAtPath<CancerProfileSO>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<CancerProfileSO>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.cancerType = type;
            asset.displayTitle = title;
            asset.shortCardSummary = summary;
            asset.briefInfo = brief;
            asset.accentColor = accent;
            asset.initialSequence = initial;
            asset.highSeverityRepeatPool = highPool;
            asset.lowSeverityRepeatPool = lowPool;
            asset.dialogueBySideEffectLevel = dialogues;
            EditorUtility.SetDirty(asset);
        }

        private static void CreateOrUpdateBrief(
            string path,
            MinigameId id,
            string title,
            string desc,
            string hint,
            Color accent)
        {
            var asset = AssetDatabase.LoadAssetAtPath<TreatmentBriefSO>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<TreatmentBriefSO>();
                AssetDatabase.CreateAsset(asset, path);
            }

            asset.minigameId = id;
            asset.treatmentTitle = title;
            asset.briefDescription = desc;
            asset.controlHint = hint;
            asset.accentColor = accent;
            EditorUtility.SetDirty(asset);
        }

        public static void EnsureFolder(string parent, string child)
        {
            if (!AssetDatabase.IsValidFolder($"{parent}/{child}"))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }
    }
}
