# Cửa hàng, vàng, địa hình và tầm chiêu boss — 11/12/2026

Bản Windows x64 tạo bằng Unity 6000.3.21f1 từ Initialization. Baseline Git d1e200a; giữ toàn bộ tiến độ/save thật, chỉ dùng profile QA riêng và mute phiên game.

## Cửa hàng và biểu tượng

- Thiết kế lại phần ví vàng, mô tả nâng cấp, tổng bonus hiện tại → bậc tiếp theo; 14 thẻ dùng vùng bấm đầy đủ và hiển thị bậc đã mua.
- Icon đồng vàng chung trong ví, giá nâng cấp, HUD và tổng kết. CurrencyCoin được cắt từ tài nguyên thật của kit bằng Unity API; giữ alpha, Point filter, không mipmap. Tools/Art/ShopTerrainAuthoring.cs tái tạo asset.
- Khi tối đa: ẩn icon giá, nút ghi ĐÃ TỐI ĐA/FULLY UPGRADED và không mua tiếp được. Thiếu vàng vẫn bấm để nhận thông báo cụ thể; giữ giao dịch mua và xử lý lỗi lưu cũ.
- Thay hình thoi/vòng tròn ở cửa hàng, màn tải và kết quả bằng biểu tượng cây cổ thụ/nhật thực; màn chuẩn bị dùng khung Panel.

## Địa hình của 10 map

Nguyên nhân vùng gần đen là lớp địa hình không đi được của StageLayout dùng texture nền nhân với màu chỉ 0,12–0,25. Không phải mất texture. Nâng độ sáng texture vùng chặn và thêm viền theo màu vật liệu bằng một mesh/bản đồ. Giữ nguyên hình học, collider, flood/navigation và world revision của save.

Suite backgrounds vào đủ 10 map, kiểm tra nền, bounds, liên thông, viền, di chuyển, pause và icon vàng. Ảnh terrain-edge-07.png chụp lại đúng kiểu góc nhà thờ đã báo lỗi, giữ nhân vật trong khung hình.

## Chiêu boss

- Bán kính và chiều dài vùng đánh tăng 50%; vòng quỹ đạo 2,8 → 4,2; bề dày vòng sát thương tăng cùng tỷ lệ.
- Đạn giữ tốc độ cũ, tăng thời gian bay 50% để tăng tầm. VFX nhận đúng thông số vùng sát thương.
- Sát thương dùng hệ số 1,3 từ 8, làm tròn theo hệ thống HP nguyên (10 trước giáp). Không đổi HP boss, thưởng, lịch xuất hiện hoặc vòng xáo trộn.
- Ảnh quan sát chiêu có thể hiển thị 100.000 HP của fixture QA để xem đủ animation; HP sản phẩm được đo trước khi tăng độ bền riêng của ca kiểm thử.
- Giữ ẩn các hình cảnh báo trước chiêu; giữ nhịp chuẩn bị bằng animation và hiệu ứng khi đòn đã kích hoạt. Banner boss xuất hiện vẫn tồn tại.

## Tổng kết vàng cuối ván

Màn thắng/thua hiển thị riêng vàng kiếm được trong ván từ GlobalConfig.CurrentGetGold, gồm thưởng boss đã nộp vào ví trước đó. Không dùng tổng ví và không cộng thưởng thêm khi dựng giao diện. Kiểm tra thắng nhận 500 vàng và thua Boss Rush với fixture 37 vàng, thao tác chơi lại/về menu không nộp hai lần.

## Kiểm chứng cuối

| Suite | Độ phân giải | Kết quả | Kiểm tra |
|---|---|---|---:|
| panel-layout | 1280x720 | PASS | 368 |
| ui | 1280x720 | PASS | 408 |
| backgrounds | 1280x720 | PASS | 200 |
| result-navigation | 1280x720 | PASS | 131 |
| bosses | 1280x720 | PASS | 612 |
| permanent-save-failure | 1280x720 | PASS | 23 |
| run-save-bosses | 1280x720 | PASS | 1063 |
| panel-layout | 1280x800 | PASS | 368 |
| ui-interactions | 1280x800 | PASS | 120 |
| result-navigation | 1280x800 | PASS | 131 |
| panel-layout | 1920x1080 | PASS | 368 |
| ui-interactions | 1920x1080 | PASS | 120 |
| result-navigation | 1920x1080 | PASS | 131 |

Tổng: 13 lượt suite, 4043 kiểm tra PASS; 11 unit test harness PASS. Các lượt cuối không FAIL, exception runtime, timeout hoặc mã thoát khác 0. Đã xem trực tiếp ảnh giao diện và địa hình render từ build.

Ca result-navigation đầu tiên FAIL do đoạn QA mới đọc tổng kết Boss Rush trước khi nhân vật chết. Sửa thời điểm đo sang sau khi GameOver xuất hiện, rồi chạy lại từ build mới. Lượt FAIL được giữ trong TestLogs/BeforeFix, không tính vào tổng PASS.

## File thay đổi

- Assets/Scripts/UI/ForestUI.cs, ForestLobby.cs, JadeVisualDetails.cs: bố cục, logo, tiền tệ và tổng kết.
- Assets/RGame/RoguelikeKit/Scripts/UI/MainMenu/PowerUp/PowerUpDescription.cs: tổng bonus và trạng thái mua/tối đa.
- Assets/Scripts/Trial/TrialController.cs: truyền tổng vàng của ván vào màn kết quả.
- Assets/Scripts/World/StageLayout.cs: chất liệu vùng chặn và viền địa hình.
- Assets/RGame/RoguelikeKit/Scripts/Game/Enemy/BossBrain.cs, BossHazard.cs: tầm, sát thương và VFX khớp vùng đánh.
- Assets/Resources/SGJade/CurrencyCoin.png và meta; Tools/Art/ShopTerrainAuthoring.cs: asset và authoring.
- DatnBossRegression.cs, DatnPanelLayoutRegression.cs, DatnRegression.cs, DatnResultNavigationRegression.cs: kiểm tra hồi quy và bằng chứng mới.

## Bàn giao và giới hạn

Build: `F:\Do_An_KT\Build\ShadowgroveSurvivors_UI_Map_Boss_2026-12-11/ShadowgroveSurvivors.exe`. Log và ảnh: `TestLogs` cạnh exe. Manifest: `build-manifest.json`. Đối chiếu SHA256 3392 file nguồn và 193 file runtime, xác nhận bản giao trùng bản đã kiểm thử. Không đóng gói profile QA, cache Unity hay save thật.

Đây là kiểm thử tự động có xem ảnh, chưa phải lượt chơi tay dài để đánh giá độ khó sau khi tăng tầm/sát thương boss. Âm thanh được mute theo yêu cầu nên chưa đánh giá cảm nhận âm lượng. Không khẳng định toàn bộ game hết lỗi.
