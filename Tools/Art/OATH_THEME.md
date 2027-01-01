# Khế Ước Nhật Thực — UI được duyệt

Tài liệu ghi thiết kế Oath ban đầu; phần roster/nền đã được cập nhật bởi [HERO_ROSTER.md](HERO_ROSTER.md). Hiện trạng chung nằm ở [CURRENT_STATE.md](../../CURRENT_STATE.md).

Người dùng chọn hướng 2 từ `UIConcepts/2026-12-26` để tích hợp vào Unity. Mốc trước tích hợp: `70595e4`.

## Hệ thống trình bày

- uGUI/TMP hiện có, Unity **6000.3.21f1**. Giữ nguyên callback, prefab và luồng chức năng gốc.
- Màu: than xanh `#111612`, mặt đá `#191F18`, viền `#5D5337`, vàng cổ `#D2B16C`, ngà `#EEE5CF`, chữ phụ `#A3B597`.
- Be Vietnam Pro Regular/SemiBold dùng font TMP đã có, hỗ trợ tiếng Việt. Giữ atlas khi build.
- `Resources/SGOath`: nền hiện hành Camp, giữ Sanctuary để đối chiếu; Panel/Button/Card/Primary có góc cắt và viền chín lát. `OathThemeAuthoring.cs` import/tạo lại các tài nguyên này qua Unity API. Bản SGJade cũ và toàn bộ mockup vẫn giữ nguyên.
- `ForestUI` tiếp tục là thành phần dùng chung cho nút, panel, tiền vàng, nhãn song ngữ, scrollbar và thông báo. Không đặt một lớp giao diện độc lập đè lên những nút cũ.

## Bố cục

- Menu đối xứng, logo giữ tỷ lệ, nhóm hành động ở trung tâm, thương hiệu và ngôn ngữ trên cùng.
- Chọn nhân vật: roster hai cột có cuộn và khung chi tiết riêng. HeroRosterLayout quản lý viewport/grid/detail; OathHeroGrid giữ kích thước thẻ. Ba nhân vật sản phẩm vẫn là Rowan/Lyra/Kael.
- Cửa hàng: 14 nâng cấp ở hai cột/bảy hàng, rank đã mua, phần chi tiết và so sánh ở bên phải; ví và giá dùng cùng CurrencyCoin. Giữ cơ chế thiếu vàng/đã tối đa/lỗi lưu.
- Chọn màn và màn chuẩn bị: nền Camp, tên màn đã duyệt, preview và khóa/tiến trình hiện có.
- HUD: portrait, tên/cấp, HP, ba lượt lướt và EXP nằm trong cụm trái trên; timer giữa trên; minimap bên phải; kỹ năng xếp hàng từ trái sang phải ở dưới giữa.
- Cài đặt menu/trong trận, pause/kỹ năng/thông số, xác nhận, mở rương, loading, banner boss và kết quả sử dụng cùng palette, font và bề mặt mới. Giữ màu định danh của từng boss, thanh máu và các dữ liệu tổng kết/vàng thật.
- Bảng chọn kỹ năng có nền che riêng đủ đậm để không thấy chữ pause phía sau. Nhãn lướt không xuống dòng. Nút chính bị vô hiệu hóa vẫn phải đọc được.

## Kiểm chứng và ranh giới

`oath-ui` là ca kiểm thử bổ sung trong harness: asset/palette/font, menu, ba nhân vật, cửa hàng hai cột, raycast và nội dung mục tiêu VI/EN theo chế độ (Tutorial ở màn 1, 5 phút/boss ở màn 2–8). Dùng các ca `ui`, `skills`, `panel-layout`, `pause-lock-layout`, `expansion-ui`, `expansion-settings-read`, `confirmations`, `result-navigation`, `eclipse-ui` để hồi quy các luồng liên quan.

Các ảnh đầu trong Editor được chụp lại bằng Game View **1280×720 cố định**: cửa sổ batch-mode ban đầu có tỷ lệ dọc nên ảnh tự co kéo không hợp lệ cho đánh giá thiết kế. Không sử dụng những ảnh đó làm bằng chứng chất lượng.

Trong lượt Windows đầu, kiểm thử Oath đọc nhãn quá sớm ngay sau đổi locale. Đã sửa fixture chờ nội dung thực tế và chờ theme/grid của cửa hàng hoàn tất. Các kiểm tra nội dung và raycast vẫn giữ nguyên. Ảnh Windows cũng phát hiện nhãn lướt bị ngắt dòng và nền chọn kỹ năng còn lộ chữ bên dưới; bản sửa đặt NoWrap/autosize cho nhãn và dùng WhiteSprite làm lớp che.

Rà ảnh tiếp theo phát hiện các dấu chọn cửa hàng được tạo ở trạng thái bật cho mọi ô. Chỉ thuộc tính đang chọn mới bật dấu; giữ mặc định chọn Sức mạnh của cửa hàng. `oath-ui` chờ mô tả/giá khởi tạo, rồi kiểm chọn luân phiên bằng pointer thật và đối chiếu cả dấu chọn lẫn nội dung. Lớp che bảng kỹ năng dùng alpha 1 để che hoàn toàn chữ pause, thay vì còn nhìn thấy chữ qua lớp alpha 0,99.

Ca `run-save-write` từng đặt boss cách Lyra 4 đơn vị rồi chờ 0,14 giây; hurtbox lớn có thể nhận cầu và trả đạn về pool trước lúc lưu. Các kỹ năng khác làm phép kiểm `SkillBase` quá rộng vẫn đạt. Fixture đặt boss cách 6 đơn vị trong tầm đánh và yêu cầu đúng `ToNearestSkill` còn hoạt động lúc pause; phép kiểm key trong checkpoint và đối chiếu qua tiến trình mới vẫn giữ nguyên. Không sửa logic lưu để xử lý lỗi fixture này.

Rà ảnh độc lập phát hiện nhãn cài đặt menu EN còn tên khóa `MasterVolume`/`ShowDamageText`; phần theme thay các nhãn này bằng câu chữ VI/EN dễ đọc và tắt binding cũ trên đúng nhãn. Legend minimap đổi locale mỗi frame, còn topology/marker vẫn 10 Hz. Ảnh xác nhận kết quả chờ layout và raycast sẵn sàng; ca EXP chụp HUD khi gameplay hiển thị thay vì để menu pause che thanh cần kiểm tra.

Chưa thay gameplay, hitbox, giá/chỉ số, phần thưởng, điều kiện thắng, tiến trình hoặc định dạng save. Kiểm thử bằng profile QA riêng, mute riêng game. Bản Windows bàn giao để thư mục riêng, không ZIP.

Kết quả xác nhận cuối, đường dẫn build/log và các giới hạn được ghi trong báo cáo kiểm thử của lượt bàn giao.
