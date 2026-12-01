using System;
using Dalamud.Game.Text;
using Dalamud.Bindings.ImGui;

namespace NoClippy
{
    public partial class Configuration
    {
        public bool LogToChat = false;
        public XivChatType LogChatType = XivChatType.None;
    }
}

// This is a module because why not
namespace NoClippy.Modules
{
    public class Logging : Module
    {
        public override int DrawOrder => 8;

        public override void DrawConfig()
        {
            if (ImGui.Checkbox(Loc.T("Output to Chat Log"), ref NoClippy.Config.LogToChat))
                NoClippy.Config.Save();
            PluginUI.SetItemTooltip(Loc.T("Sends logging to the chat log instead."));

            if (!NoClippy.Config.LogToChat) return;

            if (ImGui.BeginCombo(Loc.T("Log Chat Type"), ChatTypeName(NoClippy.Config.LogChatType)))
            {
                foreach (var chatType in Enum.GetValues<XivChatType>())
                {
                    if (!ImGui.Selectable(ChatTypeName(chatType))) continue;

                    NoClippy.Config.LogChatType = chatType;
                    NoClippy.Config.Save();
                }

                ImGui.EndCombo();
            }

            PluginUI.SetItemTooltip(Loc.T("Overrides the default Dalamud chat channel."));
        }

        // Display name of a chat type; the enum name stays the English text and the item's ID (Loc.Label).
        private static string ChatTypeName(XivChatType type) => type switch
        {
            XivChatType.None => Loc.Label("None"),
            XivChatType.Debug => Loc.Label("Debug"),
            XivChatType.Urgent => Loc.Label("Urgent"),
            XivChatType.Notice => Loc.Label("Notice"),
            XivChatType.Say => Loc.Label("Say"),
            XivChatType.Shout => Loc.Label("Shout"),
            XivChatType.TellOutgoing => Loc.Label("TellOutgoing"),
            XivChatType.TellIncoming => Loc.Label("TellIncoming"),
            XivChatType.Party => Loc.Label("Party"),
            XivChatType.Alliance => Loc.Label("Alliance"),
            XivChatType.Ls1 => Loc.Label("Ls1"),
            XivChatType.Ls2 => Loc.Label("Ls2"),
            XivChatType.Ls3 => Loc.Label("Ls3"),
            XivChatType.Ls4 => Loc.Label("Ls4"),
            XivChatType.Ls5 => Loc.Label("Ls5"),
            XivChatType.Ls6 => Loc.Label("Ls6"),
            XivChatType.Ls7 => Loc.Label("Ls7"),
            XivChatType.Ls8 => Loc.Label("Ls8"),
            XivChatType.FreeCompany => Loc.Label("FreeCompany"),
            XivChatType.NoviceNetwork => Loc.Label("NoviceNetwork"),
            XivChatType.CustomEmote => Loc.Label("CustomEmote"),
            XivChatType.StandardEmote => Loc.Label("StandardEmote"),
            XivChatType.Yell => Loc.Label("Yell"),
            XivChatType.CrossParty => Loc.Label("CrossParty"),
            XivChatType.PvPTeam => Loc.Label("PvPTeam"),
            XivChatType.CrossLinkShell1 => Loc.Label("CrossLinkShell1"),
            XivChatType.Echo => Loc.Label("Echo"),
            XivChatType.SystemError => Loc.Label("SystemError"),
            XivChatType.SystemMessage => Loc.Label("SystemMessage"),
            XivChatType.GatheringSystemMessage => Loc.Label("GatheringSystemMessage"),
            XivChatType.ErrorMessage => Loc.Label("ErrorMessage"),
            XivChatType.NPCDialogue => Loc.Label("NPCDialogue"),
            XivChatType.NPCDialogueAnnouncements => Loc.Label("NPCDialogueAnnouncements"),
            XivChatType.RetainerSale => Loc.Label("RetainerSale"),
            XivChatType.CrossLinkShell2 => Loc.Label("CrossLinkShell2"),
            XivChatType.CrossLinkShell3 => Loc.Label("CrossLinkShell3"),
            XivChatType.CrossLinkShell4 => Loc.Label("CrossLinkShell4"),
            XivChatType.CrossLinkShell5 => Loc.Label("CrossLinkShell5"),
            XivChatType.CrossLinkShell6 => Loc.Label("CrossLinkShell6"),
            XivChatType.CrossLinkShell7 => Loc.Label("CrossLinkShell7"),
            XivChatType.CrossLinkShell8 => Loc.Label("CrossLinkShell8"),
            _ => type.ToString(),
        };
    }
}
