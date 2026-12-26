# Creature expansion — 25/12/2026

## Phạm vi

Chín quái mới: tám loại riêng theo màn thường và Kẻ Nuốt Sao trong Endless. Ba đệ mới theo chủ: Vệ Rễ Cổ, Tiểu Đao Phủ, Ấu Nhãn Vực Thẳm. Có 12 sheet gốc, 144 pose, 60 clip, controller, stats, hurtbox/footprint và hành vi thật. Nguồn ảnh và quy trình Unity API: `Tools/Art/Sources/EnemyExpansion/README.md`, `Tools/Art/EnemyExpansionAuthoring.cs`.

Giữ HP cơ bản 30/90 và công thức tăng theo thời gian/màn. Quái mới thay một phần ngân sách spawn sau 15 giây, không thêm luồng spawn. Giữ trần 40, luật màn 5 phút, Boss Rush không có wave thường. Đệ giữ nhịp 15 giây, 10% HP/20% công boss, không rơi EXP/vàng, mất khi boss chết.

## Lỗi tìm được và sửa

1. **Quái mới chết nhưng không giải phóng slot.** Controller mới tắt component di chuyển cũ; `BaseEnemy.HandleDeathEnd` kiểm tra `isActiveAndEnabled` nên bỏ callback khi dissolve kết thúc. Giữ component identity để tương thích save; chỉ cho phép callback hoàn tất với actor còn active, đã chết và có themed controller đang hoạt động. Ca `creatures` hạ thật từng loại và chờ actor trả pool, không dùng trả pool trực tiếp để chứng minh vòng đời chết. `expansion-campaign` hạ đệ, kiểm phần thưởng và hoàn thành boss/mở màn.
2. **Resource prefab kéo thêm bản sao dữ liệu dùng chung.** Prefab kế thừa GlobalConfig/Pool từ template; Windows Player tải thêm dependency bên cạnh bản Addressable đang dùng. Các ca `enemy-cap`, `combat-pickups` gặp nhiều asset cùng tên thay vì một ví dữ liệu. Authoring bỏ tham chiếu GlobalConfig/Pool khỏi cả 12 prefab bằng SerializedObject; stage/summoner/restore truyền context thật. Thêm kiểm tra số ví sau khi tải toàn bộ prefab; không đổi truy vấn Single thành First để che lỗi. Authoring Validate kiểm cả 12 prefab không nhúng singleton.
3. **Một frame Tu Sĩ bị cắt mép khi chia lưới cứng.** Sửa importer nhận diện toàn bộ silhouette theo alpha, giữ Sprite ID và chừa viền trong suốt. Cả 144 frame được kiểm tra pixel/mép trước build; GPU kiểm tra hình thật, không chỉ Sprite khác null.

4. **Kẻ Nuốt Sao có thể giữ nhóm cũ khi gom nhóm mới.** Qua rà soát, nhóm ngoài bán kính tuyển không được bỏ liên kết khi đợt gom tiếp theo chọn quái khác. Xóa liên kết nhóm thuộc chính leader trước khi chọn lại tối đa bốn quái. Ca hồi quy đưa nhóm cũ ra xa/đóng băng, tạo bốn quái mới, chờ lần cast thứ hai, kiểm đúng bốn liên kết và nhóm cũ được thả, rồi save/load đội hình mới.
5. **Harness đặt cuộn trước khi grid ổn định.** Lượt lặp `20261225-164317-test-40360` bắt lại FAIL ở màn cuối dù nút unlocked/interactable. Ảnh và log chỉ ra normalized position đã tự về ~1, tâm nút ngoài viewport, raycast trúng Forest_Shade. Grid thích ứng cập nhật LateUpdate khiến phép đặt normalized position quá sớm bị clamp. Sửa EnterRound tìm thẻ bằng sự kiện wheel qua raycast như người chơi; vẫn đợi và Require vùng bấm thật, giữ chụp ảnh/log khi FAIL. Không sửa layout sản phẩm hoặc gọi callback nút trực tiếp.

