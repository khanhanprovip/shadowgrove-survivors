# Lyra bay ngang và xác nhận Chơi lại — 14–18/12/2026

## Thay đổi

- Lyra có bốn pose bay ngang riêng: thân nghiêng, tóc/tà áo kéo về sau. Di chuyển phải dùng hướng gốc, trái dùng hướng lật của PlayerMovement hiện hành. Thả phím trở về bốn pose đứng bay. Idle/Attack/Dash, tốc độ, collider, tầm đánh và chỉ số giữ nguyên.
- Bốn sprite thật ở `Assets/Resources/SGMotion/LyraFlight`; clip `Lyra_Run.anim` giữ GUID, dùng đúng Jade override đang gắn vào prefab. Canvas 192×192, PPU 60, pivot (96,54.4), point filter, alpha đầy đủ và chân bay trên mốc mặt đất. Cắt/import/clip được tạo bằng Unity API.
- Dùng imagegen tích hợp, không dùng CLI/API mới. [Nguồn, prompt đầy đủ và cách tái tạo](../Art/Sources/LyraFlight.md); sheet `Tools/Art/Sources/LyraFlight.png`; authoring `Tools/Art/LyraFlightAuthoring.cs`. Khi dựng lại bộ motion gốc, chạy authoring bay ngang sau cùng.
- Nút Chơi lại trong pause và kết quả thắng/thua hiện hộp `CHƠI LẠI TRẬN?` / `RESTART RUN?`, mô tả bắt đầu trận từ đầu, hai nút Chơi lại/Hủy. Hủy hoặc Escape giữ nguyên trận/kết quả, vàng, chỉ số và checkpoint; chỉ xác nhận mới gọi logic Restart cũ. Hộp dùng phong cách và VI/EN hiện hành, chặn bấm xuyên/nhiều lần.

## Kiểm chứng

Unity 6000.3.21f1, bắt đầu từ Initialization; build Windows x64 mới, profile QA riêng, chỉ mute game. Không sửa save thật.

Lượt phát triển `20261214-150034-verify-8960` không đạt: phép đo hướng lấy frame cũ ngay sau khi gửi phím A, trước khi input được áp dụng ở FixedUpdate; quan sát dash 0,12 giây có thể bỏ qua pose do GPU/PNG chặn. Đã sửa bộ kiểm thử: đợi vận tốc thực nhận hướng mới; flush frame chụp khi vẫn pause; lấy mẫu pose dash ở timeScale 0,35. Giữ nguyên ngưỡng số pose, không thay timing sản phẩm. `expansion-dash` kiểm cơ chế ở tốc độ bình thường. Log lượt này được giữ để đối chiếu, không dùng kết quả tổng của nó làm PASS.

Lượt `20261214-150623-verify-70356` có sáu ca PASS (bay, motion, animation, hit, dash, confirmation); tổng không đạt do fixture `result-navigation` chỉ tua `_matchSeconds`/`SurvivalMode._remaining` theo luật cũ. Chiến dịch hiện dùng `_survivalSeconds` riêng và cần ba boss, nên bộ kiểm thử không tạo được kết quả thắng. Đã sửa fixture: tua riêng ba mốc sinh tồn 300/600/900, chờ boss thật xuất hiện và hạ từng boss qua EnemyHit; chỉ sau đủ ba boss mới dùng màn thắng thật để thử chuột. Không đổi clock, điều kiện thắng hoặc chỉ số sản phẩm.

Lượt `20261215-085708-verify-14036` xác nhận boss đầu xuất hiện và thưởng đúng; fixture dừng vì `PendingChoices=0` nhưng `HasOpenChoice=true` ở thẻ thưởng cuối. Đã bổ sung hoàn tất cả hai trạng thái trước khi gọi Pause/tua mốc tiếp theo. Các lỗi trên thuộc cách chuẩn bị/đo của QA, không bỏ assertion hoặc sửa luật sản phẩm để lấy PASS.

Build đã qua `result-navigation`: `20261215-090049-verify-5348`, 278 assertions PASS, runtime errors=0, exit 0. Assembly-CSharp SHA-256: `79b3b8de3fa6ac58952689a81b98ce1d661f38561783cc8fdae55a5eb2a715db`. Ngày 18/12 kiểm SHA các file C#/animation/controller/prefab/PNG/meta: không có file thay đổi so với snapshot build này.

