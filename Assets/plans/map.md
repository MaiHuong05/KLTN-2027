# Cat Knight — Kế hoạch màn hình và cảnh

## 1. Phạm vi

Dự án có **7 màn chính** và **3 màn phụ**. Tài liệu này quản lý luồng chuyển màn và yêu cầu dùng chung; từng file riêng theo dõi thiết kế và tiến độ của màn tương ứng. Đây là cập nhật tài liệu, chưa triển khai scene, prefab, script, input, video hay gameplay trong Unity.

- **[Có trong dữ liệu]**: yêu cầu của chủ dự án hoặc nội dung từ cốt truyện đã cung cấp.
- **[Đề xuất]**: phương án để xem xét khi triển khai, không phải quyết định cuối.
- **[Chưa chốt]**: còn chờ quyết định hoặc tài nguyên; không tự bổ sung.

Tài nguyên: [Cốt truyện Cat Knight](Cat%20Knight%20%E2%80%93%20Game%20Story.docx), [ảnh bìa](baner.jpg), [ảnh tham khảo nhân vật](cat-knight.png), [scene mẫu](../Scenes/SampleScene.unity). Chủ dự án sẽ cung cấp bộ hình nút và tự thiết kế layout Map 1–3. Map 4 là khu đánh Rồng Umbra, tương ứng Phòng giam trong cốt truyện cũ. Không thêm vùng đất hay tuyến truyện mới.

“Màn” là một bước trải nghiệm, không nhất thiết là một file `.unity`. Credit thuộc Màn 7; phần giới thiệu Umbra thuộc Màn 6.

## 2. Bảy màn chính

| Màn | Chi tiết | Nội dung trọng tâm |
|---|---|---|
| 1 | [Khởi đầu](man-01-khoi-dau.md) | Menu, cài đặt, bảng âm thanh |
| 2 | [Mở đầu cốt truyện](man-02-mo-dau-cot-truyen.md) | Từ lúc tới vương quốc mèo đến khi lên đường giải cứu |
| 3 | [Map 1 — Rừng Sương Mù](man-03-map-1-rung-suong-mu.md) | Nấm Chúa Mycor; nâng cấp kiếm |
| 4 | [Map 2 — Hang Đen](man-04-map-2-hang-den.md) | Nhện Chúa Silka; nâng cấp giáp |
| 5 | [Map 3 — Vực Dung Nham](man-05-map-3-vuc-dung-nham.md) | Hộ Pháp Đá Golem; tăng máu tối đa |
| 6 | [Map 4 — Phòng giam](man-06-map-4-phong-giam.md) | Giới thiệu và giao chiến với Rồng Umbra; gặp MiMi sau chiến thắng |
| 7 | [Kết truyện và credit](man-07-ket-truyen-credit.md) | Từ lúc hạ rồng đến nhận danh hiệu, sau đó chiếu credit |

### Màn 1 — Khởi đầu

- Bố trí tên game và nhóm nút **Bắt đầu game**, **Cài đặt**, **Thoát** ở khu vực giữa và bên trái. Dùng ảnh bìa làm tham chiếu cho nền; cách cắt ảnh, logo và bộ nút cuối chờ duyệt.
- Nút ở góc trên bên phải mở bảng âm thanh, cho phép tắt âm/điều chỉnh âm lượng nhạc và chỉnh hiệu ứng. Chưa rõ phần hiệu ứng là rung hay hiệu ứng âm thanh.
- **Bắt đầu game** mở Màn 2. **Thoát** rời game; chưa chốt có hộp xác nhận hay không. Nội dung cụ thể của nút **Cài đặt** chưa chốt.

### Màn 2 — Mở đầu cốt truyện

Thứ tự trình bày: Mochi đến Meowdoria, câu chuyện cho thấy MiMi bị bắt cóc, Mochi nhận nhiệm vụ từ Vua Leo, rồi lên đường giải cứu. Umbra là thủ lĩnh bắt cóc theo cốt truyện. Dàn cảnh cụ thể, gồm cách thể hiện bảng thông báo công chúa mất tích, chưa chốt.

