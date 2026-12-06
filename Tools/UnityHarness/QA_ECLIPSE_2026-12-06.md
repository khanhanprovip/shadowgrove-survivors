# QA giao diện Ấn Nhật Thực — 06/12/2026

Đã tích hợp hướng 2 và 10 tên màn được duyệt, phóng hình nhân vật 30% trong trận thường, giữ nguyên ID màn, gameplay và tiến độ người chơi. Dùng Unity 6000.3.21f1, khởi động từ Initialization, profile QA riêng và mute riêng game.

Kết quả cuối: **37 ca Windows, 7249 kiểm tra PASS**, không FAIL, không lỗi runtime, không timeout, các tiến trình thoát 0. Bộ kiểm thử harness cũng đã qua 11 unit test. Đây là kết quả của các ca dưới đây, không phải khẳng định mọi lỗi trong game đều đã hết.

## Ca đã chạy

| Ca | 1280×720 | 1920×1080 |
|---|---|---|
| run-save-write | PASS (19) | PASS (19) |
| run-save-read | PASS (136) | PASS (116) |
| menus | PASS (70) | PASS (70) |
| eclipse-ui | PASS (157) | PASS (157) |
| run-save-modes | PASS (370) | Không lặp |
| run-save-bosses | PASS (998) | Không lặp |
| ui-interactions | PASS (120) | PASS (120) |
| hero-kits | PASS (79) | PASS (79) |
| skills | PASS (1531) | PASS (1531) |
| ui | PASS (408) | PASS (408) |
| pause-skills | PASS (98) | PASS (98) |
| confirmations | PASS (36) | PASS (36) |
| readability | PASS (144) | PASS (144) |
| animations | PASS (78) | Không lặp |
| hit-feedback | PASS (33) | Không lặp |
| settings-write | PASS (4) | PASS (4) |
| settings-read | PASS (2) | PASS (2) |
| skill-lifetime | PASS (4) | PASS (4) |
| killtarget-burst | PASS (15) | PASS (15) |
| endless | PASS (13) | PASS (13) |

Thử lại checkpoint trước đợt giao diện: PASS (118 kiểm tra), 29 thực thể; chỉ dùng bản sao profile QA. Nguồn fixture gốc không thay đổi. Tải trận giữ HP, thời gian, kỹ năng, boss, đạn, hiệu ứng và lịch boss; lớp loading/fade hết che màn hình khi game vẫn đang pause. Một số ca dùng HP/vàng đệm trong bộ nhớ của profile QA để cô lập kiểm thử; đó không phải chỉ số sản phẩm và không được lưu vào tài nguyên build.

## Lỗi đã sửa và bằng chứng

- Xung đột LayoutGroup khiến chọn nhân vật lỗi/thiếu ảnh lớn: tái sử dụng grid hàng và kiểm tra bấm cả ba nhân vật, mô tả VI/EN, portrait thực tế.
- Mask làm danh sách màn vô hình; ContentSizeFitter bị tắt khiến cuộn giả hoặc không bấm được màn 10: sửa stencil, bật fitter, tăng chiều cao thẻ. Kiểm tra chiều cao cuộn thật, wheel qua EventSystem và vào đủ 10 màn.
- Dấu chọn thiếu glyph: dùng nét giao diện thay ký tự phụ thuộc font.
- Banner và tên/HP boss bị vỡ chữ do tạo material outline trước khi đổi font: khởi tạo đúng font trước outline, kiểm tra cả material TMP và CanvasRenderer, xem ảnh thực tế.
- Hàng nâng cấp đè phụ đề, số vàng đè mô tả: tách vùng, kiểm tra cả 14 ô và khoảng cách hình học.
- Đổi ngôn ngữ ép chữ trắng lên nút kỹ năng nền sáng: chọn màu theo nền. Sửa phép đo QA cũ chỉ yêu cầu chữ trắng thành tương phản tối thiểu 4,5:1.
- Tải save bị đen dù kiểm tra dữ liệu PASS: cả fade và camera loading chờ thời gian gameplay trong khi restore vào pause. Chuyển delay/tween sang thời gian thực, hủy hiệu ứng chuyển cảnh cũ khi có yêu cầu mới. Bổ sung kiểm tra camera loading đã tắt và pixel ảnh ở giữa màn hình; xác nhận lại ảnh pause lẫn trận đang chạy.
- Tăng tỷ lệ qua camera nhưng giữ kích thước va chạm, tầm đánh, vị trí spawn, phạm vi đạn nảy và tỷ lệ boss/người chơi. Lưu riêng camera logic và camera hiển thị; kiểm tra checkpoint hiện tại và dữ liệu phiên bản trước, không phóng hai lần.

Các lần thử trung gian có FAIL hoặc bị dừng không được cộng vào kết quả cuối. Log gốc vẫn nằm trong artifacts để đối chiếu, gồm ca phát hiện chữ vỡ, cuộn không hoạt động và ảnh khôi phục đen.

## Bản giao và truy vết

- Build: `F:\Do_An_KT\Build\ShadowgroveSurvivors_Eclipse_2026-12-05`. Toàn bộ 193 file runtime được so SHA-256 với build gốc.
- Assembly-CSharp.dll: `3e3d870a28560ee636573622f53c76229cad4449cde14c953d423ad1c7bb4fd9`.
- Đối chiếu lại 3371 file của snapshot nguồn: không thay đổi trong quá trình kiểm thử.
- Danh sách đầy đủ file đổi và kết quả máy đọc: `EclipseVerification_2026-12-06.json`.
- Asset: `Assets/Resources/SGEclipse/Fonts` và `Assets/Resources/SGJade/EclipseEmblem.png`; giữ font gốc và giấy phép OFL, tài nguyên trước vẫn được giữ.
- Thiết kế/tên màn và cách author bằng Unity API: `Tools/Art/ECLIPSE_THEME.md`.
- Raw log, report và ảnh cuối được sao vào `TestLogs` trong thư mục build; profile save QA không đưa vào bản giao hay Git.

## Phạm vi chưa xác minh

Chưa thử trên máy/GPU khác, tỷ lệ siêu rộng hoặc ngoài hai độ phân giải trên. Các ca camera/save dùng bước nhảy đồng hồ QA để tới pha boss, không phải chơi tay đủ năm phút cho mỗi lần xuất hiện. Không đánh giá cảm nhận âm thanh vì game được mute theo yêu cầu; đây không phải đợt cân bằng toàn bộ gameplay hoặc đo hiệu năng chuyên biệt. Các ca không lặp ở 1080p đã chạy ở 720p như bảng; không tính chúng là đã chạy hai lần.
