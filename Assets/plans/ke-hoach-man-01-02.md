# Kế hoạch triển khai Màn 1 và Màn 2

## Mục tiêu và phạm vi

Tạo hai giao diện Unity: **Khởi đầu** và **Mở đầu cốt truyện**. Luồng mong muốn: menu → danh sách ảnh → Loading → Map 1. Map 1 chưa có scene thật; không tạo scene giả, không làm gameplay trong kế hoạch này.

Nguồn: [Màn 1](man-01-khoi-dau.md), [Màn 2](man-02-mo-dau-cot-truyen.md), [tổng quan](map.md). Ưu tiên điện thoại màn ngang; nền tảng Android/iOS chưa chốt.

## Thiết kế

### Màn 1 — Khởi đầu

- Tên/logo Cat Knight và nhóm **Bắt đầu game**, **Cài đặt**, **Thoát** nằm giữa-bên trái; nút âm thanh góc trên phải.
- Bắt đầu mở Màn 2. Cài đặt và nút âm thanh mở cùng bảng, gồm mute, âm lượng nhạc và hiệu ứng âm thanh (SFX).
- Thoát mở xác nhận **Hủy / Thoát**. Cách thoát thật tùy nền tảng được chốt; không coi thoát trong Editor là kiểm thử thiết bị.
- Bố cục thích ứng màn ngang, safe area; các asset chưa cung cấp phải phân biệt với mỹ thuật cuối.

### Màn 2 — Mở đầu cốt truyện

**Trạng thái:** Màn 2 đã nối `StoryIntrov2` và có mảng `Arr` trên controller; chờ người dùng nhập nội dung, scene Map 1 và nghiệm thu mỹ thuật. Màn 1 đã hoàn thành: không sửa scene, prefab, script, asset hoặc chức năng liên quan Màn 1 nếu chưa được chủ dự án cho phép; nếu cần sửa thành phần dùng chung thì dừng và xin phép trước.

**Giao diện:** `StoryIntrov2` là Canvas trong [StoryIntro.unity](../Scenes/StoryIntro.unity), gồm `background`, `khung-chat` với TextMeshPro và `btn-skip`. Giữ nguyên vị trí/kích thước thiết kế; hai mũi tên bên trong khung chat là Quay lại/Tiếp tục. Nhánh Canvas và nút cũ đã gỡ khỏi scene. Controller nối với UI v2 và Skip có sự kiện.

**Dữ liệu mỗi trang:** một ảnh nền Sprite, nội dung khung chat và thời lượng trang. Cho phép truyền danh sách nhiều trang qua hàm và cấu hình/thêm/bớt/sắp xếp trong Inspector; mỗi ảnh luôn đi cùng nội dung và thời lượng của chính nó. Không giới hạn số trang theo tên file hay mốc truyện; không đọc/nhận dạng chữ trong ảnh. Thời lượng trang là một thiết lập chung cho ảnh và chữ của trang đó.

**Thiết lập tự chuyển trang:** thêm trường boolean `Auto Advance` (`autoAdvance`) cho toàn bộ lượt trình chiếu, chỉnh được trong Inspector và truyền qua hàm cấu hình. Đề xuất mặc định **tắt** để kiểm tra dữ liệu thủ công:

- **Bật:** hết thời lượng trang thì tự chuyển sang trang kế nếu còn trang kế tiếp.
- **Tắt:** chữ vẫn chạy theo thời lượng đã đặt; hết giờ thì hiện đủ chữ và giữ nguyên ảnh/nội dung để kiểm tra, chờ Quay lại hoặc Tiếp tục. Không tắt hiệu ứng chữ, không tự chuyển trang.
- Thiết lập này không khóa Quay lại/Tiếp tục/Bỏ qua và không quyết định việc tự vào Map 1 ở trang cuối.

**Phát trang:** hiển thị ảnh ngay khi vào trang; chữ xuất hiện dần từ trái sang phải, xuống dòng từ trên xuống dưới trong khung chat. Đề xuất phân bố thời gian hiện chữ theo thời lượng trang để hiển thị hết trước hoặc khi hết giờ; cho phép chỉnh thời lượng riêng từng trang. Hết thời gian, xử lý theo `Auto Advance` ở trên. Chuyển trang bằng Tiếp tục ngay cả khi chữ đang chạy; Quay lại về trang trước và phát lại nội dung, thời gian từ đầu. Hủy bộ đếm/hiệu ứng cũ khi đổi trang hoặc rời màn để tránh tự chuyển nhiều lần. Có thể giữ fade hiện có nếu không làm chậm thao tác Tiếp tục; cách kết hợp cụ thể cần nghiệm thu.

