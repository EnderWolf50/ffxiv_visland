using Dalamud.Interface.Utility.Raii;
using visland.Helpers;
using Dalamud.Bindings.ImGui;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;

namespace visland.Workshop;

unsafe class WorkshopWindow : UIAttachedWindow
{
    private WorkshopConfig _config;
    private WorkshopManual _manual = new();
    private WorkshopOCImport _oc = new();
    private WorkshopDebug _debug = new();

    public WorkshopWindow() : base(Loc.T("Workshop automation"), "MJICraftSchedule", new(500, 650))
    {
        _config = Service.Config.Get<WorkshopConfig>();
    }

    public override void PreOpenCheck()
    {
        base.PreOpenCheck();
        var agent = AgentMJICraftSchedule.Instance();
        IsOpen &= agent != null && agent->Data != null;

        _oc.Update();
    }

    public override void Draw()
    {
        using var tabs = ImRaii.TabBar("Tabs");
        if (tabs)
        {
            using (var tab = ImRaii.TabItem(Loc.T("OC import")))
                if (tab)
                    _oc.Draw();
            using (var tab = ImRaii.TabItem(Loc.T("Manual schedule")))
                if (tab)
                    _manual.Draw();
            using (var tab = ImRaii.TabItem(Loc.T("Settings")))
                if (tab)
                    DrawSettings();
            using (var tab = ImRaii.TabItem(Loc.T("Debug")))
                if (tab)
                    _debug.Draw();
        }
    }

    public override void OnOpen()
    {
        if (_config.AutoOpenNextDay)
        {
            WorkshopUtils.SetCurrentCycle(AgentMJICraftSchedule.Instance()->Data->CycleInProgress + 1);
        }
        if (_config.AutoImport)
        {
            _oc.ImportRecsFromClipboard(true);
        }
    }

    private void DrawSettings()
    {
        if (ImGui.Checkbox(Loc.T("Automatically select next cycle on open"), ref _config.AutoOpenNextDay))
            _config.NotifyModified();
        if (ImGui.Checkbox(Loc.T("Automatically import base recs on open"), ref _config.AutoImport))
            _config.NotifyModified();
        if (ImGui.Checkbox(Loc.T("Use experimental favor solver"), ref _config.UseFavorSolver))
            _config.NotifyModified();
    }
}
