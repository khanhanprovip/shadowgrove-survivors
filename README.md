# Shadowgrove Survivors

![Shadowgrove Survivors](Media/ShadowgroveLogo.png)

Đồ án Unity 2D thuộc thể loại survivors roguelike, chủ đề rừng cổ. Phiên bản được duy trì bởi [khanhanprovip](https://github.com/khanhanprovip), phát triển từ Survivors Roguelike Kit của Roo-Roo-Roo.

**Hiện trạng:** [CURRENT_STATE.md](CURRENT_STATE.md) ghi luật chơi, UI, dữ liệu và phạm vi kiểm chứng sau Tutorial. Tài liệu có ngày trong tên là bằng chứng của phiên bản được ghi, không thay luật hiện hành.

![Gameplay Windows](Media/ShadowgroveGameplay.png)

Ảnh Media minh họa quá trình phát triển; ảnh Tutorial và log của đúng binary nằm trong bộ bàn giao cục bộ.

## Nội dung hiện có

- Ba nhân vật Rowan, Lyra, Kael; nội tại cố định và vũ khí tự đánh độc quyền năm bậc. Chỉ đánh khi có mục tiêu hợp lệ trong tầm. Rowan chém tầm 2,2; Lyra bắn cầu tầm 7; Kael bắn tên tầm 10,5.
- Mười màn: Tutorial không boss ở màn 1, bảy Survival campaign ở màn 2–8, Endless màn 9, Boss Rush màn 10. Hoàn thành bảy bài Tutorial và bấm Hoàn thành để mở màn 2.
- Campaign đủ 300 giây sinh tồn rồi hạ một boss 600 HP/30 công mới thắng/mở màn sau. Đồng hồ sinh tồn loại trừ pha boss, pause và chọn kỹ năng.
- Endless gọi boss mỗi 300 MatchSeconds; đủ 1.200 SurvivalSeconds không tính boss mở Boss Rush, trận vẫn tiếp tục. Boss Rush có mười lựa chọn ban đầu, không có wave thường và đánh boss vô hạn; nghỉ năm giây sau chọn thưởng giữa các boss.
- Năm boss/mỗi boss năm chiêu; Endless/Boss Rush xáo đủ năm loại trước khi lặp, HP 300/600/900… theo lượt gặp. Có animation, màn xuất hiện, tên màu/thanh HP và cảnh báo vùng trúng đòn mờ ít nhất 0,8 giây trước sát thương.
- Quái cơ sở 30 HP/tinh anh gấp ba, tăng theo thời gian/màn; chín loại quái theo màn, ba loại đệ theo boss. Đệ snapshot 10% HP/20% công, gọi mỗi 15 giây, không thưởng và biến mất khi chủ chết. Trần chung 40 địch, tối đa hai lượt sinh mới/frame.
- Ba lượt lướt hồi tuần tự; Rowan lao chém, Lyra dịch chuyển, Kael lùi/bắn trả. Lyra bay. Lên cấp hồi đầy HP nếu còn sống; load giữ HP đã lưu.
- UI VI/EN theo Khế Ước Nhật Thực, nền Camp, roster hai cột có cuộn/bảng chi tiết; HUD HP/EXP/ba lượt lướt, minimap, kỹ năng, chỉ số và cài đặt trong trận.
- Vàng/nâng cấp vĩnh viễn/mở khóa được lưu; Lưu và về menu/Tiếp tục phục hồi trạng thái sân. Rương cộng 50 vàng; boss thưởng năm cấp/500 vàng; giữ cơ chế chống ghi vàng lặp.

## Chạy dự án

1. Dùng Unity **6000.3.21f1** theo ProjectSettings/ProjectVersion.txt.
2. Mở bằng Unity Hub và chờ resolve package/Addressables.
3. Mở Assets/RGame/RoguelikeKit/Scenes/Initialization.unity, nhấn Play.

Built-in Render Pipeline và Unity Input System; giữ tệp .meta. WASD/mũi tên di chuyển; Space lướt; Esc pause; M mở rộng/thu nhỏ minimap.

## Kiểm thử và bàn giao

Xem [harness](Tools/UnityHarness/README.md), [Tutorial](Tools/UnityHarness/TUTORIAL.md), [checkpoint](Tools/UnityHarness/RUN_CHECKPOINT.md), [Boss Rush](Tools/UnityHarness/BOSS_RUSH.md), [QA hiện hành](Tools/UnityHarness/QA_CURRENT.md) và [đối chiếu minh chứng bảo vệ](Tools/UnityHarness/DEFENSE_EVIDENCE.md).

```powershell
./Tools/UnityHarness/harness.ps1 doctor
./Tools/UnityHarness/harness.ps1 verify --suites tutorial,tutorial-progress-read --timeout 420
```

Đợt Tutorial: **19 lượt suite/2.449 assertions PASS**, mã gameplay/build d09c044ff88ee0b6479dbb3e5dea594284da477d. Commit tài liệu sau đó không phải build mới. Không cộng QA lịch sử. `--suites all` chạy toàn bộ danh sách trong harness.py, gồm ca cũ/tương thích; không coi mọi ca là tiêu chí luật hiện tại.

Bộ giao cục bộ: F:/Do_An_KT/tong hop do an tn. Chạy MO_GAME.cmd; giữ toàn bộ 02_Demo/Windows-x64, không gửi riêng EXE. Có Word/PDF, VPP, mã nguồn/log; không ZIP. Build/cache/log/save/profile QA không lên Git.

## Nguồn gốc và giấy phép

- Mã nền: [Survivors Roguelike Kit — Roo-Roo-Roo](https://github.com/Roo-Roo-Roo/survivors-roguelike-kit).
- Giữ [MIT và bản quyền gốc](LICENSE); [UPSTREAM_README.md](UPSTREAM_README.md) lưu thông tin kit.
- Phần mở rộng gồm chế độ/tiến trình, nhân vật/kỹ năng, checkpoint, UI/bản địa hóa, tài nguyên và QA. Một số hình ảnh được tạo với công cụ AI rồi xử lý để tích hợp.
- Font, plug-in, DOTween và tài nguyên kế thừa giữ nguồn/giấy phép riêng; không tuyên bố toàn bộ là tự viết/tự vẽ.

## Giới hạn kiểm chứng

Chưa chơi tay trọn Tutorial/bảy campaign trên nhiều máy, chưa profiler dài hạn/nghe đầy đủ/thử mọi save lịch sử trên bản cuối. Cảnh báo ComputeBuffer khi thoát vẫn trong log. Chưa có slide/video mới. PASS một nhóm không chứng minh hết lỗi hoặc đủ điều kiện bảo vệ.
