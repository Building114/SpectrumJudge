using System;
using System.Collections.Generic;

namespace SpectrumJudge
{
    internal enum UiLanguage
    {
        Chinese, English, Korean
    }

    internal static class I18n
    {
        private sealed class LocalizedText
        {
            internal readonly string Chinese;
            internal readonly string English;
            internal readonly string Korean;

            internal LocalizedText(string chinese, string english, string korean)
            {
                Chinese = chinese ?? string.Empty;
                English = english ?? string.Empty;
                Korean = korean ?? string.Empty;
            }
        }

        private static readonly Dictionary<string, LocalizedText> Text = new Dictionary<string, LocalizedText>(StringComparer.Ordinal)
            {
                { "statistics.px_smaller_values_wrap_earlier_larger_values", L(" px 可用宽度。调小更早换行。", " px. Smaller values wrap earlier.", " px입니다. 값을 줄이면 더 일찍 줄바꿈하고.") },
                { "advanced.toggle", L(" 切换。", " toggle.", " 토글.") },
                { "rules.cycles_s", L(" 周期/s", " cycles/s", " 주기/s") },
                { "display.frames", L(" 帧", " frames", " 프레임") },
                { "display.frames_later", L(" 帧后", " frames later", " 프레임 뒤") },
                { "advanced.hold", L(" 按住，", " hold, ", " 홀드, ") },
                { "rules.count_suffix", L(" 条：", ": ", "번 찾음: ") },
                { "display.times", L(" 次", " times", "회") },
                { "rules.number_suffix", L(" 的规则编号。", ".", " 사이의 규칙 번호를 입력하세요.") },
                { "common.seconds", L(" 秒后再试。", " seconds.", "초 후 다시 시도합니다.") },
                { "statistics.screen_width", L("% 屏幕宽度", "% screen width", "% 화면 너비") },
                { "statistics.n_0_same_layer_vanilla_timing_meter_default", L("0 = 和原版误差条同层，默认 +1。", "0 = same layer as the vanilla timing meter. Default is +1.", "0 = 원본 타이밍 미터와 같은 레이어입니다. 기본값은 +1입니다.") },
                { "quick.n_121_chinese", L("121 中文", "121 Chinese", "121 중국어") },
                { "quick.n_121_chinese_finest_grained_vanilla_like_feels", L("", "", "") },
                { "common.none", L("<无>", "<none>", "<없음>") },
                { "common.no_text", L("<无文字>", "<no text>", "<텍스트 없음>") },
                { "rules.unnamed", L("<未命名>", "<unnamed>", "<이름 없음>") },
                { "common.inherit_hidden", L("<继承或隐藏>", "<inherit or hidden>", "<상속 또는 숨김>") },
                { "advanced.colorspec_rrggbb_aa_gradient_unit_min_max", L("ColorSpec：#RRGGBB[AA]；gradient(unit,min,max,colorA,colorB)；spectrum(unit,min,max[,alpha])；rainbow(unit,min,max,speed[,alpha])。unit 只能是 angle 或 ms。平时改颜色用规则页就行。", "ColorSpec: #RRGGBB[AA]; gradient(unit,min,max,colorA,colorB); spectrum(unit,min,max[,alpha]); rainbow(unit,min,max,speed[,alpha]). unit supports angle or ms only. Normally, use the color editor on the Rules page.", "ColorSpec: #RRGGBB[AA]; gradient(unit,min,max,colorA,colorB); spectrum(unit,min,max[,alpha]); rainbow(unit,min,max,speed[,alpha]). unit은 angle 또는 ms만 지원합니다. 평소에는 규칙 페이지의 색상 편집기를 사용하면 됩니다.") },
                { "statistics.counter_overlay_restored_game_font", L("Counter Overlay 已改回游戏字体。", "Counter Overlay restored to the game font.", "Counter Overlay를 게임 글꼴로 되돌렸습니다.") },
                { "statistics.counter_overlay_now_uses_game_font", L("Counter Overlay 已改用游戏字体。", "Counter Overlay now uses the game font.", "Counter Overlay가 게임 글꼴을 사용합니다.") },
                { "quick.english", L("English", "English", "English") },
                { "statistics.overlay_layout_reset", L("Overlay 布局已恢复。", "Overlay layout reset.", "Overlay 배치를 초기화했습니다.") },
                { "statistics.overlay_advanced_settings", L("Overlay 高级设置", "Overlay Advanced Settings", "Overlay 고급 설정") },
                { "common.spectrumjudge_vanilla_comparison", L("SpectrumJudge 原版对照 | ", "SpectrumJudge Vanilla Comparison | ", "SpectrumJudge 원본 판정 비교 | ") },
                { "restriction.includes_endpoint_excludes_negative_early_positive_late", L("[ ] 包含端点，( ) 不包含。负数是提前，正数是延后。", "[ ] includes the endpoint. ( ) excludes it. Negative is early, positive is late.", "[ ]는 끝값을 포함하고 ( )는 포함하지 않습니다. 음수는 빠름, 양수는 늦음입니다.") },
                { "rules.name_suffix", L("”的规则。", "\".", "\"가 포함된 규칙을 찾지 못했습니다.") },
                { "results.remove_vanilla", L("✓剔除原版", "✓ remove vanilla", "✓ 원본 제거") },
                { "common.something_looks_wrong_use_recovery_point_created", L("。有问题可用刚才的恢复点撤回。", ". If something looks wrong, use the recovery point created just now to undo it.", " 문제가 있으면 방금 만든 복구 지점으로 되돌릴 수 있습니다.") },
                { "rules.click_again_find_next_one", L("。再点一次寻找下一条。", ". Click again to find the next one.", " 다시 누르면 다음 항목을 찾습니다.") },
                { "restriction.valid_range_1", L("。可用范围是 1-", ". Valid range: 1-", ". 사용 가능한 범위: 1-") },
                { "rules.previous", L("上一条", "Previous", "이전") },
                { "rules.upper_color", L("上限颜色", "Upper Color", "상한 색상") },
                { "display.next_frame", L("下一帧", "next frame", "다음 프레임") },
                { "rules.next", L("下一条", "Next", "다음") },
                { "rules.lower_color", L("下限颜色", "Lower Color", "하한 색상") },
                { "rules.end_colors_swapped_save_rule_apply_change", L("两端颜色已交换。保存这条规则后生效。", "End colors swapped. Save this rule to apply the change.", "양끝 색상을 교환했습니다. 이 규칙을 저장하면 적용됩니다.") },
                { "statistics.center", L("中", "Center", "가운데") },
                { "common.language_chinese", L("中文", "中文", "中文") },
                { "profile.could_not_read_main_profile_loaded_backup", L("主配置无法读取，已改用备份", "Could not read the main profile. Loaded the backup instead.", "기본 프로필을 읽지 못해 백업을 대신 불러왔습니다") },
                { "rules.swap_end_colors", L("交换两端颜色", "Swap End Colors", "양끝 색상 교환") },
                { "restriction.any_matched_rule", L("任意命中规则", "Any Matched Rule", "일치한 규칙 중 하나") },
                { "rules.priority", L("优先级", "Priority", "우선순위") },
                { "display.extra_write_frames_help", L("会额外多等几帧。一般保持 0，如果原版内容出来得更晚就往上加。", "Adds extra frames on top of the current strategy. Usually leave this at 0. Increase it only if the vanilla content is confirmed to appear later.", "현재 방식에 추가 프레임 대기를 더합니다. 보통 0으로 두세요. 원본 내용이 더 늦게 나타나는 것이 확인된 경우에만 늘리세요.") },
                { "rules.custom_enabled_state_copied_too_current_rule", L("“是否自定义”也会复制。当前规则没文字或颜色时，可以批量清掉对应设置。", "The custom-enabled state is copied too. If the current rule has no text or color, this can also clear that setting from the selected rules.", "사용자 지정 여부도 함께 복사됩니다. 현재 규칙에 텍스트나 색상이 없으면 선택한 규칙의 해당 설정을 일괄로 지우는 데도 사용할 수 있습니다.") },
                { "advanced.use_unity_keycode_names_such_f8_f9", L("键名为 Unity KeyCode，比如 F8、F9、LeftAlt。默认是 ", "Use Unity KeyCode names, such as F8, F9, or LeftAlt. Defaults: ", "Unity KeyCode 이름을 사용하세요. 예: F8, F9, LeftAlt. 기본값: ") },
                { "advanced.save_toggle_key", L("保存切换键", "Save Toggle Key", "토글 키 저장") },
                { "restriction.failed_save_restriction_toggle", L("保存判定限制开关失败", "Failed to save restriction toggle", "제한 스위치 저장 실패") },
                { "rules.profile_became_unavailable_after_saving_go_back", L("保存后这个配置将消失。回“开始”重新载入。", "This profile became unavailable after saving. Go back to Start and reload it.", "저장 후 이 프로필을 사용할 수 없게 되었습니다. 시작 페이지로 돌아가 다시 불러오세요.") },
                { "statistics.save_font", L("保存字体", "Save Font", "글꼴 저장") },
                { "advanced.save_hold_key", L("保存按住键", "Save Hold Key", "홀드 키 저장") },
                { "advanced.save_template", L("保存模板", "Save Template", "템플릿 저장") },
                { "restriction.save_stable_ids", L("保存稳定 ID", "Save Stable IDs", "안정 ID 저장") },
                { "restriction.failed_save_stable_ids", L("保存稳定 ID 失败", "Failed to save stable IDs", "안정 ID 저장 실패") },
                { "advanced.failed_save_results_template", L("保存结算模板失败", "Failed to save results template", "결과 템플릿 저장 실패") },
                { "restriction.save_range", L("保存范围", "Save Range", "범위 저장") },
                { "restriction.failed_save_range", L("保存范围失败", "Failed to save range", "범위 저장 실패") },
                { "restriction.failed_save_rule_matching_mode", L("保存规则匹配方式失败", "Failed to save rule matching mode", "규칙 일치 방식 저장 실패") },
                { "restriction.save_rule_numbers", L("保存规则编号", "Save Rule Numbers", "규칙 번호 저장") },
                { "restriction.failed_save_rule_numbers", L("保存规则编号失败", "Failed to save rule numbers", "규칙 번호 저장 실패") },
                { "rules.save_rule", L("保存这条规则", "Save This Rule", "이 규칙 저장") },
                { "statistics.keep_all_vanilla_statistics_add_spectrumjudge_judgements", L("原版统计保留，再加 SpectrumJudge 判定。", "Keep all vanilla statistics and add SpectrumJudge judgements before them.", "원본 통계를 모두 유지하고 앞에 SpectrumJudge 판정을 추가합니다.") },
                { "common.keep_vanilla", L("保留原版", "Keep Vanilla", "원본 유지") },
                { "restriction.allowed_range", L("允许范围", "Allowed Range", "허용 범위") },
                { "quick.start_here", L("先看这里", "Start Here", "먼저 보기") },
                { "rules.enter_rule_name_search_first", L("先输入要找的规则名称。", "Enter a rule name to search for first.", "먼저 찾을 규칙 이름을 입력하세요.") },
                { "quick.choose_preset", L("选择预设", "Choose a Preset", "프리셋 선택") },
                { "display.off", L("关闭", "Off", "끄기") },
                { "statistics.auto_shrink_content_large", L("内容多时自动缩小", "Auto-shrink When Content Is Large", "내용이 많을 때 자동 축소") },
                { "statistics.grow_upward_too_tall_avoid_screen_bottom", L("内容太高时向上移动，避开屏幕底部", "Grow Upward When Too Tall to Avoid Screen Bottom", "내용이 너무 높으면 화면 아래를 피하도록 위로 확장") },
                { "advanced.built_profile_ids_builtin_121_zh_v3", L("内置 Profile ID：builtin-121-zh-v3、builtin-original-approx-v1、builtin-continuous-spectrum-v1、builtin-rainbow-v1。", "Built-in Profile IDs: builtin-121-zh-v3, builtin-original-approx-v1, builtin-continuous-spectrum-v1, builtin-rainbow-v1.", "내장 Profile ID: builtin-121-zh-v3, builtin-original-approx-v1, builtin-continuous-spectrum-v1, builtin-rainbow-v1.") },
                { "advanced.internal_ids_advanced_syntax", L("内部 ID 和高级语法", "Internal IDs and Advanced Syntax", "내부 ID 및 고급 문법") },
                { "advanced.failed_save_disk", L("写入磁盘失败", "Failed to save to disk", "디스크 저장 실패") },
                { "display.write_strategy", L("写入策略", "Write Strategy", "쓰기 방식") },
                { "restriction.failed_change_unit", L("切换单位失败", "Failed to change unit", "단위 변경 실패") },
                { "rules.switch_rule", L("切换规则", "switch rule", "규칙 전환") },
                { "rules.changes_auto_saved_switching_rules_pages_number", L("切规则或翻页会自动保存。", "Changes are auto-saved when switching rules or pages.", "규칙이나 페이지를 전환할 때 자동 저장됩니다.") },
                { "restriction.failed_change_restriction_mode", L("切换限制方式失败", "Failed to change restriction mode", "제한 방식 변경 실패") },
                { "ui.switch_page", L("切换页面", "switch page", "페이지 전환") },
                { "quick.save_before_switching_preset", L("切换预设前保存", "save before switching preset", "프리셋 전환 전 저장") },
                { "rules.save_before_deleting", L("删除前保存", "save before deleting", "삭제 전 저장") },
                { "rules.failed_delete_rule", L("删除规则失败：", "Failed to delete rule: ", "규칙 삭제 실패: ") },
                { "rules.delete_rule", L("删除这条规则", "Delete This Rule", "이 규칙 삭제") },
                { "display.judgement_text", L("判定文字", "Judgement Text", "판정 텍스트") },
                { "restriction.judgement_restrictions", L("判定限制", "Judgement Restrictions", "판정 제한") },
                { "profile.judgement_restrictions_saved", L("判定限制已保存", "Judgement restrictions saved", "판정 제한을 저장했습니다") },
                { "restriction.judgement_restrictions_disabled", L("判定限制已关闭。", "Judgement restrictions disabled.", "판정 제한을 껐습니다.") },
                { "restriction.judgement_restrictions_enabled", L("判定限制已开启。", "Judgement restrictions enabled.", "판정 제한을 켰습니다.") },
                { "statistics.item_spacing", L("判定项间距", "Item Spacing", "판정 항목 간격") },
                { "rules.round_before_matching", L("匹配前取整", "Round Before Matching", "일치 전 반올림") },
                { "rules.special_fail_help", L("原版会单独记这些失误；打开后，范围也命中时这条规则才会算它。", "Vanilla already counts these failures separately; when enabled, this rule can also match them if its range matches.", "원본 게임이 이 실패를 따로 집계하므로, 켠 경우에만 범위가 맞을 때 이 규칙도 적용됩니다.") },
                { "rules.match_fail_miss", L("错过（FailMiss）时也算这条规则", "Match this rule on FailMiss", "FailMiss 때도 이 규칙 적용") },
                { "rules.match_fail_overload", L("按太快（FailOverload / OverPress）时也算这条规则", "Match this rule on FailOverload / OverPress", "FailOverload / OverPress 때도 이 규칙 적용") },
                { "restriction.unit_changed", L("单位已切换。", "Unit changed.", "단위를 바꿨습니다.") },
                { "rules.solid", L("单色", "Solid", "단색") },
                { "rules.vanilla", L("原版", "Vanilla", "원본") },
                { "rules.vanilla_ms", L("原版 + ms", "Vanilla + ms", "원본 + ms") },
                { "common.vanilla_no_judgement_yet", L("原版=<尚无判定>", "Vanilla=<no judgement yet>", "원본=<아직 판정 없음>") },
                { "common.vanilla_value_value_ms_value_player_value", L("原版={0} | {1:+0.000;-0.000;0.000}ms | {2:+0.000;-0.000;0.000}° | 玩家{3} 方块{4}", "Vanilla={0} | {1:+0.000;-0.000;0.000}ms | {2:+0.000;-0.000;0.000}° | Player {3} Tile {4}", "원본={0} | {1:+0.000;-0.000;0.000}ms | {2:+0.000;-0.000;0.000}° | 플레이어 {3} 타일 {4}") },
                { "advanced.vanilla_comparison", L("原版对照", "Vanilla Comparison", "원본 판정 비교") },
                { "advanced.auto_play", L("Auto Play", "Auto Play", "Auto Play") },
                { "advanced.auto_protection_and_correction", L("Auto 保护与 0 偏差纠正", "Protect Auto and Force Zero Timing", "Auto 보호 및 0 타이밍 보정") },
                { "advanced.auto_protection_and_correction_help", L("默认开启。Auto Play 和自动格子会跳过判定限制，并固定按 0.00° / 0.00 ms 记录。关掉后按实际捕获结果走，也会受限制器影响。", "On by default. Auto Play and auto tiles bypass judgement restrictions and are recorded as exactly 0.00° / 0.00 ms. Turn it off to use captured timing and allow restrictions to affect Auto.", "기본적으로 켜집니다. Auto Play와 자동 타일은 판정 제한을 우회하고 정확히 0.00° / 0.00 ms로 기록됩니다. 끄면 실제 캡처된 타이밍을 사용하며 제한도 적용됩니다.") },
                { "common.vanilla_comparison_toggle_key_saved", L("原版对照切换键已保存", "Vanilla comparison toggle key saved", "원본 판정 비교 토글 키를 저장했습니다") },
                { "common.vanilla_comparison_hold_key_saved", L("原版对照按住键已保存", "Vanilla comparison hold key saved", "원본 판정 비교 홀드 키를 저장했습니다") },
                { "advanced.vanilla_comparison_keys_saved_hold", L("原版对照键位已保存：按住=", "Vanilla comparison keys saved: hold=", "원본 판정 비교 키 저장됨: 홀드=") },
                { "display.rewrite_anomaly_help", L("只有当别的 Mod 抢判定文字或判定文字有异常变化再来。", "Use this only if another mod overwrites the judgement text, the vanilla text appears later, or it occasionally reverts to vanilla.", "다른 Mod가 판정 텍스트를 덮어쓰거나, 원본 텍스트가 더 늦게 나타나거나, 가끔 원본으로 돌아갈 때만 사용하세요.") },
                { "statistics.spectrumjudge_only", L("只留 SpectrumJudge", "SpectrumJudge Only", "SpectrumJudge만") },
                { "restriction.primary_rule_only", L("只看主规则", "Primary Rule Only", "주 규칙만") },
                { "rules.available_value_value_value_value_value_value", L("可用：{vanilla} {vanilla_id} {judge} {rule_id} {ms} {ms_abs} {angle} {angle_abs} {player} {tile}。数值支持格式，例如 {ms:+0.00}。{{ 和 }} 输出字面花括号。", "Available: {vanilla} {vanilla_id} {judge} {rule_id} {ms} {ms_abs} {angle} {angle_abs} {player} {tile}. Numbers support formats such as {ms:+0.00}. {{ and }} output literal braces.", "사용 가능: {vanilla} {vanilla_id} {judge} {rule_id} {ms} {ms_abs} {angle} {angle_abs} {player} {tile}. 숫자는 {ms:+0.00} 같은 형식을 지원합니다. {{ 및 }}는 중괄호 자체를 출력합니다.") },
                { "statistics.right", L("右", "Right", "오른쪽") },
                { "rules.name", L("名称", "Name", "이름") },
                { "advanced.names_people_profile_id_rule_id_provide", L("名称给人看，Profile ID 和 Rule ID 给 JSON、计数器、限制和 API 用。换规则顺序也不会改 Rule ID。", "Names are for people. Profile ID and Rule ID provide stable references for JSON, counters, restrictions, and the API. Reordering rules does not change Rule IDs.", "이름은 사람이 보는 값입니다. Profile ID와 Rule ID는 JSON, 카운터, 제한, API에서 안정적으로 참조할 때 사용합니다. 규칙 순서를 바꿔도 Rule ID는 바뀌지 않습니다.") },
                { "restriction.enable_judgement_restrictions", L("启用判定限制", "Enable Judgement Restrictions", "판정 제한 사용") },
                { "restriction.kill_player_on_failure", L("限制失败时让玩家死亡", "Fail the Player When Restriction Fails", "제한 실패 시 플레이어 사망") },
                { "restriction.kill_player_help", L("关着时只把这次判定改成失败；开着时会走原版失败流程和死亡动画。高级页的 Auto 保护开着时，Auto Play 和自动格子会跳过限制。", "Off: the hit is only changed to a failure. On: SpectrumJudge enters the vanilla fail flow and death animation. When Auto protection is enabled in Advanced settings, Auto Play and auto tiles bypass restrictions.", "끄면 해당 판정만 실패로 바꿉니다. 켜면 원본 게임의 실패 처리와 사망 애니메이션을 사용합니다. 고급 설정에서 Auto 보호가 켜져 있으면 Auto Play와 자동 타일은 제한을 우회합니다.") },
                { "restriction.kill_player_setting_saved", L("死亡设置已保存。", "Fail-player setting saved.", "플레이어 사망 설정을 저장했습니다.") },
                { "restriction.failed_save_kill_player_setting", L("保存死亡设置失败", "Failed to save fail-player setting", "플레이어 사망 설정 저장 실패") },
                { "display.enable_timing_meter", L("启用误差条", "Enable Timing Meter", "타이밍 미터 사용") },
                { "rules.enable_rule", L("启用这条规则", "Enable This Rule", "이 규칙 사용") },
                { "rules.enable_selected", L("启用选中", "Enable Selected", "선택 항목 켜기") },
                { "rules.fixed_spectrum", L("固定光谱", "Fixed Spectrum", "고정 스펙트럼") },
                { "rules.fixed_spectrum_changes_color_by_hit_offset", L("固定光谱按击中偏差变色，颜色不会主动改变。", "Fixed Spectrum changes color by hit offset. The colors do not move over time.", "고정 스펙트럼은 타격 오차에 따라 색이 바뀌며 시간에 따라 움직이지 않습니다.") },
                { "advanced.corner_radius", L("圆角", "Corner Radius", "모서리 둥글기") },
                { "statistics.vertical_offset", L("垂直微调", "Vertical Offset", "세로 미세 조정") },
                { "statistics.enter_system_font_name_cannot_found_game", L("填系统字体名。找不到就用游戏字体。", "Enter a system font name. If it cannot be found, the game font is used automatically.", "시스템 글꼴 이름을 입력하세요. 찾을 수 없으면 게임 글꼴을 자동으로 사용합니다.") },
                { "advanced.failed_copy_json", L("复制 JSON 失败", "Failed to copy JSON", "JSON 복사 실패") },
                { "rules.duplicate", L("复制一份", "Duplicate", "복제") },
                { "rules.save_before_copying", L("复制前保存", "save before copying", "복사 전 저장") },
                { "rules.failed_copy_rule", L("复制规则失败：", "Failed to copy rule: ", "규칙 복사 실패: ") },
                { "advanced.copy_profile_json", L("复制配置 JSON", "Copy Profile JSON", "프로필 JSON 복사") },
                { "advanced.copy_preview", L("复制预览", "Copy Preview", "미리보기 복사") },
                { "statistics.show_p1_p2_multiplayer", L("多人显示 P1 / P2", "Show P1 / P2 in Multiplayer", "멀티플레이에서 P1 / P2 표시") },
                { "statistics.checkpoint_respawn", L("存档点复活", "Checkpoint Respawn", "체크포인트 부활") },
                { "statistics.keep_judgements_after_checkpoint_respawn", L("复活后保留判定数字", "Keep Judgement Counts After Respawn", "부활 후 판정 수 유지") },
                { "statistics.keep_judgements_after_checkpoint_respawn_help", L("默认开启。复活后继续累计这次 Run 已经打过的判定。关掉后会把 SpectrumJudge 的 Run 统计回滚到存档点。", "On by default. Judgements already recorded in this run keep accumulating after a checkpoint respawn. Turn it off to roll SpectrumJudge run statistics back to the checkpoint.", "기본적으로 켜집니다. 체크포인트에서 부활해도 이번 Run에서 이미 기록한 판정을 계속 누적합니다. 끄면 SpectrumJudge Run 통계를 체크포인트 시점으로 되돌립니다.") },
                { "rules.multiple_rules_match_higher_priority_wins_priorities", L("多条规则一起命中时，优先级高的先触发；若优先级一样则使用列表里靠后的。若要限制判定请前往“限制”页。", "When multiple rules match, higher priority wins. If priorities are equal, the rule later in the list wins. Use Restrictions to narrow vanilla judgement.", "여러 규칙이 동시에 일치하면 우선순위가 높은 규칙을 사용합니다. 우선순위가 같으면 목록에서 뒤에 있는 규칙을 사용합니다. 원본 판정 범위를 줄이려면 제한 페이지를 사용하세요.") },
                { "results.too_early", L("太快", "Too Early", "너무 빠름") },
                { "results.too_late", L("太慢", "Too Late", "너무 늦음") },
                { "statistics.font", L("字体", "Font", "글꼴") },
                { "statistics.font_saved_game_cannot_find_game_font", L("字体已保存。找不到将使用游戏字体。", "Font saved. If the game cannot find it, the game font is used automatically.", "글꼴을 저장했습니다. 게임에서 찾을 수 없으면 게임 글꼴을 자동으로 사용합니다.") },
                { "statistics.font_size", L("字号", "Font Size", "글꼴 크기") },
                { "results.perfect", L("完美", "Perfect", "완벽") },
                { "advanced.width", L("宽度", "Width", "너비") },
                { "ui.comparison_advanced", L("对照 / 高级", "Comparison / Advanced", "비교 / 고급") },
                { "advanced.failed_import_json", L("导入 JSON 失败", "Failed to import JSON", "JSON 가져오기 실패") },
                { "advanced.import_json_clipboard", L("导入剪贴板 JSON", "Import JSON from Clipboard", "클립보드 JSON 가져오기") },
                { "rules.decimal_digits", L("小数位", "Decimal Digits", "소수 자릿수") },
                { "rules.decimal_digits_must_between_0_15_input", L("小数位要在 0 到 15 之间。", "Decimal digits must be between 0 and 15.", "소수 자릿수는 0에서 15 사이여야 합니다.") },
                { "advanced.show_help", L("展开说明", "Show Help", "설명 펼치기") },
                { "statistics.left", L("左", "Left", "왼쪽") },
                { "profile.switched_preset", L("已切换到预设：", "Switched to preset: ", "프리셋으로 전환: ") },
                { "profile.created_built_121_chinese_profile", L("已创建内置 121 中文配置", "Created built-in 121 Chinese profile", "내장 121 중국어 프로필을 만들었습니다") },
                { "common.local_settings_created", L("已创建本地设置", "Local settings created", "로컬 설정을 만들었습니다") },
                { "rules.rule_copied_new_rule_has_new_stable", L("已复制一条，新规则有新的稳定 ID。", "Rule copied. The new rule has a new stable ID.", "규칙을 복사했습니다. 새 규칙에는 새 안정 ID가 있습니다.") },
                { "profile.restored_previous_recovery_point_state_before_restoration", L("已恢复到上一个恢复点。恢复前的状态也保存了一个恢复点。", "Restored the previous recovery point. The state before restoration was also saved as a recovery point.", "이전 복구 지점으로 복원했습니다. 복원 전 상태도 복구 지점으로 남겼습니다") },
                { "rules.found_rule", L("已找到第 ", "Found rule ", "규칙 ") },
                { "restriction.switched_rule_based_restrictions_no_rules_selected", L("已改成按规则限制。由于现在没选规则，所以先保持关闭。", "Switched to rule-based restrictions. No rules are selected yet, so restrictions remain disabled.", "규칙 기반 제한으로 바꿨습니다. 아직 선택한 규칙이 없어 제한은 꺼진 상태로 유지됩니다.") },
                { "advanced.template_changes_discarded", L("已放弃模板修改。", "Template changes discarded.", "템플릿 변경을 취소했습니다.") },
                { "restriction.stable_id_changes_discarded", L("已放弃稳定 ID 修改。", "Stable ID changes discarded.", "안정 ID 변경을 취소했습니다.") },
                { "restriction.range_changes_discarded", L("已放弃范围修改。", "Range changes discarded.", "범위 변경을 취소했습니다.") },
                { "restriction.rule_number_changes_discarded", L("已放弃规则编号修改。", "Rule number changes discarded.", "규칙 번호 변경을 취소했습니다.") },
                { "rules.rule_changes_discarded", L("已放弃这条规则的修改。", "Rule changes discarded.", "규칙 변경을 취소했습니다.") },
                { "advanced.key_binding_changes_discarded", L("已放弃键位修改。", "Key binding changes discarded.", "키 설정 변경을 취소했습니다.") },
                { "profile.loaded_v1_profile_converted_v2_memory_file", L("v1 配置已载入（为什么会这样），内存里已经转成 v2。下次保存时磁盘文件也会一起升级。", "Loaded a v1 profile and converted it to v2 in memory. The file will be upgraded on the next save.", "v1 프로필을 불러와 메모리에서 v2로 변환했습니다. 다음 저장 시 디스크 파일도 업그레이드됩니다.") },
                { "common.local_settings_loaded", L("已载入本地设置", "Local settings loaded", "로컬 설정을 불러왔습니다") },
                { "quick.common_toggles", L("常用开关", "Common Toggles", "자주 쓰는 설정") },
                { "advanced.persistence_help", L("一般不用动。改东西会自动保存。手动改过文件、迁移或者要恢复时再来。导入 JSON 会替换当前配置，替换前会留一个恢复点。", "You normally do not need this section. Everyday changes are saved automatically. Use it after external file edits, migration, or recovery. Importing JSON replaces the current profile and creates a recovery point first.", "평소에는 이 부분을 건드릴 필요가 없습니다. 일반 변경 사항은 자동 저장됩니다. 외부 파일 수정, 마이그레이션, 복구 후에 사용하세요. JSON 가져오기는 현재 프로필을 교체하며 먼저 복구 지점을 만듭니다.") },
                { "display.balanced", L("平衡", "Balanced", "균형") },
                { "statistics.bottom_safe_margin", L("底部安全边距", "Bottom Safe Margin", "하단 안전 여백") },
                { "rules.late_side", L("延后侧", "Late Side", "늦은 쪽") },
                { "display.delayed_write", L("延迟写入", "Delayed Write", "지연 쓰기") },
                { "display.delayed_write_2", L("延迟写入：", "Delayed Write: ", "지연 쓰기: ") },
                { "ui.start", L("开始", "Start", "시작") },
                { "display.start_total_writes", L("开始，共写入 ", " start, total writes: ", " 시작, 총 쓰기 횟수: ") },
                { "display.current_frame", L("当前帧", "current frame", "현재 프레임") },
                { "rules.current_rule", L("当前规则", "Current Rule", "현재 규칙") },
                { "rules.current_rule_text_color_was_copied_selected", L("当前规则的文字或颜色已经复制到选中规则。", "The current rule text or color was copied to the selected rules.", "현재 규칙의 텍스트 또는 색상을 선택한 규칙에 복사했습니다.") },
                { "advanced.current_profile_saved_disk", L("当前配置已写入磁盘。", "Current profile saved to disk.", "현재 프로필을 디스크에 저장했습니다.") },
                { "profile.current_profile_value_value_rules", L("当前配置：{0}｜规则 {1} 条", "Current profile: {0} | {1} rules", "현재 프로필: {0} | 규칙 {1}개") },
                { "display.shape", L("形状", "Shape", "모양") },
                { "common.too_many_pending_operations_unprocessed_operations_were", L("待处理操作太多，后面的操作已取消。检查配置再试。", "Too many pending operations. Unprocessed operations were cancelled. Check the current profile and try again.", "대기 중인 작업이 너무 많아 실행되지 않은 작업을 취소했습니다. 현재 프로필을 확인한 뒤 다시 시도하세요.") },
                { "quick.recovery", L("恢复", "Recovery", "복구") },
                { "statistics.reset_overlay_layout", L("恢复 Overlay 布局", "Reset Overlay Layout", "Overlay 배치 초기화") },
                { "quick.restore_previous_recovery_point", L("恢复到上一个恢复点", "Restore Previous Recovery Point", "이전 복구 지점으로 복원") },
                { "quick.recovery_failed", L("恢复失败", "Recovery failed", "복구 실패") },
                { "statistics.reset_results_layout", L("恢复结算布局", "Reset Results Layout", "결과 배치 초기화") },
                { "rules.truncate", L("截断", "Truncate", "버림") },
                { "rules.manual_save", L("手动保存", "manual save", "수동 저장") },
                { "rules.batch_edit_failed", L("批量修改失败", "Batch edit failed", "일괄 수정 실패") },
                { "profile.rules_enabled_batch", L("批量启用规则", "Rules enabled in batch", "규칙을 일괄로 켰습니다") },
                { "rules.batch_copy_failed", L("批量复制失败", "Batch copy failed", "일괄 복사 실패") },
                { "profile.display_overrides_copied_batch", L("批量复制显示覆盖", "Display overrides copied in batch", "표시 덮어쓰기를 일괄 복사했습니다") },
                { "rules.batch_actions", L("批量操作", "Batch Actions", "일괄 작업") },
                { "rules.save_before_batch_operation", L("批量操作前保存", "save before batch operation", "일괄 작업 전 저장") },
                { "profile.rules_disabled_batch", L("批量禁用规则", "Rules disabled in batch", "규칙을 일괄로 껐습니다") },
                { "rules.find_next", L("找下一条", "Find Next", "다음 찾기") },
                { "rules.find_name", L("找名称", "Find Name", "이름 찾기") },
                { "rules.copy_current_text_selected", L("把当前文字复制到选中", "Copy Current Text to Selected", "현재 텍스트를 선택 항목에 복사") },
                { "rules.copy_current_color_selected", L("把当前颜色复制到选中", "Copy Current Color to Selected", "현재 색상을 선택 항목에 복사") },
                { "advanced.toggle_key", L("持续切换键", "Toggle Key", "토글 키") },
                { "advanced.keep_vanilla_judgement_visible", L("持续显示原版判定", "Keep Vanilla Judgement Visible", "원본 판정 계속 표시") },
                { "common.toggle_mode", L("持续模式", "Toggle Mode", "토글 모드") },
                { "display.persistent_rewrite", L("持续补写", "Persistent Rewrite", "지속 다시 쓰기") },
                { "display.persistent_rewrite_2", L("持续补写：", "Persistent Rewrite: ", "지속 다시 쓰기: ") },
                { "common.hold_mode", L("按住模式", "Hold Mode", "홀드 모드") },
                { "advanced.hold_key", L("按住键", "Hold Key", "누르고 있을 키") },
                { "rules.select_by_current_rule_numbers_supports_1", L("按当前编号选择，支持 1-15,31-45,61。改完这批只保存一次！", "Select by current rule numbers. Supports 1-15,31-45,61. The batch is saved once after all changes.", "현재 규칙 번호로 선택합니다. 1-15,31-45,61 형식을 지원합니다. 일괄 변경이 끝난 뒤 한 번만 저장합니다.") },
                { "restriction.by_range", L("按范围", "By Range", "범위로") },
                { "restriction.by_rules", L("按规则", "By Rules", "규칙으로") },
                { "advanced.could_not_save_key_binding_existing_settings", L("按键没保存成功，设置将会保持：", "Could not save the key binding. Existing settings were kept: ", "키 설정을 저장하지 못했습니다. 기존 설정은 유지됩니다: ") },
                { "results.early", L("提前", "Early", "빠름") },
                { "rules.early_side", L("提前侧", "Early Side", "빠른 쪽") },
                { "common.operation_failed", L("操作未完成", "Operation failed", "작업 실패") },
                { "common.operation_failed_2", L("操作未完成：", "Operation failed: ", "작업 실패: ") },
                { "rules.supports_rrggbb_rrggbbaa_example_f4ffff_ff000080", L("格式用 #RRGGBB 或 #RRGGBBAA，比如 #F4FFFF、#FF000080。", "Supports #RRGGBB or #RRGGBBAA, for example #F4FFFF or #FF000080.", "예: #F4FFFF, #FF000080 형식의 #RRGGBB 또는 #RRGGBBAA를 지원합니다.") },
                { "rules.hide_batch_actions", L("收起批量操作", "Hide Batch Actions", "일괄 작업 접기") },
                { "advanced.hide_help", L("收起说明", "Hide Help", "설명 접기") },
                { "common.hide_advanced_settings", L("收起高级设置", "Hide Advanced Settings", "고급 설정 접기") },
                { "display.change_judgement_text", L("修改判定文字", "Change Judgement Text", "판정 텍스트 변경") },
                { "display.change_judgement_color", L("修改判定颜色", "Change Judgement Color", "판정 색상 변경") },
                { "common.discard_changes", L("放弃修改", "Discard Changes", "변경 취소") },
                { "rules.text_template", L("文字模板", "Text Template", "텍스트 템플릿") },
                { "statistics.text_shadow", L("文字阴影", "Text Shadow", "텍스트 그림자") },
                { "profile.legacy_json_imported_converted_current_format", L("旧版 JSON 已导入，并转成当前格式", "Legacy JSON imported and converted to the current format", "이전 JSON을 가져와 현재 형식으로 변환했습니다") },
                { "statistics.show_zero_count_judgements", L("显示 0 次判定", "Show Zero-count Judgements", "0회 판정 표시") },
                { "statistics.show_zero_count_judgements_example_all_121", L("显示 0 次判定（例如完整 121 档）", "Show Zero-count Judgements (for example all 121 levels)", "0회 판정 표시 (예: 전체 121단계)") },
                { "statistics.show_counter_overlay", L("显示 Counter Overlay", "Show Counter Overlay", "Counter Overlay 표시") },
                { "statistics.show_spectrumjudge_judgements", L("显示 SpectrumJudge 判定", "Show SpectrumJudge Judgements", "SpectrumJudge 판정 표시") },
                { "statistics.layer_offset", L("显示层级", "Layer Offset", "표시 레이어") },
                { "restriction.show_stable_ids_advanced", L("显示稳定 ID（高级）", "Show Stable IDs (Advanced)", "안정 ID 표시 (고급)") },
                { "rules.round_half_up", L("普通四舍五入", "Round Half Up", "일반 반올림") },
                { "display.curved", L("曲线", "Curved", "곡선") },
                { "display.curve_antialiasing", L("曲线抗锯齿", "Curve Antialiasing", "곡선 안티앨리어싱") },
                { "rules.more_actions", L("更多操作", "More Actions", "추가 작업") },
                { "statistics.replace_vanilla_judgement_stats", L("替换原版判定统计", "Replace Vanilla Judgement Stats", "원본 판정 통계 교체") },
                { "statistics.replace_vanilla_early_perfect_late_similar_timing", L("替换原版的提前、完美、延后这些判定统计，其他内容不动。", "Replace vanilla early, perfect, late, and similar timing statistics. Keep other content.", "원본의 빠름, 완벽, 늦음 등의 타이밍 통계를 교체하고 나머지는 유지합니다.") },
                { "statistics.maximum_visible_rows", L("最多显示行数", "Maximum Visible Rows", "최대 표시 행 수") },
                { "statistics.maximum_rows", L("最大行数", "Maximum Rows", "최대 행 수") },
                { "statistics.minimum_font_size", L("最小字号", "Minimum Font Size", "최소 글꼴 크기") },
                { "common.could_not_read_main_local_settings_file", L("本地设置主文件读不了，改用备份。原文件没动", "Could not read the main local settings file. Loaded the backup instead. The original file was not changed.", "기본 로컬 설정 파일을 읽지 못해 백업을 대신 불러왔습니다. 원본 파일은 변경하지 않았습니다") },
                { "common.could_not_read_local_settings_file_its", L("本地设置和备份都读不了，现在用默认值。原文件没动", "Could not read the local settings file or its backup. Using defaults. The original files were not changed.", "로컬 설정 파일과 백업을 모두 읽지 못해 기본값을 사용합니다. 원본 파일은 변경하지 않았습니다") },
                { "common.local_settings_saved", L("本地设置已保存", "Local settings saved", "로컬 설정을 저장했습니다") },
                { "rules.save_before_searching_rules", L("查找规则前保存", "save before searching rules", "규칙 검색 전 저장") },
                { "display.standard", L("标准", "Standard", "표준") },
                { "display.standard_2", L("标准：", "Standard: ", "표준: ") },
                { "advanced.template_has_unsaved_changes_preview_uses_current", L("模板改了但未保存。预览直接用当前输入。", "The template has unsaved changes. Preview uses the current input.", "템플릿에 저장되지 않은 변경 사항이 있습니다. 미리보기는 현재 입력을 사용합니다.") },
                { "advanced.template_error", L("模板存在问题：", "Template error: ", "템플릿 오류: ") },
                { "rules.center", L("正中", "Center", "정중앙") },
                { "statistics.judgement_items_per_row", L("每行判定项", "Judgement Items per Row", "행당 판정 항목") },
                { "rules.milliseconds", L("毫秒", "Milliseconds", "밀리초") },
                { "statistics.horizontal_offset", L("水平微调", "Horizontal Offset", "가로 미세 조정") },
                { "rules.save_failed_input_still_here", L("未保存成功，你的输入是：", "Save failed. Your input is still here: ", "저장하지 못했습니다. 입력 내용은 그대로 유지됩니다: ") },
                { "rules.no_rule_name_contains", L("未找到名称里带“", "No rule name contains \"", "이름에 \"") },
                { "profile.there_no_recovery_point", L("没有恢复点。", "There is no recovery point.", "복구 지점이 없습니다.") },
                { "rules.there_no_changes_discard", L("没有要放弃的修改。", "There are no changes to discard.", "취소할 변경 사항이 없습니다.") },
                { "profile.could_not_create_recovery_point_so_operation", L("无法创建恢复点，操作未能执行。请先检查配置目录写入权限，或磁盘空间是否充足。", "Could not create a recovery point, so the operation was not performed. Check that the profile directory is writable and that the disk has free space.", "복구 지점을 만들지 못해 작업을 실행하지 않았습니다. 프로필 폴더에 쓸 수 있는지와 디스크 여유 공간을 확인하세요.") },
                { "common.animated_rainbow", L("流动彩虹", "Animated Rainbow", "움직이는 무지개") },
                { "rules.animated_rainbow_moves_fixed_spectrum_over_time", L("流动彩虹会在固定光谱上继续移动。速度为负即反着走。", "Animated Rainbow moves the fixed spectrum over time. A negative speed reverses the direction.", "움직이는 무지개는 고정 스펙트럼을 시간에 따라 이동시킵니다. 속도가 음수면 반대 방향으로 움직입니다.") },
                { "rules.animation_speed", L("流动速度", "Animation Speed", "이동 속도") },
                { "display.animated_color_refresh_rate", L("流动配色刷新率", "Animated Color Refresh Rate", "움직이는 색상 갱신 빈도") },
                { "display.smooth", L("流畅", "Smooth", "부드러움") },
                { "rules.gradient", L("渐变", "Gradient", "그라데이션") },
                { "rules.gradient_follows_actual_timing_offset_lower_color", L("渐变按实际偏差从下限颜色走到上限颜色。括号里的正负号就是提前和延后的方向。", "The gradient follows the actual timing offset from the lower color to the upper color. The sign in parentheses shows the early or late direction.", "그라데이션은 실제 타이밍 오차에 따라 하한 색상에서 상한 색상으로 이동합니다. 괄호의 부호는 빠름 또는 늦음 방향을 뜻합니다.") },
                { "common.player_value_tile_value_vanilla_value_value", L("玩家{0} 方块{1} | 原版={2} [{3}] | {4:+0.000;-0.000;0.000}ms | {5:+0.000;-0.000;0.000}° | 自定义={6} | 规则={7}", "Player {0} Tile {1} | Vanilla={2} [{3}] | {4:+0.000;-0.000;0.000}ms | {5:+0.000;-0.000;0.000}° | Custom={6} | Rule={7}", "플레이어 {0} 타일 {1} | 원본={2} [{3}] | {4:+0.000;-0.000;0.000}ms | {5:+0.000;-0.000;0.000}° | 사용자={6} | 규칙={7}") },
                { "profile.there_no_profile_save", L("没有可保存的配置。", "There is no profile to save.", "저장할 프로필이 없습니다.") },
                { "profile.there_no_profile_export", L("没有可导出的配置。", "There is no profile to export.", "내보낼 프로필이 없습니다.") },
                { "profile.there_no_editable_profile", L("没有可编辑的配置。", "There is no editable profile.", "편집할 수 있는 프로필이 없습니다.") },
                { "common.there_no_editable_profile_right_now_go", L("没有可编辑的配置。回“开始”重新载入。", "There is no editable profile right now. Go back to Start and reload it.", "현재 편집할 수 있는 프로필이 없습니다. 시작 페이지로 돌아가 다시 불러오세요.") },
                { "restriction.there_no_rules_select", L("没有可选的规则。", "There are no rules to select.", "선택할 규칙이 없습니다.") },
                { "restriction.there_no_rules", L("没有规则。", "There are no rules.", "규칙이 없습니다.") },
                { "rules.there_no_rules_available_batch_editing", L("没有规则可以批量修改。", "There are no rules available for batch editing.", "일괄 수정할 규칙이 없습니다.") },
                { "rules.there_no_rules_search", L("没有规则可查。", "There are no rules to search.", "검색할 규칙이 없습니다.") },
                { "rules.there_no_rules_jump", L("没有规则可跳。", "There are no rules to jump to.", "이동할 규칙이 없습니다.") },
                { "statistics.about", L("约 ", "About ", "현재 약 ") },
                { "statistics.use_game_font", L("用游戏字体", "Use Game Font", "게임 글꼴 사용") },
                { "quick.interface_language", L("界面语言", "Interface Language", "인터페이스 언어") },
                { "quick.interface_language_changed", L("界面语言已切换。", "Interface language changed.", "인터페이스 언어를 변경했습니다.") },
                { "display.straight", L("直线", "Straight", "직선") },
                { "display.performance", L("省性能", "Performance", "성능 우선") },
                { "rules.disable_selected", L("禁用选中", "Disable Selected", "선택 항목 끄기") },
                { "statistics.remove_vanilla_results_content_show_only_spectrumjudge", L("结算页不显示原版内容，只留 SpectrumJudge 判定和结算模板。", "Remove vanilla results content and show only SpectrumJudge judgements and the results template.", "원본 결과 내용을 제거하고 SpectrumJudge 판정과 결과 템플릿만 표시합니다.") },
                { "results.slightly_early", L("稍快", "Slightly Early", "조금 빠름") },
                { "results.slightly_late", L("稍慢", "Slightly Late", "조금 늦음") },
                { "display.write_slightly_later", L("稍晚写入", "Write Slightly Later", "조금 늦게 쓰기") },
                { "display.write_slightly_later_2", L("稍晚写入：", "Write Slightly Later: ", "조금 늦게 쓰기: ") },
                { "restriction.stable_ids_saved", L("稳定 ID 已保存。", "Stable IDs saved.", "안정 ID를 저장했습니다.") },
                { "restriction.stable_ids_have_unsaved_changes", L("稳定 ID 已更改，还没保存。", "Stable IDs have unsaved changes.", "안정 ID에 저장되지 않은 변경 사항이 있습니다.") },
                { "restriction.stable_id_help", L("稳定 ID 给 JSON、API 和内部引用用。反正你不用记就完了。", "Stable IDs are for JSON, the API, and references that must survive reordering. You normally do not need to remember them.", "안정 ID는 JSON, API, 순서 변경 후에도 유지되어야 하는 참조에 사용합니다. 평소에는 외울 필요가 없습니다.") },
                { "advanced.save_disk_now", L("立即写入磁盘", "Save to Disk Now", "지금 디스크에 저장") },
                { "quick.results_judgement_stats", L("结算判定统计", "Results Judgement Stats", "결과 판정 통계") },
                { "statistics.results_layout_reset", L("结算布局已恢复。", "Results layout reset.", "결과 배치를 초기화했습니다.") },
                { "advanced.results_template", L("结算模板", "Results Template", "결과 템플릿") },
                { "profile.results_template_saved", L("结算模板已保存", "Results template saved", "결과 템플릿을 저장했습니다") },
                { "advanced.results_template_saved", L("结算模板已保存。", "Results template saved.", "결과 템플릿을 저장했습니다.") },
                { "statistics.results_statistics", L("结算统计", "Results Statistics", "결과 통계") },
                { "statistics.results_statistics_restored_game_font", L("结算统计已改回游戏字体。", "Results statistics restored to the game font.", "결과 통계를 게임 글꼴로 되돌렸습니다.") },
                { "statistics.results_statistics_now_use_game_font", L("结算统计已改用游戏字体。", "Results statistics now use the game font.", "결과 통계가 게임 글꼴을 사용합니다.") },
                { "statistics.results_advanced_settings", L("结算高级设置", "Results Advanced Settings", "결과 고급 설정") },
                { "ui.stats_results", L("统计 / 结算", "Stats / Results", "통계 / 결과") },
                { "statistics.statistics_text_scale", L("统计文字缩放", "Statistics Text Scale", "통계 텍스트 배율") },
                { "common.auto", L("自动", "Auto", "자동") },
                { "statistics.auto", L("自动处理", "Auto", "자동 처리") },
                { "statistics.auto_removes_only_vanilla_judgement_stats_fully", L("自动处理只删当前规则已经完整覆盖的原版判定统计。", "Auto removes only vanilla judgement stats fully covered by the current rules.", "자동 처리는 현재 규칙이 완전히 덮는 원본 판정 통계만 제거합니다.") },
                { "statistics.wrap_width", L("自动换行宽度", "Wrap Width", "자동 줄바꿈 너비") },
                { "statistics.minimum_scale_auto_shrink", L("自动缩小时的最小尺寸", "Minimum Scale for Auto-shrink", "자동 축소 최소 배율") },
                { "results.auto_coverage", L("自动覆盖：", "Auto coverage: ", "자동 커버리지: ") },
                { "results.auto_coverage_no_current_profile", L("自动覆盖：当前没有配置", "Auto coverage: no current profile", "자동 커버리지: 현재 프로필 없음") },
                { "statistics.auto_fit_off_text_wraps_here_but", L("自动适配关着：只换行，不缩字号。", "Auto-fit is off: text wraps here, but font size is not reduced.", "자동 맞춤 꺼짐: 여기서는 줄바꿈만 하며 글꼴 크기는 줄이지 않습니다.") },
                { "statistics.auto_fit_font_size_reduced_needed_stay", L("自动适配开着：行太多就缩字号，尽量压到最大行数以内。", "Auto-fit is on: font size is reduced when needed to stay within the maximum row count.", "자동 맞춤 켜짐: 내용이 많으면 글꼴 크기를 줄여 최대 행 수를 넘지 않도록 합니다.") },
                { "quick.custom_judgement", L("自定义判定", "Custom Judgement", "사용자 판정") },
                { "common.custom_judgement_text", L("自定义判定文字", "Custom Judgement Text", "사용자 판정 텍스트") },
                { "rules.custom_judgement_color", L("自定义判定颜色", "Custom Judgement Color", "사용자 판정 색상") },
                { "restriction.enter_least_one_stable_id", L("至少填一个稳定 ID。", "Enter at least one stable ID.", "안정 ID를 하나 이상 입력하세요.") },
                { "rules.range", L("范围", "Range", "범위") },
                { "rules.range_priority_decimal_digits_invalid_use_ascii", L("范围、优先级或小数位看不懂。用半角数字和小数点。", "The range, priority, or decimal digits are invalid. Use ASCII digits and a decimal point.", "범위, 우선순위 또는 소수 자릿수를 읽을 수 없습니다. 반각 숫자와 소수점을 사용하세요.") },
                { "rules.range_maximum", L("范围上限", "Range Maximum", "범위 최댓값") },
                { "rules.range_minimum", L("范围下限", "Range Minimum", "범위 최솟값") },
                { "restriction.range_saved", L("范围已保存。", "Range saved.", "범위를 저장했습니다.") },
                { "restriction.range_has_unsaved_changes", L("范围已更改，还没保存。", "Range has unsaved changes.", "범위에 저장되지 않은 변경 사항이 있습니다.") },
                { "restriction.range_start_cannot_greater_than_range_end", L("范围起点比终点大。改一下再试。", "The range start cannot be greater than the range end. Adjust the values and try again.", "범위 시작값은 끝값보다 클 수 없습니다. 값을 수정한 뒤 다시 시도하세요.") },
                { "rules.range_start_cannot_greater_than_range_end", L("范围起点比终点大。改一下再试，", "The range start cannot be greater than the range end. Adjust the values and try again.", "범위 시작값은 끝값보다 클 수 없습니다. 값을 수정한 뒤 다시 시도하세요.") },
                { "statistics.auto_shrink_there_too_many_rows", L("行数太多时自动缩小", "Auto-shrink When There Are Too Many Rows", "행이 너무 많을 때 자동 축소") },
                { "statistics.line_spacing", L("行距", "Line Spacing", "줄 간격") },
                { "statistics.row_spacing", L("行间距", "Row Spacing", "행 간격") },
                { "ui.rules", L("规则", "Rules", "규칙") },
                { "quick.rules_decide_which_bucket_timing_offset_belongs", L("规则决定偏差落在哪一档，以及显示什么文字和颜色。不会放宽原版判定！要限制判定请前往“限制”页。", "Rules decide which bucket a timing offset belongs to and what text and color to show. They do not widen vanilla judgement. To narrow the valid range, use the Restrictions page.", "규칙은 타이밍 오차가 어느 단계에 속하는지와 어떤 텍스트와 색상을 표시할지 정합니다. 원본 판정 범위를 넓히지는 않습니다. 유효 범위를 줄이려면 제한 페이지를 사용하세요.") },
                { "restriction.rule_matching_mode_saved", L("规则匹配方式已保存。", "Rule matching mode saved.", "규칙 일치 방식을 저장했습니다.") },
                { "rules.rule_name_ms", L("规则名 + 毫秒", "Rule Name + ms", "규칙 이름 + ms") },
                { "profile.rule_saved", L("规则已保存", "Rule saved", "규칙을 저장했습니다") },
                { "profile.rule_deleted_related_references_cleaned_up", L("规则已删除，相关引用已清理", "Rule deleted and related references cleaned up", "규칙을 삭제하고 관련 참조도 정리했습니다") },
                { "profile.rule_copied_continue_editing", L("规则已复制，可以继续改", "Rule copied. You can continue editing it.", "규칙을 복사했습니다. 계속 편집할 수 있습니다") },
                { "rules.stable_rule_id", L("规则稳定 ID", "Stable Rule ID", "안정 Rule ID") },
                { "common.rule_numbers", L("规则编号", "Rule Numbers", "규칙 번호") },
                { "restriction.rule_numbers_saved_judgement_restrictions_currently_off", L("规则编号已保存。判定限制现在关着，开启后生效。", "Rule numbers saved. Judgement restrictions are currently off and will take effect when enabled.", "규칙 번호를 저장했습니다. 판정 제한은 현재 꺼져 있으며 켜면 적용됩니다.") },
                { "restriction.rule_numbers_saved_restrictions_active", L("规则编号已保存，限制已经生效。", "Rule numbers saved. Restrictions are active.", "규칙 번호를 저장했습니다. 제한이 적용됩니다.") },
                { "restriction.rule_numbers_have_unsaved_changes", L("规则编号已更改，还没保存。", "Rule numbers have unsaved changes.", "규칙 번호에 저장되지 않은 변경 사항이 있습니다.") },
                { "ui.visuals", L("视觉", "Visuals", "시각") },
                { "rules.angle", L("角度", "Angle", "각도") },
                { "common.warning_english_korean_translations_ai_generated_may", L("警告：English 和 한국어 翻译由 AI 提供。", "Warning: English and Korean translations are AI-generated and may contain errors or unnatural wording.", "경고: 영어 및 한국어 번역은 AI가 제공했으며 오류나 부자연스러운 표현이 있을 수 있습니다.") },
                { "common.failed_save_settings", L("设置保存失败：", "Failed to save settings: ", "설정 저장 실패: ") },
                { "common.settings_saved_disk_writes_working_again", L("设置已保存，写盘正常了。", "Settings saved. Disk writes are working again.", "설정을 저장했습니다. 디스크 쓰기가 정상으로 돌아왔습니다.") },
                { "common.settings_have_not_been_written_disk_so", L("设置还没写进磁盘，卸载取消。请检查配置目录能不能写，磁盘还有没有空间，再试。", "Settings have not been written to disk, so unload was cancelled. Check that the settings directory is writable and that the disk has free space, then try again.", "설정이 아직 디스크에 저장되지 않아 언로드를 취소했습니다. 설정 폴더에 쓸 수 있는지와 디스크 여유 공간을 확인한 뒤 다시 시도하세요.") },
                { "common.timing_meter", L("误差条", "Timing Meter", "타이밍 미터") },
                { "display.parts_timing_meter_beyond_vanilla_valid_range", L("外侧规则有颜色就跟规则走，没有就用上面的颜色。", "If an outer rule provides a color, the edge caps use it. Otherwise they use the color above.", "바깥쪽 규칙에 색상이 있으면 양끝 확장 부분도 그 색상을 사용합니다. 없으면 위의 색상을 사용합니다.") },
                { "display.show_meter_edge_caps", L("显示两端延伸条（直线 8 px）", "Show Edge Extensions (8 px straight)", "양끝 확장 표시 (직선 8 px)") },
                { "display.meter_edge_caps_color", L("没规则颜色时", "Fallback Edge Color", "규칙 색상이 없을 때") },
                { "display.meter_edge_caps_invalid_color", L("未知的颜色。用 #RRGGBB 或 #RRGGBBAA。", "Unknown color. Use #RRGGBB or #RRGGBBAA. Your input is still here.", "알 수 없는 색상입니다. #RRGGBB 또는 #RRGGBBAA를 사용하세요. 입력값은 그대로 남아 있습니다.") },
                { "advanced.timing_meter_center_marker", L("误差条中心标记", "Timing Meter Center Marker", "타이밍 미터 중앙 표시") },
                { "rules.enter_rule_number_1", L("填 1 到 ", "Enter a rule number from 1 to ", "1에서 ") },
                { "restriction.enter_rule_numbers_such_1_15_31", L("填规则编号，比如 1-15,31-45。", "Enter rule numbers, such as 1-15,31-45.", "규칙 번호를 입력하세요. 예: 1-15,31-45.") },
                { "rules.negative_early_positive_late", L("负数是提前，正数是延后。", "Negative is early, positive is late.", "음수는 빠름, 양수는 늦음입니다.") },
                { "rules.negative_early_positive_late_color_transitions_range", L("负数是提前，正数是延后。颜色会从范围下限过渡到上限。", "Negative is early, positive is late. The color transitions from the range minimum to maximum.", "음수는 빠름, 양수는 늦음입니다. 색상은 범위 최솟값에서 최댓값으로 전환됩니다.") },
                { "quick.vanilla_like", L("贴近原版", "Vanilla-like", "원본에 가깝게") },
                { "ui.out_range_nearest_limit_being_used", L("超出范围，已经按边界值使用。", "Out of range. The nearest limit is being used.", "범위를 벗어났습니다. 가장 가까운 경계값을 사용합니다.") },
                { "statistics.distance_top", L("距顶部", "Distance from Top", "위쪽에서 거리") },
                { "rules.jump", L("跳到", "Jump to", "이동") },
                { "rules.go", L("跳转", "Go", "이동") },
                { "restriction.enter_rule_numbers_allowed_through_such_1", L("填允许通过的规则编号，比如 1-15,31-45,61。保存后会自动换成稳定 ID。", "Enter rule numbers that are allowed through, such as 1-15,31-45,61. They are converted to stable IDs when saved.", "통과를 허용할 규칙 번호를 입력하세요. 예: 1-15,31-45,61. 저장하면 안정 ID로 자동 변환됩니다.") },
                { "common.not_initialized_yet", L("还没初始化", "Not initialized yet", "아직 초기화되지 않음") },
                { "common.unknown_key_name", L("这个按键名看不懂：", "Unknown key name: ", "알 수 없는 키 이름: ") },
                { "ui.invalid_number_keeping_previous_value", L("这个数字看不懂，保持原值。", "Invalid number. Keeping the previous value.", "숫자를 읽을 수 없습니다. 이전 값을 유지합니다.") },
                { "restriction.invalid_range_use_ascii_digits_decimal_point", L("这个范围看不懂。用半角数字和小数点。", "Invalid range. Use ASCII digits and a decimal point.", "범위를 읽을 수 없습니다. 반각 숫자와 소수점을 사용하세요.") },
                { "restriction.invalid_rule_number", L("这个规则编号不对：", "Invalid rule number: ", "잘못된 규칙 번호: ") },
                { "restriction.invalid_rule_range", L("这个规则范围不对：", "Invalid rule range: ", "잘못된 규칙 범위: ") },
                { "rules.empty_profile_help", L("这个配置没有规则。回“开始”选个预设，或者去“对照 / 高级”导入 JSON（比如别人的预设）。想自己造就先随便选个预设再改。", "This profile has no rules. Go back to Start and choose a preset, or import JSON from Comparison / Advanced.", "이 프로필에는 규칙이 없습니다. 시작 페이지에서 프리셋을 선택하거나 비교 / 고급에서 JSON을 가져오세요.") },
                { "rules.invalid_color", L("未知的颜色。用 #RRGGBB 或 #RRGGBBAA。", "Invalid color. Use #RRGGBB or #RRGGBBAA.", "색상을 읽을 수 없습니다. #RRGGBB 또는 #RRGGBBAA를 사용하세요.") },
                { "rules.invalid_advanced_color_expression_check_syntax_comparison", L("这个高级颜色表达式看不懂。去“对照 / 高级”看语法。", "Invalid advanced color expression. Check the syntax on Comparison / Advanced and try again.", "고급 색상 표현식을 읽을 수 없습니다. 비교 / 고급 페이지에서 문법을 확인한 뒤 다시 시도하세요.") },
                { "rules.rule", L("这条规则", "This Rule", "이 규칙") },
                { "rules.rule_related_references_were_deleted_pre_delete", L("这条规则和相关引用已删除。删除前的配置留在恢复点里。", "The rule and related references were deleted. The pre-delete profile is saved in a recovery point.", "규칙과 관련 참조를 삭제했습니다. 삭제 전 프로필은 복구 지점에 저장되어 있습니다.") },
                { "rules.rule_saved", L("这条规则已保存。", "Rule saved.", "규칙을 저장했습니다.") },
                { "rules.rule_has_changes", L("这条规则已更改", "This Rule Has Changes", "이 규칙에 변경 사항 있음") },
                { "rules.rule_used_by_counter_judgement_restriction_click", L("这条规则正被计数器或判定限制使用。8 秒内再点一次“删除这条规则”将全部删除。动手前会留一个恢复点。", "This rule is used by a counter or judgement restriction. Click Delete This Rule again within 8 seconds to remove those references too. A recovery point will be created first.", "이 규칙은 카운터 또는 판정 제한에서 사용 중입니다. 8초 안에 \"이 규칙 삭제\"를 다시 누르면 해당 참조도 함께 제거됩니다. 먼저 복구 지점을 만듭니다.") },
                { "restriction.restrictions_only_narrow_vanilla_success_range_they", L("这里只能收窄原版成功范围，不能把原版失败改成成功。", "Restrictions can only narrow the vanilla success range. They cannot turn a vanilla failure into a success.", "제한은 원본 성공 범위를 줄일 수만 있습니다. 원본 실패를 성공으로 바꿀 수는 없습니다.") },
                { "quick.continuous_spectrum", L("连续光谱", "Continuous Spectrum", "연속 스펙트럼") },
                { "restriction.selected_rule_has_no_usable_stable_id", L("选中的规则没有可用稳定 ID。请重新载入配置再试。", "A selected rule has no usable stable ID. Reload the profile and try again.", "선택한 규칙에 사용할 수 있는 안정 ID가 없습니다. 프로필을 다시 불러온 뒤 시도하세요.") },
                { "rules.selected_rules_enabled", L("选中的规则都已启用。", "Selected rules enabled.", "선택한 규칙을 모두 켰습니다.") },
                { "rules.selected_rules_disabled", L("选中的规则都已禁用。", "Selected rules disabled.", "선택한 규칙을 모두 껐습니다.") },
                { "common.opacity", L("透明度", "Opacity", "불투명도") },
                { "advanced.profile_json_copied", L("配置 JSON 已复制。", "Profile JSON copied.", "프로필 JSON을 복사했습니다.") },
                { "profile.profile_json_imported", L("配置 JSON 已导入", "Profile JSON imported", "프로필 JSON을 가져왔습니다") },
                { "advanced.profile_json_imported", L("配置 JSON 已导入。", "Profile JSON imported.", "프로필 JSON을 가져왔습니다.") },
                { "profile.profile_saved", L("配置已保存", "Profile saved", "프로필을 저장했습니다") },
                { "profile.profile_reloaded", L("配置已重新载入", "Profile reloaded", "프로필을 다시 불러왔습니다") },
                { "advanced.profile_files_json", L("配置文件和 JSON", "Profile Files and JSON", "프로필 파일 및 JSON") },
                { "profile.profile_file_has_problem_using_built_121", L("配置文件存在问题。尝试切换到内置 121 中文，你的源文件没有改变（说的什么话…）", "The profile file has a problem. Using the built-in 121 Chinese profile temporarily. The original file was not changed.", "프로필 파일에 문제가 있습니다. 임시로 내장 121 중국어 프로필을 사용합니다. 원본 파일은 변경하지 않았습니다") },
                { "profile.profile_file_larger_than_4_mib_cannot", L("配置文件超过 4 MiB，太大，载不进来。", "The profile file is larger than 4 MiB and cannot be loaded.", "프로필 파일이 4 MiB를 넘어 불러올 수 없습니다.") },
                { "advanced.reload_disk", L("重新从磁盘读取", "Reload from Disk", "디스크에서 다시 읽기") },
                { "advanced.reload_failed", L("重新读取失败", "Reload failed", "다시 읽기 실패") },
                { "profile.reload_failed_using_built_121_chinese_profile", L("重新载入失败。现在先用内置 121 中文。", "Reload failed. Using the built-in 121 Chinese profile temporarily.", "다시 불러오기에 실패했습니다. 임시로 내장 121 중국어 프로필을 사용합니다") },
                { "rules.banker_s_rounding", L("银行家舍入(四舍六入五成双)", "Banker's Rounding", "은행가 반올림") },
                { "advanced.key_bindings_have_unsaved_changes", L("键位已更改，还没保存。", "Key bindings have unsaved changes.", "키 설정에 저장되지 않은 변경 사항이 있습니다.") },
                { "advanced.length", L("长度", "Length", "길이") },
                { "statistics.shadow_x", L("阴影 X", "Shadow X", "그림자 X") },
                { "statistics.shadow_y", L("阴影 Y", "Shadow Y", "그림자 Y") },
                { "statistics.shadow_opacity", L("阴影透明度", "Shadow Opacity", "그림자 불투명도") },
                { "ui.restrictions", L("限制", "Restrictions", "제한") },
                { "restriction.restriction_mode_changed", L("限制方式已切换。", "Restriction mode changed.", "제한 방식을 바꿨습니다.") },
                { "rules.hide_text", L("隐藏文字", "Hide Text", "텍스트 숨기기") },
                { "restriction.hide_stable_ids", L("隐藏稳定 ID", "Hide Stable IDs", "안정 ID 숨기기") },
                { "advanced.preview_copied", L("预览已复制。", "Preview copied.", "미리보기를 복사했습니다.") },
                { "quick.preset_replace_help", L("预设会直接换掉整套规则。替换前将保存一个恢复点。后面改东西会自己保存。", "A preset replaces the full rule set and creates a recovery point first. Rule, restriction, and template changes are saved immediately. Appearance settings are saved automatically.", "프리셋은 전체 규칙 세트를 교체하며 먼저 복구 지점을 만듭니다. 규칙, 제한, 템플릿 변경은 바로 저장되고 외형 설정은 자동 저장됩니다.") },
                { "quick.could_not_switch_preset", L("预设没换上：", "Could not switch preset: ", "프리셋을 바꾸지 못했습니다: ") },
                { "rules.color", L("颜色", "Color", "색상") },
                { "advanced.color_types_solid_single_color_gradient_gradient", L("颜色类型：Solid 单色，Gradient 渐变，Spectrum 固定光谱，Rainbow 流动彩虹。存档和 API 里才会看到这些英文。", "Color types: Solid = single color, Gradient = gradient, Spectrum = fixed spectrum, Rainbow = animated rainbow. These English tokens only appear in saved data and the API.", "색상 유형: Solid = 단색, Gradient = 그라데이션, Spectrum = 고정 스펙트럼, Rainbow = 움직이는 무지개. 이 영문 토큰은 저장 데이터와 API에만 나타납니다.") },
                { "rules.color_range", L("颜色范围", "Color Range", "색상 범위") },
                { "rules.there_problem_color_settings_check_range_numbers", L("颜色设置有问题。请检查范围、数字和颜色格式。输入还在。", "There is a problem with the color settings. Check the range, numbers, and color format. Your input is still here.", "색상 설정에 문제가 있습니다. 범위, 숫자, 색상 형식을 확인하세요. 입력 내용은 그대로 유지됩니다.") },
                { "rules.color_2", L("颜色（", "Color (", "색상 (") },
                { "display.extra_delay", L("额外延迟", "Extra Delay", "추가 지연") },
                { "rules.advanced_expression", L("高级表达式", "Advanced Expression", "고급 표현식") },
                { "rules.advanced_expression_edits_underlying_color_syntax_directly", L("高级表达式会直接改底层颜色语法。语法在“对照 / 高级”页。", "Advanced Expression edits the underlying color syntax directly. Syntax help is on the Comparison / Advanced page.", "고급 표현식은 내부 색상 문법을 직접 편집합니다. 문법 설명은 비교 / 고급 페이지에 있습니다.") },
                { "common.advanced_settings", L("高级设置", "Advanced Settings", "고급 설정") },
                { "common.language_korean", L("한국어", "한국어", "한국어") },
                { "display.lowest_cost", L("，开销最低。", ", lowest cost.", " 비용이 가장 낮습니다.") },
                { "advanced.toggle_2", L("，持续切换=", ", toggle=", ", 토글=") },
                { "display.better_against_repeated_overwrites_higher_cost", L("，更能扛反复覆盖，但开销也更高。", ", better against repeated overwrites, with higher cost.", " 반복 덮어쓰기에 더 강하지만 비용도 더 큽니다.") },
                { "display.overwrites_happen_later", L("，用来处理更晚出现的覆盖。", ", for overwrites that happen later.", " 더 늦게 발생하는 덮어쓰기에 대응합니다.") },
                { "display.avoid_same_frame_overwrites", L("，用来避开同一帧的覆盖。", ", to avoid same-frame overwrites.", " 같은 프레임의 덮어쓰기를 피합니다.") },
                { "rules.rule_auto_saved", L("：这条规则已自动保存。", ": rule auto-saved.", ": 규칙이 자동 저장되었습니다.") },
                { "common.retrying", L("；将在 ", "; retrying in ", "; ") },
            };

