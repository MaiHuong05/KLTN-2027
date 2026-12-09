# Màn 2 — Mở đầu cốt truyện

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Đã dựng trình chiếu danh sách ảnh, điều hướng và khung 16:9; chờ scene Map 1 thật và asset cuối.
> **Nguồn:** [map.md](map.md). **Màn trước:** [Khởi đầu](man-01-khoi-dau.md). **Màn tiếp:** [Map 1](man-03-map-1-rung-suong-mu.md).
>
> Chỉ cập nhật tài liệu. Checklist triển khai/kiểm thử là **[Đề xuất]**, chỉ thực hiện khi chủ dự án yêu cầu.

## 1. Chức năng chính

**Kể quá trình Mochi bắt đầu nhiệm vụ giải cứu MiMi, dẫn người chơi vào Map 1.**

- **[Có trong dữ liệu]** Bắt đầu khi người chơi chọn Bắt đầu game ở Màn 1.
- **[Có trong dữ liệu]** Trình bày bằng video **hoặc** chuỗi cảnh có hiệu ứng hình ảnh; chưa chọn hướng cuối.
- **[Có trong dữ liệu]** Cả hai hướng có nút **Bỏ qua** để vào thẳng Màn 3 — Map 1.
- **[Chưa chốt]** Thời lượng, phụ đề, tạm dừng, hiệu ứng chuyển cảnh và cách rời cảnh ảnh cuối nếu không dùng Bỏ qua.

## 2. Nội dung bắt buộc

| Mốc | Cảnh cần truyền đạt | Trạng thái |
|---|---|---|
| 1 | Mochi đến vương quốc mèo Meowdoria | Có trong dữ liệu; dàn cảnh chưa chốt |
| 2 | Công chúa MiMi bị bắt cóc; Umbra là thủ lĩnh bắt cóc | Có trong dữ liệu; chi tiết vụ bắt cóc chưa có |
| 3 | Mochi nhận nhiệm vụ giải cứu từ Vua Leo | Có trong dữ liệu |
| 4 | Mochi lên đường giải cứu MiMi | Có trong dữ liệu |

Thứ tự trình bày theo bổ sung mới của chủ dự án. Chi tiết bảng thông báo công chúa mất tích trong cốt truyện cũ được giữ làm tham chiếu; vị trí đưa vào chuỗi cảnh chưa chốt. Không tự thêm nguyên nhân bắt cóc, nhân vật, lời thoại hoặc cảnh phụ.

## 3. Luồng vào / ra và điều khiển

### Hướng video

- Phát hết video thì tự chuyển vào Màn 3 — Map 1.
- Có nút **Bỏ qua** để dừng phần mở truyện và vào thẳng Map 1.

### Hướng hiệu ứng hình ảnh

| Nút | Cảnh đầu | Cảnh giữa | Cảnh cuối |
|---|---|---|---|
| Quay lại | Không xuất hiện | Hiện, bấm để về cảnh trước | Hiện, bấm để về cảnh trước |
| Tiếp tục | Hiện, bấm để sang cảnh kế | Hiện, bấm để sang cảnh kế | Vẫn hiện nhưng vô hiệu hóa, không kích hoạt sự kiện |
| Bỏ qua | Hiện, bấm được | Hiện, bấm được | Hiện, bấm được |

**Bỏ qua** ở mọi cảnh đều dẫn thẳng tới Map 1. **[Chưa chốt]** Cách kết thúc cảnh cuối nếu không bấm Bỏ qua; không tự đổi Tiếp tục thành Bắt đầu hoặc tự cho nút đang vô hiệu hóa phát sự kiện.

| Sự kiện | Kết quả | Điểm còn chờ |
|---|---|---|
| Bắt đầu game ở Màn 1 | Mở Màn 2 | Chọn hình thức media |
| Video phát hết | Tự vào Map 1 | Hiệu ứng chuyển cảnh |
| Bấm Bỏ qua ở video hoặc chuỗi ảnh | Vào thẳng Map 1 | Mỹ thuật nút |
| Chờ tải dữ liệu Map 1 | Hiện Loading, vào Map 1 khi dữ liệu sẵn sàng | Giao diện Loading thiết kế sau |
| Đến cảnh ảnh cuối | Tiếp tục bị vô hiệu hóa; Quay lại và Bỏ qua vẫn dùng được | Cách hoàn tất không qua Bỏ qua |

Bỏ qua cốt truyện không đồng nghĩa bỏ qua việc tải dữ liệu. Loading chỉ hỗ trợ chuyển tới Map 1, không thêm màn cốt truyện khác. Chi tiết màn phụ tại [map.md](map.md).

## 4. Tài nguyên