Bản giao ở `F:/Do_An_KT/Build/ShadowgroveSurvivors_LyraFlight_RestartConfirm_2026-12-18/Windows-x64/ShadowgroveSurvivors.exe`. Đã so đủ 193 file runtime trùng SHA-256 với build nguồn; các ca sau chạy trực tiếp từ bản sao này.

| Lượt native cuối | Độ phân giải | Ca PASS | Assertions PASS |
|---|---|---:|---:|
| `20261215-090049-verify-5348`: result-navigation, build nguồn | 1280×720 | 1 | 278 |
| `20261218-093049-test-31796`: lyra-gait, survivor-motion, animations, hit-feedback, expansion-dash, confirmations, exe bàn giao | 1280×720 | 6 | 1176 |
| `20261218-093556-test-36652`: lyra-gait, confirmations, exe bàn giao | 1280×800 | 2 | 317 |
| `20261218-093657-test-42016`: lyra-gait, confirmations, exe bàn giao | 1920×1080 | 2 | 319 |

Tổng **11/11 ca, 2.090 assertions PASS**, từng Player exit 0, không timeout, runtime error count=0 trong các lượt cuối. Đã đọc cả report và log thô qua cổng harness, xem trực tiếp ảnh bay trái/phải, idle và hộp xác nhận VI/EN ở ba độ phân giải. Hộp có đủ nội dung/hai nút, không tràn khung; chuyển hướng không làm mất sprite. Số assertion theo frame khác nhau theo FPS, không nới ngưỡng.

`QA/REPORT.md`, các thư mục log/PNG theo lượt, `QA/verification.json` và `runtime-manifest.json` nằm bên cạnh Windows-x64. Gói không kèm profile/save QA. Inventory runtime không thiếu hoặc thừa file so với 193 mục nguồn; đối chiếu SHA-256 lại sau khi kiểm thử.

Lượt copy đầu ngày 18/12 (`20261218-092904-test-20920`) bị lỗi mở MainMenu do thiếu bundle builtin-assets. Nguyên nhân ở công cụ copy của đợt bàn giao: `Path.is_file()` trên đường dẫn nguồn dài 261 ký tự trả false; prefix chỉ ở open/copy chưa đủ. Đã dừng riêng batch QA đó, thêm `package_release.py` dùng extended-length path cho cả enumeration/stat/copy/hash, đóng gói lại đủ 193 file và 10 bundle. Đây là lỗi đóng gói đã sửa; không dùng lượt copy lỗi làm kết quả PASS.

## Phạm vi và giới hạn

File sản phẩm thay đổi: `Assets/Scripts/Trial/TrialController.cs`, `Assets/RGame/RoguelikeKit/Art/Animations/Shadowgrove/Lyra_Run.anim`, thư mục `Assets/Resources/SGMotion/LyraFlight` và meta. File kiểm thử: `DatnLyraGaitRegression.cs`, `DatnSurvivorMotionRegression.cs`, `DatnConfirmationRegression.cs`, `DatnResultNavigationRegression.cs`, `DatnRegression.cs`; thêm `Tools/UnityHarness/package_release.py`, cập nhật README, nguồn authoring, tài liệu asset, AGENTS và báo cáo này.

`lyra-gait`: input A/D thật, đủ bốn pose hai hướng, pixel GPU/độ đục/canvas/pivot, di chuyển và collider mặt đất, nhả phím/đứng bay và pause. `survivor-motion`, `animations`, `hit-feedback`, `expansion-dash`: lướt ba nhân vật, mọi clip/pixel, nhận đòn và checkpoint lướt/đạn/cầu. `confirmations`: pause VI/EN, hủy/Escape, không đổi checkpoint/chỉ số/vàng, xác nhận tạo nhân vật mới. `result-navigation`: chuột Input System và raycast thực, hủy/xác nhận tại thắng, thua campaign/Endless/Boss Rush, kiểm không cộng vàng hai lần.

Lượt này không kiểm lại toàn bộ tiến trình 15 phút của cả 10 màn hoặc máy cấu hình khác. Ảnh pose đóng băng thời gian để ghi PNG; thanh lượt lướt tự ẩn khi pause theo HUD hiện tại.
