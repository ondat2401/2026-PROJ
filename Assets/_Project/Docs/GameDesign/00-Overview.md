# TRÀNH — Game Overview

## Concept
Psychological horror lấy bối cảnh **rừng cao su miền Nam Việt Nam, 1955** — ngay sau Hiệp định Genève, đất nước chia đôi. Không jump scare rẻ tiền, không combat — horror đến từ sự cô lập, mất ký ức, và nỗi đau của một linh hồn không thể buông bỏ.

## Genre & Tone
- **Genre:** First-Person Psychological Horror, Story-Driven
- **Tone:** Slow burn, emotional dread, Vietnamese folk horror
- **Setting:** Đồn điền cao su miền Nam Việt Nam, mùa mưa 1955
- **Inspiration:** Firewatch (routine + isolation), Devotion (Asian horror + family trauma), Silent Hill 2 (psychological guilt)
- **Visual Style:** Analog horror, washed-out palette, VHS aesthetic (xem `PostProcessing.md`)

## Engine & Tech
- Unity 6 + HDRP
- Amanotes Playable Core framework
- DOTween, TextMesh Pro, Unity Input System

## Nhân vật — Hệ thống tên Ngũ Hành

| Hành | Tên | Vai trò | Ý nghĩa |
|------|-----|---------|----------|
| **Hỏa (火)** | **Nhật** | Player — nhân viên bảo vệ rừng | Ánh sáng, đèn pin, đốt cháy bóng tối. Hỏa khắc Kim — Nhật là người tìm thấy và giải thoát Kim |
| **Thủy (水)** | **Thủy** | Người vợ — linh hồn trở thành TRÀNH | Nước, mủ cao su trắng, nước mắt. Thủy khắc Hỏa — TRÀNH kéo Nhật vào rừng |
| **Kim (金)** | **Kim** | Người chồng — bị hổ giết | Sắc bén, dao cạo, bị cắt đứt. Kim sinh Thủy — cái chết của Kim sinh ra nỗi đau Thủy |
| **Thổ (土)** | **Sơn** | NPC công nhân — biến mất giữa game | Đất, chôn vùi, nền tảng. Thổ sinh Kim — Sơn dẫn Nhật tới manh mối về Kim |
| **Mộc (木)** | *Khu rừng* | Rừng cao su — nhân vật thứ ba | Sinh trưởng, nuốt chửng, giữ linh hồn. Mộc khắc Thổ — rừng nuốt Sơn |

> **Design note:** Ngũ hành tương sinh tương khắc phản ánh mối quan hệ giữa các nhân vật. Player không cần biết điều này — nó là layer ẩn cho người chơi lần 2 hoặc người phân tích.

## Core Pillars

### 1. Routine tạo sự bình thường giả
Ban ngày lặp lại công việc quen thuộc — để khi mọi thứ bắt đầu sai, player *cảm nhận* được sự khác biệt thay vì bị *nói cho biết*.

### 2. Horror từ sự mất mát
Không có monster đuổi giết. TRÀNH là nỗi đau bị bóp méo — một người mẹ tìm con. Nhật bị kéo vào vì chính anh cũng đang mất kết nối với con mình.

### 3. Rừng là nhân vật
Rừng cao su không phải backdrop — nó chủ động thay đổi, nuốt ký ức, gọi người lạc lõng. Hàng cây thẳng tắp tạo cảm giác mê cung dù là không gian mở.

### 4. Kết thúc bằng sự thấu hiểu, không phải bạo lực
Climax là hành động empathy — đưa hài cốt Kim và Thủy về bên nhau. Resolution đến từ việc Nhật hiểu và chấp nhận, không phải chiến đấu.

### 5. Player tự suy luận
Game **không giải thích rõ** bất cứ điều gì. Cốt truyện ẩn trong thư, báo, nhật ký, vật phẩm, và môi trường. Player tự ghép mảnh. Những câu hỏi lớn (Sơn là ai? Supervisor có thật không? Rừng muốn gì?) không bao giờ được trả lời trực tiếp.

### 6. Bối cảnh lịch sử như horror layer
1955 — đất nước vừa chia đôi, đồn điền Pháp bỏ lại, con người lạc lõng giữa thời cuộc. Sự cô lập của Nhật không chỉ vật lý mà còn là sản phẩm của thời đại.

## Target Experience
- **Thời lượng:** 4–6 giờ (7–10 ngày in-game)
- **Pacing:** Ngày 1–2 ngắn (15–20 phút), sau đó 25–35 phút/ngày. Horror seed từ tối ngày 2
- **Replayability:** Thấp (story-driven), nhưng có hidden details + ngũ hành symbolism + báo chí ẩn ý cho lần chơi thứ 2

---

*Xem thêm:*
- `01-Narrative.md` — Cốt truyện đầy đủ
- `02-CoreGameplay.md` — Gameplay loop chi tiết
- `03-HorrorSystems.md` — Các hệ thống horror
- `04-Mechanics.md` — Mechanics chi tiết
- `05-Progression.md` — Tiến trình game theo ngày
- `06-DesignReview.md` — Review & decisions
