# Nguồn sprite Enemy Expansion

12 PNG được tạo bằng công cụ Image Generation tích hợp; ảnh gốc của công cụ được giữ ở thư mục generated_images của Codex. Bản dùng trong dự án được sao chép vào đây và `Assets/Resources/SGCreatures/Sheets/`, không để asset phụ thuộc vào thư mục ngoài dự án.

Prompt chung: một sprite sheet pixel-art 16-bit cho Unity 2D top-down dark fantasy, hướng phải ba phần tư, giới hạn palette, viền tối rõ, alpha thật, không chữ/lưới/cảnh/nền/bóng đổ. 4 cột × 3 hàng, cùng tỉ lệ và mặt đất: Idle 1–2; Run 1–4; Windup 1–2; Attack 1–2; Recovery 1–2. Chừa khoảng trống quanh tay/chân/vũ khí.

| PNG | Prompt nhân vật và động tác chính |
|---|---|
| seed | Gốc cây bò thấp phủ rêu/gai, mắt hạt sáng, chân rễ; co người rồi phóng gai |
| mirror | Tượng đá vỡ màu ngà/xám tím mang gương trăng bạc; nâng gương rồi phóng mảnh nguyệt |
| toad | Cóc bùn phủ nấm, bụng vàng lục; phồng bụng, nhảy, đáp và thu người |
| miner | Thợ mỏ xương đội mũ than, đèn đồng và cuốc nung đỏ; giơ cuốc rồi bổ |
| wolf | Sói gầy lông xanh than, bờm/đuôi tinh thể cyan; hạ vai, lấy đà, lao và đáp |
| lantern | Hồn áo choàng cầm đèn dầu tím, không chân; bay và đưa đèn ra phóng phép. Bản cuối dùng image-edit để bỏ hoàn toàn khói/nền xám, giữ ánh tím trong kính đèn |
| beetle | Bọ máy bốn chân, giáp đồng cong phía trước, lõi điện teal; mở giáp, phóng điện rồi đóng lại |
| priest | Tu sĩ áo đỏ/viền vàng cổ, tay xương cầm chuỗi ấn; niệm và quét tay tạo đường máu |
| star | Sao vỏ hắc diện thạch, mắt hổ phách, xúc tu tím; mở vỏ để gom quái |
| thornkin | Lính rễ nhỏ của Thorn Regent, vương miện cành vàng, vai rêu, lõi ngực trắng; vung nhánh rễ |
| harvestkin | Đệ xương áo đỏ của Crimson Harvester, sừng nhỏ, giáp xương và hái đỏ/ngà; quét hái |
| voidkin | Đệ mắt hổ phách của Abyss Oracle, xúc tu tím, vương miện và vòng vàng; mắt tụ phép rồi bắn |

`EnemyExpansionAuthoring.cs` dùng Unity Sprite Editor Data Provider để đặt rect/pivot và giữ sprite GUID theo tên. Rect lấy đủ silhouette liên thông (kể cả áo/vũ khí lấn sang khoảng trống ô bên cạnh), thêm viền trong suốt; không sửa pixel ảnh gốc hoặc cắt mất chi tiết. PPU theo chiều cao chuẩn từng loại, Point filter, không mipmap, cùng mặt đất. Kiểm tra 144 frame có alpha thân và viền trong suốt ở bốn mép.
