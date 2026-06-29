# UI Kit 美术生成规格（交付 Codex 直接生成）

> **给 Codex 的总指令**
> 你要为一款 Unity 2D 手游（俯视 / 类双摇杆、霓虹夜街赛博朋克主题、横屏）生成一整套 **UI 外壳贴图**。
> 下面每个条目是一张 PNG，必须**作为一整套、用同一套风格规则生成**（统一描边、发光、圆角、像素密度）。
> 逐条产出到指定 `Path`，尺寸严格按 `Canvas`，**透明背景**，不要在图里烤任何文字（除 `game_logo`），文字由游戏用 TextMeshPro 渲染。
> 每条的生成 prompt = 「§1 STYLE PREFIX」 + 该条的 `Subject`。先读 §1、§2，再从 §4 批次 1 开始。
> 已有资产见 §3，**不要重复生成**，能复用就复用。

---

## 1. STYLE PREFIX（每张图的 prompt 都以这段开头）

```
Game UI asset, top-down cyberpunk neon-noir mobile game, rainy-night neon city theme.
Crisp high-detail pixel art, dark charcoal base with glowing neon edges, soft bloom on neon,
selective dark outline, clean rounded corners. Flat front-facing UI (not perspective).
Transparent background. No text, no letters, no numbers baked in. No drop watermark.
Color language: deep charcoal/navy glass surfaces, neon CYAN as primary accent,
neon MAGENTA/PINK as secondary/selected accent, warm amber as highlight.
Consistent with a single cohesive UI kit. Subject:
```

---

## 2. 全局规则（技术约束 + 配色 + 命名）

### 2.1 配色（十六进制，必须统一使用）
| 角色 | Hex | 用途 |
|---|---|---|
| 炭黑底 | `#0E0E16` | 最深背景 |
| 玻璃面板 | `#16182A`（~88% 不透明） | 面板/弹窗填充 |
| 面板高光内描边 | `#2B2F4A` | 玻璃内沿 |
| 霓虹青（主） | `#2DE2E6` | 边框、常态高亮、移动摇杆 |
| 霓虹品红（次/选中） | `#FF2E97` | 主操作按钮、选中态、瞄准摇杆 |
| 暖琥珀（点缀） | `#FFC44D` | 金币、奖励高光 |
| 成功绿 | `#39FF7A` | 完成/可领取 |
| 危险红 | `#FF4D4D` | 血条低血、危险操作 |
| 文字主 | `#EAEAF2` | （仅供预览参考，文字不烤进图） |
| 文字次/禁用 | `#8A90A8` | 同上 |

### 2.2 输出规则
- 格式：`PNG`，32-bit，**透明背景**，sRGB。
- 分辨率按 2x 出图（已在各条 `Canvas` 给定），保证高分屏清晰。
- **9-slice 件**：四周边框花纹放在 `9-slice border` 给定的内边距内，中间区域必须是**可平铺的纯色/玻璃填充**（拉伸不露馅）。
- **图标/glyph**：居中，四周留 ~8% 透明安全边，不顶满画布。
- 不要画文字、不要画快捷键数字、不要画鼠标/键盘元素（这是手游）。

### 2.3 命名与路径
- 全部输出到 `Assets/Sprites/UI/Kit/`（新建子目录），文件名见各条 `Path`。
- 全小写 + 下划线，状态用后缀：`_normal` / `_pressed` / `_selected`。

### 2.4 Unity 导入提示（写给接手的人，非 Codex 必做）
- 9-slice 件：Sprite Editor 里按 `9-slice border` 设 Border。
- 禁用态 = 引擎里降透明度/染灰，不单独出图。
- 像素清晰可用 `Filter Mode: Point` + `Compression: None`（按需）。

---

## 3. 已有资产（复用，**禁止重新生成**）
- **场景底图**：`bg_mainmenu` `bg_street` `bg_boss` `home_bg`、家园站点 `home_props`。
- **内容图标（成套）**：`strengthen_icon`（生命/移速/伤害/磁铁/弹药/穿透/追踪/爆炸 8 连）→ 升级卡 + 永久强化 + 特殊枪图标。
- **道具/状态图标**：`icon_grenade` `icon_ammo` `icon_medkit` `icon_homing` `icon_pierce` `icon_explode` `icon_lock` `icon_no_lock` `c4`。
- **武器**：`weapon_knife` `weapon_shotgun` `weapon_smg` `weapon_rifle` `weapon_enemy_smg`。
- 风格锚点参考：新出的 UI 框边质感对齐 `icon_grenade` 的「青色科技边框 + 柔光」；glyph 线条质感对齐 `strengthen_icon` 的「霓虹灯管描边」。

