# TRÀNH — Mechanics Detail

---

## 1. Đèn pin Dynamo

### Concept
Đèn pin quay tay — nguồn sáng chính ban đêm. Phù hợp 1955 (đèn pin dynamo đã tồn tại từ WWII). Tạo resource management loop đơn giản nhưng tạo tension.

### Parameters (config trong `FlashlightConfig`)

| Parameter | Value | Mô tả |
|-----------|-------|-------|
| maxBattery | 100 | Pin tối đa |
| drainRate | 5/giây | Tốc độ hao pin khi bật |
| chargeRate | 15/giây | Tốc độ sạc khi quay tay |
| chargeTime | ~3 giây | Thời gian quay để full (từ 50%) |
| lightRange | 15m | Tầm chiếu |
| lightAngle | 45° | Góc chiếu (spot light) |
| chargeSpeedMultiplier | 0.3 | Hệ số tốc độ di chuyển khi charge (30% walk speed) |

### States

```
[On] → pin giảm dần → [Low Battery Warning] → [Dead]
                                                  ↓
                                          [Charging] → quay tay → [On]
```

### Khi charging
- Nhật **đi chậm lại** (walk speed × 0.3 — gần như đi bộ rất chậm)
- Nhật **vẫn nhìn xung quanh được** (mouse look bình thường)
- Nhật **vẫn di chuyển được** nhưng rất chậm
- Camera rung nhẹ theo nhịp quay tay
- Nghe tiếng cơ khí quay (diegetic sound)
- Đèn nhấp nháy yếu trong lúc charge
- **Không thể chạy (sprint disabled)**

> **Design rationale:** Cho phép di chuyển chậm + look tạo vulnerability (không chạy được, dễ bị bao vây bởi bóng tối) mà player vẫn có agency. Tốt hơn lock hoàn toàn.

### Horror integration
- Khi pin < 20%: đèn nhấp nháy, tầm chiếu giảm
- Khi pin = 0: bóng tối hoàn toàn, tension tăng nhanh
- TRÀNH encounters thường xảy ra khi pin thấp (scripted drain)
- Sound horror events trigger khi đang charge (Nhật vulnerable)

---

## 2. Đèn dầu

### Concept
Nguồn sáng thứ hai — treo dọc đường tuần tra ban ngày, dùng trong cabin ban đêm. Cơ sở hạ tầng Pháp để lại + Nhật tự bổ sung.

### Types
- **Đèn dầu treo:** Nhật treo trên cây/cọc dọc đường. Cháy ~8 giờ in-game. Là beacon ban đêm
- **Đèn dầu xách tay:** Mang theo khi đi inspection. Sáng hơn đèn pin nhưng chiếm 1 tay (không dùng dao cạo cùng lúc)
- **Đèn dầu cabin:** Cố định trong cabin. Bật/tắt bằng interact

### Horror integration
- Đèn dầu treo bị tắt bất thường (gió? hay TRÀNH?)
- Đèn dầu cabin tự tắt ban đêm (ngày 7+)
- Ngọn lửa đèn dầu nhấp nháy khi tension cao
- Đèn dầu xách tay: lửa phản chiếu trên mủ cao su trắng → visual creepy

---

## 3. Radio

### Physical interaction
- Radio sóng ngắn đặt trên bàn trong cabin (**không portable**)
- Player đến gần → interact → mở radio UI
- Xoay núm tần số (mouse drag) để tìm đúng kênh
- Nhấn nút talk + giữ micro để nói (hold)

### Radio UI
- Mặt radio analog: núm xoay, kim chỉ sóng, đèn LED đỏ
- Static noise visual + audio khi chưa đúng kênh
- Giọng supervisor qua speaker (có static)

### Progression mechanic
- **Ngày 1–2:** Tần số cố định, dễ tìm
- **Ngày 3–4:** Tần số drift nhẹ, phải fine-tune
- **Ngày 5–6:** Nhiều tần số "giả" — nghe giọng lạ, tiếng khóc, giọng Sơn
- **Ngày 7+:** Tần số đúng gần như không tìm được
- **Ngày 9:** Radio im lặng ở mọi tần số

---

## 4. Logbook

### Concept
Sổ ghi chép bằng tay — vừa là narrative device, vừa là subtle horror mechanic. Bắt buộc cho nhân viên bảo vệ đồn điền.

### Mechanic
- Cuối mỗi ngày: mở logbook tại bàn trong cabin
- Chọn từ 3–4 pre-written entries cho mỗi category:
  - **Công việc:** "Thu đủ mủ" / "Thiếu mủ khu B" / "Không tìm thấy khu B"
  - **Bất thường:** "Không có gì lạ" / "Nghe tiếng động khu C" / "Sơn vẫn chưa về"
  - **Cá nhân:** "Viết thư cho Nhi" / "Không viết được thư" / "Không nhớ viết cho ai"

