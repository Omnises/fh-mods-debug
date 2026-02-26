using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using Fahrenheit.Core;
using Fahrenheit.Core.FFX;
using Fahrenheit.Core.FFX.Battle;
using Fahrenheit.Mods.Debug;
using Hexa.NET.ImGui;
using TerraFX.Interop.DirectX;
using static Fahrenheit.Core.FFX.Globals;

namespace Fahrenheit.Mods.Debug.GUI;

public unsafe static class DebugGUI {
    private static void render_debug_tab() {
        fixed (int* ap_mult = 1) {
            uint step = 1;
            uint step_fast = 10;
            ImGui.InputScalar("AP multiplier", ImGuiDataType.U32, ap_mult, &step, &step_fast);
        }

        ImGui.Text($"Current room: {Globals.save_data->current_room_id} ({Marshal.PtrToStringAnsi((nint)DebugModule.get_event_name(*(uint*)Globals.event_id))!})");
        ImGui.Text($"Current story progress: {Globals.save_data->story_progress}");

        ImGui.SeparatorText("Region states");
        if (ImGui.BeginTable("Region states", 5)) {
            ImGui.TableSetupColumn("Region");
            ImGui.TableSetupColumn("story_progress");
            ImGui.TableSetupColumn("room");
            ImGui.TableSetupColumn("entrance");
            ImGui.TableSetupColumn("completed_visits");
            ImGui.TableHeadersRow();
            foreach (var region in DebugModule.region_states) {
                ImGui.TableNextColumn();
                ImGui.Text($"{region.Key}");
                ImGui.TableNextColumn();
                ImGui.Text($"{region.Value.story_progress}");
                ImGui.TableNextColumn();
                ImGui.Text($"{region.Value.room_id}");
                ImGui.TableNextColumn();
                ImGui.Text($"{region.Value.entrance}");
                ImGui.TableNextColumn();
                ImGui.Text($"{region.Value.completed_visits}");
            }
            ImGui.EndTable();
        }

        if (Globals.Battle.btl->battle_state != 0) {
            ImGui.Text($"Battle Name: {Marshal.PtrToStringAnsi((nint)FhUtil.ptr_at<char>(0xD2C25A))}");
        }
        else {
            fixed (uint* battle_input = &LaunchBattleInput) {
                uint p_step = 1;
                uint p_step_fast = 10;
                ImGui.InputScalar("launchBattleInput", ImGuiDataType.U32, battle_input, &p_step, &p_step_fast, "%x");
            }
            if (ImGui.Button("launchBattleButton")) {
                DebugModule._MsBattleLabelExe(LaunchBattleInput, 1, 1);
            }
        }

        AtelBasicWorker* worker0 = Atel.controllers[0].worker(0);
        Chr * curr_chr = worker0->chr_handle;
        if (curr_chr != null) {
            //ImGui.InputScalar("grav_mode", ImGuiDataType.U8, (nint)(&curr_chr->grav_mode));
            //ImGui.InputScalar("field_mode", ImGuiDataType.U8, (nint)(&curr_chr->field_mode));
            //ImGui.InputScalar("motion_type", ImGuiDataType.U8, (nint)(&curr_chr->motion_type));

            bool load_character = ImGui.InputInt("character_model", ref character_model);

            if (load_character) {
                character_model = Math.Clamp(character_model, 0, 6);
                DebugModule.set_character_model((PlySaveId)character_model);
            }

            //ImGui.Text($"grav mode: {curr_chr->grav_mode}");
            //ImGui.Text($"field mode: {curr_chr->field_mode}");
            //ImGui.Text($"motion type: {curr_chr->motion_type}");
        }
    }
}