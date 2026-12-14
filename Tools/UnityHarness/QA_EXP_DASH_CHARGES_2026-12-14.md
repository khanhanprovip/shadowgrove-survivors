# EXP phía trên và ba lượt lướt — 14/12/2026

## Bản sửa được duyệt

- EXP chuyển từ sát mép dưới lên trong khung trạng thái góc trên trái, dưới HP/lướt; khung được mở cao, vàng/kill dời xuống để có khoảng cách. Giữ số hiện tại/ngưỡng/phần trăm, không đổi công thức lên cấp.
- Lướt tối đa ba lượt, SPACE tiêu một lượt. Ba ô riêng thể hiện lượt đầy và tiến độ hồi của ô tiếp theo; chữ `SPACE n / 3` thay `100 / 100`.
- Hồi sau một giây không lướt, mỗi lượt khoảng 2,22 giây, hồi tuần tự. Giữ thang nội bộ 0–100 của save và tốc độ hồi 15/giây; giá mỗi lượt đổi 35 → 100/3 theo yêu cầu ba lượt. Máu, tiến trình và phần hồi còn dở của save cũ không bị reset. Tầm/hướng/miễn thương/VFX từng nhân vật giữ nguyên.
- File runtime: `ForestUI.cs`, `DashEnergyHud.cs`, `SurvivorDash.cs`; QA sửa luật cũ hai lượt trong `DatnExpansionRegression.cs`, thêm kiểm vị trí EXP trong `DatnOrdinaryScalingRegression.cs`. AGENTS cập nhật luật ba lượt đã duyệt.

## Kiểm chứng

Unity 6000.3.21f1, Initialization, native Windows, profile riêng, mute riêng game. `expansion-dash` kiểm Rowan/Lyra/Kael: phím SPACE, hướng, va chạm, miễn thương, save/load giữa lướt và đạn/cầu; dùng hết ba lượt, chặn lượt thứ tư, hồi lại ba lượt và ba track thực trong HUD. `exp-hud` kiểm EXP 0/50/99%, vị trí phía trên, ngưỡng mới và checkpoint. `ui` kiểm các luồng/nút VI/EN và ảnh HUD. Harness unit: 11/11 PASS.

Build `20261214-092635-verify-90092`: ba suite PASS ở 1280×720: `expansion-dash` 312 assertions, `exp-hud` 99, `ui` 390. Cả ba nhân vật có đủ ba lượt, chặn lượt thứ tư và hồi đủ ba; checkpoint giữ nguyên trạng thái đang lướt, năng lượng còn lại và hiệu ứng chức năng. Không timeout/runtime error trong các lượt PASS.

Bản Windows riêng: `F:/Do_An_KT/Build/ShadowgroveSurvivors_EXP_Charges_2026-12-14/Windows-x64/ShadowgroveSurvivors.exe`. Assembly-CSharp SHA-256: `cce3b02bc99335fa0d1a63c21f49735524c6dd2fdce73602c9f35ac53647a132`. Đủ 193 file runtime được so SHA-256 với build đã kiểm; profile/save QA không được đóng gói.

Chạy trực tiếp bản đóng gói: `20261214-093014-test-21784` (1280×800) và `20261214-093106-test-88484` (1920×1080), mỗi lượt `ui` 390 + `exp-hud` 99 assertions PASS. Tổng **7/7 ca native, 1.779 assertions PASS**, mã thoát 0, không timeout/runtime error. Đã xem ảnh gameplay native ở cả ba độ phân giải: EXP trong khung trạng thái, ba ô lướt tách biệt, không còn chữ 100/100. Log, ảnh và report trong `QA` cạnh bản Windows; `runtime-manifest.json` để đối chiếu file.

Không chạy lại toàn bộ chiến dịch/boss trong đợt chỉnh HUD/lướt này.