        private static LocalizedText L(string chinese, string english, string korean)
        {
            return new LocalizedText(chinese, english, korean);
        }

        private static UiLanguage _language = UiLanguage.Chinese;

        internal static UiLanguage Language => _language;

        internal static void SetLanguage(UiLanguage language)
        {
            _language = language;
        }

        internal static string T(string keyOrText)
        {
            if (string.IsNullOrEmpty(keyOrText))
                return keyOrText ?? string.Empty;

            LocalizedText text;
            if (!Text.TryGetValue(keyOrText, out text))
                return keyOrText;

            switch (_language)
            {
                case UiLanguage.English: return text.English;
                case UiLanguage.Korean: return text.Korean;
                default: return text.Chinese;
            }
        }

        internal static string F(string keyOrText, params object[] args)
        {
            return string.Format(T(keyOrText), args);
        }

        internal static string Error(string message)
        {
            string value = message ?? string.Empty;
            if (_language == UiLanguage.Chinese || value.Length == 0)
                return value;

            string exact = TranslateCoreErrorExact(value);
            if (exact != null)
                return exact;

            string middle;
            if (TryExtract(value, "这个 schemaVersion 不支持：", "。目前只能导入 v1 或 v2 配置。", out middle))
                return Pick("Unsupported schemaVersion: " + middle + ". Only v1 or v2 profiles can be imported.", "지원하지 않는 schemaVersion: " + middle + ". v1 또는 v2 프로필만 가져올 수 있습니다.");
            if (TryExtract(value, "这个 schemaVersion 不支持：", "。当前格式是 v2。", out middle))
                return Pick("Unsupported schemaVersion: " + middle + ". The current format is v2.", "지원하지 않는 schemaVersion: " + middle + ". 현재 형식은 v2입니다.");
            if (TryExtract(value, "计数器 ID 重复了：", "。", out middle))
                return Pick("Duplicate counter ID: " + middle + ".", "중복된 카운터 ID: " + middle + ".");
            if (TryExtract(value, "计数器名称重复了：", "。", out middle))
                return Pick("Duplicate counter name: " + middle + ".", "중복된 카운터 이름: " + middle + ".");
            if (TryExtract(value, "限制引用了找不到的规则 ID：", "。", out middle))
                return Pick("Restriction references an unknown Rule ID: " + middle + ".", "제한이 존재하지 않는 Rule ID를 참조합니다: " + middle + ".");
            if (TryExtract(value, "这个规则单位不支持：", "。请用 angle 或 ms。", out middle))
                return Pick("Unsupported rule unit: " + middle + ". Use angle or ms.", "지원하지 않는 규칙 단위: " + middle + ". angle 또는 ms를 사용하세요.");
            if (TryExtract(value, "这个舍入模式不支持：", "。", out middle))
                return Pick("Unsupported rounding mode: " + middle + ".", "지원하지 않는 반올림 방식: " + middle + ".");
            if (TryExtract(value, "这个限制模式不支持：", "。请用 range 或 rules。", out middle))
                return Pick("Unsupported restriction mode: " + middle + ". Use range or rules.", "지원하지 않는 제한 방식: " + middle + ". range 또는 rules를 사용하세요.");
            if (TryExtract(value, "这个 restriction.ruleMatch 不支持：", "。请用 primary 或 matched。", out middle))
                return Pick("Unsupported restriction.ruleMatch: " + middle + ". Use primary or matched.", "지원하지 않는 restriction.ruleMatch: " + middle + ". primary 또는 matched를 사용하세요.");

            if (value.StartsWith("规则“", StringComparison.Ordinal) && value.EndsWith("”的颜色设置有问题。请用 #RRGGBB、#RRGGBBAA，或支持的颜色表达式。", StringComparison.Ordinal))
            {
                middle = value.Substring("规则“".Length, value.Length - "规则“".Length - "”的颜色设置有问题。请用 #RRGGBB、#RRGGBBAA，或支持的颜色表达式。".Length);
                return Pick("Rule \"" + middle + "\" has invalid color settings. Use #RRGGBB, #RRGGBBAA, or a supported color expression.",
                    "규칙 \"" + middle + "\"의 색상 설정이 잘못되었습니다. #RRGGBB, #RRGGBBAA 또는 지원되는 색상 표현식을 사용하세요.");
            }
            if (value.StartsWith("计数器“", StringComparison.Ordinal))
            {
                int marker = value.IndexOf("”引用了找不到的规则 ID：", StringComparison.Ordinal);
                if (marker > 3 && value.EndsWith("。", StringComparison.Ordinal))
                {
                    string name = value.Substring("计数器“".Length, marker - "计数器“".Length);
                    string id = value.Substring(marker + "”引用了找不到的规则 ID：".Length);
                    id = id.Substring(0, id.Length - 1);
                    return Pick("Counter \"" + name + "\" references an unknown Rule ID: " + id + ".",
                        "카운터 \"" + name + "\"가 존재하지 않는 Rule ID를 참조합니다: " + id + ".");
                }
            }
            if (value.StartsWith("结算模板里的 {", StringComparison.Ordinal) && value.EndsWith("} 数字格式看不懂。", StringComparison.Ordinal))
            {
                middle = value.Substring("结算模板里的 {".Length);
                middle = middle.Substring(0, middle.Length - "} 数字格式看不懂。".Length);
                return Pick("Invalid number format for {" + middle + "} in the results template.", "결과 템플릿의 {" + middle + "} 숫자 형식을 읽을 수 없습니다.");
            }

            return Pick("Validation error: " + value, "검증 오류: " + value);
        }

