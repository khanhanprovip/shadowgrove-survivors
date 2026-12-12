# Shadowgrove Survivors — bàn giao 13/12/2026

Unity 6000.3.21f1; chạy Windows x64 từ Initialization. Build bàn giao: `F:\Do_An_KT\Build\ShadowgroveSurvivors_Campaign_Dash_2026-12-13/Windows-x64/ShadowgroveSurvivors.exe`.
Assembly-CSharp SHA-256: `0767dcf5d673653e4743e8c1db19c06adf314b8be348c9613989728a187c4913`. Đã đối chiếu toàn bộ 193 file runtime trong `runtime-sha256.json` với bản gốc được build.
Profile QA tách riêng; không đóng gói save/profile QA. Các lượt thử mute riêng game.

## Thay đổi

- Thêm lướt Space cho Rowan/Lyra/Kael; Kael lướt lùi và bắn trả. 100 năng lượng, tốn 35, hồi 15/giây sau 1 giây, miễn sát thương 0,2 giây đầu; giữ va chạm địa hình và lưu cả lướt/đạn/cầu bóng đêm.
- Tám màn thường chuyển thành 15 phút sống sót không tính pha boss; cùng một boss ở phút 5/10/15, hạ boss thứ ba mới mở màn sau. Boss 600 HP/30 công, tăng 30% mỗi lượt. Endless mở Boss Rush sau 20 phút không tính pha boss. Giữ nâng cấp/vàng đã mua; chuyển checkpoint Survival/KillTarget cũ sang luật mới.
- Ba boss gọi đệ riêng mỗi 15 giây, không giới hạn ba đệ; vẫn chịu trần chung 40 địch. Đệ nhận 10% HP tối đa và 20% công của boss lúc gọi, không cho EXP/vàng, biến mất khi boss chết.
- Thêm minimap toàn bộ mặt bằng cho màn hữu hạn; M/nút để phóng lớn. Endless dùng bản đồ cục bộ theo người chơi vì không có biên hữu hạn. Bỏ lưới ô dày và tách vùng bản đồ khỏi tiêu đề.
- Thêm chỉ số thực tế trong pause, cài đặt trong trận, bốn dropdown cho tùy chọn rời rạc, thanh âm lượng kéo được và định dạng scrollbar thống nhất. Icon tấn công/bị động đi theo thứ tự nhận, đầy hàng trên rồi xuống hàng dưới, giữ thứ tự qua save/load.
- Chỉnh khung tên/máu/năng lượng; vàng/kill nằm dưới khung. Thanh năng lượng có sprite fill thật, ẩn khi pause/chọn nâng cấp; tay kéo âm lượng không tràn hàng. Thu gọn wordmark, giữ dấu VI/EN.
- Vùng chiêu boss mờ trước sát thương ít nhất 0,8 giây, theo disc/capsule/ring/đường đạn/cung quỹ đạo. Giảm alpha và nhịp chớp VFX, dọn ngay khi boss chết.

## Lỗi đã sửa và nguyên nhân

1. Cài đặt trong trận bị phủ kín: nút Close ở cùng object với wrapper bị đặt anchor 0–1 lần thứ hai. Phân biệt nút gốc và nút con.
2. Đệ còn sau khi tải save rồi hạ boss: owner là Unity reference public nên bộ serializer coi là tham chiếu prefab và bỏ qua. Đổi thành liên kết runtime private, kiểm tra đúng owner sau tải.
3. VFX bị cắt thành mảnh: các sub-sprite là lá/tia của hình minh họa, không phải strip animation. Boss dùng toàn bộ texture gốc, chuyển động bằng transform/opacity; cache được giải phóng đúng vòng đời.
4. Vùng chiêu mất thông số khi save: bộ lọc LineRenderer bỏ luôn root chức năng. Luôn giữ root, chỉ loại các con trang trí. Đã lưu/tải lại hình dạng, vị trí/hướng, tuổi chiêu, windup, owner/target và cờ đã trúng đòn.
5. Save cũ thiếu hình dạng chiêu: theo lựa chọn của người dùng, bỏ riêng đòn thiếu dữ liệu thay vì tạo disc mặc định gây sát thương sai; giữ trạng thái khác và hiện thông báo trong pause.
6. Minimap che tiêu đề, lưới rối: AspectRatioFitter trước đây fit vào cả khung. Thêm viewport riêng và vẽ mặt bằng liền.
7. Thanh năng lượng và tay kéo tràn viền: điều chỉnh vùng chứa, khoảng cách; tay kéo không cộng thêm chiều cao vào anchor stretch do Slider điều khiển.
8. Ký tự ô vuông trên UI: bỏ glyph chưa có trong font ở legend/chevron.

