# 缺图生成提示词 — 货币 / 掉落 / 特殊武器（给 Codex）

> ⚠️ 这些是**道具 / 武器**，不是角色——**不要套角色那套「¾ 侧身 / 走路循环 / 武器无关身体」模板**。
> 每类有自己合适的画法（货币=小图标、武器=侧面持握）。但**风格必须和游戏统一**：
> 暗底 + 霓虹青 + 品红、像素、柔光微辉、透明背景。

---

## 通用底子（每张都贴在最前）
```
Neon-noir cyberpunk pixel art game sprite, dark near-black base with electric cyan and hot
magenta-pink neon accents, subtle emissive glow, soft lighting, clean readable silhouette.
Centered, fully TRANSPARENT background (PNG alpha), no text, no border, no background.
```

---

## A. 货币掉落（小道具图，正面/微俯视，**小尺寸也要清晰**）

现状：金币、碎片、武器掉落**共用同一张子弹占位图**，完全分不清。要把金币和碎片做成**一眼能分**的两张。

### 金币 `pickup_gold`（128×128）
```
[底子] A cyberpunk currency COIN pickup — a round glowing coin, dark metal rim with a bright
CYAN-and-amber glowing emblem in the center, holographic shine, a faint floating glow.
Front view, simple and bold so it READS CLEARLY when very small.
```

### 碎片 `pickup_fragment`（128×128）—— 必须和金币区分
```
[底子] A cyberpunk CRYSTAL SHARD pickup — an angular, faceted MAGENTA/purple data-crystal
fragment, dark edges with a bright neon inner glow, sharp jagged shape (clearly NOT a round
coin). Reads clearly when very small.
```
> 金币 = **圆形 / 青+金**；碎片 = **尖角晶体 / 品红紫**。**形状和颜色都要拉开**，玩家一眼分清。

---

## B. 特殊枪（持握图——**沿用武器画法**，不是角色）

参照现有 `weapon_enemy_smg`：**侧面、枪口朝上、握把在底部居中（=旋转轴）、透明**，约 512×512。
三把枪要**和彼此、和现有武器同一套质感**，靠造型区分功能。

### 爆炸弓 `weapon_explosivebow`
```
[底子] A futuristic neon CROSSBOW that fires explosive bolts. Side profile, BARREL/limbs pointing
UP, grip/handle at the BOTTOM-CENTER. Dark frame with cyan+magenta accents and a glowing,
explosive-tipped bolt loaded. Neon cyberpunk weapon style.
```

### 追踪弹跳枪 `weapon_homingbounce`
```
[底子] A sleek sci-fi blaster/pistol that fires homing bouncing energy orbs. Side profile,
MUZZLE pointing UP, grip at the BOTTOM-CENTER. A rounded glowing MAGENTA emitter at the muzzle,
cyan tech lines along the body. Neon cyberpunk weapon style.
```

### 穿透步枪 `weapon_piercingrifle`
```
[底子] A long railgun-style PIERCING rifle. Side profile, BARREL pointing UP, grip at the
BOTTOM-CENTER. A long sleek barrel with glowing CYAN energy rails (railgun feel) and magenta
accents. Neon cyberpunk weapon style.
```

---

## C. 可选（缺但不急）

### 预警圈 `area_warning`（256×256，**俯视平面**）
现状用的是 Unity 内置图占位。
```
[底子] A top-down danger WARNING ring / target marker decal — a glowing magenta-red circular
ring with a subtle inner crosshair and a faint semi-transparent fill, neon glow. FLAT top-down
view (seen from directly above).
```

> **武器掉落不用单独出图**——代码里让掉落物直接显示「对应武器的图」即可（我来接）。

---

## 命名 / 尺寸 / 交付

| 资产 | 文件名 | 尺寸 | 备注 |
|---|---|---|---|
| 金币 | `pickup_gold.png` | ~128×128 | 圆/青金 |
| 碎片 | `pickup_fragment.png` | ~128×128 | 尖角晶体/品红 |
| 爆炸弓 | `weapon_explosivebow.png` | ~512×512 | 枪口朝上、握把在底 |
| 追踪弹跳 | `weapon_homingbounce.png` | ~512×512 | 同上 |
| 穿透步枪 | `weapon_piercingrifle.png` | ~512×512 | 同上 |
| 预警圈(可选) | `area_warning.png` | ~256×256 | 俯视平面 |

- 全部**透明 PNG**、风格和现有霓虹武器/角色一致。
- 出好后给我文件夹路径，**导入设置 / 接线 / 相关代码（金币碎片区分、特殊枪持握、掉落显示对应武器）我来做**。