Lượt `20261225-104437-verify-3436` giữ nguyên FAIL của backgrounds/enemy-cap/combat-pickups. Campaign bị dừng sau khi xác định lỗi chết/pooling; run-save-bosses chưa chạy ở lượt đó. Không tính lượt bị dừng là PASS. Lượt `20261225-163207-verify-36816` đạt 2128 PASS trước phần bổ sung cohort/wheel; build cuối và bảng dưới được cập nhật từ lượt chạy mới, không dùng kết quả binary cũ để thay thế.

## Đợt hồi quy tám nhóm — mã sản phẩm

- Unity **6000.3.21f1**, Windows x64, Initialization. Build: **0 errors, 0 warnings**.
- Build/test: `Tools/UnityHarness/artifacts/20261225-164628-verify-21336`.
- `Assembly-CSharp.dll` SHA-256: `a8c2708fee1ce0a88b1211d9f6b75f833861f014b8d278f393c6a375c9dc4f37`.
- Hồ sơ QA riêng; chỉ mute game. Không thay save thật. 1280×720, RTX 3060 Laptop GPU.

| Ca | Kết quả | PASS |
|---|---|---:|
| creatures | PASS | 465 |
| creature-save | PASS | 155 |
| creature-minions | PASS | 32 |
| backgrounds | PASS | 212 |
| enemy-cap | PASS | 17 |
| combat-pickups | PASS | 97 |
| expansion-campaign | PASS | 151 |
| run-save-bosses | PASS | 1048 |
| **Tổng lượt cuối** | **PASS** | **2177** |

Đã đọc report, log runtime và mã thoát: tám ca exit 0, không timeout, không runtime exception. 11 unit test của harness PASS. Số assertion của vòng lấy mẫu theo frame có thể thay đổi theo FPS; điều kiện chấp nhận không thay đổi.

Bao gồm: hành vi thực thi của cả chín quái; 144 frame render thật; chuyển pose vào Attack; khiên trước/sau/mở giáp; Cóc chỉ gây sát thương lúc đáp; bùn hồi phục tốc độ; đội hình bốn quái và giải tán khi chủ chết; ba đệ phát đúng line/cone/bolt; cleanup; save/menu/load giữ geometry, warning/age, projectile, slow và owner links. Năm boss đều được lưu/tải giữa entrance và cast, rồi hạ và xử lý đủ thưởng. Campaign chạy đồng hồ mô phỏng tăng tốc, không phải chơi tay năm phút.

Ở fixture bot đứng yên đủ 40 quái: 132 FPS trung bình trong cửa sổ 3 giây, frame xấu nhất lấy mẫu 21.1 ms. Không dùng số này để khẳng định hiệu năng trên máy khác hoặc trận dài.

## Bàn giao và giới hạn

Thư mục đích: `F:/Do_An_KT/Build/ShadowgroveSurvivors_CreatureExpansion_Verified_2026-12-26`. Runtime copy được kiểm SHA-256; debug sidecar để trong QA, không kèm profile vào runtime; không tạo ZIP theo yêu cầu. `TEST_REPORT.txt`, `runtime-manifest.json`, `source-revision.txt` trong bản bàn giao ghi bằng chứng và commit thực tế.

Bản sao runtime được chạy trực tiếp từ thư mục bàn giao: `creature-hitboxes` **1949 PASS**, `creature-save` **152 PASS**. Cả hai exit 0, không timeout/runtime exception; artifact: `Tools/UnityHarness/artifacts/20261226-105108-test-16264`. Tất cả 192 file shipping được đối chiếu SHA-256. Không tạo ZIP theo yêu cầu; QA profile không nằm trong runtime, debug sidecar để riêng trong QA. Chưa xác minh chơi tay dài để chốt độ khó, mọi độ phân giải cho riêng bộ quái mới, hoặc mọi save cũ của người dùng. Lưu/tải quái mới trong ca chuyên biệt là qua menu trong cùng process; không coi đó là kiểm tra đầy đủ mọi tình huống khởi động lại máy. Không có sửa toàn bộ 25 VFX boss hay âm thanh mới trong đợt này. Nghiên cứu/công cụ VFX: `Tools/Art/CREATURE_VFX_RESEARCH.md`; chưa cài Effekseer.


## Các nhóm file thay đổi

