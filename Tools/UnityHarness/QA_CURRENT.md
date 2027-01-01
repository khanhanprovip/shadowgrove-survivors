# QA bản Tutorial bàn giao

Đối chiếu ngày 01/01/2027. Tổng hợp lại bằng chứng đã chạy, không phải lượt chơi mới. Luật hiện hành: [CURRENT_STATE.md](../../CURRENT_STATE.md).

## Mã và binary được kiểm

- Mã gameplay/build: `d09c044ff88ee0b6479dbb3e5dea594284da477d`.
- Assembly SHA-256: `c42f9f4fcf4c8058d9e6d1a98c3a80dc32d7f8954504f3a7e0bd927a24662d73`.
- Runtime 193 tệp; 3.344 đầu vào build đã đối chiếu. Commit chỉ sửa tài liệu sau mốc trên không đại diện lần build/test khác.
- Bản giao: `F:/Do_An_KT/tong hop do an tn/02_Demo/Windows-x64/ShadowgroveSurvivors.exe`.

## Lượt kiểm thử đã hoàn tất

| Run | Độ phân giải | Lượt suite | Assertions PASS |
| --- | --- | ---: | ---: |
| 20270101-101921-verify-34372 | 1280×720 | 5 | 425 |
| 20270101-102403-test-14476 | 1280×800 | 10 | 1.342 |
| 20270101-103212-test-20308 | 1920×1080 | 4 | 682 |
| Tổng cùng assembly | | 19 | 2.449 |

720p: tutorial, tutorial-progress-read, confirmations, expansion-campaign, expansion-progress-read. 800p: tutorial, tutorial-progress-read, menus, backgrounds, oath-ui, panel-layout, hover-feedback, roster-expansion, ui-interactions, confirmations. 1080p: tutorial, tutorial-progress-read, panel-layout, hover-feedback. Không coi cả 19 suite đã chạy tại cả ba độ phân giải.

Các Player hoàn tất có runtime error gate 0, exit code 0 và không timeout. Log/report/PNG và verification.json ở `04_Kiem_thu/<run>` trong bộ tổng hợp; bản gốc ở `Tools/UnityHarness/artifacts/<run>` không đưa lên Git. Mười một unit test harness PASS riêng, không cộng vào 2.449 assertions.

Tutorial dùng input bàn phím/chuột thật trên ba nhân vật; kiểm Lyra hết lượt/hồi/Space, chuỗi bài học, lưu/xác nhận/menu/tiếp tục giữa bài EXP, không nhân đôi mục tiêu, rương gần cộng đúng 50 vàng, không thắng/gọi boss theo timer cũ và mở màn 2 qua Player mới. Expansion campaign kiểm tiếp mở màn 3 qua boss chết thật bằng fixture tăng tốc; không tuyên bố chơi đủ năm phút thực.

## Lỗi sửa trước đợt PASS cuối

- Pickup Tutorial dùng nhầm TrySpawn dành cho quái, bị đặt xa ít nhất tám đơn vị/lẫn rương nền: đổi vị trí gần hợp lệ, bỏ rương nền riêng trong Tutorial.
- Bài lướt so một mốc năng lượng cố định có thể kẹt khi hết lượt: theo dõi năng lượng từng frame và thử hết lượt/hồi/Space thật.
- Fixture confirmations chuyển màn nhưng vẫn đòi TrialLevel: đưa kiểm lưu tổng quát về Tutorial; combat restart ở màn 2. Không sửa save để lấy PASS.

FAIL phát triển không tính vào tổng PASS. Đợt 28–29/12 (35 lượt/9.991 assertions), Camp 31/12 (10 lượt/1.301 assertions) và motion/hitbox/âm thanh trước đó là lịch sử theo binary riêng.

## Giới hạn

Chưa chạy lại toàn bộ harness/mọi save lịch sử, chưa chơi tay trọn bảy campaign/Endless 20 phút trên nhiều máy, chưa profiler dài hạn hoặc nghe toàn bộ âm thanh. Cảnh báo ComputeBuffer khi thoát vẫn giữ trong log. Callback-only không thay input/raycast; ảnh tồn tại không thay kiểm tra pixel. Đồng bộ tài liệu không tạo thêm PASS.
