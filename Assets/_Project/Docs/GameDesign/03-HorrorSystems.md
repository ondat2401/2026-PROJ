# TRÀNH — Horror Systems

---

## 1. Tension System

Hệ thống trung tâm điều khiển mức độ horror. Mọi hệ thống khác đọc tension level để điều chỉnh behavior.

### Tension Level (0.0 – 1.0)

| Range | State | Mô tả |
|-------|-------|-------|
| 0.0 – 0.2 | Calm | Bình thường, ambient nhẹ |
| 0.2 – 0.4 | Uneasy | Có gì đó sai, âm thanh lạ xa xa |
| 0.4 – 0.6 | Anxious | Rõ ràng không an toàn, visual distortion nhẹ |
| 0.6 – 0.8 | Terrified | Horror rõ ràng, distortion mạnh, sound horror |
| 0.8 – 1.0 | Breaking | Gần mất kiểm soát, max distortion |

### Tension tăng khi:
- Ở trong rừng ban đêm (+rate/giây)
- Xa cabin (+rate dựa trên khoảng cách)
- Nghe sound horror event (+burst)
- Thấy TRÀNH (+large burst)
- Đèn pin hết pin (+rate)
- Bị lạc / forest distortion (+burst)
- Đọc narrative item đáng sợ (+small burst)
- Ở khu vực Sơn biến mất (+rate, ngày 4+)

### Tension giảm khi:
- Ở trong cabin (-rate/giây)
- Có ánh sáng (đèn pin, đèn dầu) (-rate)
- Ban ngày (-rate nhanh)
- Sau khi đọc/viết thư con gái (-burst)
- Ngồi uống trà trong cabin (-small rate)

### Tension ảnh hưởng:

| System | Low Tension | High Tension |
|--------|-------------|--------------|
| Post-processing | Clean | Static noise, distortion, desaturation |
| Audio | Ambient nhẹ (côn trùng, gió) | Layered horror sounds, heartbeat |
| Player | Bình thường | Camera sway, breathing sound, FOV narrow |
| Forest | Bình thường | Paths thay đổi, markers biến mất |
| TRÀNH | Không xuất hiện | Xuất hiện xa → gần |

---

## 2. Radio System

Radio sóng ngắn trong cabin — vừa là **objective system**, **narrative device**, và **psychological horror tool**.

### Chức năng gameplay
- Nhận daily task assignments (sáng)
- Gửi báo cáo cuối ngày (tối)
- Nhận night inspection requests (đêm)
- Báo cáo Sơn mất tích (ngày 4)

### Physical design (1955 — radio quân đội Pháp để lại)
- Radio sóng ngắn kiểu quân đội Pháp (vd: SCR-300 hoặc tương tự)
- Núm xoay tần số (analog)
- Đèn báo nguồn
- Kim chỉ sóng (analog meter)
- Micro cầm tay có dây
- Antenna dây kéo ra ngoài cửa sổ
- Vỏ kim loại xước, nhãn tiếng Pháp còn sót

### Horror progression

| Phase | Radio behavior |
|-------|---------------|
| Ngày 1–2 | Supervisor phản hồi bình thường, rõ ràng |
| Ngày 3–4 | Delay phản hồi, nhiễu nhẹ. Supervisor hỏi về Sơn |
| Ngày 5–6 | Nhiễu nặng, nghe giọng lạ xen vào, đôi khi nghe giọng Sơn |
| Ngày 7–8 | Nghe chính giọng mình nói những câu mình chưa nói |
| Ngày 9 | Không chắc ai còn ở đầu dây bên kia |
| Ngày 10 | Radio im lặng → sau resolution: radio clear lần đầu tiên |

### Horror events qua radio
- Static burst giữa câu nói
- Giọng supervisor dần thay đổi (subtle pitch/tone shift)
- Nghe tiếng khóc trẻ em qua radio
- Radio tự bật lúc 3 giờ sáng
- Nhận request từ "supervisor" nhưng nội dung vô lý ("đi tới cây số 47 và đợi")
- Nghe giọng Sơn nói "tôi ở đây" (sau ngày 4)

### Visual feedback
- Kim sóng chỉ vào tần số không tồn tại khi có anomaly
- Đèn LED nhấp nháy pattern lạ
- Static noise visual trên mặt radio

---

## 3. Letter & Newspaper Mechanic

Nhật nhận **thư mới từ Nhi** và **báo từ Sài Gòn** qua người giao thư. Mỗi tối, anh đọc thư, đọc báo, và viết thư trả lời.

### Người giao thư
- Đến đồn điền không đều (hậu chiến, đường xấu, mưa)
- Để thư + báo ở **hòm thư gỗ** trước cabin
- Nhật gửi thư trả lời qua hòm thư (người giao thư lấy khi đến)
- **Ambiguity:** Nhật có thực sự thấy người giao thư không? Game không trả lời

### Thư Nhi — Emotional anchor

