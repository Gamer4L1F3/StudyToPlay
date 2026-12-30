using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.UI;

namespace StudyToPlay.Common.UI;

[Autoload(Side = ModSide.Client)]
public class StudyUISystem : ModSystem
{
    private UserInterface userInterface;
    private StudyMenuState menu;
    private static bool visible;

    public override void Load()
    {
        if (Main.dedServ)
            return;

        menu = new StudyMenuState();
        menu.Activate();

        userInterface = new UserInterface();
        userInterface.SetState(menu);
        visible = false;
    }

    public override void UpdateUI(GameTime gameTime)
    {
        if (Main.dedServ || Main.gameMenu)
            return;

        if (visible)
            userInterface?.Update(gameTime);
    }

    public override void ModifyInterfaceLayers(System.Collections.Generic.List<GameInterfaceLayer> layers)
    {
        if (Main.dedServ || Main.gameMenu || !visible || userInterface == null)
            return;

        int index = layers.FindIndex(layer => layer.Name.Equals("Vanilla: Mouse Text"));
        if (index != -1)
        {
            layers.Insert(index, new LegacyGameInterfaceLayer("StudyToPlay: Study Menu", () =>
            {
                userInterface.Draw(Main.spriteBatch, new GameTime());
                return true;
            }, InterfaceScaleType.UI));
        }
    }

    public static void ToggleMenu()
    {
        if (Main.netMode != NetmodeID.SinglePlayer || Main.gameMenu || !Main.LocalPlayer.active)
            return;

        visible = !visible;
    }

    public static void HideMenu() => visible = false;

    public override void OnWorldUnload()
    {
        visible = false;
    }

    public override void Unload()
    {
        userInterface = null;
        menu = null;
        visible = false;
    }
}