Các lỗi thuộc bộ thử cũng được sửa: HP fixture quá lớn gây tràn phép nhân int; input gửi trước khi graphic có raycast depth; gọi Pause khi timeScale đã bằng 0. Giữ điều kiện sản phẩm, sửa thứ tự/giá trị fixture và chạy lại. Fixture thời gian có HP 10000, tạm ngăn auto attack bằng cooldown 100000; các con số này chỉ xuất hiện trong QA, không phải balance giao cho người chơi.

## Kiểm chứng

| Nhóm | Build/log | Trạng thái | PASS assertions |
|---|---|---|---:|
| boss-readability | B_final | PASS | 317 |
| expansion-ui | B_final | PASS | 144 |
| expansion-settings-read | B_final | PASS | 5 |
| expansion-campaign | A_runtime_regression | PASS | 157 |
| expansion-progress-read | A_runtime_regression | PASS | 3 |
| expansion-endless | A_runtime_regression | PASS | 21 |
| expansion-dash | A_runtime_regression | PASS | 297 |
| expansion-migration | A_runtime_regression | PASS | 30 |
| backgrounds | A_runtime_regression | PASS | 202 |
| hit-feedback | A_runtime_regression | PASS | 35 |
| boss-rush | A_runtime_regression | PASS | 198 |
| level-heal | A_runtime_regression | PASS | 280 |

Nhóm UI/cài đặt còn PASS trên chính exe đóng gói tại 1280×800 và 1920×1080 (C/D); cả ba kích thước được xác nhận bằng Screen.width/height và kích thước PNG thực, không chỉ tham số khởi động. Bộ Python harness: 11/11 tests PASS.

A là `20261213-005911-verify-38604`: 11 nhóm PASS, riêng boss-readability FAIL do thứ tự Pause của fixture. B là build cuối `20261213-063457-verify-25984`: đã chạy lại boss-readability (317 assertions), UI và đọc cài đặt sau restart. So sánh source-sha256 A/B chỉ khác DatnExpansionRegression.cs và hai file hướng dẫn; toàn bộ mã sản phẩm/tài nguyên giống nhau. Không coi FAIL fixture ở A là PASS; kết quả thay thế nằm ở B.

Ca boss-readability lưu/tải qua menu ở cả windup lẫn active, so sánh từng trường geometry/time/hit, kiểm tra owner thật, kiểm tra snapshot cũ thiếu dữ liệu và đối chiếu toàn bộ phần thế giới còn lại. UI dùng raycast và pointer/drag events trên control thật. Có ảnh native và đã xem trực tiếp. Các lượt chấp nhận không có runtime exception/error hoặc timeout; log Unity có cảnh báo kết nối dịch vụ cloud không dùng cho gameplay, và thông báo bỏ hazard cũ được mong đợi trong fixture.

Các lượt thử trước đó vẫn được giữ trong artifacts để truy vết; lượt `20261213-004941-verify-32376` đã dừng giữa backgrounds khi phát hiện lỗi root hazard và được đánh dấu SUPERSEDED. Các ca 90/120 giây/KillTarget và thao tác mũi tên cài đặt cũ không phải tiêu chí của luật/giao diện mới; không khẳng định toàn bộ legacy suite hiện PASS.

## Phạm vi chưa xác minh

- Chưa chơi tay đủ 15–20 phút ở cả tám màn. Ca clock chạy thời gian mô phỏng tăng tốc và cô lập sống sót/auto attack; không dùng làm đo hiệu năng hoặc đánh giá độ khó.
- Kiểm sâu summon trực tiếp ở Cổ Vương Gai; prefab/context của ba loại đã author, chưa thử kéo dài từng loại đệ còn lại hoặc stress 40 đệ trên mọi cấu hình máy.
- Đã kiểm đủ 25 mapping hình VFX và năm dạng geometry; chưa quan sát thủ công toàn bộ chuỗi 25 chiêu bằng AI tự nhiên trong lượt này.
- Chưa đánh giá âm thanh bằng tai (đang mute theo yêu cầu) hoặc benchmark trên máy khác.
- Save Endless cũ không có clock loại trừ boss: giữ match clock, bắt đầu theo dõi điều kiện mở Boss Rush từ lúc tiếp tục. Dữ liệu vùng chiêu không từng được ghi trong save cũ không thể khôi phục; đã xử lý theo lựa chọn được duyệt.

## File thay đổi

