# QA thông báo thiếu vàng — 06/12/2026

Bấm Nâng cấp khi chưa đủ vàng sẽ hiện “Không đủ vàng để nâng cấp. Cần thêm N vàng.” hoặc bản EN. Thông báo nằm dưới danh sách, không chặn input, tự ẩn sau 4 giây; bấm lại làm mới và dùng lại một thông báo. Đổi thuộc tính hoặc mua thành công sẽ xóa thông báo cũ. Nút đã nâng tối đa vẫn vô hiệu hóa.

## Xác minh

Unity 6000.3.21f1, Windows x64, scene Initialization, profile QA riêng, mute riêng game. 4 ca, 870 kiểm tra PASS, không FAIL/exception runtime/timeout, mọi tiến trình thoát 0.

| Ca | Độ phân giải | Kết quả |
|---|---|---|
| panel-layout | 1280x800 | PASS (250) |
| ui-interactions | 1280x800 | PASS (120) |
| panel-layout | 1280x720 | PASS (250) |
| panel-layout | 1920x1080 | PASS (250) |

Đã thử VI/EN: thiếu đúng 1 vàng, 0 vàng, bấm nhiều lần, tự ẩn, số vàng/cấp giữ nguyên khi thất bại, đủ đúng giá thì trừ một lần và nâng đúng một bậc, xóa thông báo sau mua thành công. Các kiểm tra cũ của ba màn vẫn chạy trong panel-layout. Xem ảnh insufficient-gold-vi/en.png trong log từng lượt để đối chiếu vị trí và chữ.

Đã đối chiếu 3379 file nguồn với snapshot build, 193 file runtime sau khi sao chép. Build: `F:\Do_An_KT\Build\ShadowgroveSurvivors_GoldNotice_2026-12-06`. Raw report/log/ảnh ở `TestLogs` bên trong, không đóng gói profile QA. Chưa lặp lại chiến dịch/boss/save hoặc thử trên máy khác; lỗi kết nối telemetry Unity và cảnh báo pool có sẵn vẫn nằm trong log.

## File thay đổi

- `Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/PowerUp/PowerUpAttributeUpgrade.cs`
- `Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/PowerUp/PowerUpDescription.cs`
- `Assets/Scripts/Trial/DatnPanelLayoutRegression.cs`
- Báo cáo này và `GoldNoticeVerification_2026-12-06.json`.
