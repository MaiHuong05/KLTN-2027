# Màn 5 — Map 3: Vực Dung Nham

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Chưa thực hiện.
> **Nguồn:** [map.md](map.md). **Màn trước:** [Map 2](man-04-map-2-hang-den.md). **Màn tiếp:** [Map 4 — Phòng giam](man-06-map-4-phong-giam.md).
>
> Chỉ cập nhật tài liệu. Checklist triển khai/kiểm thử là **[Đề xuất]**, thực hiện khi chủ dự án yêu cầu. Không coi yêu cầu đã ghi nhận là chức năng đã chạy.

## 1. Chức năng chính

**Vùng thử thách thứ ba trước trận Umbra; môi trường dung nham và boss Hộ Pháp Đá Golem.**

- **[Có trong dữ liệu]** Tông đỏ cam, dung nham, tro bụi. Quái: Lính Bóng, Lửa Con; boss: Hộ Pháp Đá Golem.
- **[Có trong dữ liệu]** Cầu dung nham, bục di động và chuỗi bẫy theo cốt truyện cũ; thắng boss tăng máu tối đa.
- **[Có trong dữ liệu]** Chủ dự án tự thiết kế layout; Mochi xuất hiện tại điểm bắt đầu. Quái và boss có khu vực riêng, hiệu ứng riêng.
- **[Có trong dữ liệu]** Joystick góc dưới trái; đánh thường góc dưới phải. Ultimate nằm chéo phía trên đánh thường nhưng hiện tại **ẩn và không tương tác**.
- **[Có trong dữ liệu]** Góc trên trái hiển thị máu/giáp và hiệu ứng tương ứng; có thể dùng biểu tượng trái tim/khiên, chưa chốt hình thức cuối.
- **[Có trong dữ liệu]** Nút Cài đặt góc trên phải tạm dừng toàn bộ gameplay, mở cài đặt và hiển thị tiến trình hiện tại.
- **[Có trong dữ liệu]** Máu về 0 mở giao diện chết, có nút Thoát về Màn 1. Loading dùng khi chờ dữ liệu chuyển màn; chủ dự án thiết kế giao diện Loading sau.
- **[Chưa chốt]** EXP, sát thương môi trường, cơ chế bục/bẫy, hiệu ứng ánh sáng/tro chuyển động.

## 2. Phạm vi cảnh

| Hạng mục | Nội dung | Tình trạng |
|---|---|---|
| Môi trường | Dung nham, tro bụi, tông đỏ cam | Có mô tả; chờ asset/hiệu ứng |
| Quái/boss | Lính Bóng, Lửa Con, Golem; khu vực và hiệu ứng riêng | Chờ layout, AI, sprite và thông số |
| Chướng ngại | Cầu dung nham, bục di động, chuỗi bẫy | Cơ chế chưa chốt |
| Phần thưởng | Tăng máu tối đa | Chờ lượng tăng và cách duy trì giữa các map |
| EXP | Không xác định | Chưa chốt |
| Điểm vào/ra | Điểm bắt đầu từ Map 2 / cổng Map 4 | Cổng là luồng dự kiến; vị trí/cơ chế chờ layout |
| Điều khiển/HUD | Joystick, đánh thường, Ultimate ẩn, máu/giáp | Vị trí đã chốt; chờ hình thức và asset |
| Cài đặt/trạng thái | Pause gameplay, hiển thị tiến trình | Chờ trường thông tin và cách đóng bảng |
| Tử vong/Loading | Màn phụ dùng chung khi hết máu/chuyển màn | Có yêu cầu; chưa triển khai |
| Checkpoint/chơi lại | Chưa có quy tắc | Không mặc định bổ sung |

## 3. Luồng trải nghiệm dự kiến

1. Từ Map 2, chờ dữ liệu Vực Dung Nham qua Loading nếu cần; Mochi xuất hiện tại điểm bắt đầu theo layout chủ dự án.
2. Dùng joystick/đánh thường để vượt vùng nguy hiểm, gặp Lính Bóng và Lửa Con.
3. Tiếp cận khu Golem qua các chướng ngại được duyệt.
4. Hạ Golem, tăng máu tối đa; dự kiến qua cổng tới Map 4 để gặp Umbra.

Trong khi chơi: Cài đặt dừng toàn bộ gameplay và hiển thị tiến trình; máu về 0 mở màn tử vong, Thoát về menu. Chưa chốt cách đóng bảng/tiếp tục gameplay, checkpoint hoặc hồi sinh.

**Không tự chốt:** sát thương dung nham, số lượng phòng/bẫy, chuyển động bục, lượng tăng máu, EXP và cơ chế chơi lại.

**Màn phụ liên quan:** trạng thái/cài đặt, nhân vật tử vong và Loading được mô tả trong [map.md](map.md). Việc bảng trạng thái dùng chung với cài đặt hay là bảng riêng chưa chốt.

## 4. Tài nguyên

