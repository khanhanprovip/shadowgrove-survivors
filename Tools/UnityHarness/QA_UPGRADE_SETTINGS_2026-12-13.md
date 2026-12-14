# Icon nâng cấp, cài đặt, EXP và quái — 13–14/12/2026

## Thay đổi

- 14 icon thuộc tính: atlas gốc không có các hàng cao bằng nhau. Cách cắt lưới 5×5 trước đây lấy lẫn viền hàng bên cạnh, đặc biệt Thời gian, Tốc chạy, Hút EXP. Unity authoring `Tools/Art/UpgradeIconRepair.cs` cắt lại toàn bộ khung, giữ GUID, point filter, zero border và thêm khoảng đệm trong PNG 96×96. Nguồn và tọa độ tái tạo nằm trong `Tools/Art/Sources/UpgradeIconsAtlas.*`.
- Cài đặt menu và trong trận có nút **Khôi phục mặc định / Restore defaults**, kèm hộp xác nhận và nút Hủy. Dùng chung model/sự kiện lưu hiện có; cập nhật ngay slider/dropdown sau xác nhận. Không sửa vàng, bậc nâng cấp, tiến trình mở màn hoặc checkpoint.
- Ba nút chọn kỹ năng dùng chung nền trung tính. Trước đây `ForestUI.Upgrade` gắn nền Primary trực tiếp vào nút đầu tiên bằng chỉ số ô, nên ô đầu sáng kể cả khi không trỏ/chọn. Đã bỏ điều kiện theo chỉ số, dùng ColorTint để phản hồi hover/focus thực tế. Suite `skills` kiểm đủ ba nền/nút qua raycast và tint render khi hover, đồng thời kiểm hồi quy nâng kỹ năng.
- Giá trị khôi phục khớp Settings.asset đã giao: âm lượng chung 70%, nhạc 60%, hiệu ứng 80%, độ phân giải chỉ mục 0 trong danh sách được màn hình hỗ trợ, cửa sổ, tắt số sát thương. Ngôn ngữ theo cơ chế cài mới: VI trên hệ thống tiếng Việt, EN trên hệ thống khác.
- Thanh EXP cũ chỉ cao 1,5% màn hình và chữ chỉ ghi cấp; đã tăng lên 4%, thêm EXP hiện tại/ngưỡng/phần trăm và đưa các ô kỹ năng lên trên để không đè thanh. `LevelUI` cập nhật ngay khi mở HUD, khi EXP/cấp đổi và sau restore; `ForestHud` không ghi đè nhãn EXP bằng chữ cấp nữa. Không thay ngưỡng EXP.

## Cân bằng quái thường được duyệt trong lượt này

`t` là phút trên đồng hồ sinh quái thường (dừng trong pause, boss và màn xuất hiện), `m` là màn 1–8, Endless dùng m=8.

```
HP thường = round_half_up(30 × (1 + 0.10t + 0.002t²) × (1 + 0.05(m−1)))
HP tinh anh = 3 × HP thường
Công = round_half_up(công gốc × (1 + 0.06t))
Tốc chạy = round(tốc gốc × (1 + min(0.20, 0.01t)))
```

Màn 1, phút 0/5/10/15: 30/47/66/89 HP; màn 8 và Endless: 41/63/89/119 HP. Chỉ áp dụng lúc sinh quái, luôn tính từ cấu hình gốc để tránh cộng dồn qua pool. Quái đang sống giữ HP còn lại/chỉ số; boss và đệ triệu hồi giữ luật riêng. Không tăng trần 40 quái, vàng/EXP rơi hoặc giá nâng cấp. World checkpoint giữ nguyên maxHP, HP còn lại, công/tốc chạy và đồng hồ scaling; quái của save cũ không bị tự nâng/chữa máu lúc tải.

## Kiểm chứng

Unity 6000.3.21f1, Initialization, Windows x64, profile QA riêng; watcher mute riêng game. `settings-defaults-write/read` kiểm input/raycast thật, VI/EN, hủy/xác nhận, cập nhật slider, giữ vàng/bậc, menu trong trận vẫn pause và đọc lại bằng tiến trình Player mới. `ui` chọn đủ 14 ô qua raycast và xem mô tả VI/EN; `permanent-write/read` kiểm mua/lưu/đọc lại.

