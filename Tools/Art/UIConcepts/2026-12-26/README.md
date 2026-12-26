# Shadowgrove Survivors — hai hướng UI để duyệt

Giai đoạn A. Mở `index.html` bằng trình duyệt để đổi hướng, chọn năm màn hình và chuyển VI/EN. Có thể bấm thử chọn nhân vật, nâng cấp, cài đặt, tạm dừng và hộp xác nhận. Tất cả thay đổi chỉ nằm trong bộ nhớ bản xem trước; không đọc/ghi profile hoặc save game.

## Khảo sát

- Mốc mã nguồn: `bc2ddb9a3a5c86d8051369302355b59241a10fd2`, Git sạch trước khi tạo đề xuất.
- Đã đọc AGENTS.md, ProjectVersion.txt và hướng dẫn UI của dự án. Unity hiện tại là **6000.3.21f1**, uGUI/TMP; đề xuất không nâng phiên bản hay thay hệ thống UI.
- Đã xem trực tiếp Forest, Logo, ba portrait, icon thuộc tính/kỹ năng, sprite Lyra bay, sprite quái và ảnh kiểm thử giao diện hiện có.
- Điểm cần cải thiện: quá nhiều panel cùng trọng lượng thị giác; màu mint dùng cả cho nhấn mạnh và trang trí; thông tin HUD dày ở các góc; marker chọn nhỏ; tiêu đề và mô tả dài dễ chạm biên; hình nền phía sau chữ cạnh tranh sự chú ý.
- `LanguageManager` còn một số mô tả luật 15 phút đã cũ. Mockup dùng luật được duyệt hiện hành: màn thường sinh tồn 5 phút rồi hạ boss. Chưa sửa mã sản phẩm trong giai đoạn này.

## Hai hướng

| Thành phần | Di Tích Lục Ngọc | Khế Ước Nhật Thực |
|---|---|---|
| Bố cục | Bất đối xứng; chân dung được chọn lớn, roster gọn | Đối xứng; ba nhân vật ngang hàng, cửa hàng dạng sổ hai cột |
| Palette | `#0D1915`, `#14241D`, `#3D5545`, `#C9AF73`, `#F1ECDE`, `#99C6A8` | `#111612`, `#191F18`, `#5D5337`, `#D2B16C`, `#EEE5CF`, `#A3B597` |
| Typography | Spectral Regular cho tiêu đề; Be Vietnam Pro cho nội dung | Be Vietnam Pro SemiBold/Regular |
| Chất liệu | Rừng nguyên bản, lá tối, đường viền mảnh, vàng cổ làm điểm nhấn | Thánh điện nhật thực, cạnh cắt, vàng trên đá tối |
| Tương tác | Nút chính vàng; lựa chọn có đường nhấn và marker | Thẻ cân đối; lựa chọn viền vàng, marker hình thoi |

Đề xuất **Di Tích Lục Ngọc**: tận dụng tốt nền và portrait hiện có, tạo phân cấp rõ giữa hình ảnh và thao tác. Có thể giữ cách căn hàng thông số của hướng Khế Ước Nhật Thực khi hoàn thiện.

Nguyên tắc chuyển động cho tích hợp sau duyệt: hover/nhấn 100–150 ms; mở panel khoảng 180 ms bằng opacity và dịch nhẹ; không cho chữ/icon co giãn; không rung hoặc chớp HUD. Chuyển động trang trí phải tiết chế, không che chiến đấu. Đây là chỉ dẫn thiết kế, chưa phải animation được kiểm chứng trong Unity.

## Nội dung và tài nguyên

Năm mockup mỗi hướng: menu chính, chọn nhân vật, nâng cấp vĩnh viễn, gameplay HUD, chọn kỹ năng. Modal xem trước gồm cài đặt, chọn màn, tạm dừng và xác nhận. Chưa có toàn bộ thiết kế hoàn chỉnh của mở rương, banner boss, thắng/thua hoặc tổng kết; các màn đó thuộc bước hoàn thiện sau khi duyệt hướng.

