# Lyra chạy chỉ thấy một chân — 13/12/2026

## Nguyên nhân và bản sửa

Sáu PNG Run Lyra_04–09 có chân sau gần như khuất/mất nét trong toàn chu kỳ. Rect 160×160 và tham chiếu clip đúng; đây là lỗi hình vẽ, không cần sửa state machine.

Dùng imagegen chỉnh phần chân từ montage sáu ảnh gốc. Unity authoring `Tools/Art/LyraRunRepair.cs` chỉ thêm chân sau vào pixel trong suốt phía sau hình cũ, giữ nguyên mọi pixel đã vẽ. Số pixel mới lần lượt 132/87/250/222/83/87. Mốc sole y=16, canvas 160×160, PPU=60 và pivot=(0.5,0.34) giữ nguyên; clip 10 FPS/0,6 giây, controller, hitbox và gameplay không thay đổi. Ảnh gốc và sheet hiệu chỉnh giữ trong Tools/Art/Sources để tái tạo/đối chiếu.

## Kiểm chứng

Unity 6000.3.21f1, scene Initialization, profile QA riêng. lyra-gait dùng phím D/A thật trong Input System, đếm đủ 6 sprite Run ở mỗi hướng, kiểm GPU visibility/opacity/pivot và lưu 12 ảnh game. Ảnh tạm giữ pose khi chụp để tránh lệch khung; không phải thay sprite thủ công để giả lập chuyển động. Đã xem trực tiếp montage và ảnh native hai hướng.

| Lượt | Suite | Kết quả | PASS assertions |
|---|---|---|---:|
| build-tests | lyra-gait | PASS | 308 |
| build-tests | animations | PASS | 128 |
| build-tests | hit-feedback | PASS | 35 |
| packaged-1080p | lyra-gait | PASS | 318 |

Tổng 789 assertions PASS; 11/11 unit tests của harness PASS. Các report/runtime log/mã thoát không có exception/error hoặc timeout. animations và hit-feedback kiểm tra hồi quy Idle/Run/Attack/nhận đòn của cả ba nhân vật. Lượt đầu ở 1280×720, lượt trực tiếp exe đóng gói ở 1920×1080.

Watcher mute bổ sung ban đầu bị automatic approval review từ chối do hết hạn mức; lượt QA đang chạy đã kết thúc và có báo cáo. Sau khi hạn mức phục hồi, lượt kiểm trực tiếp bản đóng gói đã bật watcher mute riêng game, không thay âm thanh Windows/ứng dụng khác. Không khẳng định đã đánh giá chất lượng âm thanh bằng tai.

## Bản giao

`F:\Do_An_KT\Build\ShadowgroveSurvivors_Lyra_Run_2026-12-13/Windows-x64/ShadowgroveSurvivors.exe`

Assembly-CSharp SHA-256 `e9f3b61f7e7b64d6927fdb0c04b30c36309e0333a734d7a767e0c41ae506f3d1`. 193 file runtime được đối chiếu SHA-256 với build đã test; log/ảnh trong QA, không kèm profile/save QA. Bộ test không dùng save thật. Đây là đợt sửa hình chạy; không chạy lại toàn bộ 10 màn hoặc các luật thắng/thua.

## File thay đổi

```text
Assets/Resources/SGJade/Heroes/Lyra/Lyra_04.png
Assets/Resources/SGJade/Heroes/Lyra/Lyra_05.png
Assets/Resources/SGJade/Heroes/Lyra/Lyra_06.png
Assets/Resources/SGJade/Heroes/Lyra/Lyra_07.png
Assets/Resources/SGJade/Heroes/Lyra/Lyra_08.png
Assets/Resources/SGJade/Heroes/Lyra/Lyra_09.png
Assets/Scripts/Trial/DatnLyraGaitRegression.cs
Assets/Scripts/Trial/DatnLyraGaitRegression.cs.meta
Assets/Scripts/Trial/DatnRegression.cs
Tools/Art/LyraRunRepair.cs
Tools/Art/Sources/LyraRunOriginal/Lyra_04.png
Tools/Art/Sources/LyraRunOriginal/Lyra_05.png
Tools/Art/Sources/LyraRunOriginal/Lyra_06.png
Tools/Art/Sources/LyraRunOriginal/Lyra_07.png
Tools/Art/Sources/LyraRunOriginal/Lyra_08.png
Tools/Art/Sources/LyraRunOriginal/Lyra_09.png
Tools/Art/Sources/LyraRunRepair.md
Tools/Art/Sources/LyraRunRepair.png
Tools/UnityHarness/QA_LYRA_RUN_2026-12-13.md
Tools/UnityHarness/harness.py
```

Commit/push bàn giao ghi trong delivery-manifest.json.
