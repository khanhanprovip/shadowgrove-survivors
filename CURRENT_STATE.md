# Hiện trạng Shadowgrove Survivors

Đồng bộ ngày 01/01/2027 sau khi thay màn 1 bằng Tutorial. Mã gameplay đã build/kiểm thử: `d09c044ff88ee0b6479dbb3e5dea594284da477d`. Cập nhật tài liệu không thay gameplay hoặc tạo thêm kết quả kiểm thử.

## Mười màn và tiến trình

| Màn | Tên | Chế độ và điều kiện |
| --- | --- | --- |
| 1 | Lối Rễ Cổ | Tutorial bảy bài học, không boss; xác nhận hoàn thành mở màn 2 |
| 2 | Phế Tích Nguyệt Ảnh | Survival 300 giây rồi hạ Ảnh Hồn Nhật Thực |
| 3 | Đầm Rễ Chìm | Survival 300 giây rồi hạ Cổ Vương Gai |
| 4 | Mỏ Tàn Hỏa | Survival 300 giây rồi hạ Huyết Nguyệt Đao Phủ |
| 5 | Khe Băng Vĩnh Dạ | Survival 300 giây rồi hạ Ai Nữ Băng Sương |
| 6 | Làng Giếng Đen | Survival 300 giây rồi hạ Tiên Tri Vực Thẳm |
| 7 | Thành Lõi Đồng | Survival 300 giây rồi hạ Ảnh Hồn Nhật Thực |
| 8 | Thánh Đường Huyết Nguyệt | Survival 300 giây rồi hạ Huyết Nguyệt Đao Phủ |
| 9 | Vực Sao Tắt | Endless; mở sau màn 8, đủ 1.200 giây sinh tồn mở Boss Rush, không tự kết thúc |
| 10 | Điện Nhật Thực | Boss Rush; mười lựa chọn đầu trận, vòng boss vô hạn |

Màn 2–8 mở tuần tự sau chiến thắng màn trước. Đồng hồ sinh tồn không tăng trong pha boss, pause hoặc chọn kỹ năng. Mỗi màn thường chỉ có một boss cuối, HP 600/công 30. Công thức tăng 30% trong CampaignRules giữ cho lượt boss tiếp theo/tương thích; không tạo ba lượt boss trong màn hiện hành.

Tutorial: đi đủ ba đơn vị qua input → lướt thật → hạ quái luyện tập bằng tự đánh → nhặt EXP/chọn nâng cấp → chạm rương được đánh dấu nhận 50 vàng → pause/resume → bấm Hoàn thành. Không thắng theo timer, không sinh wave thường hoặc boss. Lưu/tải giữ bài học và mục tiêu. Checkpoint Survival màn 1 có từ trước Tutorial tiếp tục theo luật cũ của lượt đó; chơi mới/chơi lại vào Tutorial. Giữ vàng, bậc đã mua và mở khóa cũ.

## Nhân vật và quái

Ba nhân vật thật: Rowan cận chiến tầm 2,2, Lyra pháp sư tầm 7, Kael cung thủ tầm 10,5. Mỗi người có một nội tại cố định và vũ khí độc quyền tự đánh, năm bậc; kỹ năng chung vẫn có thể xuất hiện. Không đánh khi thiếu mục tiêu hợp lệ trong tầm. Lyra bay; Kael lướt lùi và bắn trả.

Ba lượt lướt hiển thị từng ô, hồi tuần tự sau trì hoãn một giây; khoảng 2,2 giây hồi một lượt. Save giữ thang năng lượng 0–100 nội bộ. Lên cấp hồi đầy HP nếu còn sống; load giữ HP đã lưu.

Quái thường có HP cơ sở 30. Lúc sinh: HP = làm tròn[30 × (1 + 0,10t + 0,002t²) × (1 + 0,05(m−1))], t là phút sinh tồn không tính boss, m là màn 1–8; Endless dùng m=8. Tinh anh gấp ba HP; công tăng 6%/phút từ công cơ sở; tốc chạy tăng tối đa 20%. Có chín loại quái theo màn và ba loại đệ theo boss. Trần chung 40 địch, tối đa hai lượt sinh mới/frame; không hiểu 30/90 là HP cố định suốt trận.

## Boss

Năm boss, mỗi con năm chiêu theo chủ đề. Endless/Boss Rush rút đủ năm loại trước khi xáo lại; HP theo lượt gặp 300, 600, 900… không đặt lại khi hết bộ. Endless gọi boss ở các mốc 300 giây MatchSeconds; mở Boss Rush dùng SurvivalSeconds riêng, loại trừ pha boss.