        private static string TranslateCoreErrorExact(string value)
        {
            if (value == "范围下限不能是 NaN。") return Pick("Range minimum cannot be NaN.", "범위 최솟값은 NaN일 수 없습니다.");
            if (value == "范围上限不能是 NaN。") return Pick("Range maximum cannot be NaN.", "범위 최댓값은 NaN일 수 없습니다.");
            if (value == "范围下限不能大于上限。") return Pick("Range minimum cannot be greater than maximum.", "범위 최솟값은 최댓값보다 클 수 없습니다.");
            if (value == "配置是空的。") return Pick("The profile is empty.", "프로필이 비어 있습니다.");
            if (value == "缺少 profileId。") return Pick("Missing profileId.", "profileId가 없습니다.");
            if (value == "缺少 name。") return Pick("Missing name.", "name이 없습니다.");
            if (value == "缺少 rules。") return Pick("Missing rules.", "rules가 없습니다.");
            if (value == "rules 里不能有 null。") return Pick("rules cannot contain null.", "rules에는 null을 넣을 수 없습니다.");
            if (value == "每条规则都要有稳定 ID（id）。") return Pick("Every rule must have a stable ID (id).", "모든 규칙에는 안정 ID(id)가 있어야 합니다.");
            if (value == "规则的 matchRoundingDigits 要在 0 到 15 之间。") return Pick("Rule matchRoundingDigits must be between 0 and 15.", "규칙의 matchRoundingDigits는 0에서 15 사이여야 합니다.");
            if (value == "counters 里不能有 null。") return Pick("counters cannot contain null.", "counters에는 null을 넣을 수 없습니다.");
            if (value == "每个计数器都要有稳定 ID（id）。") return Pick("Every counter must have a stable ID (id).", "모든 카운터에는 안정 ID(id)가 있어야 합니다.");
            if (value == "每个计数器都要有名称（name）。") return Pick("Every counter must have a name.", "모든 카운터에는 이름(name)이 있어야 합니다.");
            if (value == "限制的 matchRoundingDigits 要在 0 到 15 之间。") return Pick("Restriction matchRoundingDigits must be between 0 and 15.", "제한의 matchRoundingDigits는 0에서 15 사이여야 합니다.");
            if (value == "启用按规则限制时，restriction.ruleIds 至少要有一个现有规则 ID。") return Pick("When rule-based restrictions are enabled, restriction.ruleIds must contain at least one existing Rule ID.", "규칙 기반 제한을 켤 때 restriction.ruleIds에는 기존 Rule ID가 하나 이상 있어야 합니다.");
            if (value == "旧版配置是空的。") return Pick("The legacy profile is empty.", "이전 형식 프로필이 비어 있습니다.");
            if (value == "剪贴板里的配置 JSON 是空的。请先复制完整 JSON。") return Pick("The profile JSON in the clipboard is empty. Copy the complete JSON first.", "클립보드의 프로필 JSON이 비어 있습니다. 먼저 전체 JSON을 복사하세요.");
            if (value == "配置 JSON 超过 4 MiB，太大了，没法导入。") return Pick("Profile JSON is larger than 4 MiB and cannot be imported.", "프로필 JSON이 4 MiB를 넘어 가져올 수 없습니다.");
            if (value == "配置 JSON 看不懂。请检查语法和字段类型。") return Pick("Could not parse profile JSON. Check the syntax and field types.", "프로필 JSON을 읽을 수 없습니다. 문법과 필드 형식을 확인하세요.");
            return null;
        }