| Tài nguyên | Trạng thái | Cần cung cấp/chốt |
|---|---|---|
| Nền/tileset dung nham | Chưa có bản cuối | Đá, dung nham, kích thước tile, giấy phép |
| Cầu/bục/bẫy | Chưa có asset/cơ chế cuối | Asset, tín hiệu, chuyển động và reset |
| Hiệu ứng tro/ánh sáng | Chưa chốt | Có dùng hay không, giới hạn hiệu năng |
| Lính Bóng/Lửa Con/Golem | Chưa có bản cuối | Sprite, animation, hitbox, AI và hiệu ứng riêng |
| Layout | Do chủ dự án thiết kế | Điểm bắt đầu, đường đi, vùng nguy hiểm, khu quái/boss, cổng |
| Tăng máu/EXP | Chưa đủ chi tiết | Lượng, giới hạn và cách hiển thị; EXP chỉ thêm nếu được duyệt |
| Điều khiển/HUD và màn phụ | Đã có yêu cầu bố cục | Asset và hiệu ứng UI; Loading thiết kế sau |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M05-01:** Chốt góc nhìn, camera/collider, tỷ lệ màn hình và cách xử lý sát thương môi trường.
- [ ] **M05-02:** Nhận layout chủ dự án; xác định điểm bắt đầu, khu quái, dung nham/cầu/bục/bẫy, khu Golem và cổng; chỉ thêm checkpoint nếu có yêu cầu.
- [ ] **M05-03:** Nhận/duyệt tileset, trang trí, chướng ngại, quái/Golem, hiệu ứng và asset UI.
- [ ] **M05-04:** Chốt lượng tăng máu tối đa, giới hạn và có/không có EXP; không mặc định có save/load.

### B. Dựng khung map

- [ ] **M05-05:** Dựng điểm bắt đầu, tuyến đi, vùng nguy hiểm, khu quái/Golem và cổng theo layout chủ dự án.
- [ ] **M05-06:** Dùng placeholder có nhãn cho asset thiếu; dựng bố cục HUD/điều khiển với Ultimate ẩn.
- [ ] **M05-07:** Rà tuyến chính; không tự thêm phòng/cơ chế chưa duyệt.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M05-08:** Tích hợp joystick, đánh thường, camera và collider từ hệ thống chung.
- [ ] **M05-09:** Tích hợp AI/hiệu ứng riêng của Lính Bóng, Lửa Con và Golem trong các khu được duyệt.
- [ ] **M05-10:** Tích hợp sát thương dung nham, cầu/bục di động và chuỗi bẫy theo thiết kế chốt.
- [ ] **M05-11:** Tích hợp chiến đấu, máu/giáp, tăng máu tối đa và mở cổng Map 4 qua Loading khi cần.
- [ ] **M05-12:** Tích hợp hiệu ứng HUD, Cài đặt/pause/tiến trình và giao diện tử vong dùng chung; không tự thêm checkpoint/chơi lại.

### D. Kiểm thử / nghiệm thu

- [ ] **M05-13:** Từ Map 2 vào đúng điểm bắt đầu; joystick/đánh thường hoạt động; Ultimate ẩn, không nhận input; đi hết tuyến không bị kẹt.
- [ ] **M05-14:** Dung nham, cầu/bục và bẫy đúng thiết kế; khi pause, chuyển động và sát thương gameplay đều dừng.
- [ ] **M05-15:** Hạ Golem tăng máu tối đa đúng một lần; HUD và hiệu ứng hiển thị đúng giá trị mới.
- [ ] **M05-16:** Cổng Map 4 chỉ mở sau điều kiện thắng; Loading chờ đủ dữ liệu và chuyển đúng màn, không kích hoạt trùng.
- [ ] **M05-17:** Kiểm tra hiệu năng/hiệu ứng; Cài đặt dừng toàn bộ gameplay nhưng UI vẫn dùng được, hiện đúng tiến trình. Máu bằng 0 mở giao diện chết; Thoát về Màn 1.

## 6. Tiêu chí hoàn thành

**Dựng cảnh đạt khi:** nhận diện Vực Dung Nham rõ; điểm bắt đầu, các khu nguy hiểm/quái/Golem/cổng theo layout chủ dự án; UI đúng vị trí, asset thiếu có nhãn.

**Chức năng đạt khi:** môi trường không gây kẹt tiến trình; điều khiển/HUD, pause và tử vong đúng yêu cầu; Ultimate ẩn; Golem trao tăng máu tối đa và dẫn tới Map 4. EXP chỉ có nếu được chốt. Chỉ đánh dấu sau kiểm thử thực tế.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Góc nhìn/camera/collider, tỷ lệ màn hình | Dựng map/UI | Chưa chốt |
| Sát thương dung nham/bục/cầu/bẫy | Tích hợp môi trường | Chưa chốt |
| Hiệu ứng tro/ánh sáng và giới hạn hiệu năng | Tích hợp hình ảnh | Chưa chốt |
| Lượng tăng máu, giới hạn, EXP | Tích hợp phần thưởng | Chưa chốt |
| Layout/spawn, AI/đòn/hiệu ứng Golem | Dựng chi tiết | Layout do chủ dự án; thông số chờ |
| Hình thức/hiệu ứng HUD, trường tiến trình, cách đóng bảng trạng thái/cài đặt | Tích hợp UI | Bố cục đã chốt; chi tiết chờ |
| Checkpoint/chơi lại, điều kiện cổng | Tích hợp luồng map | Chưa chốt; tử vong và Thoát về menu đã có yêu cầu |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi ngày `YYYY-MM-DD`; thay đổi boss/phần thưởng/luồng cần đồng bộ [map.md](map.md) và màn liền kề.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M05-BS01 | 2026-12-08 | Layout chủ dự án; điều khiển, HUD, pause/tiến trình, tử vong và Loading theo mục 1–3 | Map/UI/hiệu ứng | Theo yêu cầu tiếp theo | Đúng checklist mục 5 | Đã ghi nhận; chưa triển khai |

## 9. Nhật ký tiến độ

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| | | | | |
