# Màn 6 — Map 4: Phòng giam / Trận Rồng Umbra

> **Dự án:** Cat Knight. **Trạng thái triển khai:** Chưa thực hiện.
> **Nguồn:** [map.md](map.md). **Màn trước:** [Map 3](man-05-map-3-vuc-dung-nham.md). **Màn tiếp:** [Kết truyện và credit](man-07-ket-truyen-credit.md).
>
> “Phòng giam” là tên tạm từ cốt truyện. Chỉ cập nhật tài liệu; checklist triển khai/kiểm thử là **[Đề xuất]**, thực hiện khi chủ dự án yêu cầu.

## 1. Chức năng chính

**Giới thiệu boss cuối, giao chiến với Rồng Umbra, gặp MiMi sau chiến thắng rồi sang Màn 7.**

- **[Có trong dữ liệu]** Phòng tối, ánh sáng lạnh từ song sắt; MiMi bị giam phía cuối phòng. Umbra chặn đường giải cứu.
- **[Có trong dữ liệu]** Có giao diện giới thiệu boss cuối trước trận; đóng giao diện mới bắt đầu giao chiến. Phần giới thiệu thuộc Màn 6, không tính là màn chính mới.
- **[Có trong dữ liệu]** Mochi xuất hiện tại điểm bắt đầu. Giao diện gameplay giống Map 1–3: joystick dưới trái, đánh thường dưới phải, Ultimate nằm chéo phía trên nhưng **ẩn và không tương tác**, máu/giáp trên trái và Cài đặt trên phải.
- **[Có trong dữ liệu]** HUD máu/giáp có hiệu ứng tương ứng; có thể dùng biểu tượng trái tim/khiên. Bấm Cài đặt tạm dừng toàn bộ gameplay, mở bảng cài đặt và hiển thị tiến trình hiện tại.
- **[Có trong dữ liệu]** Boss có hiệu ứng riêng; khu boss và quái được bố trí theo layout. Đòn từng được nêu: phun lửa, lao xuống, triệu hồi Lính Bóng.
- **[Có trong dữ liệu]** Hạ Umbra, Mochi gặp MiMi rồi tiến vào Màn 7. Máu Mochi về 0 mở giao diện chết; Thoát về Màn 1. Loading dùng khi chờ dữ liệu chuyển màn.

## 2. Phạm vi cảnh và boss

| Hạng mục | Nội dung | Tình trạng |
|---|---|---|
| Bối cảnh | Phòng giam tối, song sắt, ánh sáng lạnh | Có mô tả; asset/layout chờ |
| Nhân vật | Mochi, MiMi, Umbra | Vai trò đã có; bộ asset cuối chờ |
| Giới thiệu boss | Giao diện trước trận; đóng mới giao chiến | Có yêu cầu; hình thức, nội dung và nút đóng chờ |
| Boss/đòn | Phun lửa, lao xuống, gọi Lính Bóng | Chờ AI, thông số, tín hiệu cảnh báo và hiệu ứng |
| Pha hai | Chưa xác định | Chưa chốt |
| Điều khiển/HUD | Dùng chung bố cục Map 1–3 | Đã có yêu cầu; asset/hiệu ứng chi tiết chờ |
| Cài đặt/tử vong/Loading | Dùng hành vi chung của các map | Chi tiết xem [map.md](map.md) |
| Đầu ra | Thắng Umbra, gặp MiMi, sang Màn 7 | Có yêu cầu; cách dàn cảnh chờ |
| Mở cửa giam | Gắn với cảnh gặp/giải cứu và chuyển sang kết truyện | Điểm cắt giữa hai màn chưa chốt |

## 3. Luồng trải nghiệm dự kiến

1. Từ Map 3, chờ dữ liệu Map 4 qua Loading nếu cần; Mochi xuất hiện tại điểm bắt đầu.
2. Hiển thị giao diện giới thiệu Umbra; trận đánh chưa hoạt động.
3. Người chơi đóng giới thiệu; bắt đầu giao chiến theo cơ chế boss được duyệt.
4. Hạ Umbra, gặp MiMi.
5. Chuyển sang Màn 7 để trình bày kết truyện đến lễ trao danh hiệu.

