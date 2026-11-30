using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Components;
using Dalamud.Interface.Windowing;
using ECommons.ImGuiMethods;
using FFTriadBuddy;
using FFXIVClientStructs.FFXIV.Client.Game.GoldSaucer;
using PunishLib.ImGuiMethods;
using Saucy.CuffACur;
using Saucy.OtherGames;
using Saucy.TripleTriad;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Numerics;
using TriadBuddyPlugin;

namespace Saucy;

// It is good to have this be disposable in general, in case you ever need it
// to do any cleanup
public unsafe class PluginUI : Window
{
    public PluginUI() : base("Saucy##Saucy")
    {
        Size = new Vector2(520, 420);
        SizeCondition = ImGuiCond.FirstUseEver;
    }

    public GameNpcInfo CurrentNPC
    {
        get;
        set
        {
            if (field != value)
            {
                TriadAutomater.TempCardsWonList.Clear();
                field = value;
            }
        }
    }

    public bool Enabled { get; set; } = false;

    public override void Draw()
    {
        ImGuiEx.EzTabBar("###Games",
            (Loc.T("Cuff-a-Cur"), DrawCufTab, null, false),
            (Loc.T("Triple Triad"), DrawTriadTab, null, false),
            (Loc.T("Out on a Limb"), () =>
            {
                ImGuiEx.EzTabBar("Out on a Limb",
                    (Loc.T("Main"), P.LimbManager.DrawSettings, null, false),
                    (Loc.T("Debug"), P.LimbManager.DrawDebug, null, false));
            }, null, false),
            (Loc.T("Other Games"), DrawOtherGamesTab, null, false),
            (Loc.T("Stats"), DrawStatsTab, null, false),
            (Loc.T("About"), () => AboutTab.Draw("Saucy"), null, false)
#if DEBUG
            , (Loc.T("Debug"), DrawDebugTab, null, false)
#endif
            );
    }

    private void DrawOtherGamesTab()
    {
        //ImGui.Checkbox("Enable Air Force One Module", ref AirForceOneModule.ModuleEnabled);

        if (ImGui.Checkbox(Loc.T("Enable Slice is Right Module"), ref C.SliceIsRightModuleEnabled))
        {
            if (C.SliceIsRightModuleEnabled)
                C.EnabledModules.Add(ModuleManager.GetModule<SliceIsRight>().InternalName);
            else
                C.EnabledModules.Remove(ModuleManager.GetModule<SliceIsRight>().InternalName);
        }

        if (ImGui.Checkbox(Loc.T("Enable Auto Mini-Cactpot"), ref C.EnableAutoMiniCactpot))
        {
            if (C.EnableAutoMiniCactpot)
                C.EnabledModules.Add(ModuleManager.GetModule<MiniCactpot.MiniCactpot>().InternalName);
            else
                C.EnabledModules.Remove(ModuleManager.GetModule<MiniCactpot.MiniCactpot>().InternalName);
        }

        if (ImGui.Checkbox(Loc.T("Enable Any Way the Wind Blows Module"), ref C.AnyWayTheWindowBlowsModuleEnabled))
        {
            if (C.AnyWayTheWindowBlowsModuleEnabled)
                C.EnabledModules.Add(ModuleManager.GetModule<AnyWayTheWindBlows>().InternalName);
            else
                C.EnabledModules.Remove(ModuleManager.GetModule<AnyWayTheWindBlows>().InternalName);
        }
    }

