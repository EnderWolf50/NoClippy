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
                    if (!ImGui.Selectable(ChatTypeName(chatType) + "###" + chatType)) continue;

                    NoClippy.Config.LogChatType = chatType;
                    NoClippy.Config.Save();
                }

                ImGui.EndCombo();
            }

            PluginUI.SetItemTooltip(Loc.T("Overrides the default Dalamud chat channel."));
        }

        // Display name of a chat type; the enum name stays the English text.
        private static string ChatTypeName(XivChatType type) => type switch
        {
            XivChatType.None => Loc.T("None"),
            XivChatType.Debug => Loc.T("Debug"),
            XivChatType.Urgent => Loc.T("Urgent"),
            XivChatType.Notice => Loc.T("Notice"),
            XivChatType.Say => Loc.T("Say"),
            XivChatType.Shout => Loc.T("Shout"),
            XivChatType.TellOutgoing => Loc.T("TellOutgoing"),
            XivChatType.TellIncoming => Loc.T("TellIncoming"),
            XivChatType.Party => Loc.T("Party"),
            XivChatType.Alliance => Loc.T("Alliance"),
            XivChatType.Ls1 => Loc.T("Ls1"),
            XivChatType.Ls2 => Loc.T("Ls2"),
            XivChatType.Ls3 => Loc.T("Ls3"),
            XivChatType.Ls4 => Loc.T("Ls4"),
            XivChatType.Ls5 => Loc.T("Ls5"),
            XivChatType.Ls6 => Loc.T("Ls6"),
            XivChatType.Ls7 => Loc.T("Ls7"),
            XivChatType.Ls8 => Loc.T("Ls8"),
            XivChatType.FreeCompany => Loc.T("FreeCompany"),
            XivChatType.NoviceNetwork => Loc.T("NoviceNetwork"),
            XivChatType.CustomEmote => Loc.T("CustomEmote"),
            XivChatType.StandardEmote => Loc.T("StandardEmote"),
            XivChatType.Yell => Loc.T("Yell"),
            XivChatType.CrossParty => Loc.T("CrossParty"),
            XivChatType.PvPTeam => Loc.T("PvPTeam"),
            XivChatType.CrossLinkShell1 => Loc.T("CrossLinkShell1"),
            XivChatType.Echo => Loc.T("Echo"),
            XivChatType.SystemError => Loc.T("SystemError"),
            XivChatType.SystemMessage => Loc.T("SystemMessage"),
            XivChatType.GatheringSystemMessage => Loc.T("GatheringSystemMessage"),
            XivChatType.ErrorMessage => Loc.T("ErrorMessage"),
            XivChatType.NPCDialogue => Loc.T("NPCDialogue"),
            XivChatType.NPCDialogueAnnouncements => Loc.T("NPCDialogueAnnouncements"),
            XivChatType.RetainerSale => Loc.T("RetainerSale"),
            XivChatType.CrossLinkShell2 => Loc.T("CrossLinkShell2"),
            XivChatType.CrossLinkShell3 => Loc.T("CrossLinkShell3"),
            XivChatType.CrossLinkShell4 => Loc.T("CrossLinkShell4"),
            XivChatType.CrossLinkShell5 => Loc.T("CrossLinkShell5"),
            XivChatType.CrossLinkShell6 => Loc.T("CrossLinkShell6"),
            XivChatType.CrossLinkShell7 => Loc.T("CrossLinkShell7"),
            XivChatType.CrossLinkShell8 => Loc.T("CrossLinkShell8"),
            _ => type.ToString(),
        };
    }
}
