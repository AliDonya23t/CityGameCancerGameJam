namespace CancerGame.Core
{
    public enum CancerType
    {
        Lung = 0,
        Colon = 1,
        Leukemia = 2
    }

    public enum MinigameId
    {
        MG1_Pill = 0,
        MG2_DrugRunner = 1,
        MG3_CellSort = 2,
        MG4_Mirror = 3,
        MG5_BeamGrid = 4
    }

    public enum ImpactTier
    {
        Weak = 0,
        Medium = 1,
        Max = 2
    }

    public static class SceneNames
    {
        public const string BootAndMenu = "00_BootAndMenu";
        public const string OutsideHub = "01_OutsideHub";
        public const string MG1_PillRiver = "02_MG1_PillRiver";
        public const string MG2_DrugRunner = "03_MG2_DrugRunner";
        public const string MG3_CellSort = "04_MG3_CellSort";
        public const string MG4_MirrorLight = "05_MG4_MirrorLight";
        public const string MG5_BeamGrid = "06_MG5_BeamGrid";

        public static string GetMinigameScene(MinigameId id)
        {
            switch (id)
            {
                case MinigameId.MG1_Pill: return MG1_PillRiver;
                case MinigameId.MG2_DrugRunner: return MG2_DrugRunner;
                case MinigameId.MG3_CellSort: return MG3_CellSort;
                case MinigameId.MG4_Mirror: return MG4_MirrorLight;
                case MinigameId.MG5_BeamGrid: return MG5_BeamGrid;
                default: return MG1_PillRiver;
            }
        }
    }
}
