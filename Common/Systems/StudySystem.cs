using Terraria.ModLoader;
using StudyToPlay.Common.UI;

namespace StudyToPlay.Common.Systems;

[Autoload(Side = ModSide.Client)]
public class StudySystem : ModSystem
{
    public static System.Collections.Generic.List<StudyQuestion> Questions => StudyQuestionBank.Questions;

    public override void Load()
    {
        StudyQuestionBank.Load();
    }
}
