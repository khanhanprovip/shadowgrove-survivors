# Cấu hình theo máy và hoạt ảnh lướt/bay — 14/12/2026

## Cấu hình mặc định

Lần chạy chưa có save và nút Khôi phục mặc định trong menu/trong trận cùng gọi `SettingsSO.ApplyRecommendedDefaults`. Nút tính lại ngay theo GPU render, RAM và màn hình đang chứa cửa sổ game; không trả về chỉ mục độ phân giải 0 cố định.

- Ưu tiên tỷ lệ màn hình và kích thước phù hợp, không vượt độ phân giải desktop. Ngân sách render bảo thủ: RAM dưới 4 GB → 720p; GPU từ 4 GB VRAM và RAM từ 8 GB → tối đa 1440p; còn lại tối đa 1080p. Chỉ chọn chế độ trong danh sách có sẵn/desktop hiện tại.
- Toàn màn hình không viền; VSync 1 theo màn hình; MSAA tắt để giữ nét pixel. Cơ chế vật lý/thời gian gameplay giữ nguyên.
- Master 70%, nhạc 60%, hiệu ứng 80%; hiển thị sát thương trên máy RAM từ 4 GB. Ngôn ngữ giữ cơ chế mặc định theo hệ thống.
- Save thêm cờ `UseRecommendedDisplay`: chế độ tự chọn tính lại khi mở trên màn hình/máy khác. Thao tác chọn độ phân giải hoặc toàn màn hình thủ công tắt cờ này. Save cũ thiếu cờ được coi là tùy chọn thủ công, giữ âm lượng và các lựa chọn đã có; không thay vàng, nâng cấp hoặc tiến độ.
- Windows Player 6000.3 có khai báo `DisplayInfo.resolutions` nhưng ném NotSupportedException lúc chạy. Nhánh Windows dùng `Screen.resolutions`, bổ sung chế độ desktop của màn hình hiện tại nếu còn thiếu; vẫn lấy kích thước/tần số quét từ `mainWindowDisplayInfo`.

Đây là cấu hình khuyến nghị dựa trên phần cứng/màn hình và kiểm chạy trên máy hiện tại; không phải benchmark tự động mọi GPU hay đảm bảo FPS trên mọi máy.

## Hoạt ảnh

16 sprite mới trong `Assets/Resources/SGMotion`, từ sheet imagegen theo ba nhân vật gốc. Rowan lao/chém thấp, Kael co chân → bật nhảy lùi → tiếp đất, Lyra lơ lửng và lướt phép. Lyra Idle/Run/Attack dùng hover/glide thay bước chân. Sprite giữ PPU 60 và mốc pivot theo chân; độ nâng nằm trong hình vẽ, vị trí Rigidbody/collider không nhảy theo. Quãng lướt, thời lượng, ba lượt dùng, hồi và miễn thương giữ nguyên.

`PlayerAnim` ưu tiên clip Dash theo thời gian lướt rồi trở về Idle/Run. Rig thực tế sử dụng Jade Animator Override Controllers: đã dựng lại bảng override cùng GUID, giữ Idle/Run/Attack cũ của Rowan/Kael và gỡ ánh xạ đi bộ cũ của Lyra. Chỉ sửa controller gốc là chưa đủ để thay clip của rig đang chạy.

Nguồn và cách tái tạo: `Tools/Art/Sources/SurvivorMotion.png`, `SurvivorMotion.md`, `MotionOriginal` và `Tools/Art/SurvivorMotionAuthoring.cs`. Sprite cũ giữ nguyên. Scene/prefab/clip/controller được chỉnh bằng Unity API; không sửa YAML bằng tay.

## Kiểm chứng và lỗi trong quá trình phát triển

Lượt `20261214-095241-verify-31228` bị FAIL do API độ phân giải không hỗ trợ Windows và clip bị override cũ; đã dừng riêng Player/harness do tác vụ tạo, giữ log, sửa nguyên nhân rồi build lại. Không dùng các assertion PASS trong lượt có runtime exception làm bằng chứng thành công.

