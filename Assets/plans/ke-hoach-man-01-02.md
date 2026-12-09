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

- Một danh sách Sprite có thể thêm, bớt, thay, sắp xếp trong Unity Inspector. Không đọc/nhận dạng nội dung ảnh; không cố định số lượng theo tên file hay mốc truyện.
- Ảnh fit vào khung 16:9, giữ tỷ lệ, không kéo méo/cắt mặc định; ảnh gốc không bị chỉnh sửa. Thanh điều hướng có vùng riêng, tránh che ảnh.
- Chuyển ảnh bằng fade ngắn có thể điều chỉnh; Bỏ qua vẫn dùng được trong lúc chuyển.

| Vị trí | Quay lại | Tiếp tục | Bỏ qua | Vào Map 1 |
|---|---|---|---|---|
| Đầu | Ẩn | Bật | Bật | Ẩn |
| Giữa | Bật | Bật | Bật | Ẩn |
| Cuối | Bật | Hiện, vô hiệu | Bật | Bật |

Nếu chỉ có một ảnh, ảnh đó vừa là đầu vừa là cuối: Quay lại ẩn, Tiếp tục vô hiệu, Vào Map 1 hiện. Danh sách rỗng hoặc có ảnh thiếu phải báo rõ; Bỏ qua vẫn gọi luồng chuyển chung.

### Loading và điểm đến

Loading hiển thị đơn giản khi tải scene, tách giao diện để thay sau. Skip và Vào Map 1 dùng cùng đường chuyển; khóa yêu cầu trùng. Khi chưa có scene Map 1 thật, hiện thông báo **Map 1 chưa sẵn sàng**, giữ ảnh hiện tại; không Loading vô hạn.

## Công việc

- [x] P1. Kiểm tra Unity, input và asset hiện có; ghi quyết định triển khai hiện hành trong kế hoạch này.
- [x] P2. Tạo test trước cho trạng thái danh sách ảnh, giới hạn điều hướng và chống yêu cầu tải trùng; xác nhận RED rồi GREEN.
- [x] P3. Dựng menu, bảng âm thanh, xác nhận thoát; điều chỉnh safe area và cảm ứng.
- [x] P4. Dựng scene truyện, cấu hình Sprite list, khung ảnh và nút; tích hợp fade.
- [x] P5. Dựng Loading, không tạo Map 1 giả; route báo Map 1 chưa sẵn sàng khi thiếu scene.
- [x] P6. Chạy Edit Mode, Play Mode và build Windows; review C#. Ghi kết quả và nội dung chưa kiểm chứng.
- [ ] P7. Nhận asset cuối, thay các phần tạm và nghiệm thu mỹ thuật.

## Kiểm thử

- Danh sách rỗng, một ảnh, nhiều ảnh, ảnh thiếu; thêm/xóa/đổi thứ tự, Next/Back giới hạn đúng.
- Ảnh vuông, dọc và ngang đều fit khung; nút không đè ảnh ở 16:9, 20:9 và vùng khuyết màn hình.
- Cài đặt và nút âm thanh mở cùng bảng; modal chặn tương tác phía sau; Hủy thoát quay lại menu.
- Hai kênh âm lượng và mute thay đổi đúng âm thanh. Kiểm thử thật cần clip nhạc/SFX.
- Skip/Vào Map 1 không kích hoạt tải hai lần; thiếu scene báo lỗi, giữ trạng thái; test tải bằng bộ tải giả. Chỉ nghiệm thu end-to-end khi có scene Map 1 thật.
- Test Edit Mode, Play Mode, thiết bị thật và coverage ≥80% nếu công cụ đo khả dụng; ghi rõ nếu chưa chạy hoặc chưa đo.

## Chạy thử và chỉnh ảnh

1. Mở [MainMenu.unity](../Scenes/MainMenu.unity), bấm **Play**, rồi **Bắt đầu game** để vào màn truyện.
2. Mở [StoryIntroSlides.asset](../Data/Story/StoryIntroSlides.asset), kéo Sprite vào `Images` rồi sắp xếp theo thứ tự muốn chiếu. `Fade Seconds = 0` tắt hiệu ứng chuyển ảnh.
3. Chỉ khi có scene Map 1 thật: thêm scene vào **Build Profiles → Scene List**, rồi điền đường dẫn scene vào `Map Scene`. Khi `Map Scene` để trống, Bỏ qua và Vào Map 1 giữ nguyên ảnh, hiện thông báo; không tạo scene tạm.
4. Chỉnh giao diện Loading trong [Loading.prefab](../Prefabs/UI/Loading.prefab). Giữ tham chiếu `LoadingController` và `CanvasGroup` để bộ tải tiếp tục điều khiển overlay.

## Cần chủ dự án cung cấp

1. Chọn Android/iOS; nếu dùng iOS, xác định hành vi nút Thoát phù hợp nền tảng.
2. Scene Map 1 thật khi sẵn sàng; ảnh trong [map-01-story](../Sprites/map-01-story/) hiện là dữ liệu ảnh, không phải scene gameplay.
3. Xác nhận dùng [baner.jpg](baner.jpg) hay gửi nền mới; logo/font tiếng Việt, bộ nút và trạng thái tương tác. Có thể tiếp tục thêm ảnh vào danh sách sau.
4. Nhạc menu, SFX; mức mặc định, phạm vi mute, có lưu lựa chọn âm thanh khi mở lại game hay không.
5. Xác nhận quyền dùng asset và thiết bị/tỷ lệ cần nghiệm thu.

## Nhật ký tiến độ

| Ngày | Công việc | Trạng thái | Kết quả / bước tiếp |
|---|---|---|---|
| 2026-12-09 | Phân tích và lập kế hoạch | Đã duyệt | Hai màn, danh sách ảnh linh hoạt, Loading đơn giản, chờ Map 1 thật. |
| 2026-12-09 | TDD điều hướng | Hoàn tất logic | RED: thiếu lớp logic; GREEN: EditMode 5/5. |
| 2026-12-09 | UI và scene | Hoàn tất khung | MainMenu/StoryIntro/prefab được tạo; PlayMode 3/3; Windows build thành công. |
| 2026-12-09 | Review và sửa tham chiếu | Hoàn tất | Test bắt được lỗi tham chiếu slide trống; đã nối lại asset. Lần chạy cuối: EditMode 5/5, PlayMode 3/3. |
| 2026-12-09 | Cấu hình điện thoại | Chờ nền tảng | UI thiết kế ngang; chưa khóa xoay màn hình ở cấp dự án, chưa kiểm thử thiết bị. |
| 2026-12-09 | Nghiệm thu cuối | Bị chặn một phần | Chưa có Map 1, clip/mixer, asset nút/logo cuối, platform thiết bị và coverage report. |
