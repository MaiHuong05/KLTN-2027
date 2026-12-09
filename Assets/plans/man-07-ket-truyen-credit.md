# Màn 7 — Kết truyện và credit

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Chưa thực hiện.
> **Nguồn:** [map.md — Màn 7](map.md). **Màn trước:** [Map 4 — Phòng giam](man-06-map-4-phong-giam.md).
>
> File theo dõi riêng Màn 7. Kết truyện và credit là hai phần của cùng một màn trải nghiệm, **không có màn chính thứ tám**. Kế hoạch triển khai/kiểm thử bên dưới là **[Đề xuất]**, chỉ thực hiện khi được yêu cầu.

## 1. Chức năng chính

**Khép lại hành trình giải cứu MiMi, trình bày credit toàn game.**

- **[Có trong dữ liệu]** Sau khi thắng Rồng Umbra, phần kết được trình bày bằng video hoặc hiệu ứng hình ảnh.
- **[Có trong dữ liệu]** Nội dung phần kết đi từ thời điểm đánh bại rồng, gặp/giải cứu MiMi đến lúc Mochi nhận danh hiệu.
- **[Có trong dữ liệu]** Phần B là credit, bắt đầu sau cảnh nhận danh hiệu.
- **[Chưa chốt]** Tên danh hiệu, phần thưởng cuối, hình thức media, điều khiển và hành động sau credit.
- Không tự bổ sung lời thoại, cảnh cưới, kết thúc bí mật hoặc diễn biến sau lễ trao danh hiệu.

## 2. Nội dung từng phần

### Phần A — Kết truyện

| Thứ tự | Mốc cần thể hiện | Tình trạng |
|---|---|---|
| 1 | Bắt đầu sau khi Umbra đã bị đánh bại | Có trong dữ liệu; không phát lại trận đánh |
| 2 | Mochi gặp MiMi sau chiến thắng; mạch truyện nối tiếp cảnh mở cửa giam/giải cứu | Gặp MiMi trước khi sang Màn 7; điểm cắt và cách thể hiện mở cửa/giải cứu chưa chốt, không lặp cảnh |
| 3 | Mochi đưa MiMi về Meowdoria | Có trong dữ liệu |
| 4 | Vua Leo trao danh hiệu/phong chức | Có trong dữ liệu; tên danh hiệu và phần thưởng chưa chốt |

### Phần B — Credit

**[Đề xuất]** Chuẩn bị chỗ cho tên game, người thực hiện/vai trò, nguồn hình ảnh, âm thanh, công cụ và lời cảm ơn. Chỉ điền nội dung khi chủ dự án cung cấp và nguồn đã được xác minh; không tự đặt tên người hoặc nguồn tài nguyên.

**[Chưa chốt]** Credit cuộn hay chuyển trang; thời lượng, nút bỏ qua và đích đến khi hết credit.

## 3. Luồng vào / ra và phụ thuộc

| Sự kiện | Kết quả dự kiến | Điều cần chốt |
|---|---|---|
| Hạ Umbra và gặp MiMi ở Map 4 | Vào phần kết; dùng Loading nếu chờ dữ liệu | Điểm cắt media và cách mở cửa giam; không lặp cảnh đã chiếu |
| Kết thúc cảnh nhận danh hiệu | Bắt đầu credit | Tín hiệu media hoàn tất/cách chuyển |
| Credit kết thúc | Chưa xác định | Về menu, giữ màn kết hoặc thoát |
| Bỏ qua kết truyện/credit | Chưa xác định | Có cho phép không; bỏ phần nào, đến đâu |

**Phụ thuộc:** cảnh gặp MiMi ở cuối Map 4, media kết truyện đã duyệt, danh hiệu và nội dung credit. Không mặc định bỏ qua phần kết cũng bỏ luôn credit. “Tương tự phần mở đầu” xác nhận hình thức video/hiệu ứng ảnh; chưa tự áp dụng bộ nút Quay lại/Tiếp tục/Bỏ qua của Màn 2 cho Màn 7.

## 4. Tài nguyên

| Tài nguyên | Hiện có / cần bổ sung | Cách sử dụng |
|---|---|---|
| Mốc kết truyện | Có trong `map.md` | Giữ nguyên trình tự và nhân vật |
| Video/chuỗi ảnh | Chờ cung cấp | Giải cứu, trở về vương quốc, trao danh hiệu |
| Danh hiệu/phần thưởng cuối | Chưa chốt | Giữ chỗ có nhãn, không đặt tên thay chủ dự án |
| Credit | Chờ cung cấp | Tên/vai trò, nguồn, giấy phép/ghi công nếu cần |
| Nhạc/âm thanh/phụ đề | Chưa chốt | Chỉ thêm nội dung đã duyệt |
| Điều khiển phần kết | Chưa chốt | Tiếp tục, bỏ qua, tạm dừng nếu dùng |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M07-01:** Chọn video hoặc hiệu ứng hình ảnh; duyệt nội dung bốn mốc kết truyện.
- [ ] **M07-02:** Chốt tên danh hiệu và phần thưởng cụ thể nếu có.
- [ ] **M07-03:** Thu thập, xác minh tên/vai trò và nguồn cần ghi credit; ghi rõ tài nguyên chưa rõ nguồn.
- [ ] **M07-04:** Chốt kiểu credit, thời lượng, phụ đề, bỏ qua/tạm dừng và hành động sau credit.
- [ ] **M07-05:** Thống nhất với Map 4 điểm chuyển cảnh, trạng thái Umbra và cửa giam để không giải cứu hai lần.