Điểm cắt chính xác của cảnh mở cửa/giải cứu giữa Màn 6 và Màn 7 chưa chốt. Không phát lại toàn bộ trận đánh hoặc lặp cảnh giải cứu đã diễn ra.

Trong trận, Cài đặt dừng toàn bộ gameplay, hiển thị tiến trình; máu về 0 mở màn tử vong với nút Thoát về menu. Bảng trạng thái riêng hay chung với cài đặt, cách đóng/quay lại, checkpoint và chơi lại vẫn chưa chốt. Xem ba màn phụ trong [map.md](map.md).

Không tự thêm kết thúc, pha boss, kích thước đấu trường, đường đi hoặc cơ chế hồi sinh ngoài yêu cầu.

## 4. Tài nguyên

| Tài nguyên | Trạng thái | Cần cung cấp/chốt |
|---|---|---|
| Nền/tileset phòng giam | Chưa có bản cuối | Phòng, nền, song sắt, ánh sáng |
| Cửa giam | Chưa có bản cuối | Sprite, animation, trạng thái mở/đóng |
| Umbra/Lính Bóng | Chưa có bản cuối | Sprite, animation, hiệu ứng, hitbox và AI/đòn |
| MiMi | Có tham chiếu cốt truyện | Sprite, animation, vị trí/hoạt cảnh gặp Mochi |
| Layout đấu trường | Chưa có | Điểm bắt đầu, biên, khu quái/boss, khu giam |
| Giới thiệu boss | Chưa có thiết kế | Hình thức, nội dung được duyệt, điều khiển đóng |
| Điều khiển/HUD và màn phụ | Đã có bố cục chung | Asset, hiệu ứng máu/giáp, bảng cài đặt/trạng thái, màn chết; Loading thiết kế sau |
| Chuyển Màn 7 | Chưa có kỹ thuật | Trạng thái thắng/gặp MiMi, mở cửa giam và điểm bắt đầu media kết truyện |

## 5. Kế hoạch thực hiện

### A. Chuẩn bị

- [ ] **M06-01:** Chốt tên hiển thị Map 4 và nội dung/hình thức giới thiệu boss.
- [ ] **M06-02:** Chốt layout, kích thước đấu trường, điểm bắt đầu, vị trí Umbra/MiMi và biên di chuyển.
- [ ] **M06-03:** Nhận/duyệt nền, song sắt, cửa giam, Umbra, MiMi, hiệu ứng và asset UI.
- [ ] **M06-04:** Chốt máu, pha, AI, tín hiệu cảnh báo, phun lửa, lao xuống và triệu hồi Lính Bóng; không tự thêm đòn.
- [ ] **M06-05:** Chốt cảnh gặp MiMi/mở cửa giam và điểm bàn giao Màn 7; xử lý thắng/thua đồng thời nếu cần. Chỉ thêm checkpoint/chơi lại sau quyết định riêng.

### B. Dựng khung map

- [ ] **M06-06:** Dựng điểm bắt đầu, đấu trường, vị trí Umbra, khu giam MiMi và HUD dùng chung.
- [ ] **M06-07:** Dựng khung giới thiệu boss; asset thiếu có placeholder; Ultimate ẩn.
- [ ] **M06-08:** Kiểm tra khu giam nhận biết được nhưng không tự cho phép giải cứu trước chiến thắng.

### C. Tích hợp chức năng — khi được yêu cầu

- [ ] **M06-09:** Tích hợp joystick/đánh thường, camera, collider và giới hạn đấu trường; không nhận input gameplay trong giới thiệu boss.
- [ ] **M06-10:** Chỉ kích hoạt trận khi đóng giới thiệu; tích hợp AI/đòn/hiệu ứng boss theo thiết kế.
- [ ] **M06-11:** Tích hợp máu/giáp, hiệu ứng HUD, Lính Bóng triệu hồi, Cài đặt/pause/tiến trình và tử vong với Thoát về Màn 1.
- [ ] **M06-12:** Ghi trạng thái Umbra bị hạ, thực hiện cảnh gặp MiMi rồi chuyển Màn 7; dùng Loading khi cần.
- [ ] **M06-13:** Đồng bộ mở cửa/giải cứu với media kết truyện, tránh thực hiện lại cùng sự kiện.

