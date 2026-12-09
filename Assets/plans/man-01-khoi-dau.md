# Màn 1 — Khởi đầu

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Đã dựng khung menu, bảng âm thanh, xác nhận Thoát và nối sang Màn 2; chờ asset cuối/kiểm thử thiết bị.
> **Nguồn:** [map.md — Màn 1](map.md). **Màn tiếp theo:** [Mở đầu cốt truyện](man-02-mo-dau-cot-truyen.md).
>
> File này dành cho việc chỉnh sửa yêu cầu và theo dõi riêng Màn 1. Các bước thực hiện, cách kiểm thử là **[Đề xuất]**, chưa phải chức năng đã có. Chỉ triển khai phần được chủ dự án yêu cầu; không tự thực hiện toàn bộ checklist.

## 1. Chức năng chính và phạm vi

**Đón người chơi, hiển thị nhận diện Cat Knight và cung cấp các thao tác chính.**

- **[Có trong dữ liệu]** Nhóm nút chính gồm **Bắt đầu game**, **Cài đặt** và **Thoát**.
- **[Có trong dữ liệu]** Giao diện chính được bố trí ở khu vực giữa và bên trái màn hình.
- **[Có trong dữ liệu]** Góc trên bên phải có nút mở bảng âm thanh để tắt âm hoặc điều chỉnh âm lượng nhạc. Bảng có mục **Hiệu ứng**; cần xác nhận đó là rung hay hiệu ứng âm thanh.
- **[Có trong dữ liệu]** Bắt đầu game chuyển sang Màn 2.
- **[Chưa chốt]** Hình dạng, kích thước và asset cuối của các nút; nội dung đầy đủ của Cài đặt; có yêu cầu xác nhận trước khi Thoát hay không. Chưa chốt bảng âm thanh mở riêng hay thuộc Cài đặt.
- Không mặc định thêm Tiếp tục, Chọn map, Đăng nhập hoặc hệ thống save/load.

## 2. Nội dung và thành phần

| Thành phần | Nội dung cần thể hiện | Tình trạng |
|---|---|---|
| Tên game | Cat Knight | Có trong dữ liệu; logo/font chưa chốt |
| Nền | Ảnh bìa có hiệp sĩ mèo, công chúa và rồng | Có ảnh tham khảo; cách dùng/cắt ảnh chưa chốt |
| Bố cục chính | Nhóm nội dung ở giữa và bên trái màn hình | Có trong dữ liệu; tọa độ/kích thước chờ duyệt |
| Bắt đầu game | Chuyển sang Màn 2 | Có trong dữ liệu; asset nút chờ cung cấp |
| Cài đặt | Mở giao diện cài đặt | Có trong dữ liệu; nội dung và quan hệ với bảng âm thanh chưa chốt |
| Thoát | Thoát game | Có trong dữ liệu; quy tắc xác nhận chưa chốt |
| Nút âm thanh | Góc trên bên phải; mở bảng âm thanh | Có trong dữ liệu |
| Bảng âm thanh | Tắt âm hoặc chỉnh âm lượng nhạc; có mục Hiệu ứng | Chờ chốt ý nghĩa của Hiệu ứng, kiểu điều khiển và giá trị mặc định |
| Âm thanh/chuyển cảnh | Nhạc menu, âm thanh nút, hiệu ứng chuyển màn | Tài nguyên và cách chuyển chưa chốt |

## 3. Luồng vào / ra và phụ thuộc

| Từ / sự kiện | Kết quả dự kiến | Điều kiện cần chốt |
|---|---|---|
| Mở game | Hiển thị Màn 1 | Cách tổ chức scene/UI |
| Chọn Bắt đầu game | Sang Màn 2 | Nút thật và điểm nhận của Màn 2 |
| Chọn Cài đặt hoặc nút âm thanh | Mở bảng tương ứng trong Màn 1 | Nội dung Cài đặt và cách đóng bảng |
| Chọn Thoát ở Màn 1 | Rời game | Có cần xác nhận hay không |
| Chọn Thoát ở màn Nhân vật tử vong | Quay lại Màn 1, không rời game | Áp dụng cho Map 1–4 |
| Kết thúc credit | Có thể quay lại Màn 1 | Chưa chốt; không mặc định thực hiện |

**Phụ thuộc:** tỷ lệ màn hình, bộ nút, nền được duyệt và khung nhận của Màn 2. Có thể dựng bố cục giữ chỗ trước; chưa coi đó là bản mỹ thuật hoàn chỉnh.

## 4. Tài nguyên

| Tài nguyên | Hiện có / cần bổ sung | Cách sử dụng |
|---|---|---|
| [baner.jpg](baner.jpg) | Có ảnh tham khảo | Xin xác nhận dùng nguyên ảnh hay chỉnh lại |
| [cat-knight.png](cat-knight.png) | Có ảnh nhân vật tham khảo | Không mặc định là sprite UI/gameplay cuối |
| Logo/font | Chờ cung cấp hoặc duyệt | Kiểm tra chữ tiếng Việt nếu nhãn có dấu |
| Bộ nút | Chờ cung cấp | Nhãn, thứ tự, hình và trạng thái tương tác nếu dùng |
| Nhạc/âm thanh | Chưa chốt | Không chặn bước dựng khung tĩnh |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị yêu cầu

