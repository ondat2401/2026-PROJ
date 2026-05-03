# TRÀNH — Core Gameplay Loop

---

## Bối cảnh công nghệ — 1955

Đồn điền cao su thời hậu Pháp thuộc. Cơ sở hạ tầng Pháp để lại, xuống cấp.

- **Radio sóng ngắn** (cabin only) — radio quân đội Pháp, liên lạc với supervisor
- **Đèn pin dynamo** (quay tay) — nguồn sáng chính ban đêm
- **Đèn dầu** — treo dọc đường tuần tra, trong cabin
- **Thư tay** — qua người giao thư, nhận thư mới từ Nhi + gửi thư trả lời
- **Báo** — từ Sài Gòn, qua người giao thư, chứa narrative hints ẩn
- **Bản đồ giấy + la bàn** — navigation duy nhất
- **Logbook giấy** — ghi chép bằng tay, bắt buộc cho nhân viên bảo vệ

---

## Day/Night Cycle

```
[Sáng sớm] → Nhận nhiệm vụ qua radio
           → Kiểm tra hòm thư (thư Nhi + báo, nếu có)
           → Thực hiện daily tasks trong rừng
           → Quay về cabin trước hoàng hôn
[Tối]      → Báo cáo cuối ngày (logbook + radio)
           → Đọc thư Nhi / đọc báo / viết thư trả lời
           → Nhận night inspection request (optional/forced tùy ngày)
[Đêm]      → Night inspection hoặc ngủ
           → Horror events
[Bình minh] → Ngày mới
```

**Thời gian thực:**
- Ngày 1–2: ~15–20 phút mỗi ngày (tutorial, establish baseline nhanh)
- Ngày 3+: ~25–35 phút mỗi ngày (tùy exploration)
- Horror seed bắt đầu từ **tối ngày 2**

---

## Ban ngày — Routine Gameplay

### Mục đích thiết kế
Build normality. Gameplay chậm, grounded, repetitive — để player *cảm nhận* khi routine bị phá vỡ.

### Daily Tasks

#### 1. Thu gom mủ cao su
- Đi tới từng khu vực được đánh dấu
- Kiểm tra chén mủ (chén sành) trên mỗi cây
- Đổ mủ vào thùng chứa (xe đẩy tay / thùng gỗ)
- **Mechanic:** Interact → animation đổ mủ → progress bar khu vực

#### 2. Cạo cây cao su
- Dùng dao cạo tại các cây được chỉ định
- Đi đúng tuyến đường, quản lý thời gian trước trời tối
- **Mechanic:** Approach cây → hold interact → animation cạo

#### 3. Setup dụng cụ
- Thay chén hứng mủ bị hỏng/mất
- Treo đèn dầu dọc đường tuần tra
- Đánh dấu cây bệnh (sơn/băng)
- **Mechanic:** Inventory item + interact point

#### 4. Nhặt rác / xử lý bất thường
- Chai lọ, rác thải, đồ vật bỏ lại (narrative items)
- Dấu chân lạ
- **Mechanic:** Pick up → inspect → giữ/bỏ

#### 5. Kiểm tra hòm thư
- Hòm thư gỗ trước cabin
- Sáng sớm: kiểm tra có thư/báo mới không
- Nếu có: nhặt lên, mang vào cabin, đọc khi rảnh

#### 6. Báo cáo cuối ngày
- Quay về cabin
- Ghi logbook (chọn từ 3–4 pre-written entries)
- Cân mủ thu được
- Gửi báo cáo qua radio

### Task Variation theo ngày
- **Ngày 1–2:** Thu mủ + cạo cây (tutorial, ngắn)
- **Ngày 3–4:** Thêm setup dụng cụ + nhặt rác. Ngày 4: kiểm tra khu Sơn
- **Ngày 5+:** Anomaly (chén mủ sai vị trí, đèn dầu tắt, dấu chân lạ)
- **Ngày 7+:** Một số tasks không thể hoàn thành

---

## Ban đêm — Horror Phase

### Trigger
Sau hoàng hôn, Nhật nhận **night inspection requests** qua radio.

### Night Inspection Requests (ví dụ)
- Kiểm tra hàng rào bị đổ ở khu B
- Kiểm tra tiếng động từ khu C
- Tìm đèn dầu đang cháy giữa rừng (không ai thắp)
- **Tìm Sơn** (ngày 4–5)

### Inspection frequency
- **60% bắt buộc** (story-critical)
- **40% optional** (narrative clue reward)

### Night Mechanics

#### Đèn pin dynamo
- Pin giới hạn, charge bằng quay tay
- Khi charging: **đi chậm lại** (30% speed), vẫn nhìn xung quanh được
- Camera rung nhẹ, sprint disabled

#### Sound horror
- Tiếng khóc trẻ em, "Nhật ơi...", bước chân, radio tự bật
- Tiếng cạo cây ban đêm, tiếng Sơn gọi (sau ngày 4)

#### Forest distortion
- Đường thay đổi, đèn dầu biến mất, loop, cây sai vị trí

---

## Cabin — Safe Space (dần mất an toàn)

Cabin gỗ kiểu thuộc địa Pháp. Tường gỗ, mái tôn, cửa sổ lá sách, đèn dầu.

**Chức năng:**
- Ngủ (chuyển ngày mới)
- Radio sóng ngắn (báo cáo, nhận requests)
- Logbook (ghi chép)
- Bàn viết thư (đọc thư Nhi, viết thư trả lời)
- Bàn đọc báo (đọc báo từ Sài Gòn)
- Bàn làm việc (map giấy, inventory)
- Đèn dầu (bật/tắt)
- Hòm thư ngoài cửa (nhận thư + báo)

**Progression:**
- **Ngày 1–2:** An toàn, ấm cúng
- **Ngày 3–4:** Tiếng động bên ngoài. Sơn ghé (ngày 2), biến mất (ngày 4)
- **Ngày 5–6:** Đồ vật thay đổi vị trí
- **Ngày 7+:** Radio tự bật, đèn dầu tự tắt, cửa mở

---

## Interaction System

First-person raycast-based:
- Nhìn vào object → prompt
- Interact → action
- Pick up → inspect (xoay, zoom) → keep/discard
- Context action (mở cửa, thắp đèn, đổ mủ)

**Range:** ~2m

---

## Inventory

**Tools (6 slot):**
- Dao cạo, đèn pin dynamo, chén mủ thay thế, sơn đánh dấu, la bàn, đèn dầu xách tay

**Collection (không giới hạn):**
- Thư Nhi, báo, nhật ký Sơn, ảnh Kim & Thủy, bản đồ Sơn, vật dụng em bé, bùa hộ mệnh

> Narrative items + báo tự động vào Collection.
