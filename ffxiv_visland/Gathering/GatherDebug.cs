using Dalamud.Game.Text;
using Dalamud.Interface.Colors;
using Dalamud.Interface.Utility.Raii;
using ECommons;
using ECommons.DalamudServices;
using ECommons.ImGuiMethods;
using Dalamud.Bindings.ImGui;
using Lumina.Excel.Sheets;
using System.Linq;
using visland.Helpers;

namespace visland.Gathering;
public unsafe class GatherDebug(GatherRouteExec exec)
{
    private readonly UITree _tree = new();
    private GatherRouteExec exec = exec;

    public void Draw()
    {
        using var child = ImRaii.Child("child");
        if (!child) return;
        if (!PlayerEx.Available) return;

        if (exec.RouteDB.AutoRetainerIntegration)
        {
            Utils.DrawSection(Loc.T("AutoRetainer Integration"), ImGuiColors.ParsedGold);
            Utils.DrawSection(Loc.T($"Conditions to Begin"), ImGuiColors.ParsedGold, drawSeparator: false);
            ImGuiEx.Text(Loc.T($"One of:"));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("Subs Ready: {0}", Service.Retainers.HasSubsReady));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("Retainers Ready: {0}", Service.Retainers.HasRetainersReady));
            ImGuiEx.Text(Loc.F("Preferred Character == Current Character: {0}", Service.Retainers.GetPreferredCharacter() == PlayerEx.CID));
            Utils.DrawSection(Loc.T($"Conditions to End"), ImGuiColors.ParsedGold, drawSeparator: false);
            ImGuiEx.Text(Loc.F("Route paused: {0}", exec.Paused));
            ImGuiEx.Text(Loc.F("Retainers finished: {0}", Service.Retainers.Finished));
            ImGuiEx.Text(Loc.T($"All of the below:"));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("MultiMode Enabled: {0}", Service.Retainers.IPC.GetMultiEnabled()));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("Not Busy: {0}", !Service.Retainers.IPC.IsBusy()));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("Current Character == Starting Character: {0}", PlayerEx.CID == Service.Retainers.StartingCharacter));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("No Retainers Ready: {0}", !Service.Retainers.HasRetainersReady));
            ImGui.Bullet();
            ImGui.SameLine();
            ImGuiEx.Text(Loc.F("No Subs Ready: {0}", !Service.Retainers.HasSubsReady));
            ImGuiEx.Text(Loc.F("Preferred Character == Current Character: {0}", Service.Retainers.GetPreferredCharacter() == PlayerEx.CID));
        }

        if (Svc.Targets.Target != null)
        {
            Utils.DrawSection(Loc.T("Target"), ImGuiColors.ParsedGold);
            var t = Svc.Targets.Target;
            ImGuiEx.Text($"IsNode: {GenericHelpers.GetRow<GatheringPoint>(t.DataId)}");
            ImGuiEx.Text($"GatheringType: {GenericHelpers.GetRow<GatheringPoint>(t.DataId)!.Value.GatheringPointBase.Value.GatheringType.RowId}");
        }
        if (exec.CurrentRoute != null && exec.CurrentRoute.TargetGatherItem != default)
        {
            Utils.DrawSection(Loc.T("Target Item"), ImGuiColors.ParsedGold);
            var item = GenericHelpers.GetRow<Item>((uint)exec.CurrentRoute.TargetGatherItem)!.Value;
            var wp = exec.CurrentRoute.Waypoints[exec.CurrentWaypoint];
            ImGuiEx.Text($"[{exec.CurrentRoute.TargetGatherItem}] {item.Name}");
            ImGuiEx.Text($"Waypoint: IsNode: {wp.IsNode} Type: {wp.GatheringType} NodeJob: {wp.NodeJob}");
        }
        if (exec.GatheringAM != null)
        {
            Utils.DrawSection(Loc.T("Gathering Addon"), ImGuiColors.ParsedGold);
            ImGuiEx.Text(Loc.F("Integrity: {0}/{1}", exec.GatheringAM.CurrentIntegrity, exec.GatheringAM.TotalIntegrity));
            foreach (var item in exec.GatheringAM.GatheredItems.Where(x => x.IsEnabled))
            {
                ImGuiEx.TextV($@"[{item.ItemID}] Lv{item.ItemLevel} {item.GatherChance}% {item.ItemName} {(item.IsCollectable ? SeIconChar.Collectible : string.Empty)}");
                ImGui.SameLine();
                if (ImGuiEx.IconButton(Dalamud.Interface.FontAwesomeIcon.BoreHole, $"###{item.ItemID}"))
                    item.Gather();
            }
        }
        if (exec.GatheredItem != null)
        {
            Utils.DrawSection(Loc.T("Gathered Item"), ImGuiColors.ParsedGold);
            ImGuiEx.Text($"[{exec.GatheredItem.ItemID}] {exec.GatheredItem.ItemName} {(exec.GatheredItem.IsCollectable ? SeIconChar.Collectible : string.Empty)}");
        }
        if (exec.GatheringCollectableAM != null)
        {
            Utils.DrawSection(Loc.T("Gathering Collectable Addon"), ImGuiColors.ParsedGold);
            ImGuiEx.Text(Loc.F("Item: [{0}] {1}", exec.GatheringCollectableAM.ItemID, exec.GatheringCollectableAM.ItemName));
            ImGuiEx.Text(Loc.F("Integrity: {0}/{1}", exec.GatheringCollectableAM.CurrentIntegrity, exec.GatheringCollectableAM.TotalIntegrity));
            ImGuiEx.Text(Loc.F("Collectability: {0}/{1}", exec.GatheringCollectableAM.CurrentCollectability, exec.GatheringCollectableAM.MaxCollectability));
            ImGuiEx.Text(Loc.F("Scour: {0} Brazen: {1}/{2} Meticulous: {3}", exec.GatheringCollectableAM.ScourPower, exec.GatheringCollectableAM.BrazenPowerMin, exec.GatheringCollectableAM.BrazenPowerMax, exec.GatheringCollectableAM.MeticulousPower));
        }
    }
}