```text
AGENTS.md
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BaseEnemy.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossBrain.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossCastingVfx.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossHazard.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossMinion.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossMinion.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossSkillVfx.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossSummoner.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossSummoner.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashBurstVfx.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashBurstVfx.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashCounterArrow.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashCounterArrow.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashShadowOrb.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/DashShadowOrb.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Player/Hit/PlayerHit.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/Movement/PlayerMovement.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/StarterWeaponProfile.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/SurvivorDash.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/SurvivorDash.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Game/Player/SurvivorDashQa.cs
Assets/RGame/RoguelikeKit/Scripts/Game/Player/SurvivorDashQa.cs.meta
Assets/RGame/RoguelikeKit/Scripts/Input/InputReader.cs
Assets/RGame/RoguelikeKit/Scripts/System/Save/RunCampaignMigration.cs
Assets/RGame/RoguelikeKit/Scripts/System/Save/RunCampaignMigration.cs.meta
Assets/RGame/RoguelikeKit/Scripts/System/Save/RunCheckpointData.cs
Assets/RGame/RoguelikeKit/Scripts/System/Save/RunCheckpointSession.cs
Assets/RGame/RoguelikeKit/Scripts/System/Save/RunCheckpointWorld.cs
Assets/RGame/RoguelikeKit/Scripts/System/Stage/EndlessBossDirector.cs
Assets/RGame/RoguelikeKit/Scripts/System/Stage/StageManager.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Game/DashEnergyHud.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Game/DashEnergyHud.cs.meta
Assets/RGame/RoguelikeKit/Scripts/UI/Game/SkillIconPanel.cs
Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/LevelSelect/LevelItem.cs
Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/LevelSelect/LevelSelectPanel.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Setting/InGameSettingsOverlay.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Setting/InGameSettingsOverlay.cs.meta
Assets/RGame/RoguelikeKit/Scripts/UI/Setting/SettingItem.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Setting/SettingPanel.cs
Assets/Resources/SGBossMinions.meta
Assets/Resources/SGBossMinions/BossMinion_1.prefab
Assets/Resources/SGBossMinions/BossMinion_1.prefab.meta
Assets/Resources/SGBossMinions/BossMinion_3.prefab
Assets/Resources/SGBossMinions/BossMinion_3.prefab.meta
Assets/Resources/SGBossMinions/BossMinion_4.prefab
Assets/Resources/SGBossMinions/BossMinion_4.prefab.meta
Assets/Resources/SGBosses/Prefabs/AbyssOracle.prefab
Assets/Resources/SGBosses/Prefabs/CrimsonHarvester.prefab
Assets/Resources/SGBosses/Prefabs/EclipseWraith.prefab
Assets/Resources/SGBosses/Prefabs/FrostMourner.prefab
Assets/Resources/SGBosses/Prefabs/ThornRegent.prefab
Assets/Resources/SGStageModes/LV10_EclipseThrone.asset
Assets/Resources/SGStageModes/LV2_MoonlitRuins.asset
Assets/Resources/SGStageModes/LV3_SunkenMarsh.asset
Assets/Resources/SGStageModes/LV4_AshenQuarry.asset
Assets/Resources/SGStageModes/LV5_FrostHollow.asset
Assets/Resources/SGStageModes/LV6_CursedVillage.asset
Assets/Resources/SGStageModes/LV7_ClockworkCitadel.asset
Assets/Resources/SGStageModes/LV8_CrimsonCathedral.asset
Assets/Resources/SGStageModes/LV9_EndlessAbyss.asset
Assets/Resources/SGStageModes/TrialLevel.asset
Assets/Scripts/Localization/LanguageManager.cs
Assets/Scripts/Modes/CampaignRules.cs
Assets/Scripts/Modes/CampaignRules.cs.meta
Assets/Scripts/Modes/GameModeSO.cs
Assets/Scripts/Modes/GameModes.cs
Assets/Scripts/Trial/DatnExpansionRegression.cs
Assets/Scripts/Trial/DatnExpansionRegression.cs.meta
Assets/Scripts/Trial/DatnRegression.cs
Assets/Scripts/Trial/TrialController.cs
Assets/Scripts/UI/ForestUI.cs
Assets/Scripts/UI/GameplayHudAddons.cs
Assets/Scripts/UI/GameplayHudAddons.cs.meta
Assets/Scripts/UI/RunSaveUi.cs
Assets/Scripts/World/CampaignProgress.cs
Assets/Scripts/World/CampaignProgress.cs.meta
Tools/Art/CampaignAuthoring.cs
Tools/Art/StageDesignAuthoring.cs
Tools/UnityHarness/QA_EXPANSION_2026-12-13.md
Tools/UnityHarness/README.md
Tools/UnityHarness/harness.py
```

Build/cache/log/save không đưa vào Git. `origin/main`: https://github.com/khanhanprovip/shadowgrove-survivors. Commit bàn giao được ghi riêng trong delivery-manifest.json sau khi commit/push.
