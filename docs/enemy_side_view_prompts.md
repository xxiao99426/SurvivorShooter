# ¾ 侧身角色重画提示词 — 敌人篇（Chaser / Tank / Boss）

> 给 Codex 出图用。玩家已按这套做好并**验证通过**（横向走真迈腿、枪贴合）。
> 敌人沿用**同一套规则**：**¾ 侧身、朝右**（游戏内左右翻转）、**4 帧走路**、**无 death 帧**。
> 风格保持和现有角色一致：暗底 + 霓虹青 + 品红、动漫向高精度像素、霓虹辉光。

---

## 0. 通用块（每张提示词都带上）

### 0a. 风格前缀（贴在最前）
```
High-detail anime-influenced pixel art game sprite, neon-noir cyberpunk night-city style. Dark
near-black/charcoal base with TWO neon accents — electric cyan and hot magenta-pink — plus a touch of
warm amber. Soft top-down lighting, selective dark outlines, subtle emissive glow on neon parts.
THREE-QUARTER SIDE VIEW (side-scrolling beat-'em-up camera, like Streets of Rage 4): the character
FACES RIGHT, body turned right but tilted slightly toward the camera so the face/front is visible.
Keep it consistent with the game's existing characters (same palette, line weight, pixel density,
lighting).
```

### 0b. 硬规则（贴在最后）
```
Single character, FACING RIGHT (¾ side view), full body, feet flat on the ground at bottom-center,
small headroom. Fully TRANSPARENT background (PNG alpha) — no background, no ground line, no cast
shadow, no text, no border. Leave horizontal room for the walking stride.
```

### 0c. 走路循环结构（关键——横向走能不能“迈出腿”全靠这个）
```
4-frame walk cycle. The two CONTACT frames must look CLEARLY different — legs in a clear stride apart:
- walk1 CONTACT: front leg forward (heel down), back leg extended back on the toe, a clear gap between
  the legs (~one head-width); torso leans slightly forward; small upward bob.
- walk2 PASSING: both legs close together under the body, body at the TOP of the bob.
- walk3 CONTACT (mirrored): the OTHER leg forward now; arms and legs swapped vs walk1.
- walk4 PASSING: like walk2.
Keep head, outfit and colors identical across all four frames — change ONLY legs, arms and torso bob.
```
> 只想做 2 帧也行：用 **walk1 + walk3** 两个对立触地姿势。

---

## 1. Chaser — 街头混混（枪手）

和玩家一样：**武器无关身体 + 前臂“待握”接口**（枪是单独一层叠上去）。

### 基底（每帧通用）
```
A lean young street punk / gang member, SLIM build (~6 heads, same proportions as the player girl,
NOT bulky). Undercut hair with a magenta streak; worn street jacket/vest with cyan+magenta
graffiti-style accents (X marks, a small skull), ripped cargo pants, sneakers, fingerless gloves.
Hostile expression. ¾ side view facing right. WEAPON-AGNOSTIC: no gun, no weapon.
GUN-ARM INTERFACE: the FRONT arm (nearer the camera) is held BENT FORWARD in a steady "ready to hold
a weapon" pose — forearm roughly horizontal, hand at chest/waist height reaching slightly forward,
hand empty and kept small/simple. Keep this front arm/hand in the SAME position across idle and ALL
walk frames (so the gun layer anchors consistently).
```

### 各帧
- **Chaser_idle_side_right**：`...standing in a loose hostile stance; front arm in the ready-to-hold position; back arm relaxed.`
- **Chaser_walk1~4_side_right**：套用 **0c**；注意 **前臂（持枪臂）保持不动，只有后臂摆动 + 腿迈步**。

---

## 2. Tank — 防暴重装（投掷）

不持枪；攻击是身体“投掷”姿势。走路要**沉重的左右摇摆**。

### 基底（每帧通用）
```
A heavy, bulky RIOT-ARMOR enforcer — large and WIDE, top-heavy. Black tactical riot armor with
cyan+magenta neon trim, a riot helmet with a glowing cyan visor, big shoulder pads, thick armored
limbs, heavy boots. Imposing, grounded firmly on two legs. ¾ side view facing right. No weapon.
NOT a demon, NO horns, NO magic — pure cyber-street riot gear.
```

### 各帧
- **tank_idle_side_right**：`...standing heavy with a slight forward hunch, idle.`
- **tank_walk1~4_side_right**：套用 **0c**，但走成**沉重的 waddle**——左右重心摆动夸张、步幅大而慢、上下沉重晃动。
- **tank_throw_side_right**（攻击帧）：`throwing wind-up, ¾ side view — torso torqued, one arm cocked back/overhead about to HURL something forward; clearly a throwing motion.`（被扔的物体已有 `tank_projectile`，单独飞，不画在身上）

---

## 3. Boss — 双足机甲 / 治安泰坦（喷弹幕）

不持枪；攻击是身体“蓄力喷发”姿势。**庞大、双足、接地（不悬浮）**。

### 基底（每帧通用）
```
A large BIPEDAL security/combat MECH ("titan") — a humanoid robot standing and walking on two legs.
Dark gunmetal armored chassis with glowing cyan+magenta accents, a bright glowing core in the chest,
emitter ports on the chest and shoulders. Towering, heavy, powerful, grounded. ¾ side view facing
right. NO floating, NO horns, NO demon/fantasy/magic, NO organic parts.
```

### 各帧
- **boss_idle_side_right**：`...standing powered-up, chest core glowing, idle.`
- **boss_walk1~4_side_right**：套用 **0c**，走成**沉重的机械步**，双足始终接地。
- **boss_attack_side_right**（攻击帧）：`emit/charge pose, ¾ side view — the chest core flares intensely, shoulder/chest emitter ports glow and open, arms spread slightly, as if blasting a ring of projectiles outward.`

---

## 4. 命名 / 尺寸 / 交付约定

**命名**（沿用玩家约定，方便直接接线）：
```
Chaser_idle_side_right.png   Chaser_walk1_side_right.png … Chaser_walk4_side_right.png
tank_idle_side_right.png     tank_walk1_side_right.png  … tank_walk4_side_right.png   tank_throw_side_right.png
boss_idle_side_right.png     boss_walk1_side_right.png  … boss_walk4_side_right.png   boss_attack_side_right.png
```

**尺寸**：
- 透明 PNG；高度约 **465px**；宽度给迈步/体型留够：Chaser ~**300**、Tank ~**420**、Boss ~**400**。
- **脚底着地、水平居中**。各角色相对大小（Boss 最大、Tank 次之、Chaser≈玩家）我在 Unity 里用缩放统一，**出图不必纠结跨图绝对比例**。

**其它**：
- **无 death 帧**（全部不画）。
- 同一批、同一套规则生成，确保四个角色 + 玩家像“同一个画师、同一个世界”。
- 出好后放进 `Assets/Sprites/Enemies/`，或给我文件夹路径——导入设置（Single / Point / 脚底轴心）、接线、缩放都我来。

---

### 一句话给 Codex 的总纲
> 把这三个敌人重画成**¾ 侧身朝右、霓虹赛博街头风**：Chaser=纤细街头混混（武器无关+前臂待握）、Tank=防暴重装（沉重摇摆+投掷姿势）、Boss=双足机甲（机械步+喷发姿势）。每个都要 **idle + 4 帧能看出迈腿的走路循环**，透明背景、脚底着地、无 death 帧，风格和现有玩家一致。