Build cuối `20261214-143227-verify-4024`: `survivor-motion` 156, `lyra-gait` 208, `settings-defaults-write` 32 và `settings-defaults-read` 6 assertions PASS, runtime errors=0. Đã quan sát đủ bốn pose lướt của từng nhân vật và bốn pose bay ở hai hướng; kiểm GPU pixel thật, alpha, pivot, vị trí collider, thoát trạng thái lướt. Cấu hình kiểm profile mạnh/vừa/yếu bằng dữ liệu fixture; kiểm save cũ, hủy/xác nhận, lưu/đọc bằng tiến trình mới và fullscreen không viền thật.

Ảnh pose tạm đóng băng thời gian khi ghi PNG, nên thanh lượt lướt tự ẩn theo quy tắc HUD lúc timeScale=0. Ảnh HUD chạy bình thường được lấy riêng từ suite `ui`.

| Lượt | Ca | Assertions PASS |
|---|---:|---:|
| `20261214-143227-verify-4024`: motion, hover, reset write/read; khởi động 1280×720 | 4 | 402 |
| `20261214-144234-test-86832`: animations, hit-feedback, expansion-dash, ui, enemy-cap, permanent write/read | 7 | 1014 |
| `20261214-144711-test-80760`: reset write/read và enemy-cap, không truyền tham số ép màn hình | 3 | 54 |
| `20261214-144817-test-73520`: motion/hover tại 1920×1080 | 2 | 381 |

Tổng **16/16 ca, 1.851 assertions PASS**; từng Player thoát 0, không timeout và runtime error count=0. Unit harness: 11/11 PASS. Số assertion quan sát theo frame có thể khác giữa độ phân giải/FPS; không thay ngưỡng PASS.

Lượt không ép màn hình mở thực tế ở **2560×1440**. Player báo RTX 3060 Laptop, VRAM 5994 MB, RAM 15556 MB; khôi phục áp dụng fullscreen không viền và reload giữ cờ tự chọn. Máy có màn hình 2560×1440/165 Hz và màn khác 1920×1080/60 Hz; phép chọn dựa cửa sổ hiện tại. Bot 40 quái ở 2560×1440 đo khoảng **160 FPS trung bình**, frame xấu nhất trong cửa sổ mẫu 12,2 ms; không có quái vượt trần. Đây là mẫu ngắn trên máy hiện tại, không bảo đảm mọi tình huống cuối trận.

Đã xem trực tiếp ảnh pose Kael nhảy, Rowan lao, Lyra bay và ảnh giao diện cấu hình. Bốn pose lướt của mỗi nhân vật đều có ảnh native; kiểm chân bay/hop tách khỏi vị trí collider mặt đất. Các pose quay lại Idle/Run sau lướt, nhận đòn vẫn giữ độ đục và checkpoint bảo toàn đạn/cầu hiệu ứng.

Bản giao: `F:/Do_An_KT/Build/ShadowgroveSurvivors_Recommended_Motion_2026-12-14/Windows-x64/ShadowgroveSurvivors.exe`. Assembly-CSharp SHA-256: `1ab26187750af298f72da7abd231ecf506c3b383a2c6f0f1409e8d32df9cfb7d`. 193 file runtime so SHA-256 trùng build nguồn; `QA` chứa log/ảnh/report, không kèm profile QA. `runtime-manifest.json` hỗ trợ đối chiếu bản đã kiểm.

File runtime chính: `RecommendedSettings.cs`, `SettingsSO.cs`, `SettingsSystem.cs`, `SettingPanel.cs`, `SaveGame.cs`, `SaveSystemSO.cs`, `PlayerAnim.cs`, `ForestUI.cs`; 16 sprite, sáu clip liên quan, ba controller gốc/ba override và prefab Lyra. Bộ kiểm thử, harness, AGENTS và nguồn authoring được cập nhật cùng đợt.

## Tài liệu API đã đối chiếu

[Screen.mainWindowDisplayInfo](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Screen-mainWindowDisplayInfo.html), [DisplayInfo](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/DisplayInfo.html), [Screen.SetResolution](https://docs.unity3d.com/6000.3/Documentation/ScriptReference/Screen.SetResolution.html). Giới hạn Windows nêu trên được xác minh bằng log Player thật.

Không chạy lại toàn bộ chiến dịch/boss hoặc kiểm máy vật lý yếu trong đợt này.