- **Video:** phát hết thì tự vào Map 1; nút **Bỏ qua** dẫn thẳng tới Map 1.
- **Chuỗi cảnh ảnh:** **Quay lại** chỉ ẩn ở cảnh đầu; **Tiếp tục** luôn hiển thị nhưng vô hiệu hóa ở cảnh cuối, không phát sinh sự kiện. **Bỏ qua** luôn hiển thị, bấm được ở mọi cảnh, dẫn thẳng tới Map 1.
- Chưa chọn video hay chuỗi ảnh. Chưa chốt cách rời cảnh ảnh cuối **nếu không bấm Bỏ qua**. Không tự thêm thoại, nguyên nhân bắt cóc hay sự kiện mới.

### Màn 3 — Map 1: Rừng Sương Mù

- Tông xanh lục dịu, nấm phát sáng. Quái: Bóng Con, Nấm Độc. Boss: Nấm Chúa Mycor.
- Hạ Mycor nhận nâng cấp kiếm, **sát thương +1**. Dự kiến qua cổng để vào Map 2.
- Chờ layout, tileset/nền rừng, vật thể trang trí và bộ hình quái/boss. Dự kiến đánh dấu điểm bắt đầu, tuyến đi, khu quái, khu boss và cổng.

### Màn 4 — Map 2: Hang Đen

- Hang tông xanh tím lạnh, tinh thể phát sáng. Quái nhanh hơn Map 1: Dơi Hang, Nhện Con. Boss: Nhện Chúa Silka.
- Tài liệu cũ nêu bẫy gai, cầu đá rơi, hố sâu và tơ làm chậm. Cơ chế chờ chốt góc nhìn gameplay.
- Hạ Silka nhận nâng cấp giáp. Dự kiến qua cổng để vào Map 3. Chờ layout, tileset/nền đá, tinh thể, hình quái/boss và tài nguyên chướng ngại.

### Màn 5 — Map 3: Vực Dung Nham

- Tông đỏ cam, dung nham, tro bụi. Quái: Lính Bóng, Lửa Con. Boss: Hộ Pháp Đá Golem.
- Tài liệu cũ nêu cầu dung nham, bục di động và chuỗi bẫy. Cách vận hành, sát thương môi trường và hiệu ứng tro/ánh sáng chưa chốt.
- Hạ Golem tăng máu tối đa; EXP chưa chốt. Dự kiến qua cổng để vào Map 4. Chờ layout, nền/tileset và tài nguyên cho chướng ngại, quái/boss.

### Màn 6 — Map 4: Phòng giam / Trận Rồng Umbra

- Phòng tối, ánh sáng lạnh từ song sắt. MiMi bị giam cuối phòng; Umbra chặn đường giải cứu. HUD, điều khiển và nút Cài đặt dùng chung với Map 1–3.
- Hiển thị **giới thiệu boss cuối trước trận**. Chỉ bắt đầu giao chiến sau khi người chơi đóng giao diện giới thiệu.
- Umbra có hiệu ứng riêng. Các đòn từng được nêu: phun lửa, lao xuống và triệu hồi Lính Bóng; thông số và pha hai chưa chốt.
- Thắng Umbra, Mochi gặp MiMi rồi chuyển sang Màn 7. Cách mở cửa giam và điểm cắt giữa cảnh gặp công chúa với phần kết chưa chốt; tránh lặp cảnh giải cứu hoặc phát lại cả trận.

### Màn 7 — Kết truyện và credit

- Phát video hoặc hiệu ứng hình ảnh từ mốc Umbra bị đánh bại đến lễ trao danh hiệu. Chuỗi nội dung theo cốt truyện: mở cửa/giải cứu MiMi, trở về Meowdoria, Vua Leo trao danh hiệu. Giữ liền mạch với cảnh gặp MiMi cuối Map 4.
- Credit bắt đầu sau cảnh nhận danh hiệu; vẫn thuộc Màn 7. Chờ nội dung người thực hiện, vai trò và nguồn tài nguyên đã xác minh.
- Chưa chốt hình thức phát, điều khiển kết truyện, tên danh hiệu/phần thưởng, cách trình bày và đích đến sau credit. Không tự áp dụng bộ nút của Màn 2 cho Màn 7.