**Bố cục:** giữ nguyên vị trí/kích thước nền, khung chat và Bỏ qua của StoryIntrov2; dùng mũi tên trái/phải sẵn trong khung chat. Không thêm nút Vào Map 1 hoặc tái tạo UI/nút cũ; ở trang cuối chỉ dùng Bỏ qua để yêu cầu vào Map 1. Chưa nghiệm thu trên nhiều tỷ lệ màn ngang; nếu cần đổi layout phải được chủ dự án duyệt.

| Vị trí | Mũi tên Quay lại | Mũi tên Tiếp tục | Bỏ qua → Map 1 |
|---|---|---|---|
| Đầu | Ẩn | Bật nếu còn trang sau | Bật |
| Giữa | Bật | Bật | Bật |
| Cuối | Bật nếu có trang trước | Hiện, vô hiệu | Bật |

Nếu chỉ có một trang: Quay lại ẩn, Tiếp tục vô hiệu, Bỏ qua vẫn bật. Hết thời gian trang cuối thì giữ nguyên, không tự vào Map 1; không thêm nút riêng. Danh sách rỗng, ảnh thiếu, thời lượng không hợp lệ hoặc chữ tràn khung cần báo rõ; Bỏ qua vẫn gọi luồng chuyển chung.

### Loading và điểm đến

Loading hiển thị đơn giản khi tải scene, tách giao diện để thay sau. **Bỏ qua luôn khả dụng ở mọi trang**, kể cả khi `Auto Advance` tắt, chữ đang chạy, đã hết giờ hoặc đang chuyển ảnh; bấm là bỏ phần truyện và yêu cầu chuyển qua Loading vào Map 1 ngay, không chờ chữ/thời lượng. Bỏ qua dùng đường chuyển Map 1 hiện có; khóa yêu cầu tải trùng, không phát sinh nhiều lượt chuyển khi bấm liên tục. Khi chưa có scene Map 1 thật, ghi cảnh báo **Map 1 chưa sẵn sàng** vào Console và `LastMessage`, giữ ảnh hiện tại và cho phép thử lại; không Loading vô hạn. Không tự tạo scene Map 1 giả.

## Công việc

- [x] P1. Kiểm tra Unity, input và asset hiện có; ghi quyết định triển khai hiện hành trong kế hoạch này.
- [x] P2. Tạo test trước cho trạng thái danh sách ảnh, giới hạn điều hướng và chống yêu cầu tải trùng; xác nhận RED rồi GREEN.
- [x] P3. Dựng menu, bảng âm thanh, xác nhận thoát; điều chỉnh safe area và cảm ứng.
- [x] P4. Dựng scene truyện, cấu hình Sprite list, khung ảnh và nút; tích hợp fade.
- [x] P5. Dựng Loading, không tạo Map 1 giả; route báo Map 1 chưa sẵn sàng khi thiếu scene.
- [x] P6. Chạy Edit Mode, Play Mode và build Windows; review C#. Ghi kết quả và nội dung chưa kiểm chứng.
- [ ] P7. Nhận asset cuối, thay các phần tạm và nghiệm thu mỹ thuật.

### Kế hoạch bổ sung Màn 2 — phần code đã thực hiện; còn nghiệm thu thiết bị và nội dung