> 复用映射：**近战键**用 `weapon_knife`，**手雷键**用 `icon_grenade`，**升级/强化/特殊枪图标**用 `strengthen_icon`/`icon_pierce`/`icon_homing`/`icon_explode`。这些不再出图。

---

## 4. 资产清单（逐条生成）

图例：`★` = 高复用，优先做。`[9s L,T,R,B]` = 9-slice 边距像素。

### 批次 1 · UI 外壳九宫格（最高优先，根治灰盒）

#### panel_frame ★
- Path: `Assets/Sprites/UI/Kit/panel_frame.png`
- Canvas: `192×192`  ·  `[9s 56,56,56,56]`
- Subject: `a rounded-rectangle UI panel frame, dark translucent glass fill (#16182A) center, thin glowing cyan (#2DE2E6) neon border, small angular corner brackets like a HUD, subtle inner highlight rim (#2B2F4A), faint outer bloom. Center area is flat fillable glass that can tile when stretched.`
- 用途：所有面板/弹窗底（结算/军械库/装备/任务/强化/复活/设置/暂停）。

#### btn_primary_normal ★
- Path: `Assets/Sprites/UI/Kit/btn_primary_normal.png`
- Canvas: `240×88`  ·  `[9s 36,36,36,36]`
- Subject: `a wide pill/rounded UI button, filled with a magenta-to-pink neon gradient (#FF2E97), bright glowing edge, soft bloom, glossy top highlight, slight inner shadow at bottom. Empty center (no text).`
- 用途：主行动按钮（开始/购买/重开/确定）。

#### btn_primary_pressed
- Path: `Assets/Sprites/UI/Kit/btn_primary_pressed.png`
- Canvas: `240×88`  ·  `[9s 36,36,36,36]`
- Subject: `same magenta neon button as btn_primary_normal but pressed-in state: dimmer fill, reduced bloom, inset/recessed look, thinner top highlight.`

#### btn_secondary_normal ★
- Path: `Assets/Sprites/UI/Kit/btn_secondary_normal.png`
- Canvas: `240×88`  ·  `[9s 36,36,36,36]`
- Subject: `a wide rounded UI button, dark glass fill (#16182A), thin glowing cyan (#2DE2E6) outline only (outline/ghost style), faint inner glow. Empty center.`
- 用途：次按钮（返回/放弃/主菜单/关闭文字按钮）。

#### btn_secondary_pressed
- Path: `Assets/Sprites/UI/Kit/btn_secondary_pressed.png`
- Canvas: `240×88`  ·  `[9s 36,36,36,36]`
- Subject: `same cyan-outline ghost button but pressed: cyan fill glow brightens slightly and recessed inset look.`

#### slot_frame ★
- Path: `Assets/Sprites/UI/Kit/slot_frame.png`
- Canvas: `144×144`  ·  `[9s 28,28,28,28]`
- Subject: `a square item slot frame, dark glass recess center (#0E0E16), cyan neon corner brackets, thin beveled metal edge, subtle inner shadow so an icon sits inside.`
- 用途：装备槽、武器格、道具卡图标底。

#### slot_frame_selected
- Path: `Assets/Sprites/UI/Kit/slot_frame_selected.png`
- Canvas: `144×144`  ·  `[9s 28,28,28,28]`
- Subject: `same square item slot frame but selected/active: bright magenta (#FF2E97) glowing border and corner brackets, stronger bloom.`
- 锁定态复用现有 `icon_lock` 叠加,不另出图。

#### close_x
- Path: `Assets/Sprites/UI/Kit/close_x.png`
- Canvas: `96×96`
- Subject: `a round close button, dark circular glass, glowing cyan X glyph centered, thin neon ring, soft bloom.`

---

### 批次 2 · HUD（战斗内）

#### bar_frame ★（通用进度条框，HP/任务/经验都复用）
- Path: `Assets/Sprites/UI/Kit/bar_frame.png`
- Canvas: `360×56`  ·  `[9s 28,24,28,24]`
- Subject: `a horizontal bar container, dark glass track with thin cyan neon outline and rounded caps, empty hollow interior to reveal a fill behind it, subtle inner shadow.`