Các lượt phát triển phát hiện lỗi của bộ kiểm thử: kiểm chữ trước lượt refresh locale; tìm nút Cài đặt trước lượt dựng giao diện pause 0,12 giây; chờ component UpgradeSkillPanel biến mất mặc dù sản phẩm giữ component và ẩn qua CanvasGroup. Đã sửa bằng chờ trạng thái thực tế/IsVisible và deadline, không nới điều kiện PASS. Lượt EXP bị kẹt đã dừng riêng Player/harness do mình tạo, được ghi nhận FAIL; không dùng để xác nhận hoàn tất. Trước yêu cầu EXP/cân bằng mới, cả sáu suite cài đặt/UI/kỹ năng/lưu nâng cấp đã PASS trên build 19:05; build này được thay bằng build cuối bao gồm EXP và scaling.

Build cuối: `Tools/UnityHarness/artifacts/20261213-191354-verify-20712`, 12/12 suite PASS, 3.116 assertions PASS, runtime errors=0, không timeout và mã thoát từng Player=0.

| Suite (1280×720) | PASS assertions |
|---|---:|
| ordinary-scaling | 376 |
| exp-hud | 96 |
| settings-defaults-write / read | 23 / 5 |
| ui | 390 |
| skills | 1543 |
| permanent-write / read | 65 / 68 |
| combat-pickups | 94 |
| level-heal | 283 |
| enemy-cap | 16 |
| expansion-campaign | 157 |

`ordinary-scaling` đo actor qua đường sinh thật tại phút 0/5/10/15, pool, nhận damage, checkpoint, hệ số màn 8/Endless và kiểm đường cong/tỷ lệ tinh anh trên tám hệ số màn. `exp-hud` đo 0/50/99%, lên cấp, ngưỡng mới và checkpoint. `expansion-campaign` hoàn tất 900 giây sống sót mô phỏng, ba boss cùng luật tăng 30%, pause đồng hồ thường lúc boss, đệ và mở màn sau. `enemy-cap`: 40 actor, không quá 2 lượt sinh/frame, thử 200 yêu cầu vượt trần; bot đứng yên trên RTX 3060 Laptop đo khoảng 331 FPS, frame xấu nhất trong cửa sổ mẫu 7,5 ms (không đại diện mọi máy/tổ hợp VFX).

Đã xem trực tiếp ảnh shop, HUD có EXP, các trạng thái EXP, nút đặt lại và ba nút kỹ năng. Unit harness: 11/11 PASS.

Bản giao riêng: `F:/Do_An_KT/Build/ShadowgroveSurvivors_HUD_Balance_2026-12-13/Windows-x64/ShadowgroveSurvivors.exe`. Assembly-CSharp SHA-256: `6904a03f5e0effcafc49347ff5b9c88dddda4f74eb3dab5a63a06537e67cfd0c`. Đối chiếu đủ 193 file runtime với nguồn build bằng SHA-256, gồm đường dẫn bundle dài trên Windows (dùng tiền tố long-path khi hash). Build/log/cache/save không được đưa vào Git.

Ngày 14/12, chạy trực tiếp exe đóng gói tại 1280×800 (`20261214-091639-test-82500`) và 1920×1080 (`20261214-091821-test-12544`): mỗi lượt 5/5 suite PASS (`ui,exp-hud,skills,settings-defaults-write,settings-defaults-read`), mỗi lượt 2.057 assertions PASS. Tổng cả ba lượt: **22/22 ca, 7.230 assertions PASS**, không FAIL/timeout/runtime error trong các lượt cuối. Đã xem ảnh native ở cả ba độ phân giải, gồm HUD/EXP, shop và ba nút chọn trung tính.

Log/ảnh/report từng ca và `verification.json` trong thư mục `QA` cạnh `Windows-x64`; không kèm profile QA. `runtime-manifest.json` ghi SHA-256 của đủ 193 file để đối chiếu bản đã test.

## File thay đổi chính

- Runtime: `BaseEnemy.cs`, `StageManager.cs`, `OrdinaryEnemyScaling.cs`; `LevelUI.cs`, `SettingPanel.cs`, `ForestUI.cs`.
- Art: 14 PNG dưới `Assets/Resources/SGJade/Icons`; `Tools/Art/UpgradeIconRepair.cs` và nguồn atlas/document trong `Tools/Art/Sources`.
- QA: `DatnRegression.cs`, `DatnOrdinaryScalingRegression.cs`, `DatnSettingsDefaultsRegression.cs`, metadata Unity và đăng ký suite trong `Tools/UnityHarness/harness.py`.

Không khẳng định đã chơi tay liên tục 15–20 phút hoặc kiểm đủ mọi tổ hợp build nhân vật. Các mốc scaling dùng đồng hồ fixture trong Player thật; giá trị HP/công/tốc chạy và damage/save/pool được kiểm trên actor thật. Chất lượng cân bằng cảm nhận ở cuối Endless vẫn cần người chơi trải nghiệm thêm.