## 3. Yêu cầu chung của Map 1–4

| Thành phần | Vị trí / hành vi |
|---|---|
| Mochi | Xuất hiện tại điểm bắt đầu của từng map; tọa độ theo layout đã duyệt |
| Joystick | Góc dưới trái; điều khiển di chuyển |
| Đánh thường | Góc dưới phải |
| Ultimate | Dự kiến nằm chéo phía trên nút đánh thường; hiện tại **ẩn**, không tương tác được |
| HUD máu và giáp | Góc trên trái; có thể dùng biểu tượng trái tim/khiên kèm hiệu ứng. Hình thức và hiệu ứng cụ thể chưa chốt |
| Cài đặt | Góc trên phải; tạm dừng toàn bộ gameplay và mở bảng hiển thị tiến trình hiện tại |
| Quái và boss | Hiệu ứng riêng và khu vực bố trí riêng theo layout; chưa chốt vị trí, số lượng và hiệu ứng cụ thể |
| Máu về 0 | Mở màn phụ Nhân vật tử vong; nút Thoát đưa về Màn 1 |

## 4. Ba màn phụ

| Màn phụ | Khi nào mở | Nội dung và hành vi |
|---|---|---|
| 1 — Tạm dừng, cài đặt và trạng thái | Bấm Cài đặt khi đang chơi Map 1–4 | Tạm dừng toàn bộ gameplay, mở Cài đặt và hiển thị tiến trình hiện tại. Chưa chốt bảng trạng thái nằm trong Cài đặt hay tách riêng, các mục hiển thị và cách quay lại gameplay |
| 2 — Nhân vật tử vong | Máu Mochi về 0 ở bất kỳ map nào | Hiển thị giao diện chết; **Thoát** về Màn 1, không thoát game. Chưa mặc định có chơi lại, hồi sinh hay checkpoint |
| 3 — Loading | Chuyển màn trong lúc dữ liệu màn đích chưa sẵn sàng | Hiển thị khi chờ dữ liệu; tiếp tục sang màn đích khi sẵn sàng. Chủ dự án sẽ thiết kế giao diện này sau |

**Màn phụ 1:** yêu cầu có bảng trạng thái mở bằng thao tác bấm để xem thông tin. Nếu là bảng riêng ngoài Cài đặt, nút mở/vị trí và việc bảng riêng có pause hay không chưa chốt. Không tự thêm túi đồ hoặc màn nâng cấp.

**Màn phụ 2:** giao diện chết và nút Thoát về menu đã được yêu cầu. Thời điểm khóa điều khiển, hoạt cảnh tử vong và xử lý gameplay còn lại cần chốt khi triển khai. Không nhầm Thoát tại màn chết với Thoát ứng dụng tại Màn 1.

**Màn phụ 3:** chỉ ghi nhận vai trò chờ dữ liệu; chưa thiết kế giao diện, thanh phần trăm, animation, thời gian hiển thị hoặc xử lý lỗi tải. Bỏ qua truyện vẫn cần chờ dữ liệu màn đích sẵn sàng.

[Đề xuất] Khi triển khai, kiểm tra pause thực sự dừng nhân vật, quái/boss, sát thương và sự kiện gameplay trong khi UI còn thao tác được; máu về 0 chỉ mở màn chết một lần; Loading không đưa người chơi vào dữ liệu chưa sẵn sàng. Cách đóng bảng, quay lại gameplay và xử lý lỗi phải được chốt trước nghiệm thu.

## 5. Luồng chuyển màn

