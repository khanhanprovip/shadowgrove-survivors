# Pause và khóa màn — 13/12/2026

## Kết quả

- Bảng pause có khung lớn hơn, năm nút hành động xếp cùng cột và nút Chỉ số nằm trong khung. Nút VI/EN nằm ở góc trong header, trở về vị trí HUD khi tiếp tục/về menu.
- Danh sách kỹ năng và mô tả dùng khung riêng, thanh cuộn thật và khoảng đệm cuối. Chọn kỹ năng có vạch đánh dấu; nhóm chưa có nâng cấp có thông báo trống. Tên kỹ năng đứng yên khi đọc mô tả dài.
- Có thể cuộn hoặc kéo tới ký tự cuối trong VI/EN. Bỏ ghi chú nội bộ “đề xuất v1” khỏi mô tả, không đổi giá trị kỹ năng hay gameplay.
- Các màn chưa mở có padlock hình học rõ trên thumbnail và giữ nhãn KHÓA/LOCKED. Màn đã mở không có icon. Icon không chặn raycast cuộn, không phụ thuộc glyph font; điều kiện mở khóa và khóa nút giữ nguyên.

## Kiểm chứng native Windows

Unity 6000.3.21f1, từ Initialization, profile QA riêng và mute riêng game.

| Kích thước | Suite | Kết quả | PASS assertions |
|---|---|---|---:|
| 1280x720 | pause-lock-layout | PASS | 77 |
| 1280x720 | expansion-ui | PASS | 144 |
| 1280x720 | expansion-settings-read | PASS | 5 |
| 1280x800 | pause-lock-layout | PASS | 77 |
| 1920x1080 | pause-lock-layout | PASS | 77 |

Tổng 380 assertions PASS trong 5 lượt native; Python harness 11/11 tests PASS. Đã đọc report, runtime log, mã thoát; không có runtime exception/error hoặc timeout trong các lượt chấp nhận. PNG được kiểm tra đúng kích thước rồi xem trực tiếp.

Kiểm nút bằng raycast thật; wheel và drag đi qua EventSystem. Mô tả dài kiểm tới glyph cuối, nội dung ngắn được kiểm vừa viewport. Fixture chỉ mở hai màn đầu, kiểm icon/khả năng chọn của cả 10 màn, cuộn xuống Boss Rush và thử pointer vào màn khóa. Hồi quy expansion-ui có save/load thứ tự kỹ năng, nút Chỉ số/Cài đặt và đổi ngôn ngữ; expansion-settings-read chạy process mới để xác nhận lưu cài đặt.

Build đầu `20261213-064926-verify-80848` FAIL compile do lời gọi GetMesh của ca thử không đúng overload Unity 6; đã sửa sang API GetMesh() và build lại. Lượt `20261213-065011-verify-33072` PASS cả ba suite, sau đó bỏ ghi chú nội bộ khỏi text và build cuối nêu dưới. Không dùng kết quả build đầu để coi bản sửa là PASS.

## Bản giao

`F:\Do_An_KT\Build\ShadowgroveSurvivors_Pause_Locks_2026-12-13/Windows-x64/ShadowgroveSurvivors.exe`

Assembly SHA-256: `c42a1b0b4c2eecc111d92fa85c252eff8fc784282a1909887755a9f661cb4b66`. Tất cả 193 file runtime đã đối chiếu với build được thử. Cả hai kích thước phụ chạy trực tiếp exe đóng gói. Log/ảnh tại QA; không chép profile/save QA vào bộ giao và không đưa build/cache/save vào Git.

## Giới hạn

Đây là đợt sửa UI: không chạy lại toàn bộ 15–20 phút chiến dịch, tất cả chiêu boss hoặc benchmark. Các chỉ số, save schema, thưởng và luật mở màn không thay đổi. Chưa kiểm điều khiển bằng gamepad; input được thử là chuột và phím trên Windows.

## File thay đổi

```text
Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/LevelSelect/LevelItem.cs
Assets/RGame/RoguelikeKit/Scripts/UI/Setting/InGameSettingsOverlay.cs
Assets/Scripts/Trial/DatnPauseLockRegression.cs
Assets/Scripts/Trial/DatnPauseLockRegression.cs.meta
Assets/Scripts/Trial/DatnRegression.cs
Assets/Scripts/UI/CampaignLockIcon.cs
Assets/Scripts/UI/CampaignLockIcon.cs.meta
Assets/Scripts/UI/ForestUI.cs
Assets/Scripts/UI/GameplayHudAddons.cs
Assets/Scripts/UI/PauseSkillInventory.cs
Assets/Scripts/UI/RunSaveUi.cs
Assets/Scripts/UI/SkillInspection.cs
Tools/UnityHarness/QA_PAUSE_LOCKS_2026-12-13.md
Tools/UnityHarness/README.md
Tools/UnityHarness/harness.py
```

Commit/push được ghi trong delivery-manifest.json sau khi hoàn tất.
