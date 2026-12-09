# Màn 3 — Map 1: Rừng Sương Mù

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Chưa thực hiện.
> **Nguồn:** [map.md](map.md). **Màn trước:** [Mở đầu cốt truyện](man-02-mo-dau-cot-truyen.md). **Màn tiếp:** [Map 2 — Hang Đen](man-04-map-2-hang-den.md).
>
> Chỉ cập nhật tài liệu. Checklist triển khai/kiểm thử là **[Đề xuất]**, thực hiện khi chủ dự án yêu cầu. Không coi yêu cầu đã ghi nhận là chức năng đã chạy.

## 1. Chức năng chính

**Vùng gameplay đầu tiên, kết thúc bằng Nấm Chúa Mycor.**

- **[Có trong dữ liệu]** Rừng sương mù, tông xanh lục dịu, nấm phát sáng. Quái: Bóng Con, Nấm Độc; boss: Nấm Chúa Mycor.
- **[Có trong dữ liệu]** Hạ Mycor nhận nâng cấp kiếm, sát thương +1.
- **[Có trong dữ liệu]** Chủ dự án tự thiết kế layout; Mochi xuất hiện tại điểm bắt đầu. Quái và boss có khu vực riêng, hiệu ứng riêng.
- **[Có trong dữ liệu]** Joystick góc dưới trái; đánh thường góc dưới phải. Ultimate nằm chéo phía trên đánh thường nhưng hiện tại **ẩn và không tương tác**.
- **[Có trong dữ liệu]** Góc trên trái hiển thị máu/giáp và hiệu ứng tương ứng; có thể dùng biểu tượng trái tim/khiên, chưa chốt hình thức cuối.
- **[Có trong dữ liệu]** Nút Cài đặt góc trên phải tạm dừng toàn bộ gameplay, mở cài đặt và hiển thị tiến trình hiện tại.
- **[Có trong dữ liệu]** Máu về 0 mở giao diện chết, có nút Thoát về Màn 1. Loading dùng khi chờ dữ liệu chuyển màn; chủ dự án thiết kế giao diện Loading sau.

## 2. Phạm vi cảnh

| Hạng mục | Nội dung | Tình trạng |
|---|---|---|
| Môi trường | Rừng sương mù, nấm phát sáng | Có mô tả; chờ asset cuối |
| Quái/boss | Bóng Con, Nấm Độc, Mycor; khu vực và hiệu ứng riêng | Chờ layout, AI, sprite và thông số |
| Phần thưởng | Kiếm sát thương +1 | Chờ cách trao/hiển thị và duy trì giữa các map |
| Điểm vào/ra | Điểm bắt đầu từ Màn 2 / cổng Map 2 | Cổng là luồng dự kiến; vị trí/cơ chế chờ layout |
| Điều khiển/HUD | Joystick, đánh thường, Ultimate ẩn, máu/giáp | Vị trí đã chốt; chờ hình thức và asset |
| Cài đặt/trạng thái | Pause gameplay, hiển thị tiến trình | Chờ trường thông tin và cách đóng bảng |
| Tử vong/Loading | Màn phụ dùng chung khi hết máu/chuyển màn | Có yêu cầu; chưa triển khai |
| Checkpoint/chơi lại | Chưa có quy tắc | Không mặc định bổ sung |

## 3. Luồng trải nghiệm dự kiến

1. Kết thúc hoặc bỏ qua Màn 2; chờ dữ liệu Map 1 qua Loading nếu cần.
2. Mochi xuất hiện ở điểm bắt đầu theo layout chủ dự án; dùng joystick và đánh thường.
3. Đi qua các khu Bóng Con/Nấm Độc rồi tới khu Mycor.
4. Hạ Mycor, nhận nâng cấp kiếm +1; dự kiến qua cổng để vào Map 2.

Trong khi chơi: Cài đặt dừng toàn bộ gameplay và hiển thị tiến trình; máu về 0 mở màn tử vong, Thoát về menu. Chưa chốt cách đóng bảng/tiếp tục gameplay, checkpoint hoặc hồi sinh.

**Không tự chốt:** kích thước/phòng, tọa độ, số lượng và điều kiện spawn, thông số đánh, AI hoặc cơ chế chơi lại.

**Màn phụ liên quan:** trạng thái/cài đặt, nhân vật tử vong và Loading được mô tả trong [map.md](map.md). Việc bảng trạng thái dùng chung với cài đặt hay là bảng riêng chưa chốt.

## 4. Tài nguyên