| Từ | Sự kiện | Đến |
|---|---|---|
| Mở game | Khởi động | Màn 1 |
| Màn 1 | Bắt đầu game | Màn 2 |
| Màn 2 (video) | Phát hết hoặc bấm Bỏ qua | Màn 3 |
| Màn 2 (chuỗi ảnh) | Bấm Bỏ qua | Màn 3; cách rời cảnh cuối không qua Bỏ qua chưa chốt |
| Màn 3 | Hạ Mycor, nhận nâng cấp kiếm, qua cổng | Màn 4 |
| Màn 4 | Hạ Silka, nhận nâng cấp giáp, qua cổng | Màn 5 |
| Màn 5 | Hạ Golem, tăng máu tối đa, qua cổng | Màn 6 |
| Màn 6 | Đóng phần giới thiệu Umbra | Bắt đầu trận boss, vẫn ở Màn 6 |
| Màn 6 | Hạ Umbra rồi gặp MiMi | Màn 7 — Kết truyện |
| Màn 7 — Kết truyện | Kết thúc cảnh trao danh hiệu | Màn 7 — Credit |
| Màn 7 — Credit | Hết credit | Chưa chốt |
| Map 1–4 | Bấm Cài đặt | Màn phụ 1 |
| Map 1–4 | Máu Mochi bằng 0 | Màn phụ 2 |
| Màn phụ 2 | Bấm Thoát | Màn 1 |
| Đang chuyển màn | Chờ tải dữ liệu màn đích | Màn phụ 3, sau đó vào màn đích |

Cổng và cơ chế trao phần thưởng Map 1–3 là luồng dự kiến theo kế hoạch cũ; chi tiết triển khai vẫn chờ duyệt.

## 6. Tài nguyên và quyết định còn chờ

| Hạng mục | Còn chờ |
|---|---|
| Màn hình và mỹ thuật UI | Hướng/tỷ lệ màn hình, vùng hiển thị an toàn, cách dùng ảnh bìa, font/logo, hình nút, HUD, bảng trạng thái, giao diện chết và Loading |
| Menu và âm thanh | Nội dung Cài đặt, điều khiển tắt âm/âm lượng, ý nghĩa của phần hiệu ứng, hành vi xác nhận Thoát, tài nguyên âm thanh |
| Media Màn 2 và Màn 7 | Video hay chuỗi ảnh, thời lượng, phụ đề/tạm dừng, cách rời cảnh ảnh cuối Màn 2 không qua Bỏ qua, bộ nút riêng của Màn 7 |
| Map 1–4 | Góc nhìn top-down hay platformer, camera/va chạm, layout, điểm xuất phát, vùng quái/boss, vị trí cổng, checkpoint nếu có |
| Tiến trình và thất bại | Các mục cần hiển thị trong bảng trạng thái, cách tiếp tục sau tạm dừng, có chơi lại hoặc hồi sinh hay không |
| Map 4 | Tên hiển thị, giao diện giới thiệu Umbra, layout đấu trường, pha boss, cách mở cửa giam và điểm bàn giao sang Màn 7 |
| Kết truyện | Danh hiệu/phần thưởng, nội dung credit đã xác minh, điều khiển và hành động sau credit |

Save/load, nhiệm vụ phụ và kết thúc bí mật vẫn ngoài phạm vi. Hiển thị tiến trình hiện tại không đồng nghĩa với lưu tiến trình.

## 7. Thứ tự thực hiện đề xuất khi có yêu cầu tiếp theo

1. Duyệt phạm vi tài liệu, tỷ lệ màn hình và tài nguyên cần cho bố cục Màn 1.
2. Dựng thử menu; chuẩn bị khung mở/kết truyện và credit bằng nội dung giữ chỗ nếu thiếu media.
3. Chốt góc nhìn, nhận layout do chủ dự án cung cấp và dựng lần lượt Map 1–4.
4. Tích hợp điều khiển, chuyển màn và các màn phụ theo từng yêu cầu được giao. Không coi checklist trong các file chi tiết là tính năng đã triển khai.