        private static bool TryExtract(string value, string prefix, string suffix, out string middle)
        {
            middle = string.Empty;
            if (!value.StartsWith(prefix, StringComparison.Ordinal) || !value.EndsWith(suffix, StringComparison.Ordinal) ||
                value.Length < prefix.Length + suffix.Length)
            {
                return false;
            }
            middle = value.Substring(prefix.Length, value.Length - prefix.Length - suffix.Length);
            return true;
        }

        private static string Pick(string english, string korean)
        {
            return _language == UiLanguage.Korean ? korean : english;
        }

        internal static string ProfileDisplayName(string profileId, string storedName)
        {
            if (string.Equals(profileId, "builtin-121-zh-v3", StringComparison.Ordinal))
                return T("quick.n_121_chinese");
            if (string.Equals(profileId, "builtin-original-approx-v1", StringComparison.Ordinal))
                return T("quick.vanilla_like");
            if (string.Equals(profileId, "builtin-continuous-spectrum-v1", StringComparison.Ordinal))
                return T("quick.continuous_spectrum");
            if (string.Equals(profileId, "builtin-rainbow-v1", StringComparison.Ordinal))
                return T("common.animated_rainbow");
            return storedName ?? string.Empty;
        }

        internal static string[] Labels(string[] keysOrText)
        {
            if (keysOrText == null)
                return new string[0];
            string[] translated = new string[keysOrText.Length];
            for (int i = 0; i < keysOrText.Length; i++)
                translated[i] = T(keysOrText[i]);
            return translated;
        }

        internal static string TranslationWarning => T("common.warning_english_korean_translations_ai_generated_may");

        internal static bool IsAiTranslated => _language == UiLanguage.English || _language == UiLanguage.Korean;
    }
}