- [x] M2-1. Trang cuối giữ nguyên, chỉ Bỏ qua yêu cầu vào Map 1; mặc định mỗi trang 5 giây và `Auto Advance` tắt. Đã khôi phục vị trí/kích thước ba phần thiết kế của StoryIntrov2; còn chờ chủ dự án nghiệm thu trực quan. Không sửa Màn 1 hoặc thành phần dùng chung chưa được phép.
- [x] M2-2. Viết test trước cho dữ liệu nhiều trang, truyền danh sách, thêm/xóa/sắp xếp; dữ liệu thiếu và thời lượng không hợp lệ. Đã dùng `Arr[]` trên controller với cấu trúc `{background, content, time}`, giữ đủ 5 ảnh và thứ tự.
- [x] M2-3. Viết test trước cho thời gian và trạng thái: `Auto Advance` bật thì hết giờ tự sang trang kế; tắt thì hết giờ hiện đủ chữ và giữ trang; hai mũi tên chuyển ngay/phát lại, Skip luôn dùng được với cả hai thiết lập, bấm liên tục/sát lúc hết giờ, xử lý trang cuối và dọn playback khi rời màn.
- [x] M2-4. Bổ sung `Arr[]` gồm ảnh nền/nội dung/thời gian, `autoAdvance` và hàm nhận nhiều trang; tái sử dụng hiệu ứng chữ, bộ đếm, điều hướng và đường chuyển Map 1 hiện có. Bỏ qua độc lập với tự chuyển trang.
- [x] M2-5. Nối StoryIntrov2 với controller/TMP; giữ spacing gốc, hai mũi tên và btn-skip; xóa nhánh UI/nút cũ khỏi StoryIntro scene. Không chạy công cụ tạo lại scene có thể ghi đè Màn 1.
- [x] M2-6. Chạy EditMode/PlayMode và review thay đổi. Đã đạt EditMode 19/19, PlayMode riêng Màn 2 5/5; chưa đo coverage và chưa nghiệm thu thiết bị thật/nhiều tỷ lệ.

## Kiểm thử

- Danh sách rỗng, một ảnh, nhiều ảnh, ảnh thiếu; thêm/xóa/đổi thứ tự, Next/Back giới hạn đúng.
- Ảnh vuông, dọc và ngang đều fit khung; nút không đè ảnh ở 16:9, 20:9 và vùng khuyết màn hình.
- Cài đặt và nút âm thanh mở cùng bảng; modal chặn tương tác phía sau; Hủy thoát quay lại menu.
- Hai kênh âm lượng và mute thay đổi đúng âm thanh. Kiểm thử thật cần clip nhạc/SFX.
- Skip/Vào Map 1 không kích hoạt tải hai lần; thiếu scene báo lỗi, giữ trạng thái; test tải bằng bộ tải giả. Chỉ nghiệm thu end-to-end khi có scene Map 1 thật.
- Test Edit Mode, Play Mode, thiết bị thật và coverage ≥80% nếu công cụ đo khả dụng; ghi rõ nếu chưa chạy hoặc chưa đo.

### Kiểm thử bổ sung Màn 2 — đã chạy phần code; còn thiết bị thật

- [x] Nhiều trang có ảnh/chữ/thời lượng khác nhau; truyền qua hàm và cấu hình `Arr[]` trong Inspector; thứ tự, ghép cặp và 5 ảnh cũ được bảo toàn.
- [x] Chữ TMP hiện dần đúng thứ tự, xuống dòng, ảnh và chữ dùng chung `Time`; trường `{background, content, time}` hiển thị trực tiếp trên controller.
- [x] `Auto Advance` bật/tắt, trang cuối dừng; hai mũi tên chuyển/phát lại; spam điều hướng không nhảy nhiều trang.
- [x] Skip dùng được khi chạy chữ/đổi trang/hết giờ, chống gọi tải trùng, thiếu Map cho retry; test rỗng, thiếu ảnh, thời lượng lỗi.
- [x] StoryIntrov2, spacing gốc, nhánh UI cũ đã xóa; chưa kiểm thử thiết bị thật/nhiều tỷ lệ.

## Chạy thử và chỉnh ảnh

**Cập nhật 2026-12-12:** khôi phục tọa độ/kích thước nền, khung chat, Skip theo StoryIntrov2; xóa nhánh UI cũ và các nút Back/Next/Skip/EnterMap cũ. Chỉ giữ hai mũi tên trong khung chat và btn-skip của v2. Không viết lại logic phát trang. Không sửa Màn 1.