#### Mechanic
- Sáng: kiểm tra hòm thư → có thư mới (không phải mỗi ngày — variation tự nhiên)
- Tối: đọc thư tại bàn viết → interact → Letter UI
- Viết thư trả lời: chọn từ 2–3 pre-written responses
- Thư trả lời để vào hòm thư → người giao thư lấy

#### Progression

| Phase | Letter behavior |
|-------|----------------|
| Ngày 1 | Thư mới từ Nhi: *"Ba ơi, trường con có bạn mới tên Lan"*. Rõ ràng, ấm áp |
| Ngày 2 | Thư mới: *"Con vẽ tranh cho ba. Con vẽ ba đứng trong rừng cây"*. Ấm áp |
| Ngày 3 | Không có thư mới (người giao thư không đến — bình thường). Đọc lại thư cũ: 1 chữ hơi nhòe |
| Ngày 4 | Thư mới: Nhi kể chuyện bạn Lan chi tiết — **nhớ tên Lan** (test sau) |
| Ngày 5 | Thư mới nhưng ngắn hơn. Nhật quên chi tiết — "con bé tên bạn thân là gì nhỉ?" |
| Ngày 6 | **CLEAR MOMENT:** Mở thư cũ → **1 lá hoàn toàn trắng**. Nhật: *"...lá thư này viết gì?"* |
| Ngày 7 | Thư mới vẫn đến nhưng chữ nhòe. Viết thư trả lời: 1 option bị blur |
| Ngày 8 | Ảnh Nhi kẹp trong thư bị méo. Chữ Nhi biến thành chữ lạ. Ai giao thư này? |
| Ngày 9 | Tất cả thư trắng. Nhật không nhớ viết cho ai. Hòm thư trống |
| Ngày 10 | **Ending: TBD** |

#### Memory test (subtle)
- Ngày 4: Nhi kể tên bạn Lan trong thư
- Ngày 6: Khi viết thư, 1 option nhắc "Lan" — player phải nhớ
- Chọn đúng → emotional, tension giảm
- Chọn sai → Nhật dừng bút, im lặng → tension không giảm

### Báo — Hidden narrative device

#### Mechanic
- Đến cùng thư qua hòm thư (không phải mỗi ngày)
- Báo để trên bàn cabin → interact → đọc
- Nhiều bài viết mỗi tờ — player tự chọn đọc bài nào
- **Game KHÔNG highlight bài quan trọng** — tất cả trông giống nhau

#### Nội dung báo
- Hầu hết: tin thời sự 1955 (chính trị, kinh tế, di dân) → atmosphere
- Một số bài chứa **ẩn ý cốt truyện** — nhưng viết như tin bình thường
- Player có thể bỏ qua hoàn toàn → vẫn chơi được
- Player đọc kỹ → ghép câu chuyện sớm hơn, trải nghiệm sâu hơn
- **Replay value:** lần 2 đọc lại báo sẽ thấy mọi thứ đã được hint từ đầu

#### Ví dụ (xem chi tiết trong `01-Narrative.md`)
- Ngày 3: "Hổ tấn công gia súc ở Bình Phước" → foreshadow
- Ngày 4: "Hai phu đồn điền mất tích 20 năm trước" → Kim & Thủy
- Ngày 7: "Người bảo vệ đồn điền X mất tích — người thứ 3 trong năm" → Sơn không phải đầu tiên
- Ngày 8: "Tiếng khóc trẻ em trong rừng cao su" → TRÀNH, viết như mê tín
- Ngày 9: Báo không đến. Hoặc: tờ báo cũ ố vàng, ngày tháng sai

### Design notes chung
- Thư là **vật thể inspectable** — cầm lên, xoay, đọc
- Giọng Nhi voiceover khi đọc thư (ngày 1–5). Méo dần (ngày 6–8). Im lặng (ngày 9)
- Viết thư = moment yên tĩnh, giảm tension. Từ ngày 6: trở thành horror
- **Variation tự nhiên:** không phải ngày nào cũng có thư/báo mới → không repetitive
- Một số đêm Nhật quá mệt → không viết thư (auto skip)

---

## 4. Memory Degradation System

Hệ thống mất ký ức — core psychological horror.

### Biểu hiện trong gameplay

| Element | Bình thường | Degraded |
|---------|-------------|----------|
| Thư Nhi (mới + cũ) | Rõ ràng, có voiceover | Nhòe dần, voiceover méo, cuối cùng trắng |
| Báo | Đọc được, tin bình thường | Ngày tháng sai, tin lặp lại, báo cũ ố vàng |
| Ảnh Nhi | Rõ ràng | Dần blur, méo, cuối cùng trắng |
| Logbook entries | Đọc được | Chữ nhòe, một số entry biến mất |
| Map markers | Chính xác | Sai vị trí, biến mất |
| Cabin items | Đúng chỗ | Thay đổi vị trí, xuất hiện đồ lạ |
| Dialogue options (viết thư) | Rõ ràng | Một số bị blur/scramble |
| Tên Nhật | Hiển thị | Dần bị thay bằng "???" |

