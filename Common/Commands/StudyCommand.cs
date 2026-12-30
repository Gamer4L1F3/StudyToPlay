using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using StudyToPlay.Common.Players;

namespace StudyToPlay.Common.Commands;

public class StudyCommand : ModCommand
{
    public override string Command => "study";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Open the Study to Play menu (single-player only).";
    public override string Usage => "/study";

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Main.netMode != NetmodeID.SinglePlayer)
        {
            caller.Reply("Study to Play progression currently supports single-player only.");
            return;
        }

        StudyToPlay.Common.UI.StudyUISystem.ToggleMenu();
    }
}

public class StudyBossCommand : ModCommand
{
    public override string Command => "studyboss";
    public override CommandType Type => CommandType.Chat;
    public override string Description => "Mark your purchased Boss Permit as used.";
    public override string Usage => "/studyboss";

    public override void Action(CommandCaller caller, string input, string[] args)
    {
        if (Main.netMode != NetmodeID.SinglePlayer)
        {
            caller.Reply("Study to Play progression currently supports single-player only.");
            return;
        }

        var player = caller.Player.GetModPlayer<StudyPlayer>();
        if (!player.HasBossPermit)
        {
            caller.Reply("You need to buy a Boss Permit in the Study menu first.");
            return;
        }

        player.HasBossPermit = false;
        caller.Reply("Boss Permit marked as used. This version does not intercept or authorize actual boss-summoning items yet.");
    }
}