1. Mở [StoryIntro.unity](../Scenes/StoryIntro.unity), chọn **StoryIntrov2** trong Hierarchy.
2. Trong Inspector → **Story Intro Controller → Arr**, thêm/sắp xếp phần tử. Mỗi phần tử có **Background** (Sprite), **Content** (nội dung), **Time** (giây). Đây là dữ liệu trực tiếp của scene; chỉnh trước khi Play để lưu lâu dài.
3. **Auto Advance** trên cùng component: bật để hết giờ chuyển trang kế, tắt để giữ trang kiểm tra dữ liệu. Trang cuối luôn dừng; Bỏ qua vào Map 1. Có thể gọi `Configure(new[] { new StoryIntroPage(background: sprite, content: "Nội dung", time: 5f) }, autoAdvance: false)` để truyền mảng qua code.
4. [StoryIntroSlides.asset](../Data/Story/StoryIntroSlides.asset) giữ thiết lập `Fade Seconds` và `Map Scene`; danh sách dự phòng trong asset không ghi đè `Arr` của scene. `Arr` rỗng là không có trang.
5. Khi có scene Map 1 thật: thêm vào **Build Profiles → Scene List**, điền `Map Scene`. Thiếu scene thì Bỏ qua giữ trang, ghi cảnh báo Console và `LastMessage`; không tạo scene giả. Không còn label/nút cũ chen vào thiết kế v2.

**Kết quả lần chỉnh này:** EditMode 19/19, PlayMode Màn 2 5/5. Background dùng `AspectRatioFitter.EnvelopeParent`, phủ kín Canvas theo tỷ lệ và crop phần dư; spacing UI không đổi. Test nền vuông + layout 2/2 pass trên bản sao Unity. Chưa nghiệm thu mỹ thuật trên thiết bị, chưa đo coverage.

## Cần chủ dự án cung cấp

1. Chọn Android/iOS; nếu dùng iOS, xác định hành vi nút Thoát phù hợp nền tảng.
2. Scene Map 1 thật khi sẵn sàng; ảnh trong [map-01-story](../Sprites/map-01-story/) hiện là dữ liệu ảnh, không phải scene gameplay.
3. Xác nhận dùng [baner.jpg](baner.jpg) hay gửi nền mới; logo/font tiếng Việt, bộ nút và trạng thái tương tác. Có thể tiếp tục thêm ảnh vào danh sách sau.
4. Nhạc menu, SFX; mức mặc định, phạm vi mute, có lưu lựa chọn âm thanh khi mở lại game hay không.
5. Xác nhận quyền dùng asset và thiết bị/tỷ lệ cần nghiệm thu.
6. Màn 2: xác nhận khi hết thời gian trang cuối giữ trang và chờ Vào Map 1/Bỏ qua hay tự vào Map 1; chốt thời lượng mặc định, cách xử lý ảnh khác tỷ lệ và nội dung/chữ dài vượt khung.

## Nhật ký tiến độ

| Ngày | Công việc | Trạng thái | Kết quả / bước tiếp |
|---|---|---|---|
| 2026-12-09 | Phân tích và lập kế hoạch | Đã duyệt | Hai màn, danh sách ảnh linh hoạt, Loading đơn giản, chờ Map 1 thật. |
| 2026-12-09 | TDD điều hướng | Hoàn tất logic | RED: thiếu lớp logic; GREEN: EditMode 5/5. |
| 2026-12-09 | UI và scene | Hoàn tất khung | MainMenu/StoryIntro/prefab được tạo; PlayMode 3/3; Windows build thành công. |
| 2026-12-09 | Review và sửa tham chiếu | Hoàn tất | Test bắt được lỗi tham chiếu slide trống; đã nối lại asset. Lần chạy cuối: EditMode 5/5, PlayMode 3/3. |
| 2026-12-09 | Cấu hình điện thoại | Chờ nền tảng | UI thiết kế ngang; chưa khóa xoay màn hình ở cấp dự án, chưa kiểm thử thiết bị. |
| 2026-12-09 | Nghiệm thu cuối | Bị chặn một phần | Chưa có Map 1, clip/mixer, asset nút/logo cuối, platform thiết bị và coverage report. |
| 2026-12-12 | Màn 2 — trang, chữ, StoryIntrov2 | Hoàn tất code/test riêng | `StoryIntrov2` có `Arr [{background,content,time}]` và `Auto Advance` trực tiếp trong Inspector; bỏ UI/nút cũ, khôi phục khoảng cách v2. EditMode 19/19; PlayMode riêng Màn 2 5/5. Full PlayMode trước đó còn lỗi Loading/Audio ngoài phạm vi Màn 2; chưa đo coverage/thiết bị thật. |
