# Màn 4 — Map 2: Hang Đen

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Chưa thực hiện.
> **Nguồn:** [map.md](map.md). **Màn trước:** [Map 1](man-03-map-1-rung-suong-mu.md). **Màn tiếp:** [Map 3 — Vực Dung Nham](man-05-map-3-vuc-dung-nham.md).
>
> Chỉ cập nhật tài liệu. Checklist triển khai/kiểm thử là **[Đề xuất]**, thực hiện khi chủ dự án yêu cầu. Không coi yêu cầu đã ghi nhận là chức năng đã chạy.

## 1. Chức năng chính

**Tăng thử thách sau Map 1 bằng quái nhanh hơn và chướng ngại; kết thúc bằng Nhện Chúa Silka.**

- **[Có trong dữ liệu]** Hang tông xanh tím lạnh, tinh thể phát sáng. Quái: Dơi Hang, Nhện Con; boss: Nhện Chúa Silka.
- **[Có trong dữ liệu]** Bẫy gai, cầu đá rơi, hố sâu theo cốt truyện cũ; phần thưởng nâng cấp giáp. Cơ chế chướng ngại và tơ làm chậm chưa chốt.
- **[Có trong dữ liệu]** Chủ dự án tự thiết kế layout; Mochi xuất hiện tại điểm bắt đầu. Quái và boss có khu vực riêng, hiệu ứng riêng.
- **[Có trong dữ liệu]** Joystick góc dưới trái; đánh thường góc dưới phải. Ultimate nằm chéo phía trên đánh thường nhưng hiện tại **ẩn và không tương tác**.
- **[Có trong dữ liệu]** Góc trên trái hiển thị máu/giáp và hiệu ứng tương ứng; có thể dùng biểu tượng trái tim/khiên, chưa chốt hình thức cuối.
- **[Có trong dữ liệu]** Nút Cài đặt góc trên phải tạm dừng toàn bộ gameplay, mở cài đặt và hiển thị tiến trình hiện tại.
- **[Có trong dữ liệu]** Máu về 0 mở giao diện chết, có nút Thoát về Màn 1. Loading dùng khi chờ dữ liệu chuyển màn; chủ dự án thiết kế giao diện Loading sau.

## 2. Phạm vi cảnh

| Hạng mục | Nội dung | Tình trạng |
|---|---|---|
| Môi trường | Hang xanh tím, tinh thể phát sáng | Có mô tả; chờ asset cuối |
| Quái/boss | Dơi Hang, Nhện Con, Silka; khu vực và hiệu ứng riêng | Chờ layout, AI, sprite và thông số |
| Chướng ngại | Bẫy gai, cầu đá rơi, hố sâu | Cơ chế chờ thống nhất góc nhìn |
| Phần thưởng | Nâng cấp giáp | Chờ tác dụng, cách trao/hiển thị và duy trì giữa các map |
| Điểm vào/ra | Điểm bắt đầu từ Map 1 / cổng Map 3 | Cổng là luồng dự kiến; vị trí/cơ chế chờ layout |
| Điều khiển/HUD | Joystick, đánh thường, Ultimate ẩn, máu/giáp | Vị trí đã chốt; chờ hình thức và asset |
| Cài đặt/trạng thái | Pause gameplay, hiển thị tiến trình | Chờ trường thông tin và cách đóng bảng |
| Tử vong/Loading | Màn phụ dùng chung khi hết máu/chuyển màn | Có yêu cầu; chưa triển khai |
| Checkpoint/chơi lại | Chưa có quy tắc | Không mặc định bổ sung |

## 3. Luồng trải nghiệm dự kiến

1. Từ Map 1, chờ dữ liệu Hang Đen qua Loading nếu cần; Mochi xuất hiện tại điểm bắt đầu theo layout chủ dự án.
2. Dùng joystick/đánh thường, đi qua khu Dơi Hang, Nhện Con và chướng ngại đã duyệt.
3. Giao chiến với Nhện Chúa Silka tại khu boss.
4. Hạ Silka, nhận nâng cấp giáp; dự kiến qua cổng sang Map 3.

Trong khi chơi: Cài đặt dừng toàn bộ gameplay và hiển thị tiến trình; máu về 0 mở màn tử vong, Thoát về menu. Chưa chốt cách đóng bảng/tiếp tục gameplay, checkpoint hoặc hồi sinh.

**Không tự chốt:** số lượng quái/bẫy, sát thương, cách rơi cầu, xử lý hố, tơ làm chậm và cơ chế chơi lại.

**Màn phụ liên quan:** trạng thái/cài đặt, nhân vật tử vong và Loading được mô tả trong [map.md](map.md). Việc bảng trạng thái dùng chung với cài đặt hay là bảng riêng chưa chốt.

## 4. Tài nguyên

