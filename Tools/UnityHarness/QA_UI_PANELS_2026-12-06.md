# QA sửa ba màn hình — 06/12/2026

Đã sửa màn nâng cấp vĩnh viễn, chọn nhân vật và chọn màn theo ảnh người dùng. Giữ hướng Ấn Nhật Thực, tên màn, chỉ số và tiến độ đã mua.

## Thay đổi

- Ô nâng cấp dùng thanh bậc sáng/tối và số đã mua / tối đa. Ẩn ô vàng và dấu đỏ cũ; icon giữ tỷ lệ.
- Dấu chọn là ấn hình thoi cố định, không bị kéo méo. Các hàng nhân vật co theo chiều rộng khung.
- Danh sách màn giữ ba cột theo viewport, chỉ cuộn dọc, có rãnh riêng cho thanh cuộn. Không còn kéo ngang làm cắt tên cột đầu.
- Chờ danh sách dữ liệu khởi tạo trước khi áp dụng bố cục; tiếp nhận thẻ tạo muộn vào lưới đúng.
- Thêm ca panel-layout kiểm tra VI/EN, ba nhân vật, mười thẻ màn, hình học ba cột, dấu chọn, cuộn và mua nâng cấp thực tế trên hồ sơ QA riêng.

## Kết quả

9 ca Windows, 1607 kiểm tra PASS. Không FAIL, exception được bộ thu runtime ghi nhận, timeout hoặc mã thoát khác 0. Harness: 11 unit test PASS.

| Ca / độ phân giải | Kết quả | Số kiểm tra |
|---|---|---|
| 01-panel-layout-1280x800 | PASS | 230 |
| 02-ui-1280x800 | PASS | 408 |
| 03-hero-kits-1280x800 | PASS | 79 |
| 04-menus-1280x800 | PASS | 70 |
| 05-ui-interactions-1280x800 | PASS | 120 |
| 01-panel-layout-1280x720 | PASS | 230 |
| 02-ui-interactions-1280x720 | PASS | 120 |
| 01-panel-layout-1920x1080 | PASS | 230 |
| 02-ui-interactions-1920x1080 | PASS | 120 |

Đã xem ảnh thực tế của ba màn ở 1280×800, 1280×720 và 1920×1080, bao gồm đầu/cuối danh sách và VI/EN. Lượt mua thử có vàng đệm chỉ trong hồ sơ QA; không sửa save người dùng hoặc chỉ số asset.

Build Unity 6000.3.21f1, scene Initialization. Đã đối chiếu SHA-256 của 3377 file nguồn với thời điểm build và 193 file runtime sau khi sao chép.

Build riêng: `F:\Do_An_KT\Build\ShadowgroveSurvivors_UI_Panels_2026-12-06`. Log và ảnh: `TestLogs` bên trong build; không đóng gói hồ sơ QA. Các thư mục chạy gốc: 20261206-104828-verify-40212, 20261206-105228-test-13788, 20261206-105304-test-26140.

## Giới hạn

Đợt này tập trung ba màn menu và các luồng liên quan, không chạy lại toàn bộ chiến dịch/boss/save. Lỗi kết nối telemetry Unity và cảnh báo pool trùng có sẵn được ghi trong log; bộ thu không ghi nhận exception runtime. Chưa kiểm chứng độ phân giải khác ba kích thước nêu trên hoặc thao tác tay bằng tay cầm. Chỉ mute phiên âm thanh game trong quá trình thử.

## File thay đổi

- `Assets/Scripts/UI/ForestUI.cs`: bố cục ba màn, rãnh cuộn, dấu chọn và chờ danh sách khởi tạo.
- `Assets/Scripts/UI/EclipseResponsiveLayout.cs` và `.meta`: lưới co theo khung và hiển thị bậc đã mua.
- `Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/PowerUp/PowerUpAttributeUpgrade.cs`: hai getter chỉ đọc cấp hiện tại/tối đa cho phần hiển thị.
- `Assets/Scripts/Trial/DatnPanelLayoutRegression.cs` và `.meta`: ca hồi quy mới.
- `Assets/Scripts/Trial/DatnRegression.cs`, `Tools/UnityHarness/harness.py`: đăng ký ca kiểm thử.
- Báo cáo này và `UIPanelsVerification_2026-12-06.json`: kết quả và manifest bản giao.

Lượt build ban đầu bị loại khỏi kết quả cuối sau khi xem ảnh phát hiện lưới rơi về một cột do tạo thẻ muộn. Bản cuối đã bổ sung kiểm tra hình học ba cột và chạy mới toàn bộ các ca liệt kê ở trên.
