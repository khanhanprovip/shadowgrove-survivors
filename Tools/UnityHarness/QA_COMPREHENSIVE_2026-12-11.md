# QA toàn diện Shadowgrove Survivors — 11/12/2026

Kiểm thử từ Initialization bằng Unity 6000.3.21f1, build Windows x64, hồ sơ QA riêng. Mã gốc caf9eaf; mọi thay đổi có trước lượt này đã được giữ nguyên. Chỉ mute phiên game, giữ audio engine và âm thanh Windows.

Các lượt kiểm thử cuối chạy ngày 09/12/2026; ngày 11/12/2026 thu kết quả, đối chiếu hash và đóng gói bàn giao. Không giả định có lượt chơi mới khi chỉ kiểm tra lại artifact.

## Kết quả cuối

69 lượt suite Windows, 13576 kiểm tra PASS. Đủ 43 suite nền ở 1280×720, thêm các lượt hồi quy sau sửa bộ đo và bộ UI ở 1280×800 và 1920×1080. Các lượt trong bảng đều không FAIL/exception runtime/timeout và thoát 0. Harness: 11 unit test PASS. Các lượt FAIL và trước bản sửa sản phẩm không tính vào tổng PASS; bộ đo chuột mới có lượt riêng.

| Suite | Kích thước | Kết quả | Build kiểm thử |
|---|---|---|---|
| result-navigation | 1280x720 | PASS (113) | 20261209-215404-verify-29272 |
| permanent-save-failure | 1280x720 | PASS (23) | 20261209-215404-verify-29272 |
| permanent-write | 1280x720 | PASS (63) | 20261209-215404-verify-29272 |
| permanent-read | 1280x720 | PASS (66) | 20261209-215404-verify-29272 |
| animations | 1280x720 | PASS (126) | 20261209-215404-verify-29272 |
| ui-interactions | 1280x720 | PASS (120) | 20261209-215404-verify-29272 |
| result-navigation | 1280x720 | PASS (62) | 20261209-093540-verify-32752 |
| permanent-save-failure | 1280x720 | PASS (23) | 20261209-093540-verify-32752 |
| permanent-write | 1280x720 | PASS (63) | 20261209-093540-verify-32752 |
| permanent-read | 1280x720 | PASS (66) | 20261209-093540-verify-32752 |
| full-smoke-30 | 1280x720 | PASS (718) | 20261209-093540-verify-32752 |
| bosses | 1280x720 | PASS (620) | 20261209-093540-verify-32752 |
| menus | 1280x720 | PASS (70) | 20261209-093540-verify-32752 |
| backgrounds | 1280x720 | PASS (161) | 20261209-093540-verify-32752 |
| skills | 1280x720 | PASS (1531) | 20261209-093540-verify-32752 |
| ui | 1280x720 | PASS (408) | 20261209-093540-verify-32752 |
| survival | 1280x720 | PASS (14) | 20261209-093540-verify-32752 |
| killtarget | 1280x720 | PASS (14) | 20261209-093540-verify-32752 |
| endless | 1280x720 | PASS (13) | 20261209-093540-verify-32752 |
| animations | 1280x720 | PASS (126) | 20261209-093540-verify-32752 |
| hit-feedback | 1280x720 | PASS (33) | 20261209-093540-verify-32752 |
| skill-lifetime | 1280x720 | PASS (4) | 20261209-093540-verify-32752 |
| audio | 1280x720 | PASS (38) | 20261209-093540-verify-32752 |
| settings-write | 1280x720 | PASS (4) | 20261209-093540-verify-32752 |
| settings-read | 1280x720 | PASS (2) | 20261209-093540-verify-32752 |
| art | 1280x720 | PASS (19) | 20261209-093540-verify-32752 |
| combat-pickups | 1280x720 | PASS (93) | 20261209-093540-verify-32752 |
| survival-boundary | 1280x720 | PASS (7) | 20261209-093540-verify-32752 |
| balance | 1280x720 | PASS (39) | 20261209-093540-verify-32752 |
| pause-skills | 1280x720 | PASS (98) | 20261209-093540-verify-32752 |
| spawn-pacing | 1280x720 | PASS (9) | 20261209-093540-verify-32752 |
| enemy-cap | 1280x720 | PASS (14) | 20261209-093540-verify-32752 |
| run-save-write | 1280x720 | PASS (19) | 20261209-093540-verify-32752 |
| run-save-read | 1280x720 | PASS (122) | 20261209-093540-verify-32752 |
| run-save-modes | 1280x720 | PASS (370) | 20261209-093540-verify-32752 |
| run-save-bosses | 1280x720 | PASS (1046) | 20261209-093540-verify-32752 |
| campaign-bosses | 1280x720 | PASS (119) | 20261209-093540-verify-32752 |
| boss-rush | 1280x720 | PASS (175) | 20261209-093540-verify-32752 |
| level-heal | 1280x720 | PASS (279) | 20261209-093540-verify-32752 |
| hero-kits | 1280x720 | PASS (79) | 20261209-093540-verify-32752 |
| endless-boundary | 1280x720 | PASS (7) | 20261209-093540-verify-32752 |
| killtarget-burst | 1280x720 | PASS (15) | 20261209-093540-verify-32752 |
| audio-budget | 1280x720 | PASS (22) | 20261209-093540-verify-32752 |
| ui-interactions | 1280x720 | PASS (120) | 20261209-093540-verify-32752 |
| deep-modes | 1280x720 | PASS (96) | 20261209-093540-verify-32752 |
| confirmations | 1280x720 | PASS (36) | 20261209-093540-verify-32752 |
| readability | 1280x720 | PASS (144) | 20261209-093540-verify-32752 |
| eclipse-ui | 1280x720 | PASS (157) | 20261209-093540-verify-32752 |
| panel-layout | 1280x720 | PASS (250) | 20261209-093540-verify-32752 |
| result-navigation | 1280x800 | PASS (113) | 20261209-215404-verify-29272 |
| panel-layout | 1280x800 | PASS (250) | 20261209-215404-verify-29272 |
| ui | 1280x800 | PASS (408) | 20261209-215404-verify-29272 |
| ui-interactions | 1280x800 | PASS (120) | 20261209-215404-verify-29272 |
| confirmations | 1280x800 | PASS (36) | 20261209-215404-verify-29272 |
| skills | 1280x800 | PASS (1531) | 20261209-215404-verify-29272 |
| pause-skills | 1280x800 | PASS (98) | 20261209-215404-verify-29272 |
| eclipse-ui | 1280x800 | PASS (157) | 20261209-215404-verify-29272 |
| readability | 1280x800 | PASS (144) | 20261209-215404-verify-29272 |
| permanent-save-failure | 1280x800 | PASS (23) | 20261209-215404-verify-29272 |
| result-navigation | 1920x1080 | PASS (113) | 20261209-215404-verify-29272 |
| panel-layout | 1920x1080 | PASS (250) | 20261209-215404-verify-29272 |
| ui | 1920x1080 | PASS (408) | 20261209-215404-verify-29272 |
| ui-interactions | 1920x1080 | PASS (120) | 20261209-215404-verify-29272 |
| confirmations | 1920x1080 | PASS (36) | 20261209-215404-verify-29272 |
| skills | 1920x1080 | PASS (1531) | 20261209-215404-verify-29272 |
| pause-skills | 1920x1080 | PASS (98) | 20261209-215404-verify-29272 |
| eclipse-ui | 1920x1080 | PASS (157) | 20261209-215404-verify-29272 |
| readability | 1920x1080 | PASS (144) | 20261209-215404-verify-29272 |
| permanent-save-failure | 1920x1080 | PASS (23) | 20261209-215404-verify-29272 |