#### bar_fill ★（通用填充,引擎里按用途染色：HP=红→绿,任务=青）
- Path: `Assets/Sprites/UI/Kit/bar_fill.png`
- Canvas: `352×48`  ·  `[9s 24,20,24,20]`
- Subject: `a solid glowing horizontal fill bar, white-to-light gradient with bright top sheen and soft bloom, rounded caps, designed to be tinted by engine color. Pure bright fill, no track.`

#### icon_coin ★（金币——HUD/结算/军械库/装备/任务/强化六处都用）
- Path: `Assets/Sprites/UI/Kit/icon_coin.png`
- Canvas: `128×128`
- Subject: `a single glowing gold coin icon, warm amber (#FFC44D) with bright rim light and soft glow, small neon-cyan reflection, front-facing, clean readable silhouette.`

#### icon_fragment ★（碎片/水晶——同样全局复用）
- Path: `Assets/Sprites/UI/Kit/icon_fragment.png`
- Canvas: `128×128`
- Subject: `a faceted glowing crystal shard icon, neon cyan-to-magenta gradient, glassy facets, bright edge glow, front-facing, clean silhouette.`

#### weapon_hud_frame（当前武器+弹药角标,可选)
- Path: `Assets/Sprites/UI/Kit/weapon_hud_frame.png`
- Canvas: `220×120`  ·  `[9s 32,32,32,32]`
- Subject: `a small angular HUD plate for the current weapon, dark glass, cyan corner brackets, a notch/divider separating a weapon-icon area from an ammo-count area, faint glow.`

---

### 批次 3 · 触控件（横屏双摇杆,P0 落地必需）

#### joystick_base ★
- Path: `Assets/Sprites/UI/Kit/joystick_base.png`
- Canvas: `256×256`
- Subject: `a circular virtual joystick base, translucent dark ring with thin glowing neon outline, subtle radial tick marks, faint inner gradient, soft bloom. Tintable (cyan for move, magenta for aim).`

#### joystick_knob ★
- Path: `Assets/Sprites/UI/Kit/joystick_knob.png`
- Canvas: `128×128`
- Subject: `a circular joystick thumb knob, glossy dark glass sphere with bright neon rim light and soft bloom, small top highlight, tintable.`

#### btn_round_normal ★
- Path: `Assets/Sprites/UI/Kit/btn_round_normal.png`
- Canvas: `160×160`
- Subject: `a round on-screen action button base, dark translucent glass circle, thin glowing cyan neon ring, soft inner gradient and bloom. Empty center for a glyph.`

#### btn_round_pressed
- Path: `Assets/Sprites/UI/Kit/btn_round_pressed.png`
- Canvas: `160×160`
- Subject: `same round action button but pressed: brighter ring glow, recessed inset look, stronger bloom.`

> 下面 5 个 glyph 居中、白色霓虹灯管描边风（对齐 `strengthen_icon`），可被引擎染色，叠在 `btn_round` 上。Canvas 均 `96×96`。

#### glyph_dash
- Path: `Assets/Sprites/UI/Kit/glyph_dash.png` · Canvas `96×96`
- Subject: `a dash/sprint glyph: three forward-pointing motion chevrons with speed lines, neon tube outline style, centered.`

#### glyph_airstrike
- Path: `Assets/Sprites/UI/Kit/glyph_airstrike.png` · Canvas `96×96`
- Subject: `an airstrike/support call glyph: a downward target reticle with a small plane/missile silhouette, neon tube outline style, centered.`

#### glyph_switch
- Path: `Assets/Sprites/UI/Kit/glyph_switch.png` · Canvas `96×96`
- Subject: `a weapon-swap glyph: two curved arrows forming a cycle around a small bullet/gun mark, neon tube outline style, centered.`

#### glyph_pickup
- Path: `Assets/Sprites/UI/Kit/glyph_pickup.png` · Canvas `96×96`
- Subject: `a pickup glyph: an open hand or grab bracket reaching for a small item, neon tube outline style, centered.`

#### glyph_pause
- Path: `Assets/Sprites/UI/Kit/glyph_pause.png` · Canvas `96×96`
- Subject: `a pause glyph: two vertical rounded bars, neon tube outline style, centered.`

---