### D. Kiểm thử / nghiệm thu

- [ ] **M06-14:** Từ Map 3 vào đúng điểm bắt đầu; hiện giới thiệu, boss không đánh trước khi đóng; đóng nhiều lần không khởi động trận trùng.
- [ ] **M06-15:** Joystick/đánh thường/HUD đúng bố cục; Ultimate ẩn và không nhận input; đòn boss/tín hiệu cảnh báo đúng thiết kế.
- [ ] **M06-16:** Thắng Umbra rồi gặp MiMi, chuyển đúng một lần sang Màn 7; không phát lại trận hoặc lặp giải cứu.
- [ ] **M06-17:** Cài đặt dừng gameplay, sát thương, quái/boss và hiệu ứng gameplay; UI vẫn dùng được, hiện tiến trình. Máu về 0 mở màn chết; Thoát về menu. Không mặc định có chơi lại.
- [ ] **M06-18:** Không giải cứu MiMi trước điều kiện thắng; Loading chờ dữ liệu đúng màn đích trước khi bàn giao.

## 6. Tiêu chí hoàn thành

**Dựng cảnh đạt khi:** phòng giam, đấu trường, Umbra và MiMi nhận diện đúng; layout được duyệt; có khung giới thiệu boss và UI chung.

**Chức năng đạt khi:** đóng giới thiệu mới đánh boss; điều khiển/HUD, pause và tử vong đúng yêu cầu; thắng rồi gặp MiMi và chuyển một lần sang Màn 7. Không thêm pha/đòn chưa duyệt. Chỉ đánh dấu sau kiểm thử thực tế.

## 7. Quyết định còn chờ

| Quyết định | Cần chốt trước | Kết quả duyệt |
|---|---|---|
| Tên chính thức Map 4, giới thiệu boss | Nhãn/tiêu đề/UI giới thiệu | Chưa chốt |
| Kích thước/biên đấu trường | Dựng collision/camera | Chưa chốt |
| Pha hai, AI/đòn, cảnh báo, cân bằng và hiệu ứng | Tích hợp boss | Chưa chốt |
| Hình thức/hiệu ứng HUD, trường tiến trình và cách đóng cài đặt | Tích hợp UI | Bố cục chung đã có; chi tiết chờ |
| Checkpoint/chơi lại, thắng/thua đồng thời | Kiểm thử trận | Chưa chốt; máu về 0 mở màn chết đã có yêu cầu |
| Gặp MiMi, mở cửa giam và điểm bàn giao Màn 7 | Tích hợp kết truyện | Đã chốt gặp MiMi trước Màn 7; cách dàn cảnh/điểm cắt chờ |

## 8. Yêu cầu bổ sung từ chủ dự án

Ghi ngày `YYYY-MM-DD`; đổi tên, điều kiện thắng hoặc đầu ra cần đồng bộ [map.md](map.md) và Màn 7.

| Mã yêu cầu | Ngày | Nội dung / hành vi mong muốn | Asset liên quan | Ưu tiên | Tiêu chí chấp nhận | Trạng thái |
|---|---|---|---|---|---|---|
| M06-BS01 | 2026-12-08 | UI như Map 1–3; đóng giới thiệu mới đánh Umbra; thắng, gặp MiMi rồi vào Màn 7 | Boss/UI/media | Theo yêu cầu tiếp theo | Đúng luồng mục 3 và checklist mục 5 | Đã ghi nhận; chưa triển khai |

## 9. Nhật ký tiến độ

| Ngày (`YYYY-MM-DD`) | Mã việc / yêu cầu | Trạng thái | Kết quả kiểm thử / bằng chứng | Vướng mắc / bước tiếp |
|---|---|---|---|---|
| | | | | |
