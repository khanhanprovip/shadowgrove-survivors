# Endless và Boss Rush hiện hành

Đồng bộ với bản Tutorial ngày 01/01/2027; xem [hiện trạng chung](../../CURRENT_STATE.md) và [QA đã chạy](QA_CURRENT.md). Mô tả này thay luật tháng 11, không tạo thêm PASS.

Màn 1 Tutorial không boss. Màn 2–8 campaign cần 300 giây sinh tồn thường rồi hạ một boss theo chủ đề mới thắng. Màn 9 Endless giữ wave thường/boss ở các mốc 300 MatchSeconds; đạt 1.200 SurvivalSeconds không tính pha boss mở màn 10 Boss Rush mà không kết thúc trận.

Boss Rush không có wave thường, mười lựa chọn đầu cấp thẳng tới cấp 11. Theo code hiện tại, boss đầu vào màn xuất hiện khi chọn xong; nghỉ năm giây áp dụng giữa các boss sau khi chọn xong toàn bộ thưởng. Vòng boss vô hạn, chỉ thua khi người chơi chết.

Endless/Boss Rush xáo đủ năm loại trước khi lặp, không lặp liền giữa hai bộ; HP 300 × số thứ tự encounter (300, 600, 900…), không đặt lại khi hết bộ. Campaign dùng một boss cuối 600 HP/30 công. Encounter mới đưa cả người chơi/boss về trung tâm an toàn; resume không dịch chuyển encounter đang có.

Hạ boss nhận năm cấp/500 vàng, lựa chọn được xếp hàng. Level gain hồi đầy HP cho người còn sống; load giữ HP đã lưu. Ngân hàng hóa phần vàng chưa ghi để tránh cộng lặp.

Cổ Vương Gai, Huyết Nguyệt Đao Phủ, Tiên Tri Vực Thẳm gọi đệ riêng mỗi 15 giây chiến đấu: snapshot 10% HP tối đa/20% công của chủ, không thưởng, biến mất khi chủ chết. Không giới hạn riêng ba đệ; dùng trần chung 40 địch.

Mỗi boss có năm chiêu theo chủ đề, animation/banner/màn xuất hiện riêng. Chuyển động chuẩn bị và vùng cảnh báo mờ khớp hình/hướng ít nhất 0,8 giây trước sát thương; luật cũ không cảnh báo sàn đã bỏ. VFX dọn khi boss chết/rời trận; tên/thanh HP không lật theo sprite.

[Checkpoint](RUN_CHECKPOINT.md) giữ boss, deck, encounter, đệ, đạn, hazard và owner/target. Hazard cũ thiếu hình học bị bỏ riêng và thông báo; giữ trạng thái còn lại.

Các suite boss-rush, campaign-bosses, bosses, boss-readability, level-heal, hero-kits, endless-boundary, expansion-endless và run-save có phạm vi khác nhau. Đọc report/fixture trước khi dùng; có suite không nghĩa đã chạy lại trên binary Tutorial. Danh sách 19 lượt hiện hành và giới hạn ở QA_CURRENT.md. Raw build/log/profile không lên Git.