43 suite nền chạy trên build 20261209-093540-verify-32752. Sau đó chỉ bộ đo DatnResultNavigationRegression.cs được sửa để theo dõi bố cục ổn định, xác nhận raycast của module và cô lập chuột/bàn phím phần cứng trong Player QA. So sánh SHA-256 toàn bộ snapshot cho thấy không có file sản phẩm nào khác giữa các build. Build bàn giao là build mới nhất, đã chạy lại ca chuột ở cả ba kích thước và các hồi quy lưu/nâng cấp/animation/UI liên quan; bảng và manifest giữ riêng build của từng lượt. Không lấy lượt cũ để chứng minh bộ đo chuột vừa sửa.

## Lỗi sản phẩm đã sửa

**Mua nâng cấp vẫn trừ vàng/tăng cấp khi ghi save thất bại.** Tái hiện bằng nút mua thật, đặt đích lưu tạm thành thư mục trong profile QA. Ca permanent-save-failure trước sửa FAIL đúng điều kiện bảo toàn rank/gold (20261207-085032-verify-36180). Nguyên nhân: Upgrade mutate dữ liệu trước, gọi kênh void và bỏ kết quả ghi file.

SaveSystemSO nay thực hiện giao dịch theo đúng channel và AttributeSO: chỉ commit khi lưu thành công, rollback rank/vàng/snapshot nếu thất bại. UI chỉ tăng bậc và áp bonus sau commit; khi thất bại hiện thông báo VI/EN cho biết chưa trừ vàng và có thể thử lại. Giá, bonus, điều kiện thắng/thua và tiến độ đã mua không đổi. Ca chạy mới kiểm tra file cũ, số vàng/cấp/bonus, snapshot, thông báo và retry đúng một lần. Writer/read hai Player kiểm tra đủ 14 nâng cấp và số vàng sau cold startup, rồi kiểm tra bonus trên nhân vật thật.

## Điều chỉnh kiểm thử