- [ ] **M01-01:** Chốt tỷ lệ, hướng màn hình và cách cắt nền.
- [ ] **M01-02:** Nhận bộ nút; ghi rõ từng nhãn, hành động, trạng thái thường/rê chuột/nhấn nếu dùng.
- [ ] **M01-03:** Duyệt bố cục nền, tên game và vùng nút; không che nhân vật quan trọng.

**Đầu ra:** bố cục và danh mục tài nguyên đã được duyệt; thiếu gì có nhãn giữ chỗ.

### B. Dựng khung

- [ ] **M01-04:** Chọn cách chứa màn trong scene/UI; không mặc định mỗi màn là một file `.unity`.
- [ ] **M01-05:** Đặt nền, tên game, nhóm nút bằng asset được duyệt hoặc placeholder có nhãn.
- [ ] **M01-06:** Duyệt khung tĩnh ở các tỷ lệ đã chọn trước khi gắn chức năng.

**Đầu ra:** bản xem bố cục Màn 1; nút giữ chỗ không bị hiểu nhầm là chức năng hoàn chỉnh.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M01-07:** Nối Bắt đầu với Màn 2; tránh kích hoạt chuyển màn nhiều lần khi nhấn liên tục.
- [ ] **M01-08:** Tích hợp Cài đặt, Thoát và bảng âm thanh theo yêu cầu tại mục 1–3; không tự thêm chức năng chưa chốt.
- [ ] **M01-09:** Tích hợp tắt âm/điều chỉnh âm lượng nhạc và mục Hiệu ứng sau khi làm rõ ý nghĩa; nhạc, âm thanh nút và chuyển cảnh dùng tài nguyên được duyệt.

### D. Kiểm thử / nghiệm thu

- [ ] **M01-10:** Mở game hiển thị đúng Màn 1, không cần thao tác ngoài dự kiến.
- [ ] **M01-11:** Chọn Bắt đầu vào đúng Màn 2; nhấn nhanh nhiều lần không mở trùng màn.
- [ ] **M01-12:** Kiểm tra chữ, vùng nút, ảnh bị cắt và tương tác trên nền tảng/tỷ lệ đã chốt.
- [ ] **M01-13:** Kiểm tra Cài đặt, Thoát, nút âm thanh góc trên phải và thao tác tắt âm/chỉnh nhạc theo thiết kế được duyệt.
- [ ] **M01-14:** Kiểm tra Thoát từ màn chết về menu, không nhầm với Thoát game tại Màn 1.

## 6. Tiêu chí hoàn thành

**Dựng khung đạt khi:** nền, tên game, vùng nút đúng bố cục duyệt; mọi asset thiếu có nhãn.

**Chức năng đạt khi:** Bắt đầu chuyển đúng Màn 2; các nút được duyệt hoạt động đúng; không phát sinh chức năng ngoài phạm vi. Chỉ đánh dấu hoàn thành sau khi có kết quả kiểm thử, không dựa trên việc viết xong tài liệu.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Tỷ lệ/hướng màn hình, vùng hiển thị an toàn | Bố cục chính thức | Chưa chốt |
| Nền nguyên ảnh hay thiết kế lại | Hoàn thiện nền | Chưa chốt |
| Hình/nhãn và trạng thái của Bắt đầu game, Cài đặt, Thoát, nút âm thanh | Dùng bộ nút thật | Danh sách nút đã chốt; chờ asset |
| Nội dung Cài đặt, cách đóng bảng, xác nhận Thoát | Tích hợp menu | Chưa chốt |
| Mục Hiệu ứng là rung hay hiệu ứng âm thanh | Tích hợp bảng âm thanh | Cần xác nhận |
| Nhạc/âm thanh/chuyển cảnh và giá trị mặc định | Tích hợp phần tương ứng | Chưa chốt |
| Có trở lại menu sau credit không | Hoàn thiện Màn 7 | Chưa chốt |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi yêu cầu riêng của Màn 1 tại đây. Dùng ngày `YYYY-MM-DD`; yêu cầu mới mặc định **Chờ duyệt**, không tự coi là đã triển khai. Nếu thay đổi luồng sang màn khác, cập nhật cả màn liên quan và `map.md`.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M01-BS01 | 2026-12-08 | Bắt đầu game/Cài đặt/Thoát ở giữa-bên trái; nút âm thanh trên phải, tắt âm/chỉnh nhạc và mục Hiệu ứng | Menu/UI/âm thanh | Theo yêu cầu tiếp theo | Đúng bố cục và luồng mục 1–3 | Khung đã dựng; chờ asset cuối và thiết bị |

## 9. Nhật ký tiến độ

Checkbox để trống nghĩa là chưa hoàn tất. Với việc không dùng: ghi “Không áp dụng” và lý do; không tích hoàn thành giả. Trạng thái gợi ý: Chưa làm / Đang làm / Bị chặn / Chờ kiểm thử / Hoàn tất.

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| 2026-12-09 | M01-BS01 | Đang chờ nghiệm thu | MainMenu/StoryIntro dựng; PlayMode 3/3, EditMode 5/5; Windows build thành công | Chưa có logo/nút/nhạc/SFX cuối; nền tảng điện thoại chưa chốt |
