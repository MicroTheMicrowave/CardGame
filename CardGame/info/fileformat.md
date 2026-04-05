# HOW THE FUCK DO THE FILE FORMATS WORK
---
## Solitaire (Klondike)

### Binary Layout
1. Magic: `"SAVE_SOLITAIRE_KLONDIKE"` + null terminator (24 bytes)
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
---
## Game History

### Binary Layout
1. Magic: `"CARDGAME_LOG"` + null terminator (13 bytes)
2. Entry Count: int32 (4 bytes)
3. Entry List: entry[count] (18+n bytes)

### Entry (18+n)
1. Variant Name Length: ushort (2 bytes)
2. Variant Name: UTF8 (n bytes)
3. Duration Ticks: int64 (8 bytes)
4. Moves: int32 (4 bytes)
5. Score: int32 (4 bytes)