    private void DrawStatsTab()
    {
        if (ImGui.BeginTabBar("Stats"))
        {
            if (ImGui.BeginTabItem(Loc.T("Lifetime")))
            {
                DrawStatsTab(C.Stats, out var reset);

                if (reset)
                {
                    C.Stats = new();
                    C.Save();
                }

                ImGui.EndTabItem();
            }
            if (ImGui.BeginTabItem(Loc.T("Session")))
            {
                DrawStatsTab(C.SessionStats, out var reset);
                if (reset)
                    C.SessionStats = new();
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }
    }

    private void DrawStatsTab(Stats stat, out bool reset)
    {
        if (ImGui.BeginTabBar("Games"))
        {
            if (ImGui.BeginTabItem(Loc.T("Cuff-a-Cur")))
            {
                DrawCuffStats(stat);
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem(Loc.T("Triple Triad")))
            {
                DrawTTStats(stat);
                ImGui.EndTabItem();
            }

            if (ImGui.BeginTabItem(Loc.T($"Out on a Limb")))
            {
                DrawLimbStats(stat);
                ImGui.EndTabItem();
            }

            ImGui.EndTabBar();
        }

        ImGui.PushItemWidth(ImGui.GetContentRegionAvail().X);
        reset = ImGui.Button(Loc.T("RESET STATS (Hold Ctrl)"), new Vector2(ImGui.GetContentRegionAvail().X, ImGui.GetContentRegionAvail().Y)) && ImGui.GetIO().KeyCtrl;
    }

    private void DrawLimbStats(Stats stat)
    {
        ImGui.BeginChild("Limb Stats", new Vector2(0, ImGui.GetContentRegionAvail().Y - 30f), true);
        ImGui.Columns(3, default, false);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(ImGuiColors.DalamudRed, Loc.T("Out on a Limb"), true);
        ImGuiHelpers.ScaledDummy(10f);
        ImGui.Columns(2, default, false);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Games Played"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("MGP Won"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.LimbGamesPlayed:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.LimbMGP:N0}");

        ImGui.EndChild();
    }

    private void DrawCuffStats(Stats stat)
    {
        ImGui.BeginChild("Cuff Stats", new Vector2(0, ImGui.GetContentRegionAvail().Y - 30f), true);
        ImGui.Columns(3, default, false);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(ImGuiColors.DalamudRed, Loc.T("Cuff-a-cur"), true);
        ImGuiHelpers.ScaledDummy(10f);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Games Played"), true);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CuffGamesPlayed:N0}");
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.Spacing();
        ImGuiEx.CenterColumnText(Loc.T("BRUISING!"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("PUNISHING!!"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("BRUTAL!!!!"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CuffBruisings:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CuffPunishings:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CuffBrutals:N0}");
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("MGP Won"), true);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CuffMGP:N0}");

        ImGui.EndChild();
    }

