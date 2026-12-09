# Màn phụ 03 — Loading dùng chung

> **Trạng thái:** Đã có scene riêng [Loading.unity](../Scenes/Loading.unity): nền đen, animation loading, “Đang tải...” và một câu random. Chờ nội dung bật mí thật và kiểm thử thiết bị.

## 1. Khi nào hiển thị?

- Trước khi vào mỗi **màn chính**, kể cả lần đầu vào Màn 1. Khi chuyển màn, hiện Loading trước rồi mới bắt đầu tải và chuẩn bị dữ liệu cho màn đích.
- Không hiện lại khi đổi ảnh trong Màn 2 hoặc mở/đóng bảng Cài đặt: đây là thao tác trong cùng một màn.
- **Bỏ qua** cốt truyện chỉ bỏ phần trình chiếu, không bỏ bước tải Map 1. Nếu scene Map 1 chưa được cấu hình, giữ màn hiện tại và báo “Map 1 chưa sẵn sàng”; không mở Loading chờ vô hạn.

## 2. Bố cục màn ngang

| Vị trí | Thiết kế đề xuất |
|---|---|
| Toàn màn | Nền đen `#000000` để rìa nền đen của ảnh không lộ thành ô vuông. Có thể thử đen ánh xanh nếu vùng quanh sprite hòa được với nền. |
| Giữa, hơi cao | Cổng xoáy xanh từ [loading.png](../Sprites/loading/loading.png). Dùng 12 sprite đã cắt (`loading_0`–`loading_11`) theo thứ tự, phát lặp từng khung; không đưa cả sheet lên màn. |
| Dưới cổng xoáy | Một nhãn **Đang tải...**; không có phần trăm. |
| Bên dưới nhãn | Một dòng bật mí chọn ngẫu nhiên từ nội dung bạn nhập; chữ sáng, căn giữa. |

## 3. Dòng bật mí

- Trong Inspector của `LoadingScreen` có một ô **Tip Lines**. Mỗi dòng là một câu bật mí.
- Mỗi lần scene Loading mở, hệ thống lọc dòng trống rồi random đúng một dòng để hiện.
- Không có dòng hợp lệ: dòng bật mí để trống. Không tự viết thêm nội dung truyện.

## 4. Tổ chức trong Unity

**Dùng một scene riêng:** [Loading.unity](../Scenes/Loading.unity). Scene có đúng: nền đen, `LoadingAnimation` dùng Animator Controller [loading_0.controller](../Sprites/loading/loading_0.controller), chữ **Đang tải...**, text `RandomTip` và `LoadingScreen`.

1. **Thời gian chờ:** chỉnh trường **Minimum Seconds** trong Inspector của `LoadingScreen`; mặc định 2 giây.
2. **Luồng:** [Bootstrap.unity](../Scenes/Bootstrap.unity) mở Loading trước MainMenu. Các scene chuyển bằng [UnitySceneLoader](../Scripts/Core/UnitySceneLoader.cs) đều qua Loading trước màn đích.
3. **Không dùng:** `Loading.prefab`, `LoadingController`, `LoadingTips` và script phát frame bằng code không còn thuộc luồng Loading scene riêng; giữ lại tạm để không xóa asset đã tạo ngoài phạm vi.
4. **Điều kiện đóng:** Loading giữ scene đích ở trạng thái chờ đến khi đủ thời gian; sau đó cho scene đích kích hoạt. Map có thể bổ sung điều kiện sẵn sàng riêng khi có scene thật.

## 5. Kiểm thử khi triển khai

- Mở game: Loading xuất hiện trước Màn 1. Bắt đầu game: Loading xuất hiện trước Màn 2. Màn 2 sang Map 1: nghiệm thu khi có scene thật, không tạo map giả.
- Animation chạy từ `loading.anim`; mỗi lượt tải chọn một dòng từ Tip Lines. Kiểm tra ô rỗng, một dòng, nhiều dòng, dòng trống.
- Yêu cầu chuyển màn không kích hoạt trùng; scene đích chỉ mở sau khi tải xong và đủ Minimum Seconds. Chưa có Map 1 thì không mở Loading vô hạn.
- Kiểm tra bố cục 16:9 và màn ngang rộng có vùng khuyết. Câu dài không che cổng xoáy, không bị cắt chữ tiếng Việt.

## 6. Cách xem và thay nội dung

1. Mở [Loading.unity](../Scenes/Loading.unity) rồi **Play** để xem riêng màn Loading. Khi chạy riêng, scene chỉ hiện animation và câu random, không tự chuyển màn.
2. Mở [Bootstrap.unity](../Scenes/Bootstrap.unity) rồi **Play** để kiểm tra luồng Loading → MainMenu. Từ MainMenu bấm Bắt đầu để kiểm tra Loading → StoryIntro.
3. Chọn GameObject `LoadingScreen` trong Loading.unity. Nhập mỗi câu bật mí trên một dòng vào **Tip Lines**. Chỉnh **Minimum Seconds** tại đây.
4. Animation dùng [loading.anim](../Sprites/loading/loading.anim) và [loading_0.controller](../Sprites/loading/loading_0.controller) đã có; scene dùng Animator trực tiếp, không phát frame bằng script.

## 7. Kết quả kiểm thử

- EditMode: **11/11 đạt** — tách dòng random, selector, danh sách rỗng, thứ tự frame và logic cũ.
- PlayMode: **7/7 đạt** với `Loading.unity` riêng: Bootstrap→Loading→Menu và Menu→Loading→StoryIntro; không tạo Map 1 giả.
- Chưa kiểm thử trên điện thoại thật; chưa nghiệm thu Map 1 vì chưa có scene Map 1.

**Cần cung cấp trước khi hoàn thiện:** nhập danh sách bật mí thật vào `Tip Lines`; mỗi dòng một câu. Dùng nền đen làm mặc định, chưa cần gửi nền mới.