**Đầu ra:** nội dung kết truyện/credit đã duyệt, danh mục media và danh sách phần còn thiếu.

### B. Dựng khung trình bày

- [ ] **M07-06:** Tạo vùng trình bày phần A và phần B trong cách tổ chức scene/UI được duyệt.
- [ ] **M07-07:** Xếp đúng giải cứu, trở về, trao danh hiệu, credit; dùng placeholder có nhãn cho media còn thiếu.
- [ ] **M07-08:** Dựng khung credit dễ cập nhật; kiểm tra tên dài, tiếng Việt và vùng hiển thị.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M07-09:** Nhận trạng thái thắng Umbra và phát phần kết đúng mốc; xử lý media lỗi theo phương án đã duyệt.
- [ ] **M07-10:** Chuyển từ cảnh nhận danh hiệu sang credit, không tính credit thành màn chính mới.
- [ ] **M07-11:** Thêm phụ đề/skip/tạm dừng nếu được duyệt; phân biệt rõ điều khiển kết truyện và credit.
- [ ] **M07-12:** Thực hiện hành vi sau credit đã chốt; chỉ nối lại Màn 1 nếu chủ dự án chọn phương án này.

### D. Kiểm thử / nghiệm thu

- [ ] **M07-13:** Hạ Umbra, gặp MiMi rồi bắt đầu phần kết đúng một lần; không phát lại trận đánh hay lặp cảnh đã trình bày.
- [ ] **M07-14:** Đủ mốc giải cứu, trở về, nhận danh hiệu theo thứ tự; không thêm diễn biến ngoài nguồn.
- [ ] **M07-15:** Credit bắt đầu sau phần kết, nội dung đúng bản đã xác minh, không bị cắt chữ.
- [ ] **M07-16:** Thử bỏ qua/tạm dừng nếu có; đích sau mỗi thao tác đúng quyết định được duyệt.
- [ ] **M07-17:** Hết credit thực hiện đúng hành động đã chốt; media lỗi không làm màn treo vô thời hạn.

## 6. Tiêu chí hoàn thành

**Dựng khung đạt khi:** có đủ bốn mốc kết truyện và khu credit; dữ liệu còn thiếu được ghi rõ, không điền nội dung giả.

**Chức năng đạt khi:** Map 4 dẫn đúng phần kết, sau đó credit, cuối cùng thực hiện hành vi đã duyệt. Danh hiệu và credit phải dùng nội dung được xác nhận trước khi coi bản cuối hoàn tất.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Video hay hiệu ứng hình ảnh | Sản xuất/tích hợp media | Chưa chốt |
| Danh hiệu và phần thưởng | Hoàn thiện cảnh trao danh hiệu | Chưa chốt |
| Nội dung/nguồn ghi credit | Hoàn thiện credit | Chờ cung cấp/xác minh |
| Credit cuộn hay chuyển trang | Dựng phần credit cuối | Chưa chốt |
| Phụ đề, skip, tạm dừng và hành động sau credit | Tích hợp điều khiển | Chưa chốt |
| Bàn giao Map 4, mở cửa, xử lý lỗi media | Nghiệm thu luồng kết | Chưa chốt |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi yêu cầu riêng Màn 7; ngày `YYYY-MM-DD`. Yêu cầu mới mặc định **Chờ duyệt**. Khi thay đổi điểm nhận từ Map 4 hoặc đích sau credit, cập nhật `map.md` và màn liên quan.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M07-BS01 | 2026-12-08 | Video/hiệu ứng kết từ thắng Umbra đến nhận danh hiệu; nối tiếp cảnh gặp MiMi ở Màn 6, sau đó credit | Media/credit | Theo yêu cầu tiếp theo | Không lặp trận/cảnh gặp MiMi; mạch kết truyện đúng | Đã ghi nhận; chưa triển khai |

## 9. Nhật ký tiến độ

Checkbox trống = chưa hoàn tất. Việc không dùng ghi “Không áp dụng” kèm lý do; không tích giả. Trạng thái gợi ý: Chưa làm / Đang làm / Bị chặn / Chờ kiểm thử / Hoàn tất.

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| | | | | |