Boss Rush không sinh wave thường. Mười lựa chọn ban đầu cấp thẳng tới cấp 11. Theo code hiện tại, boss đầu vào màn xuất hiện sau mười lựa chọn; khoảng nghỉ năm giây áp dụng giữa các boss sau khi chọn xong thưởng. Đây là mô tả code hiện có, không phải thay đổi thiết kế trong đợt đồng bộ tài liệu.

Encounter mới đưa cả người chơi và boss tới trung tâm an toàn; load encounter đang có không dịch chuyển lại. Dọn quái/đạn quái khi vào boss. Cổ Vương Gai, Huyết Nguyệt Đao Phủ, Tiên Tri Vực Thẳm gọi đệ riêng mỗi 15 giây chiến đấu: snapshot 10% HP tối đa/20% công của chủ lúc gọi, không thưởng, biến mất khi chủ chết, chịu trần 40 chung.

Vùng báo chiêu mờ hiện ít nhất 0,8 giây trước sát thương, khớp hình dạng/hướng. Giữ VFX riêng, không dùng nhãn tên chiêu riêng. Có banner/màn xuất hiện và tên màu trên thanh máu. Hạ boss nhận năm cấp và 500 vàng; chỉ ngân hàng hóa phần chưa ghi để tránh cộng lặp.

## Giao diện và lưu dữ liệu

Hướng Khế Ước Nhật Thực, nền Camp; Sanctuary giữ làm đối chiếu. Roster hai cột có cuộn/bảng chi tiết, mở rộng bằng cấu hình; fixture 12 thẻ không phải 12 nhân vật sản phẩm. Font Be Vietnam Pro hỗ trợ VI/EN. HUD có HP, EXP/số/%, ba ô lướt, mục tiêu, vàng/kill, minimap và kỹ năng xếp trái sang phải/trên xuống dưới. Pause có kỹ năng/chỉ số, cài đặt trong trận và xác nhận thao tác. Restore Defaults tính theo máy; giữ lựa chọn thủ công đã lưu.

Lưu và về menu qua xác nhận. Tiếp tục mở checkpoint trong pause, giữ trạng thái sân/chủ/đích/hazard; vàng, nâng cấp vĩnh viễn và mở khóa có dữ liệu riêng. Hazard boss cũ thiếu hình học bị bỏ riêng và thông báo; không dựng vùng sát thương mặc định. Không xóa save thật để demo.

## Phiên bản và minh chứng

- Unity 6000.3.21f1, scene Initialization, Windows x64 offline.
- Build Tutorial: 193 tệp runtime, 3.344 đầu vào build đã đối chiếu.
- Assembly SHA-256: `c42f9f4fcf4c8058d9e6d1a98c3a80dc32d7f8954504f3a7e0bd927a24662d73`.
- [QA hiện hành](Tools/UnityHarness/QA_CURRENT.md): 19 lượt suite/2.449 assertions PASS; không suy ra mọi suite đã chạy lại.
- Báo cáo: chính 94 trang, QA 7 trang; 57 hình, 43 bảng, 100 tham chiếu trang. VPP: 42 sơ đồ native, gồm 37 UML/năm sơ đồ hỗ trợ.
- Bộ tổng hợp: `F:/Do_An_KT/tong hop do an tn`, không ZIP. Source export có thể thêm tài liệu sau build; tra riêng buildSourceCommit/documentationCommit, không gán binary cũ cho commit tài liệu mới.

## Lịch sử và giới hạn

90/120 giây, 30 kill cho map sản phẩm, tám campaign, 15 phút/ba boss, boss chỉ ở Endless, không cảnh báo sàn, selector ba thẻ cố định và nền Sanctuary là các mô tả đã thay thế. Giữ QA cũ theo phiên bản. KillTarget vẫn có mã/fixture tương thích, không có trong mười màn bàn giao.

Chưa có slide/video mới, profiler dài hạn, đánh giá nghe đầy đủ, chơi tay trọn các campaign/Endless trên nhiều máy hoặc thử mọi save lịch sử. Cảnh báo ComputeBuffer lúc thoát vẫn trong log. Đối chiếu CLO là phân tích minh chứng, không phải điểm chấm/xác nhận được bảo vệ; trọng số và phiếu ký do khoa/GVHD quyết định.