| Tài nguyên | Trạng thái | Cần cung cấp/chốt |
|---|---|---|
| Nền/tileset hang | Chưa có bản cuối | Đá, nền, kích thước tile, giấy phép |
| Tinh thể/trang trí | Chưa có bản cuối | Sprite, ánh sáng/hiệu ứng môi trường nếu dùng |
| Dơi Hang/Nhện Con/Silka | Chưa có bản cuối | Sprite, animation, hitbox, AI và hiệu ứng riêng |
| Bẫy/cầu/hố | Chưa có asset/cơ chế cuối | Asset, tín hiệu cảnh báo, quy tắc reset |
| Layout | Do chủ dự án thiết kế | Điểm bắt đầu, tuyến đi, bẫy, khu quái/boss, cổng |
| Nâng cấp giáp | Có tên phần thưởng | Tác dụng, cách trao/hiển thị và duy trì giữa các map |
| Điều khiển/HUD và màn phụ | Đã có yêu cầu bố cục | Asset và hiệu ứng UI; Loading thiết kế sau |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M04-01:** Chốt góc nhìn, camera/collider, tỷ lệ màn hình và quy tắc chướng ngại.
- [ ] **M04-02:** Nhận layout chủ dự án; xác định điểm bắt đầu, vùng quái/bẫy/boss và cổng; chỉ thêm checkpoint nếu có yêu cầu.
- [ ] **M04-03:** Nhận/duyệt tileset, tinh thể, quái/Silka, hiệu ứng, chướng ngại và asset UI.
- [ ] **M04-04:** Chốt tác dụng, cách trao/hiển thị và duy trì nâng cấp giáp; không mặc định có save/load.

### B. Dựng khung map

- [ ] **M04-05:** Dựng nền hang, tuyến đi, khu quái/bẫy/boss và cổng theo layout chủ dự án.
- [ ] **M04-06:** Dùng placeholder có nhãn cho bẫy/cầu/hố và asset thiếu; dựng bố cục HUD/điều khiển với Ultimate ẩn.
- [ ] **M04-07:** Kiểm tra tuyến chính, điểm xuất phát; không tự thêm đường/phòng.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M04-08:** Tích hợp joystick, đánh thường, camera và collider từ hệ thống chung.
- [ ] **M04-09:** Tích hợp AI/hiệu ứng riêng của Dơi Hang, Nhện Con và Silka trong các khu được duyệt.
- [ ] **M04-10:** Tích hợp bẫy gai, cầu đá rơi và hố sâu, có tín hiệu/cách reset theo thiết kế.
- [ ] **M04-11:** Tích hợp chiến đấu, máu/giáp, tơ làm chậm nếu được duyệt, phần thưởng giáp và mở cổng Map 3 qua Loading khi cần.
- [ ] **M04-12:** Tích hợp hiệu ứng HUD, Cài đặt/pause/tiến trình và giao diện tử vong dùng chung; không tự thêm checkpoint/chơi lại.

### D. Kiểm thử / nghiệm thu

- [ ] **M04-13:** Từ Map 1 vào đúng điểm bắt đầu; joystick/đánh thường hoạt động; Ultimate ẩn, không nhận input; đi hết tuyến không bị kẹt.
- [ ] **M04-14:** Chướng ngại có hành vi/tín hiệu/reset đúng; không tiếp tục gây sát thương khi pause.
- [ ] **M04-15:** Hạ Silka trao giáp đúng một lần; HUD máu/giáp và hiệu ứng đúng.
- [ ] **M04-16:** Cổng Map 3 chỉ mở sau điều kiện thắng; Loading chờ đủ dữ liệu và chuyển đúng màn, không kích hoạt trùng.
- [ ] **M04-17:** Cài đặt dừng toàn bộ gameplay nhưng UI vẫn dùng được, hiển thị đúng tiến trình. Máu bằng 0 mở giao diện chết; Thoát về Màn 1.

## 6. Tiêu chí hoàn thành

**Dựng cảnh đạt khi:** nhận diện đúng hang/tinh thể; điểm bắt đầu, các khu quái/bẫy/boss/cổng theo layout chủ dự án; UI đúng vị trí, asset thiếu có nhãn.

**Chức năng đạt khi:** chướng ngại không gây kẹt tiến trình; điều khiển/HUD, pause và tử vong đúng yêu cầu; Ultimate ẩn; phần thưởng giáp và chuyển Map 3 hoạt động đúng. Chỉ đánh dấu sau kiểm thử thực tế.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Góc nhìn/camera/collider, tỷ lệ màn hình | Dựng map/UI | Chưa chốt |
| Cơ chế bẫy, cầu rơi, hố sâu | Tích hợp chướng ngại | Chưa chốt |
| Tơ làm chậm, AI/đòn/cân bằng và hiệu ứng Silka | Tích hợp boss | Chưa chốt |
| Tác dụng nâng cấp giáp | Tích hợp phần thưởng | Chưa chốt |
| Layout và spawn | Dựng chi tiết | Chờ thiết kế chủ dự án |
| Hình thức/hiệu ứng HUD, trường tiến trình, cách đóng bảng trạng thái/cài đặt | Tích hợp UI | Bố cục đã chốt; chi tiết chờ |
| Checkpoint/chơi lại, điều kiện cổng | Tích hợp luồng map | Chưa chốt; tử vong và Thoát về menu đã có yêu cầu |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi ngày `YYYY-MM-DD`; thay đổi boss/phần thưởng/luồng cần đồng bộ [map.md](map.md) và màn liền kề.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M04-BS01 | 2026-12-08 | Layout chủ dự án; điều khiển, HUD, pause/tiến trình, tử vong và Loading theo mục 1–3 | Map/UI/hiệu ứng | Theo yêu cầu tiếp theo | Đúng checklist mục 5 | Đã ghi nhận; chưa triển khai |

## 9. Nhật ký tiến độ

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| | | | | |