### 批次 4 · 控件（设置 / 任务）

#### slider_track
- Path: `Assets/Sprites/UI/Kit/slider_track.png`
- Canvas: `320×40`  ·  `[9s 20,18,20,18]`
- Subject: `a thin horizontal slider track, dark glass groove with faint cyan inner line, rounded caps.`

#### slider_fill
- Path: `Assets/Sprites/UI/Kit/slider_fill.png`
- Canvas: `320×40`  ·  `[9s 20,18,20,18]`
- Subject: `a horizontal slider filled portion, glowing cyan (#2DE2E6) bar with soft bloom, rounded left cap.`

#### slider_handle
- Path: `Assets/Sprites/UI/Kit/slider_handle.png`
- Canvas: `72×72`
- Subject: `a round slider handle, glossy dark knob with bright cyan neon rim and soft glow, small top highlight.`

#### toggle_on
- Path: `Assets/Sprites/UI/Kit/toggle_on.png`
- Canvas: `160×72`  ·  `[9s 36,36,36,36]`
- Subject: `a pill toggle switch in ON state: glowing magenta (#FF2E97) track, knob to the right, soft bloom.`

#### toggle_off
- Path: `Assets/Sprites/UI/Kit/toggle_off.png`
- Canvas: `160×72`  ·  `[9s 36,36,36,36]`
- Subject: `a pill toggle switch in OFF state: dim dark track with cyan outline, knob to the left, no glow.`

#### quest_check
- Path: `Assets/Sprites/UI/Kit/quest_check.png`
- Canvas: `96×96`
- Subject: `a completed checkmark badge, glowing green (#39FF7A) check inside a thin neon ring, soft bloom.`

---

### 批次 5 · 品牌 / 主菜单

#### game_logo
- Path: `Assets/Sprites/UI/Kit/game_logo.png`
- Canvas: `1024×512`
- Subject: `a game title logo emblem (graphic only, NO readable words required — abstract neon wordmark shape): bold cyberpunk neon insignia, cyan + magenta glow, rainy-night vibe, fits a top-down shooter. Transparent background.`
- 备注:若需要确定名字烤进去,接手的人再补;默认出可放标题文字的纯图形徽标。

#### icon_gear
- Path: `Assets/Sprites/UI/Kit/icon_gear.png` · Canvas `96×96`
- Subject: `a settings gear icon, neon cyan tube outline style, centered.`

#### icon_sound_on
- Path: `Assets/Sprites/UI/Kit/icon_sound_on.png` · Canvas `96×96`
- Subject: `a speaker with sound waves icon (sound ON), neon cyan tube outline style, centered.`

#### icon_sound_off
- Path: `Assets/Sprites/UI/Kit/icon_sound_off.png` · Canvas `96×96`
- Subject: `a speaker with a slash/cross icon (sound OFF/muted), neon tube outline style, centered.`

#### ad_badge ★
- Path: `Assets/Sprites/UI/Kit/ad_badge.png` · Canvas `128×128`
- Subject: `a small "watch rewarded ad" badge: a play-triangle inside a rounded tag with a tiny gift/sparkle accent, warm amber + cyan neon, soft glow. No letters.`

---

## 5. 输出清单（Codex 自检：共 33 张）

```
批次1 外壳(8):  panel_frame, btn_primary_normal, btn_primary_pressed,
               btn_secondary_normal, btn_secondary_pressed, slot_frame,
               slot_frame_selected, close_x
批次2 HUD(5):   bar_frame, bar_fill, icon_coin, icon_fragment, weapon_hud_frame
批次3 触控(9):  joystick_base, joystick_knob, btn_round_normal, btn_round_pressed,
               glyph_dash, glyph_airstrike, glyph_switch, glyph_pickup, glyph_pause
批次4 控件(6):  slider_track, slider_fill, slider_handle, toggle_on, toggle_off, quest_check
批次5 品牌(5):  game_logo, icon_gear, icon_sound_on, icon_sound_off, ad_badge
```

**最小可交付集（先做这 21 张就能消灭灰盒感）**：批次 1 全部 + `icon_coin` + `icon_fragment` + `bar_frame` + `bar_fill` + 批次 3 全部。

**硬约束**：① 一次成套、同风格；② §3 已有资产不重做、能复用就复用；③ 透明底、无烤字（除 game_logo）；④ 9-slice 件中心可平铺。
</content>
