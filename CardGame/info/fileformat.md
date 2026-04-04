# HOW THE FUCK DO THE FILE FORMATS WORK
---
## Solitaire (Klondike)

### Binary Layout
1. Magic: 23 bytes `"SAVE_SOLITAIRE_KLONDIKE"` (no null terminator)
2. Score: int32 (4 bytes)
3. MoveCount: int32 (4 bytes)
4. DurationTicks: int64 (8 bytes) ← `DateTime.UtcNow.Ticks`
5. Counts: 9x int32 (36 bytes) ← [Stock, Waste, Tab0..Tab6]
6. Foundation: 4x byte (4 bytes) ← card counts for H, D, C, S
7. Stock: byte[StockCount]
8. Waste: byte[WasteCount]
9. Tableau: byte[Tab0Count] + ... + byte[Tab6Count]
10. Checksum: int32 (4 bytes) ← CRC32

### Card Encoding (1 byte)
`card = (isFaceDown << 6) | ((value & 0xF) << 2) | (suit & 0x3)`
- `value`: 1-13 (Ace-King), 0 = null/empty
- `suit`: H = 0b00, D =0b01 , C = 0b10, S = 0b11
- `isFaceDown`: boolean
- `0x00` explicitly means "no card"