# Hitbox và màn thường 5 phút — 24/12/2026

## Thay đổi

- Căn 40 prefab bằng Unity API: vùng nhận đòn theo pixel thân, vùng va chạm rắn theo chân; không lấy toàn bộ canvas trong suốt, cánh, áo choàng hoặc khói làm hitbox.
- Sửa ngắm đạn vào thân và đo tầm trúng boss bằng điểm gần nhất trên collider. Lỗi được tái hiện: đạn chạm thân nhưng bị bỏ sát thương vì phép đo cũ vẫn dùng gốc tọa độ ở chân boss.
- Lượt boss mới đưa người chơi tới vùng trung tâm (-5,-2), boss tới (0,-4), có tìm vị trí đi được theo StageLayout. Dừng chuyển động lướt đang diễn ra nhưng giữ HP/năng lượng/kỹ năng. Tải trận cũ không dịch chuyển lại encounter đang lưu.
- Tám màn thường: 300 giây sinh tồn không tính lúc đánh boss, sau đó một boss cuối; hạ boss mới thắng/mở màn tiếp theo. Endless và Boss Rush giữ luật cũ. Boss màn thường giữ 600 HP/30 công.
- Save 15 phút chuyển sang luật mới trong bộ nhớ, chặn thời gian sinh tồn ở 300 giây. Giữ thế giới, HP, vàng, kỹ năng, boss/phần thưởng đang tồn tại. Save actor cũ dùng geometry collider mới; vẫn khôi phục trạng thái enabled. Tiến độ thời gian Endless revision-one được giữ nguyên.

## File chính

- `Tools/Art/ActorHitboxAuthoring.cs`: công cụ đo pixel và authoring prefab; `Tools/Art/CampaignAuthoring.cs`: cấu hình màn, sửa lời gọi cũ tới Owner chỉ đọc.
- 40 prefab nhân vật/quái/đệ/boss và 8 asset SGStageModes.
- `BaseEnemy.cs`, `EnemySystem.cs`, `StarterWeaponProfile.cs`, `ToNearestSkillCast.cs`, `ToNearestSkill.cs`: mục tiêu/ngắm đạn/va chạm.
- `EndlessBossDirector.cs`, `CampaignRules.cs`: vị trí bắt đầu boss và luật thắng.
- `RunCampaignMigration.cs`, `RunCheckpointData.cs`, `RunCheckpointWorld.cs`: tương thích save.
- Các ca DatnActorHitboxRegression, DatnExpansionRegression, DatnResultNavigationRegression; đăng ký suite trong DatnRegression/harness.py; cập nhật AGENTS và README.

## Kết quả chính thức

Unity **6000.3.21f1**, build Windows x64 từ Initialization. Build thành công, **0 lỗi/0 cảnh báo**. Chạy trên profile QA riêng, 1280×720.

| Suite | Kết quả | PASS assertions |
|---|---|---:|
| five-minute-migration | PASS | 14 |
| actor-hitboxes | PASS | 379 |
| expansion-campaign | PASS | 139 |
| expansion-progress-read | PASS | 3 |
| expansion-migration | PASS | 30 |
| combat-pickups | PASS | 94 |
| run-save-write | PASS | 21 |
| run-save-read | PASS | 120 |
| result-navigation | PASS | 234 |
| **Tổng** | **9/9 PASS** | **1034** |

Các tiến trình thoát 0, không timeout, runtime error collector = 0, không exception trong các log được harness kiểm tra. 11 unit test của harness PASS.

Kiểm tra thêm từ EXE trong chính thư mục bàn giao: `exp-hud` PASS 99 assertions, thoát 0/không timeout/runtime errors. Log cục bộ `Tools/UnityHarness/artifacts/20261224-144909-test-43996/`. Tổng native của hai lượt chính thức: **1133 assertions PASS**.

`actor-hitboxes` lấy mẫu Idle/Run/Attack của ba nhân vật khi quay hai hướng, kiểm tra alpha pixel thật tại tâm hitbox, overlap trong/ngoài, đủ năm boss, vị trí xuất hiện và đạn thực sự làm giảm HP. Đã xem trực tiếp PNG của Lyra và boss với khung hitbox QA. Khung xanh chỉ có trong ca test, không xuất hiện khi chơi thường.

Campaign sử dụng đồng hồ mô phỏng tăng tốc, đòn kết liễu qua EnemyHit thật và lựa chọn phần thưởng thật; không coi đây là một lượt chơi tay hoàn chỉnh hay xác nhận cân bằng cuối cùng. Result-navigation dùng chuột QA/Input System và raycast thực.

Log/ảnh gốc cục bộ: `Tools/UnityHarness/artifacts/20261224-093715-verify-7544/`. Assembly-CSharp SHA-256: `ba191eda78c986f896f9375c13025894b74f7aca2b9213e7a7e677fd4099a28d`. EXE Unity chung không đủ để nhận diện phiên bản; dùng assembly/bundle cùng manifest.

## Các lượt FAIL trước khi sửa

- `20261224-092334-verify-32828`: fixture chưa giải quyết hết phần thưởng boss, làm timeScale còn 0 trước lượt tiếp. Sửa thao tác test, không sửa luật game để lấy PASS.
- `20261224-092642-verify-30668`: phát hiện đạn chạm thân boss nhưng phép đo tầm tới root từ chối sát thương. Sửa ToNearestSkill; lượt chạy mới đã bắn trúng đủ năm boss.
- `20261224-092944-verify-18476`: fixture save cũ có thời gian sinh tồn lớn hơn tổng thời gian trận, bị Validate từ chối đúng. Sửa fixture thành tổng 700 giây/sinh tồn 650 giây, giữ nguyên Validate; ca mới PASS.

## Bàn giao và giới hạn

Thư mục mới: `F:/Do_An_KT/Build/ShadowgroveSurvivors_Hitboxes_5Min_2026-12-24/`; ZIP cùng tên nằm cạnh thư mục. Đóng gói có SHA-256, CRC; giữ log/ảnh QA riêng, không đóng gói profile/save, cache hoặc sidecar Burst DoNotShip. Bản trước vẫn được giữ để đối chiếu.

Chưa kiểm thử trên máy khác, mọi độ phân giải hay một lượt chơi tay dài để đánh giá toàn bộ cân bằng. Log thô còn thông báo Curl 35 và ComputeBuffer được GC thu hồi khi thoát như các lượt trước; không khẳng định đã xử lý mọi cảnh báo/hiệu năng của dự án.