- Reader cũ bỏ sót nội tại Recovery +1 của Rowan; chuyển sang Lyra để đo riêng bonus vĩnh viễn, không sửa gameplay để khớp test.
- Chuột QA giữ move/down/up qua các khoảng 80ms, chờ tọa độ nút ổn định và xác nhận raycast thực từ InputSystemUIInputModule trước nhấn. Log FAIL 800p cho thấy tọa độ cũ ở góc trái trên đã nhấn vào Forest_Shade; lượt khác có chuột phần cứng xen vào. Cô lập thiết bị native chỉ trong Player QA và khôi phục sau ca, không khóa chuột Windows. Ca mới kiểm Settings/Back/chọn nhân vật/màn, kết quả thắng/thua và Restart; không gọi onClick.Invoke.
- Full smoke chờ boss Rush hoàn tất màn xuất hiện trước khi kiểm mặt sàn. Đo vị trí giữa màn xuất hiện đã tạo FAIL sai; ca mới vẫn bắt buộc vị trí chiến đấu trên đất mở và đủ 30 tổ hợp.
- Death boss được lấy mẫu sprite/alpha trước khi encode PNG và theo dõi tới lúc trả pool, kể cả lựa chọn thưởng đã xong. Trước đó chụp ảnh trước có thể bỏ lỡ toàn bộ đoạn chết (0 mẫu). Ca mới vẫn bắt buộc clock tiến và hình/alpha đổi thật.
- Animation nhân vật kiểm thêm trạng thái render/color/property block và camera/culling ở từng tư thế, bên cạnh alpha pixel của sprite. Kết quả không chỉ dựa vào sprite khác null.
- Một lần helper QA dùng sai tên API GetLastRaycastResultForPointer đã bị compiler chặn; sửa thành GetLastRaycastResult theo package cài trong dự án. Build lỗi đó không được tính là đã thử game.

## Phạm vi đã kiểm tra

30 tổ hợp ba nhân vật × 10 màn; tám màn thường có kết quả thắng đúng; Survival 90/120s, KillTarget 30 kill, Survival boss cuối ở 3/5/8, Endless và Boss Rush. Boss: năm loại/25 chiêu, ngẫu nhiên theo túi đủ năm loại, lịch/HP/thưởng, banner, xuất hiện/animation/hướng/VFX/va chạm và pause. Có ca chết/chơi lại trước mục tiêu, chết trong pha boss, Boss Rush restart với 10 lựa chọn mới và không ngân hàng hóa vàng hai lần.

Menu, chọn nhân vật/màn/lobby, nâng cấp, cài đặt VI/EN qua hai Player, HUD, thẻ kỹ năng, rương, pause/đọc kỹ năng, các hộp xác nhận, kết quả, giới hạn quái/nhịp sinh, animation/hit feedback, âm thanh engine. Save/load qua hai Player và các chế độ/cả năm boss, cùng thử ghi ví thất bại, fallback checkpoint hỏng và chống dùng lại backup. Các ca QA có thể đệm HP/vàng hoặc nhảy đồng hồ để cô lập tình huống; không ghi các giá trị đó vào tài nguyên sản phẩm hay save thật.

## Bản giao và file

`F:\Do_An_KT\Build\ShadowgroveSurvivors_QA_2026-12-11`; chạy ShadowgroveSurvivors.exe. TestLogs chứa raw log/report/ảnh; không đóng gói hồ sơ QA. Đã đối chiếu SHA-256 của 3387 file nguồn và 193 file runtime sau sao chép. Manifest máy đọc: ComprehensiveVerification_2026-12-11.json.

File sản phẩm: SaveSystemSO.cs, PowerUpAttributeUpgrade.cs, PowerUpDescription.cs. File QA: DatnPermanentFailureRegression.cs, DatnPermanentPersistenceRegression.cs, DatnResultNavigationRegression.cs và meta; DatnRegression.cs, DatnFullSmokeRegression.cs, DatnBossRegression.cs, harness.py; báo cáo này và manifest. Scene/prefab/gameplay/art không sửa trong đợt này.

## Giới hạn

Đây là kết quả các ca được liệt kê, không phải cam kết game không còn lỗi. Chưa thử máy/GPU khác, tỷ lệ màn ngoài ba kích thước, tay cầm, hoặc đánh giá cảm nhận âm thanh vì game được mute. Chuột là MouseState qua Input System, không phải người bấm tay trên Windows. Probe pixel cô lập sprite với render state thật kết hợp kiểm camera/bounds, không chứng minh mọi tình huống bị VFX/quái che trong gameplay. Các boss sau dùng clock jump; mốc Endless đầu chạy thời gian mô phỏng thật tăng tốc, không chơi tay hàng chục phút. Các log giữ cả cảnh báo telemetry mạng/pool trùng và warning lỗi ghi file được cố ý gây ra trong QA; không coi warning đó là exception runtime.