### Trigger
- Mỗi đêm ở trong rừng: memory degradation tăng
- Night inspection: tăng thêm
- Gặp TRÀNH: burst degradation
- Đọc/viết thư thành công: **chậm lại** tốc độ mất ký ức (không reverse)
- Đọc báo: không ảnh hưởng degradation (báo là external, không phải ký ức cá nhân)

### CLEAR MOMENT (Ngày 6)
Để đảm bảo player nhận ra memory degradation:
- Nhật mở logbook → thấy **tên mình là "???"** ở 1 entry cũ
- Nhật mở thư → **1 lá thư hoàn toàn trắng**
- Inner monologue: *"...lá thư này... ai viết?"*
- Audio cue: tiếng giấy lật + whisper nhẹ
- Sau moment này: player chủ động tìm kiếm thêm dấu hiệu → engagement tăng

### Degradation KHÔNG reverse cho đến ending
- Viết thư chỉ chậm lại, không phục hồi
- Ở trong cabin chỉ chậm lại, không phục hồi
- Ending là lúc duy nhất ký ức trở lại hoàn toàn

---

## 5. Forest Distortion System

Rừng thay đổi layout — core disorientation mechanic.

### Các loại distortion

#### Spatial
- Đường đi thay đổi (path A dẫn tới nơi khác so với ban ngày)
- Đi thẳng nhưng quay lại chỗ cũ (loop)
- Khoảng cách giữa 2 điểm thay đổi (đi lâu hơn hoặc ngắn hơn)

#### Visual
- Cây xuất hiện ở vị trí sai
- Đèn dầu Nhật treo biến mất
- Landmark quen thuộc biến dạng nhẹ
- Fog density thay đổi đột ngột (mùa mưa — fog tự nhiên)

#### Temporal
- Đồng hồ (nếu có) chạy sai
- Trời không sáng dù đã qua giờ bình minh
- Ngày lặp lại (Nhật không nhận ra ngay)
- Báo đến với ngày tháng sai hoặc lặp lại

### Khi nào distortion xảy ra
- Chỉ ban đêm (ngày 1–5)
- Cả ngày lẫn đêm (ngày 6+, nhưng ban ngày subtle hơn)
- Tỷ lệ thuận với tension level
- Tăng khi Nhật đi xa cabin

### Implementation approach
- Dùng multiple layout variants cho mỗi khu vực
- Swap layout khi player không nhìn (behind camera)
- Teleport player nhẹ khi loop (seamless, không loading)
- Fog wall che transition (fog tự nhiên mùa mưa — không phá immersion)

---

## 6. TRÀNH Encounter System

TRÀNH không phải enemy — không có combat, không có chase.

### Encounter types

#### Distant presence
- Bóng Thủy đứng xa (50–100m giữa hàng cây)
- Nhìn thẳng → biến mất
- Chỉ thấy bằng peripheral vision hoặc đèn pin quét qua

#### Audio presence
- Tiếng khóc trẻ em từ hướng TRÀNH
- Tiếng gọi "Nhật ơi..." bằng giọng phụ nữ
- Tiếng ru con (lullaby Việt Nam — "Ầu ơ...")

#### Environmental presence
- Dấu chân phụ nữ chân trần xuất hiện trên đường
- Chén mủ bị xếp thành hình nôi
- Hoa dại mọc thành vòng tròn
- Mủ cao su chảy nhiều bất thường từ 1 cây (như nước mắt)

#### Direct encounter (late game only)
- TRÀNH đứng gần, nhìn thấy rõ — phụ nữ mang bầu, áo bà ba cũ
- Không tấn công — chỉ ôm bụng, khóc
- Nhật có thể đi qua (TRÀNH không block)

### Encounter frequency & tone shift

| Phase | Frequency | Type | Tone |
|-------|-----------|------|------|
| Ngày 1–3 | Không | — | — |
| Ngày 4–5 | 1–2/đêm | Distant, Audio | Sợ hãi |
| Ngày 6–7 | 2–3/đêm | Distant, Audio, Environmental | Sợ + bất an |
| Ngày 8–9 | 3–5/đêm | Tất cả types, **xen kẽ quiet moments 2–3 phút** | **Chuyển từ sợ → buồn** |
| Ngày 10 | 1 lần | Direct encounter (climax) | Buồn, empathy |

### Anti-desensitization rules (Ngày 8–9)
- **Không lặp cùng loại encounter liên tiếp** — alternate giữa audio, visual, environmental
- **Quiet moments bắt buộc:** tối thiểu 2 phút im lặng giữa encounters
- **Tone shift:** TRÀNH gần hơn nhưng **ít threatening hơn** — ôm bụng thay vì đứng im, khóc thay vì gọi tên
- **Giảm jump scare, tăng melancholy:** nhạc chuyển từ tension sang sad ambient