| Tài nguyên | Trạng thái | Cần cung cấp/chốt |
|---|---|---|
| Nền/tileset rừng | Chưa có bản cuối | Bộ nền, kích thước tile, giấy phép |
| Trang trí | Chưa có danh sách cuối | Nấm, cây, sương và quy tắc dùng |
| Mochi | Có ảnh tham khảo | Sprite, animation và hiệu ứng gameplay |
| Bóng Con/Nấm Độc/Mycor | Chưa có bản cuối | Sprite, animation, hitbox, AI và hiệu ứng riêng |
| Layout | Do chủ dự án thiết kế | Điểm bắt đầu, đường đi, vùng quái/boss, cổng |
| Điều khiển/HUD | Đã có yêu cầu bố cục | Joystick, nút, máu/giáp và hiệu ứng |
| Màn phụ | Chưa có bản cuối | Bảng tiến trình/cài đặt, giao diện chết; Loading thiết kế sau |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M03-01:** Chốt góc nhìn, camera, collider và tỷ lệ màn hình trước khi dựng map.
- [ ] **M03-02:** Nhận layout chủ dự án; xác định điểm bắt đầu, vùng quái/boss và cổng; chỉ thêm checkpoint nếu có yêu cầu.
- [ ] **M03-03:** Nhận/duyệt tileset, trang trí, Mochi, quái/Mycor, hiệu ứng và asset UI.
- [ ] **M03-04:** Chốt cách trao/hiển thị và duy trì nâng cấp kiếm +1; không mặc định có save/load.

### B. Dựng khung map

- [ ] **M03-05:** Tổ chức map/scene theo phương án được duyệt; không mặc định một map = một file `.unity`.
- [ ] **M03-06:** Dựng đúng layout chủ dự án, điểm xuất phát, khu quái/boss và cổng bằng asset hoặc placeholder có nhãn.
- [ ] **M03-07:** Duyệt tuyến đi và bố cục điều khiển/HUD; Ultimate ẩn, không có vùng bấm hoạt động.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M03-08:** Tích hợp joystick, đánh thường, camera và collider theo hệ thống chung.
- [ ] **M03-09:** Tích hợp spawn/AI và hiệu ứng riêng của Bóng Con, Nấm Độc và Mycor trong các khu được duyệt.
- [ ] **M03-10:** Tích hợp chiến đấu, máu/giáp, hiệu ứng HUD và phần thưởng kiếm +1.
- [ ] **M03-11:** Mở cổng Map 2 theo điều kiện thắng; dùng Loading khi chờ dữ liệu đích.
- [ ] **M03-12:** Nối Cài đặt/pause/tiến trình và giao diện tử vong dùng chung; không tự thêm checkpoint/chơi lại.

### D. Kiểm thử / nghiệm thu

- [ ] **M03-13:** Từ kết thúc hoặc Bỏ qua Màn 2 vào đúng điểm bắt đầu Map 1; không vào gameplay khi dữ liệu chưa sẵn sàng.
- [ ] **M03-14:** Joystick/đánh thường hoạt động; Ultimate ẩn, không nhận input; tới boss không bị kẹt hay ra ngoài vùng hợp lệ.
- [ ] **M03-15:** Hạ Mycor trao kiếm +1 đúng một lần; máu/giáp và hiệu ứng cập nhật đúng.
- [ ] **M03-16:** Cổng Map 2 chỉ hoạt động sau điều kiện thắng; chuyển màn không kích hoạt trùng.
- [ ] **M03-17:** Cài đặt dừng nhân vật, quái/boss, sát thương và hiệu ứng gameplay; UI vẫn thao tác được, hiện đúng tiến trình. Máu bằng 0 mở giao diện chết; Thoát về Màn 1.

## 6. Tiêu chí hoàn thành

**Dựng cảnh đạt khi:** đúng bối cảnh/layout chủ dự án; điểm xuất phát, khu quái/boss, cổng và bố cục UI rõ; asset thiếu có nhãn.

**Chức năng đạt khi:** điều khiển/HUD đúng yêu cầu, Ultimate ẩn; pause và tử vong dùng đúng màn phụ; Mycor trao kiếm +1 và dẫn sang Map 2 đúng luồng. Chỉ đánh dấu sau kiểm thử thực tế, không dựa vào việc cập nhật tài liệu.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Góc nhìn, camera, collider, tỷ lệ màn hình | Dựng map/UI | Chưa chốt |
| Layout, kích thước, tọa độ và spawn | Dựng chi tiết | Chờ thiết kế chủ dự án |
| AI/đòn/cân bằng và hiệu ứng quái/Mycor | Tích hợp chiến đấu | Chưa chốt |
| Hình thức máu/giáp, hiệu ứng HUD và asset điều khiển | Hoàn thiện UI | Bố cục đã chốt; chi tiết chờ |
| Trường tiến trình, bảng trạng thái riêng hay chung, cách tiếp tục | Tích hợp cài đặt/trạng thái | Chưa chốt |
| Cổng, phần thưởng, checkpoint/chơi lại nếu có | Tích hợp luồng map | Chưa chốt; tử vong và Thoát về menu đã có yêu cầu |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi ngày `YYYY-MM-DD`; thay đổi boss/phần thưởng/luồng cần đồng bộ [map.md](map.md) và màn liên quan.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M03-BS01 | 2026-12-08 | Layout chủ dự án; điều khiển, HUD, pause/tiến trình, tử vong và Loading theo mục 1–3 | Map/UI/hiệu ứng | Theo yêu cầu tiếp theo | Đúng checklist mục 5 | Đã ghi nhận; chưa triển khai |

## 9. Nhật ký tiến độ

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| | | | | |