- Tài nguyên thật: `Assets/Resources/SGJade` (Forest, Logo, portrait, CurrencyCoin, GoldChest, Icons, Starters, Level0), `SGMotion/LyraFlight`, `SGCreatures/Sheets`.
- `prepare_data.py` chỉ đọc PNG và meta để dựng tọa độ sprite quái trong `data.js`; không sửa importer, scene, prefab hoặc animation.
- Be Vietnam Pro dùng trực tiếp font có sẵn trong `Assets/Resources/SGEclipse/Fonts`.
- Spectral Regular được bổ sung riêng cho đề xuất: [Google Fonts Spectral](https://github.com/google/fonts/tree/main/ofl/spectral), giấy phép OFL tại `assets/fonts/OFL.txt`. Có hỗ trợ tiếng Việt. Không thêm dịch vụ/tài khoản trả phí.
- Nền hướng B được tạo bằng công cụ image generation hiện có, lưu tại `assets/eclipse-sanctuary.png`, dùng Forest.png làm tham chiếu phong cách. Chỉ là tài nguyên đề xuất, chưa đưa vào Resources.

Yêu cầu tạo nền B: “Original landscape pixel-art environment for a Unity 2D dark fantasy game UI. Use the supplied Forest.png as style reference only. A symmetrical ruined forest sanctuary with a gold eclipse overhead, framing root pillars, dark black-green and charcoal stone, antique-gold accents, a low altar, and a spacious dark empty center for UI. No text, UI, logo, characters, watermark.”

Đã đối chiếu nội dung nhân vật với HeroLocalization/StarterWeaponProfile: Rowan hồi 1 HP/s; Lyra cầu bay nhanh hơn 12%; Kael di chuyển nhanh hơn 8%. Ví dụ Cầu Bóng Đêm cấp 3→4: sát thương 12, hồi chiêu 1.15→1.08 giây, tầm 7→7.5.

Ví mẫu **144 vàng, Máu tối đa 1/3, giá 180, thiếu 36** là dữ liệu minh họa hợp lệ theo PermanentBalance, không phải save thật. Nút thiếu vàng vẫn nhận bấm để hiện thông báo; đã tối đa thì vô hiệu hóa. Các mức thuộc tính trong trận và tiến độ mua chỉ dùng để trình bày.

Giữ tên 10 màn: Lối Rễ Cổ, Phế Tích Nguyệt Ảnh, Đầm Rễ Chìm, Mỏ Tàn Hỏa, Khe Băng Vĩnh Dạ, Làng Giếng Đen, Thành Lõi Đồng, Thánh Đường Huyết Nguyệt, Vực Sao Tắt, Điện Nhật Thực.

## Kiểm chứng mockup

Lượt cuối: `F:/Do_An_KT/_assistant_work/UIConcept_2026-12-26/review3/render-results.json`.

- **PASS 60/60**: 2 hướng × 5 màn × 3 độ phân giải (1280×720, 1280×800, 1920×1080) × VI/EN.
- Kiểm tra viewport và kích thước PNG đúng yêu cầu, font tải đủ, ảnh không thiếu, text không overflow/ra ngoài vùng, không có JavaScript exception.
- **PASS 20/20 thao tác chuột** ở 1280×720: mở cài đặt, chọn Kael, bấm nâng cấp khi thiếu vàng, mở pause, chọn kỹ năng; chạy cho cả hai hướng và hai ngôn ngữ. Kiểm tra `elementFromPoint` rồi gửi mouse input qua Chrome DevTools Protocol, không chỉ gọi callback.
- Đã xem trực tiếp các ảnh, chỉnh line-height Spectral cho dấu tiếng Việt, độ đặc nền của lựa chọn và kích thước sprite nhân vật trên HUD. 10 PNG cuối được lưu trong `captures/` để duyệt.
- Bộ dựng ảnh: `render_preview.py` / `render_preview.mjs`, dùng Chrome riêng và profile riêng. Ví dụ: `python Tools/Art/UIConcepts/2026-12-26/render_preview.py --all --output F:/Do_An_KT/_assistant_work/UIConcept_2026-12-26/new-review`.

**Chưa chạy**: kiểm thử UI trong Unity/Windows Player, animation, mọi nút/cuộn/dropdown ở cả ba độ phân giải, save/load và gameplay. Kết quả trên xác nhận prototype trình duyệt, không phải xác nhận bản game. Không khẳng định toàn bộ giao diện hết lỗi.

## Ranh giới bàn giao

Chỉ thêm thư mục đề xuất này. Không đổi Assets, gameplay, hitbox, chỉ số, kỹ năng, phần thưởng, tiến trình hoặc save. Không tạo build game hay ZIP. Chờ người dùng chọn hướng trước khi thực hiện giai đoạn B bằng Unity API; sau đó mới kiểm thử Windows Player và chụp ảnh thực tế.
