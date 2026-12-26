# Thiết kế quái và hiệu ứng 2D — Shadowgrove

Phạm vi: chín quái mới (tám màn thường + tinh anh Endless), ba đệ theo boss chủ. Giữ Built-in Render Pipeline, phong cách pixel art Rừng cổ, bảng màu theo từng màn, luật 5 phút và trần 40 quái.

## Nơi tham khảo và công cụ

| Nguồn | Dùng để làm gì | Cách áp dụng cho dự án |
|---|---|---|
| [Unity 6000.3 — Texture Sheet Animation](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-tex-sheet-anim-module) | Particle System phát từng khung của texture grid, có chế độ cả sheet hoặc một hàng | Phù hợp cho flipbook lửa, gai mọc, băng vỡ; dùng công cụ Unity đang có, cùng material/pool và sorting layer của trận |
| [Krita — Animation](https://docs.krita.org/en/user_manual/animation.html) | Timeline, onion skin, vẽ từng frame | Dùng để tinh chỉnh tay các cực trị của skill và frame chuyển tiếp; giữ alpha thật, pivot và palette ổn định |
| [Real Time VFX — bắt đầu học](https://realtimevfx.com/t/getting-started-in-real-time-vfx-start-here/3415) | Tổng hợp học liệu và breakdown particle/mesh/material | Học cách chia hiệu ứng thành chuẩn bị, tác động và tan biến; tham khảo phương pháp, không sao chép tài nguyên chưa có quyền |
| [Jasontomlee — sketchbook 2D/pixel VFX](https://realtimevfx.com/t/jasontomlee-sketchbook/15939) | Ví dụ hình dáng, nhịp và animation hiệu ứng pixel/stylized | Tham khảo cách tạo tương phản ở khoảnh khắc tác động, hướng chuyển động và silhouette |
| [Effekseer](https://effekseer.github.io/en/download.html), [plug-in Unity](https://github.com/effekseer/EffekseerForUnity) | Công cụ dựng particle và runtime tích hợp Unity | Là phương án nghiên cứu cho đợt VFX lớn hơn; chưa cài vào dự án, chưa xác minh tương thích Unity 6000.3.21f1 |

Đợt này dùng Image Generation có sẵn cho sprite, Unity Sprite Editor/Animator cho import và animation, cùng các texture VFX thật đã có trong dự án. Không thêm tài khoản, dịch vụ hay plug-in trả phí. Chưa thay toàn bộ 25 chiêu boss bằng flipbook mới.

## Quy trình đề xuất để skill đẹp hơn

1. Vẽ silhouette vùng ảnh hưởng trước, chốt hướng và thời điểm trúng đòn.
2. Tách ba nhịp: tụ lực có chuyển động cơ thể; khung tác động sáng/rõ nhất nhưng ngắn; phần dư thu nhỏ và tan nhanh.
3. Tạo flipbook khoảng 8–12 frame cho các chiêu quan trọng. Dùng ít lớp: một hình chính, một lớp tác động và ít hạt phụ. Giữ palette, tránh phủ khói trắng toàn màn.
4. Cảnh báo phải khớp vùng sát thương, không gây sát thương trong thời gian chuẩn bị. Với quái mới: đường bổ/điện/ấn máu, vùng đáp của Cóc, quạt chém của Tiểu Đao Phủ.
5. Hiệu ứng phải gắn đúng điểm phát (thân/tay/mắt), dễ thấy trên cả nền tối và sáng. Dùng sprite đầy đủ, không nhầm các mảnh của một texture thành các frame animation.
6. Pool hiệu ứng; giới hạn số quái cùng tụ chiêu và tổng hiệu ứng đang hoạt động; dọn khi chủ chết, trả pool hoặc về menu.
7. Kiểm tra ở kích thước gameplay thật, quay hai hướng, pause và save/load giữa chiêu; xem trực tiếp ảnh/video thay vì chỉ kiểm tra reference khác null.

## Bộ quái được tích hợp

| Màn | Quái | Hành vi |
|---|---|---|
| Lõi Rễ Cổ | Mầm Gai Bò | Lấy đà rồi phóng gai thẳng; nghỉ giữa các phát |
| Phế Tích Nguyệt Ảnh | Kẻ Mang Gương | Khóa hướng, giơ gương rồi bắn ba mảnh nguyệt hình quạt |
| Đầm Rễ Chìm | Cóc Bùn Độc | Báo vùng đáp, nhảy tới vị trí đã khóa, gây sát thương khi đáp và để lại bùn làm chậm |
| Mỏ Tàn Hỏa | Phu Mỏ Tro | Giơ cuốc rồi bổ khe lửa theo đường thẳng |
| Khe Băng Vĩnh Dạ | Sói Sương Băng | Đi vòng, hạ thân rồi lao; có khoảng nghỉ sau đòn |
| Làng Giếng Đen | Hồn Đèn Lạc | Bay, thả một lửa đuổi chậm; lửa tan khi chủ chết |
| Thành Lõi Đồng | Bọ Khiên Đồng | Khiên trước giảm 70% sát thương; mở giáp để bắn điện, có thể đánh sau lưng/lúc mở giáp |
| Thánh Đường Huyết Nguyệt | Tu Sĩ Huyết Chỉ | Niệm và vẽ đường ấn, kích hoạt sau cảnh báo |
| Vực Sao Tắt | Kẻ Nuốt Sao | Tinh anh gom tối đa bốn quái đang có thành đội hình; hạ chủ thì đội hình tản ra |

Boss Rush không sinh quái thường. Các lượt mới dùng cùng ngân sách sinh quái; sau 15 giây có cơ hội thay 24% lượt bằng quái của màn. Endless có thêm tinh anh sau phút đầu. Không cộng một luồng spawn riêng.

Đệ: Vệ Rễ Cổ (cành/rễ, lõi ngực và vương miện của Cổ Vương Gai); Tiểu Đao Phủ (xương, áo đỏ, lưỡi hái và chém quạt); Ấu Nhãn Vực Thẳm (mắt hổ phách, xúc tu tím, vòng vàng và đạn phép). Giữ triệu hồi mỗi 15 giây, HP bằng 10%/công bằng 20% boss tại lúc gọi, không rơi EXP/vàng và biến mất khi boss chết.