### Horror progression
- **Ngày 1–2:** Entries bình thường, chữ viết tay rõ ràng
- **Ngày 3–4:** Một số entries mâu thuẫn với thực tế
- **Ngày 5–6:** Entries cũ bị thay đổi khi đọc lại (chữ nhòe, nội dung khác)
  - Lần đầu: subtle (1 từ khác)
  - Lần thứ 2: rõ ràng (cả câu khác, chữ viết tay khác)
  - Audio cue: tiếng giấy lật + whisper nhẹ
  - Inner monologue: *"...tôi không viết cái này..."*
- **Ngày 7:** **Tên Nhật bị thay bằng "???"** ở 1 entry cũ (CLEAR MOMENT)
- **Ngày 8+:** Xuất hiện entries Nhật không nhớ đã viết
- **Ngày 9:** Tất cả entries trắng

---

## 5. Letter Writing & Newspaper

> Chi tiết đầy đủ trong `03-HorrorSystems.md` — Letter & Newspaper Mechanic.

### Tóm tắt
- **Thư Nhi:** Nhận qua hòm thư (người giao thư), đọc tại bàn viết, viết thư trả lời
- **Báo:** Nhận cùng thư, đọc tại bàn, chứa narrative hints ẩn — game không highlight
- **Người giao thư:** Đến không đều, ambiguous (Nhật có thấy người giao không?)
- **Variation:** Không phải ngày nào cũng có thư/báo mới

### Physical interaction
- Hòm thư gỗ trước cabin → kiểm tra mỗi sáng
- Bàn viết trong cabin: giấy, bút mực, phong bì
- Bàn đọc báo: tờ báo gấp, có thể lật trang

---

## 6. Inspection / Item Pickup

### Mechanic
- Raycast hit inspectable object → prompt "Nhặt lên"
- Nhấn interact → item zoom vào trước camera
- Mouse drag để xoay item
- Scroll để zoom in/out
- Một số item có hidden detail (chữ viết mặt sau, vết máu, ký hiệu)
- Nhấn confirm → giữ item (vào Collection) hoặc đặt xuống

### Inspectable items (narrative)

| Item | Ngày tìm | Ý nghĩa |
|------|----------|----------|
| Chai nước cũ | 3 | Dấu hiệu đầu tiên — ai đó đã ở đây |
| Dấu chân chân trần | 4 | Thủy? Hoặc Sơn? |
| Giày em bé | 5 | Đứa con chưa sinh — chưa bao giờ được dùng |
| Nhật ký cũ #1 | 5 | "...ngày thứ 5... vẫn không tìm thấy đường ra..." (Kim viết, ~1935) |
| Ảnh gia đình Kim & Thủy | 6 | Cặp vợ chồng trẻ, Thủy mang bầu |
| Bản đồ Sơn vẽ | 7 | Đánh dấu 2 vị trí X (nơi Kim chết, nơi Thủy chết) |
| Nhật ký cũ #2 | 8 | "...cô ấy không chịu bỏ cuộc... tôi nghe tiếng cô ấy gọi mỗi đêm..." (Sơn viết) |
| Khăn quấn em bé | 8 | Tìm tại nơi Thủy chết — chưa bao giờ được dùng |
| Nhật ký Sơn (cuối) | 9 | "...tôi đã ở đây bao lâu?... tôi không nhớ tên mình..." |
| Bùa hộ mệnh | 7–8 | Dân gian Việt Nam — ai đó đã cố bảo vệ mình |

---

## 7. Navigation

### Ban ngày
- Bản đồ giấy trong cabin (vẽ tay, không chính xác 100%)
- Nhật đánh dấu bằng sơn/băng trên cây
- La bàn (inventory item)
- Đèn dầu treo dọc đường tuần tra (Nhật tự treo)
- Đường mòn rõ ràng (ban ngày player KHÔNG bị lạc)
- Landmark tự nhiên (cây lớn, suối, đá, gốc cây đổ)

### Ban đêm
- Chỉ có đèn pin dynamo hoặc đèn dầu xách tay
- Đèn dầu treo (nếu còn cháy) là beacon
- La bàn có thể sai (magnetic anomaly — horror mechanic, ngày 6+)
- Bản đồ không chính xác (forest distortion)
- Đường mòn biến mất

> **Design note:** Ban ngày navigation dễ, ban đêm navigation khó. Đây là core contrast. Player không bao giờ bị lạc frustrating ban ngày.

---

## 8. Day Transition

### Cách chuyển ngày
- Nhật về cabin → thực hiện evening routine (logbook, radio, thư)
- Chọn "Ngủ" tại giường
- Fade to black → text hiển thị "Ngày X" (viết tay font)
- Fade in → sáng hôm sau

### Nếu Nhật không về cabin trước tối
- Không có hard fail — game tiếp tục
- Nhưng: bị kẹt ngoài rừng ban đêm không có radio, không có thư
- Tension tăng nhanh hơn
- Forest distortion active ngay lập tức
- Phải tìm đường về cabin trong bóng tối

### Soft deadline
- Radio nhắc Nhật khi gần hoàng hôn: *"Trời sắp tối rồi, về cabin đi"*
- Ánh sáng thay đổi rõ ràng (golden hour → dusk → dark)
- Côn trùng đêm bắt đầu kêu (audio cue)
- Ngày 1–2: supervisor nhắc rõ ràng. Ngày 5+: supervisor không nhắc nữa