    private void DrawTTStats(Stats stat)
    {
        ImGui.BeginChild("TT Stats", new Vector2(0, ImGui.GetContentRegionAvail().Y - 30f), true);
        ImGui.Columns(3, default, false);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(ImGuiColors.DalamudRed, Loc.T("Triple Triad"), true);
        ImGuiHelpers.ScaledDummy(10f);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Games Played"), true);
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.GamesPlayedWithSaucy:N0}");
        ImGui.NextColumn();
        ImGui.NextColumn();
        ImGui.Spacing();
        ImGuiEx.CenterColumnText(Loc.T("Wins"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Losses"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Draws"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.GamesWonWithSaucy:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.GamesLostWithSaucy:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.GamesDrawnWithSaucy:N0}");
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Win Rate"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Cards Won"), true);
        ImGui.NextColumn();
        if (stat.NPCsPlayed.Count > 0)
        {
            ImGuiEx.CenterColumnText(Loc.T("Most Played NPC"), true);
            ImGui.NextColumn();
        }
        else
        {
            ImGui.NextColumn();
        }

        if (stat.GamesPlayedWithSaucy > 0)
        {
            ImGuiEx.CenterColumnText($"{Math.Round((stat.GamesWonWithSaucy / (double)stat.GamesPlayedWithSaucy) * 100, 2)}%");
        }
        else
        {
            ImGuiEx.CenterColumnText("");
        }
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText($"{stat.CardsDroppedWithSaucy:N0}");
        ImGui.NextColumn();

        if (stat.NPCsPlayed.Count > 0)
        {
            ImGuiEx.CenterColumnText($"{stat.NPCsPlayed.OrderByDescending(x => x.Value).First().Key}");
            ImGuiEx.CenterColumnText(Loc.F("{0:N0} times", stat.NPCsPlayed.OrderByDescending(x => x.Value).First().Value));
            ImGui.NextColumn();
            ImGui.NextColumn();
            ImGui.NextColumn();
        }

        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("MGP Won"), true);
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.T("Total Card Drop Value"), true);
        ImGui.NextColumn();
        if (stat.CardsWon.Count > 0)
        {
            ImGuiEx.CenterColumnText(Loc.T("Most Won Card"), true);
        }
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.F("{0:N0} MGP", stat.MGPWon));
        ImGui.NextColumn();
        ImGuiEx.CenterColumnText(Loc.F("{0:N0} MGP", GetDroppedCardValues(stat)));
        ImGui.NextColumn();
        if (stat.CardsWon.Count > 0)
        {
            ImGuiEx.CenterColumnText($"{TriadCardDB.Get().FindById((int)stat.CardsWon.OrderByDescending(x => x.Value).First().Key).Name.GetLocalized()}");
            ImGui.NextColumn();
            ImGui.NextColumn();
            ImGui.NextColumn();
            ImGuiEx.CenterColumnText(Loc.F("{0:N0} times", stat.CardsWon.OrderByDescending(x => x.Value).First().Value));
        }

        ImGui.Columns(1);
        ImGui.EndChild();
    }

    private int GetDroppedCardValues(Stats stat)
    {
        var output = 0;
        foreach (var card in stat.CardsWon)
            output += GameCardDB.Get().FindById((int)card.Key).SaleValue * stat.CardsWon[card.Key];

        return output;
    }

    public void DrawTriadTab()
    {
        var enabled = TriadAutomater.ModuleEnabled;

        ImGui.TextWrapped(Loc.T(@"How to use: Challenge an NPC you wish to play cards with. Once you have initiated the challenge, click ""Enable Triad Module""."));
        ImGui.Separator();

        if (ImGui.Checkbox(Loc.T("Enable Triad Module"), ref enabled))
        {
            TriadAutomater.ModuleEnabled = enabled;

            if (enabled)
                CufModule.ModuleEnabled = false;
        }

        var autoOpen = C.OpenAutomatically;

        if (ImGui.Checkbox(Loc.T("Open Saucy When Challenging an NPC"), ref autoOpen))
        {
            C.OpenAutomatically = autoOpen;
            C.Save();
        }

        var selectedDeck = C.SelectedDeckIndex;

        if (Saucy.TTSolver.profileGS.GetPlayerDecks().Count() > 0)
        {
            var useAutoDeck = C.UseRecommendedDeck;
            if (ImGui.Checkbox(Loc.T("Automatically choose your deck with the best win chance"), ref useAutoDeck))
            {
                C.UseRecommendedDeck = useAutoDeck;
                C.Save();
            }

            if (!C.UseRecommendedDeck)
            {
                ImGui.PushItemWidth(200);
                string preview;
                if (selectedDeck == -1 || Saucy.TTSolver.profileGS.GetPlayerDecks()[selectedDeck] is null)
                {
                    preview = "";
                }
                else
                {
                    preview = selectedDeck >= 0 ? Saucy.TTSolver.profileGS.GetPlayerDecks()[selectedDeck].name : string.Empty;
                }

                if (ImGui.BeginCombo(Loc.T("Select Deck"), preview))
                {
                    if (ImGui.Selectable(""))
                    {
                        C.SelectedDeckIndex = -1;
                    }

                    foreach (var deck in Saucy.TTSolver.profileGS.GetPlayerDecks())
                    {
                        if (deck is null) continue;
                        var index = deck.id;
                        //var index = Saucy.TTSolver.preGameDecks.Where(x => x.Value == deck).First().Key;
                        if (ImGui.Selectable(deck.name, index == selectedDeck))
                        {
                            C.SelectedDeckIndex = index;
                            C.Save();
                        }
                    }

                    ImGui.EndCombo();
                }
            }
        }
        else
        {
            ImGui.TextWrapped(Loc.T("Please initiate a challenge with an NPC to populate your deck list."));
        }

        if (ImGui.Checkbox(Loc.T("Play X Amount of Times"), ref TriadAutomater.PlayXTimes) && (TriadAutomater.NumberOfTimes <= 0 || TriadAutomater.PlayUntilCardDrops || TriadAutomater.PlayUntilAllCardsDropOnce))
        {
            TriadAutomater.NumberOfTimes = 1;
            TriadAutomater.PlayUntilCardDrops = false;
            TriadAutomater.PlayUntilAllCardsDropOnce = false;
        }

        if (ImGui.Checkbox(Loc.T("Play Until Any Cards Drop"), ref TriadAutomater.PlayUntilCardDrops) && (TriadAutomater.NumberOfTimes <= 0 || TriadAutomater.PlayXTimes || TriadAutomater.PlayUntilAllCardsDropOnce))
        {
            TriadAutomater.NumberOfTimes = 1;
            TriadAutomater.PlayXTimes = false;
            TriadAutomater.PlayUntilAllCardsDropOnce = false;
        }

        if (GameNpcDB.Get().mapNpcs.TryGetValue(Saucy.TTSolver.preGameNpc?.Id ?? -1, out var npcInfo))
        {
            CurrentNPC = npcInfo;
        }
        else
        {
            CurrentNPC = null;
        }

        if (ImGui.Checkbox(Loc.F("Play Until All Cards Drop from NPC at Least X Times {0}", (CurrentNPC is null ? "" : $"({TriadNpcDB.Get().FindByID(CurrentNPC.npcId).Name.GetLocalized()})")), ref TriadAutomater.PlayUntilAllCardsDropOnce))
        {
            TriadAutomater.TempCardsWonList.Clear();
            TriadAutomater.PlayUntilCardDrops = false;
            TriadAutomater.PlayXTimes = false;
            TriadAutomater.NumberOfTimes = 1;
        }

        var onlyUnobtained = C.OnlyUnobtainedCards;

        if (TriadAutomater.PlayUntilAllCardsDropOnce)
        {
            ImGui.SameLine();
            if (ImGui.Checkbox(Loc.T("Only Unobtained Cards"), ref onlyUnobtained))
            {
                TriadAutomater.TempCardsWonList.Clear();
                C.OnlyUnobtainedCards = onlyUnobtained;
                C.Save();
            }
        }

        if (TriadAutomater.PlayUntilAllCardsDropOnce && CurrentNPC != null)
        {
            ImGui.Indent();
            GameCardDB.Get().Refresh();
            foreach (var card in CurrentNPC.rewardCards)
            {
                if ((C.OnlyUnobtainedCards && !GameCardDB.Get().FindById(card).IsOwned) || !C.OnlyUnobtainedCards)
                {
                    TriadAutomater.TempCardsWonList.TryAdd((uint)card, 0);
                    ImGui.Text($"- {TriadCardDB.Get().FindById(GameCardDB.Get().FindById(card).CardId).Name.GetLocalized()} {TriadAutomater.TempCardsWonList[(uint)card]}/{TriadAutomater.NumberOfTimes}");
                }
            }

            if (C.OnlyUnobtainedCards && TriadAutomater.TempCardsWonList.Count == 0)
            {
                ImGui.PushStyleColor(ImGuiCol.Text, ImGuiColors.DalamudRed);
                ImGui.TextWrapped(Loc.T($@"You already have all cards from this NPC. This feature will not work until you untick ""Only Unobtained Cards"" or choose a different NPC."));
                ImGui.PopStyleColor();
            }
            ImGui.Unindent();
        }

        if (TriadAutomater.PlayXTimes || TriadAutomater.PlayUntilCardDrops || TriadAutomater.PlayUntilAllCardsDropOnce)
        {
            ImGui.PushItemWidth(150f);
            ImGui.Text(Loc.T("How many times:"));
            ImGui.SameLine();

            if (ImGui.InputInt("###NumberOfTimes", ref TriadAutomater.NumberOfTimes))
            {
                if (TriadAutomater.NumberOfTimes <= 0)
                    TriadAutomater.NumberOfTimes = 1;
            }

            ImGui.Checkbox(Loc.T("Log out after finishing"), ref TriadAutomater.LogOutAfterCompletion);

            var playSound = C.PlaySound;

            ImGui.Columns(2, default, false);
            if (ImGui.Checkbox(Loc.T("Play sound upon completion"), ref playSound))
            {
                C.PlaySound = playSound;
                C.Save();
            }

            if (playSound)
            {
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Select Sound"));
                if (ImGui.BeginCombo("###SelectSound", C.SelectedSound))
                {
                    var path = Path.Combine(Svc.PluginInterface.AssemblyLocation.Directory.FullName, "Sounds");
                    foreach (var file in new DirectoryInfo(path).GetFiles())
                    {
                        if (ImGui.Selectable($"{Path.GetFileNameWithoutExtension(file.FullName)}", C.SelectedSound == Path.GetFileNameWithoutExtension(file.FullName)))
                        {
                            C.SelectedSound = Path.GetFileNameWithoutExtension(file.FullName);
                            C.Save();
                        }
                    }

                    ImGui.EndCombo();
                }

                if (ImGui.Button(Loc.T("Open Sound Folder")))
                {
                    Process.Start("explorer.exe", @$"{Path.Combine(Svc.PluginInterface.AssemblyLocation.Directory.FullName, "Sounds")}");
                }
                ImGuiComponents.HelpMarker(Loc.T("Drop any MP3 files into the sound folder to add your own custom sounds."));
            }
            ImGui.Columns(1);
        }
    }

    public unsafe void DrawCufTab()
    {
        var enabled = CufModule.ModuleEnabled;

        ImGui.TextWrapped(Loc.T(@"How to use: Click ""Enable Cuff Module"" then walk up to a Cuff-a-cur machine."));
        ImGui.Separator();

        if (ImGui.Checkbox(Loc.T("Enable Cuff Module"), ref enabled))
        {
            CufModule.ModuleEnabled = enabled;
            if (enabled && TriadAutomater.ModuleEnabled)
                TriadAutomater.ModuleEnabled = false;
        }

        if (ImGui.Checkbox(Loc.T("Play X Amount of Times"), ref TriadAutomater.PlayXTimes) && TriadAutomater.NumberOfTimes <= 0)
        {
            TriadAutomater.NumberOfTimes = 1;
        }

        if (TriadAutomater.PlayXTimes)
        {
            ImGui.PushItemWidth(150f);
            ImGui.Text(Loc.T("How many times:"));
            ImGui.SameLine();

            if (ImGui.InputInt("###NumberOfTimes", ref TriadAutomater.NumberOfTimes))
            {
                if (TriadAutomater.NumberOfTimes <= 0)
                    TriadAutomater.NumberOfTimes = 1;
            }

            ImGui.Checkbox(Loc.T("Log out after finishing"), ref TriadAutomater.LogOutAfterCompletion);

            var playSound = C.PlaySound;

            ImGui.Columns(2, default, false);
            if (ImGui.Checkbox(Loc.T("Play sound upon completion"), ref playSound))
            {
                C.PlaySound = playSound;
                C.Save();
            }

            if (playSound)
            {
                ImGui.NextColumn();
                ImGui.Text(Loc.T("Select Sound"));
                if (ImGui.BeginCombo("###SelectSound", C.SelectedSound))
                {
                    var path = Path.Combine(Svc.PluginInterface.AssemblyLocation.Directory.FullName, "Sounds");
                    foreach (var file in new DirectoryInfo(path).GetFiles())
                    {
                        if (ImGui.Selectable($"{Path.GetFileNameWithoutExtension(file.FullName)}", C.SelectedSound == Path.GetFileNameWithoutExtension(file.FullName)))
                        {
                            C.SelectedSound = Path.GetFileNameWithoutExtension(file.FullName);
                            C.Save();
                        }
                    }

                    ImGui.EndCombo();
                }

                if (ImGui.Button(Loc.T("Open Sound Folder")))
                {
                    Process.Start("explorer.exe", @$"{Path.Combine(Svc.PluginInterface.AssemblyLocation.Directory.FullName, "Sounds")}");
                }
                ImGuiComponents.HelpMarker(Loc.T("Drop any MP3 files into the sound folder to add your own custom sounds."));
            }
            ImGui.Columns(1);
        }
    }

    private void DrawDebugTab()
    {
        if (GoldSaucerManager.Instance() != null && GoldSaucerManager.Instance()->CurrentGFateDirector != null)
        {
            var dir = GoldSaucerManager.Instance()->CurrentGFateDirector;
            ImGui.Text(Loc.F("GateType: {0}", dir->GateType));
            ImGui.Text(Loc.F("GatePositionType: {0}", dir->GatePositionType));
            ImGui.Text(Loc.F("Flags: {0}", dir->Flags));
            ImGui.Text(Loc.F("IsRunningGate: {0}", dir->IsRunningGate()));
            ImGui.Text(Loc.F("IsAcceptingGate: {0}", dir->IsAcceptingGate()));
        }
    }
}