- Runtime: ThemedEnemyCatalog/Brain/Hazard, EnemyFormationFollower, CreatureSlowReceiver; nối StageManager, BaseEnemy, EnemyHit, hai cast nhắm mục tiêu, PlayerMovement và RunCheckpointWorld.
- Asset: Resources/SGCreatures (sheet/clip/controller/prefab/stats/VFX) và ba prefab SGBossMinions; giữ GUID prefab cũ.
- QA: DatnCreatureRegression, DatnRegression (đăng ký ca và cuộn/raycast), DatnRunSaveRegression (đối chiếu field mới), harness.py và báo cáo này.
- Authoring/tài liệu: EnemyExpansionAuthoring.cs, nguồn ảnh/README, CREATURE_VFX_RESEARCH.md và AGENTS.md.

## Bổ sung kiểm tra kỹ hitbox — 26/12/2026

Theo yêu cầu bổ sung của người dùng, ba sub-agent **gpt-6-luna, reasoning max** rà soát độc lập geometry, độ phủ test và vùng chiêu; chỉ root chạy Unity/Player để tránh xung đột. Thêm `creature-hitboxes` vào harness và chạy lại baseline nhân vật/boss.

| Ca trên build cuối | Kết quả | PASS |
|---|---|---:|
| creature-hitboxes | PASS | 1960 |
| actor-hitboxes | PASS | 383 |
| creatures | PASS | 646 |
| creature-save | PASS | 155 |
| creature-minions | PASS | 32 |
| combat-pickups | PASS | 97 |

**3273 PASS**, exit 0, không timeout/runtime exception. Build cuối: `Tools/UnityHarness/artifacts/20261226-104522-verify-33120`. DLL SHA-256: `bfb650cd5f5f2e8a19ccdfd348af2e4526ac8a203d5d7b7ca0d1e0888b40a70b`. Đây là binary dùng cho bản bàn giao.

So với lượt tám nhóm phía trên, chỉ `Assets/Scripts/Trial/DatnRegression.cs` và `DatnCreatureRegression.cs` thay đổi để thêm kiểm thử; mọi mã gameplay và asset trong Assets giữ nguyên hash. Không coi hai binary có DLL giống nhau.

Ca mới lấy mẫu **12 loại × 12 pose × 3 cách quay** (renderer flip và root scale ±X), đối chiếu pixel alpha thật, kiểm Collider2D nhận tâm thân và từ chối ngoài mép trái/phải, tách footprint dưới thân; đọc alpha qua GPU và chụp viền xanh thân/vàng chân. Đạn Lyra va chạm thật từ hai phía trên từng loại, và các quái có đòn tiếp xúc được thử ngoài biên/đi vào trigger thật. Ca actor-hitboxes lấy mẫu cả ba nhân vật, năm boss, hướng quay và đạn thật vào thân boss.

Agent không tìm thấy lỗi offset/scale được chứng minh trong asset. Vùng Line/Landing/Cleave/Mud dùng điểm gốc trên sàn, đạn dùng hurtbox thân — đây là hai hệ tọa độ có chủ đích. Nghi vấn đầu đường cảnh báo phẳng đã được đối chiếu và loại: prefab thực tế có `numCapVertices: 8`, khớp capsule damage. Các kết luận static không được dùng thay bằng chứng Player.

Đối chiếu độc lập: agent geometry kiểm đủ 144 frame và 12 prefab, alpha baseline khớp pivot trong sai số 0,000001 pixel; footprint bottom ở y=0. Agent coverage giải mã độc lập 108 frame của chín quái thường: tâm hàng pixel đục đầu tiên ở +0,5 pixel trên pivot, không có outlier; diện tích pixel pose nằm trong hurtbox khoảng 52,3–84,6%, phù hợp việc loại vũ khí/cape khỏi vùng thân. Run này của agent coverage không tự kiểm 36 pose đệ; chúng được agent geometry và native suite kiểm riêng. Không đòi toàn bộ hình chữ nhật nhận đòn phải là pixel đục ở mọi pose.

Đã đóng thêm khoảng trống mà agent chỉ ra: Sói lao thật vào player, đo HP giảm rồi giữ nguyên trong các frame chồng tiếp của cùng lượt; lượt lao sau đặt player ngoài biên kết hợp hai hurtbox và xác nhận không mất HP. Chi tiết nhịp chiêu Line/Cleave có kiểm cast/shape; chưa mô phỏng mọi điểm sát biên của hai dạng vùng sàn này.
