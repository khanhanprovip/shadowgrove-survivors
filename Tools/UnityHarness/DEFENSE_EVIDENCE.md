# Đối chiếu minh chứng bảo vệ bản Tutorial

Đồng bộ ngày 01/01/2027 với [hiện trạng](../../CURRENT_STATE.md), hai báo cáo và [QA hiện hành](QA_CURRENT.md). Dùng nội dung CLO đã đọc từ bộ biểu mẫu cục bộ; chưa xác nhận đây là bộ/trọng số cuối cùng do khoa áp dụng. Đây là phân tích hồ sơ, không phải chấm điểm hoặc xác nhận được bảo vệ. Đợt này không chạy thêm game.

## Bản sản phẩm dùng để đối chiếu

- Gameplay/build: d09c044ff88ee0b6479dbb3e5dea594284da477d; Windows x64, Unity 6000.3.21f1, Initialization.
- Mười màn: một Tutorial không boss, bảy campaign năm phút rồi hạ boss, một Endless, một Boss Rush. Ba nhân vật thật.
- QA: 19 lượt suite/2.449 assertions PASS cùng assembly; 720p có năm lượt, 800p mười lượt, 1080p bốn lượt. Không cộng 35/9.991 hay 10/1.301 của các binary cũ.
- Báo cáo chính 94 trang, QA bảy trang; 57 hình/43 bảng, 100 tham chiếu trang đã kiểm. VPP 42 sơ đồ native, gồm 37 UML/năm sơ đồ hỗ trợ.
- Bản giao nằm trong tong hop do an tn, gồm báo cáo, demo, VPP, log, source export và hướng dẫn. Không ZIP, không profile QA/save thật trong runtime.
- Commit sửa tài liệu sau build được ghi riêng trong THONG_TIN_BAN_GIAO.json; không gán binary d09c044 cho commit tài liệu mới.

## Ma trận CLO và minh chứng

| CLO | Nội dung đối chiếu từ biểu mẫu | Minh chứng hiện hành | Phần còn cần hoàn thiện |
| --- | --- | --- | --- |
| CLO1 | Xác định đề tài, yêu cầu, ràng buộc | Phiếu nhiệm vụ bản lưu; chương 1–2 báo cáo; phạm vi Windows offline và CURRENT_STATE.md | GVHD xác nhận phiếu nhiệm vụ; slide dùng đúng bản Tutorial/bảy campaign |
| CLO2 | Phân tích chức năng, kiến trúc, thành phần/dữ liệu | Use Case, truy vết và chương 2–4; Tutorial mục 4.21/Phụ lục G; VPP chỉnh sửa được | Trình bày được luồng scene, runtime/config và profile/checkpoint; không dùng sơ đồ cũ thay bản VPP giao |
| CLO3 | Áp dụng phương pháp, thuật toán, mô hình; tính khả thi | ScriptableObject, Event Channel, Pool, Addressables; sinh quái/scaling, deck boss, checkpoint, TutorialMode và HeroRosterLayout | Bảng đóng góp cá nhân so với kit; giải thích quyết định, nguồn/giấy phép và AI hỗ trợ |
| CLO4 | Triển khai, thử nghiệm, diễn giải | Demo đủ 193 tệp; QA mục 8, báo cáo chính mục 6.6; 04_Kiem_thu, manifest/hash | Chơi tay trọn trận, profiler dài hạn/máy khác, nghe âm thanh; không suy PASS toàn game từ một nhóm |
| CLO5 | Tổ chức, phối hợp, hỗ trợ công việc | Git/lịch sử sửa, hướng dẫn vận hành; phạm vi một sinh viên | Hỏi GVHD cách áp dụng cho đồ án cá nhân; nhật ký/phản hồi thực tế. Không tạo người tham gia, giờ làm hoặc chữ ký; AI không phải thành viên sinh viên |
| CLO6 | Viết, trình bày, thảo luận và tiếp thu | Hai báo cáo cập nhật, mục lục hình/bảng, VPP và DAN_Y_DEMO_HIEN_HANH.md | Chưa có slide/video mới và bằng chứng diễn tập/hỏi đáp; cần tổng duyệt trên máy bảo vệ |

Không đổi các hàng thành điểm hoặc mức F/B/D/S/E. Trọng số CLO, điều kiện bảo vệ và phiếu ký thuộc khoa/GVHD. Biểu mẫu trắng trong Bieu_mau_tham_khao không phải phiếu đã được chấp thuận.

## Sản phẩm và việc còn thiếu

| Hạng mục | Trạng thái |
| --- | --- |
| Game, mã nguồn, build Windows | Có bản giao, GitHub và manifest. Cập nhật tài liệu không yêu cầu build lại vì đầu vào gameplay giữ nguyên |
| Báo cáo Word/PDF, UML VPP | Có, đã đồng bộ luật Tutorial; giữ lịch sử riêng |
| Hướng dẫn/demo | Có hướng dẫn chạy, dàn ý hiện hành, luật chế độ và lưu trận |
| Slide/video dự phòng | Chưa có bản mới trong bộ tổng hợp; không đánh dấu đã hoàn tất |
| Phiếu phê duyệt/nhật ký/M1/M2/phản biện | Chưa xác minh đủ chữ ký/chấp thuận; không tự điền thay |
| Cân bằng/hiệu năng/âm thanh | Có kiểm thử theo phiên bản; chưa có chứng cứ dài hạn trên nhiều máy; ComputeBuffer lúc thoát vẫn còn |
| Đóng góp và tài nguyên | Giữ MIT/nguồn kit, font và công cụ; cần hoàn thiện sổ tài nguyên/giấy phép cho toàn bộ asset |

## Dàn ý tổng duyệt và câu hỏi cần chuẩn bị

1. Giới thiệu vấn đề, ba nhân vật và phạm vi mười màn; nói rõ phần kế thừa/phát triển thêm.
2. Mở VPP giải thích một Use Case, kiến trúc và checkpoint; minh họa cấu hình ScriptableObject và Pool trong mã.
3. Chơi Tutorial thật, hoàn thành để mở màn 2. Demo một campaign đủ năm phút tới boss/kết quả nếu đủ thời gian. Nếu dùng fixture tăng tốc, phải nói rõ.
4. Lưu/xác nhận/menu/tiếp tục, kiểm HP/EXP/kỹ năng và trạng thái sân. Dùng profile demo riêng, không xóa save thật.
5. Trình bày bảng QA của đúng assembly, lỗi đã sửa và giới hạn. Không nói đã hết lỗi hoặc đã thử toàn bộ harness.
6. Chuẩn bị giải thích công thức quái, trần sinh, lịch boss, chống ghi vàng lặp, hồi máu khi level-up khác load, tương thích save, hitbox và nguồn tài nguyên.

Ưu tiên tiếp theo: xác nhận rubric/thời lượng với GVHD → làm slide → tổng duyệt liên tục trên bản cuối → đo hiệu năng/nghe âm thanh → ghi phản hồi thật. Chưa cần thêm nhân vật hoặc chế độ để sửa những thiếu sót về minh chứng.
