using Microsoft.Xna.Framework.Input;
using Terraria.ModLoader;

namespace StudyToPlay;

public class StudyToPlay : Mod
{
    internal static ModKeybind OpenMenuKeybind { get; private set; }

    public override void Load()
    {
        OpenMenuKeybind = KeybindLoader.RegisterKeybind(this, "OpenStudyMenu", Keys.P);
    }

    public override void Unload()
    {
        OpenMenuKeybind = null;
    }
}