| Tài nguyên | Trạng thái | Cần cung cấp/chốt |
|---|---|---|
| [Tài liệu cốt truyện](Cat%20Knight%20%E2%80%93%20Game%20Story.docx) | Có tham chiếu | Đồng bộ thứ tự trình bày theo yêu cầu mới |
| Video hoặc ảnh từng mốc | Chưa có bản cuối | Media, độ dài và khung hình |
| Thoại/phụ đề | Chưa chốt | Nội dung đã duyệt, font đủ dấu nếu dùng |
| Nhạc/âm thanh | Chưa chốt | Tài nguyên và thời điểm phát |
| Giao diện điều khiển | Quy tắc nút đã xác định theo từng hướng | Asset Quay lại/Tiếp tục/Bỏ qua, trạng thái vô hiệu hóa |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M02-01:** Chọn video hay hiệu ứng hình ảnh; xác định định dạng/tỷ lệ màn hình.
- [ ] **M02-02:** Duyệt nội dung bốn mốc, media và thời lượng từng mốc.
- [ ] **M02-03:** Chốt phụ đề/tạm dừng và cách rời cảnh ảnh cuối không qua Bỏ qua; giữ nguyên quy tắc nút đã yêu cầu.

### B. Dựng khung

- [ ] **M02-04:** Dựng vùng trình bày media; asset thiếu dùng placeholder có nhãn.
- [ ] **M02-05:** Xếp đủ bốn mốc theo thứ tự; dựng nút đúng hình thức phát được chọn.
- [ ] **M02-06:** Duyệt luồng từ menu vào phần mở và sang Map 1, gồm Loading khi chờ dữ liệu.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M02-07:** Tích hợp media và điều khiển phát; xử lý thiếu/lỗi media theo phương án được duyệt.
- [ ] **M02-08:** Với video, hết video hoặc Bỏ qua đều vào Map 1 đúng một lần; không để media tiếp tục phát sau chuyển màn.
- [ ] **M02-09:** Với ảnh, tích hợp Quay lại/Tiếp tục/Bỏ qua đúng bảng mục 3; nối cách kết thúc cảnh cuối sau khi được chốt.

### D. Kiểm thử / nghiệm thu

- [ ] **M02-10:** Bắt đầu từ menu; đủ bốn mốc đúng thứ tự với hình thức media được chọn.
- [ ] **M02-11:** Video hết hoặc Bỏ qua chỉ chuyển Map 1 một lần, kể cả khi hai sự kiện xảy ra sát nhau; chờ dữ liệu qua Loading nếu cần.
- [ ] **M02-12:** Chuỗi ảnh ẩn Quay lại ở cảnh đầu; Tiếp tục luôn hiện nhưng không nhận sự kiện ở cảnh cuối; Bỏ qua dùng được ở mọi cảnh. Cách hoàn tất cảnh cuối và xử lý lỗi media đúng quyết định đã duyệt.

## 6. Tiêu chí hoàn thành

**Dựng khung đạt khi:** thấy đủ bốn mốc với asset duyệt hoặc placeholder có nhãn; nút đúng vị trí/trạng thái đã duyệt.

**Chức năng đạt khi:** hình thức được chọn dẫn đúng vào Map 1; Bỏ qua hoạt động đúng; quy tắc nút và kết thúc video/ảnh không mâu thuẫn. Nhánh ảnh chưa hoàn tất nghiệm thu luồng xem hết nếu chưa chốt cách rời cảnh cuối ngoài Bỏ qua. Không coi việc viết tài liệu là đã triển khai.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Video hay hiệu ứng hình ảnh | Sản xuất/tích hợp media | Chưa chốt |
| Thời lượng và hiệu ứng chuyển mốc | Tích hợp phát | Chưa chốt |
| Cách rời cảnh ảnh cuối không qua Bỏ qua | Hoàn thiện luồng xem hết | Chưa chốt; Tiếp tục vẫn phải vô hiệu hóa |
| Phụ đề và tạm dừng | Thiết kế điều khiển bổ sung | Chưa chốt; Bỏ qua đã có yêu cầu |
| Lỗi/thiếu media xử lý ra sao | Nghiệm thu bản chạy | Chưa chốt |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi ngày `YYYY-MM-DD`; thay đổi mốc truyện/luồng cần đồng bộ [map.md](map.md) và màn liên quan.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M02-BS01 | 2026-12-08 | Danh sách ảnh linh hoạt, điều hướng chuỗi ảnh, Bỏ qua/Vào Map 1 theo mục 2–3 | Media/UI | Theo yêu cầu tiếp theo | Đúng trạng thái nút và khung 16:9; không OCR ảnh | Khung đã dựng; chờ scene Map 1 thật và asset cuối |

## 9. Nhật ký tiến độ

Checkbox trống = chưa hoàn tất. Nếu không dùng một hình thức, ghi “Không áp dụng” kèm quyết định chọn hình thức còn lại.

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| 2026-12-09 | M02-BS01 | Đang chờ nghiệm thu | StoryIntro dùng `StoryIntroSlides.asset`; khung 16:9; PlayMode 3/3, EditMode 5/5 | Chờ scene Map 1 thật; chưa có quyết định Android/iOS; asset/fade cuối còn chờ |
