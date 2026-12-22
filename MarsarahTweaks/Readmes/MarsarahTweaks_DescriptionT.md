# <strong> Marsarah Tweaks </strong>

**Version:** 1.12.0  
**Author:** Marsarah

---

## <strong> 🧰 About the Mod </strong>

Marsarah Tweaks is a modular and optimized port of my previous project, *MarsarahMod*.  
It features numerous code improvements, cleaned-up logic, and **ServerSync** integration.  
This mod changes many aspects of the game so it's advised to look through and read the description or the config file, to decide which features to enable and which to turn off.  
Each feature is grouped into sections to make this process easier. In addition, the mod scans for already installed mods and automatically disables its own relevant configs if it finds mods that are incompatible or that may cause issues together.  
If any issues or incompatibilities are found, please post them on the mod's Nexus page.

⚠️ **Upgrade Note:** The custom build pieces and UI features previously included in Marsarah Tweaks have been moved into their own standalone mods.  
[**MarsarahBuildPieces**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahBuildPieces/) now contains the Pocket Portal, Extra Lights, Glacial Stone Portal, Mystical Light Ward, and other custom build-piece functionality.  
[**MarsarahUI**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahUI/) now contains the UI features previously included in Marsarah Tweaks.  
Both mods are optional and Marsarah Tweaks can still be used on its own.

If updating from an older version of Marsarah Tweaks that still contained the custom build pieces, make a world backup before updating and install [**MarsarahBuildPieces**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahBuildPieces/) if you want to continue using those pieces.

---

## **Development Notes**

**AI Usage Disclosure:** Marsarah Tweaks grew out of my original MarsarahMod project, whose code I initially wrote myself. 
AI tools were later used to assist with porting that code into Marsarah Tweaks and are now used as part of my development workflow for tasks such as debugging, refactoring, compatibility updates, researching game API changes, and documentation. 
Development remains human-directed: I decide what features are added, how they should behave, and I write code, review and test the changes included in releases. The mod's logo was created using generative AI.

---

### **Related Marsarah Mods**

- [**MarsarahUI**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahUI/) - Standalone UI mod containing the UI features previously included in Marsarah Tweaks.
- [**MarsarahBuildPieces**](https://old.thunderstore.io/c/valheim/p/Marsarah/MarsarahBuildPieces/) - Standalone build-piece mod containing the custom build pieces previously included in Marsarah Tweaks, along with new functional pieces.
- Neither mod is required to use Marsarah Tweaks. When installed together, the mods automatically use relevant compatibility integrations where available.

---

## <strong> 🔒 Permissions </strong>

Reuploading this mod, whether in part or in full, is **not permitted**.  
Anyone is free to take inspiration or implement similar features, but must do so with their own code and assets.

---

## <strong> 🧱 Requirements </strong>

This mod requires **BepInEx for Valheim**, available here:  https://valheim.thunderstore.io/package/denikson/BepInExPack_Valheim/  
⚠️ **Note:** BepInEx needs to be installed on the **dedicated server** as well as **all clients**.

---

## <strong> 📦 Installation </strong>

- Unpack the `.zip` file and copy `MarsarahTweaks.dll` into your `Valheim/BepInEx/plugins` folder.
- Or use a mod manager.

⚠️ **Note:** This mod must be installed on both the **server** and **all clients**.  
⚠️ **Note:** Configs may be renamed or reshuffled upon mod updates, so always check the config file when updating this mod.

---

## <strong> ⚙️ Configuration </strong>

- A config file is generated on first launch:  
  `Valheim/BepInEx/config/Marsarah.MarsarahTweaks.cfg`
- Each feature is in its own section and can be toggled individually.
- Features can be changed manually or using a Configuration Manager.
- Most features support **mid-game toggling**, but some require crafting menus to be reopened, reloading areas or **client** relogs (this is specified in their relevant sections below).
- Some configs below will have more detailed changes written in the [Docs] tab of the Nexusmods page. 

⚠️ **Note:** All features are synced using ServerSync. 
⚠️ **Note:**  Players will be disconnected if their mod version differs from the server.

**⚠️ Note for v1.10.0:**
- **Crown of Roots Changes:** Removed as vanilla now allows repairs at a level 1 Workbench. Purchase price returns to 3000 Coins.
- **Less Ashlands Enemies:** Removed following the vanilla spawn rate reductions in Valheim 1.0.
- **Alternate Build Pieces Materials:** Grausten Chest modification removed as vanilla now uses the same recipe.

Some configurations have been relocated and reset to their default values. Please review your settings after updating.

---

## <strong> 💰 Donations </strong>

My mods are and will always be free to use. If you'd like to support my work, you can donate here:
https://paypal.me/Marsarah9

---

## <strong> ⚡ Main Features </strong>

## <strong>⚙️ Lock Configuration</strong>

Prevents non-admin players from modifying any configuration values while in-game.  
Useful for dedicated servers to maintain consistent settings.

---

## <strong>⚙️ Grind Reduction</strong>

All features below are synced with the server.  
They can be toggled mid-game, unless otherwise specified.

---

### <strong>🔧 Double Bronze Crafting</strong>

- Doubles the amount of **Bronze** produced when combining **Copper and Tin** at a Forge.
- Only affects the **output amount** — resource costs stay the same.  
- Toggling mid-game requires reopening the Forge menu for changes to take effect.
- **Conflicts:** TripleBronze by KaceCottam or Triple Bronze JVL by Digitalroot.
  - Automatically disabled if the above are detected.

---

### <strong>🔧 Cheaper Gear Recipe Amounts</strong>

- Reduces the **amount** (not type) of resources needed to craft or upgrade vanilla gear.
- Focused especially on metal for weapons and armor.  
- Rebalances the material amounts for some recipes (e.g. more wood or leather) for game balance.
- Added Deep North gear, including Nord weapons, Frostfire/Thunderblood variants, shields, armor and projectiles. 
- Specific details can be found in the **Docs** tab of the **Nexusmods** page (very long list)
- Toggling mid-game requires reopening the relevant crafting menu.
- **Conflicts:** Mods that change gear recipe ingredients.

---

### <strong>🔧 Alternate Gear Recipe Materials</strong>

- Changes gear crafting and upgrade materials to match the **biome progression**.  
- This prevents players from needing to backtrack to earlier biomes to gather outdated materials (not all inclusive).
- Other changes are made where it made sense (e.g. Dundr using Iolite instead of Bloodstone)
- Toggling mid-game requires reopening the relevant crafting menu.
- **Conflicts:** Mods that modify vanilla gear recipe resources.

**🔹 Changes:**
- **Club:**  
  - Material:         Bone Fragments → Leather Scraps
- **Copper Knife:**  
  - Material:         Greydwarf Eye  → Leather Scraps   
    - Upgrade Amount:   8/16/24        → 2/4/6 
- **Silver Knife:**  
  - Material:         Wood           → Fine Wood  
  - Material:         Iron           → Obsidian  
- **Silver Sword:**  
  - Material:         Wood           → Fine Wood  
    - Craft Amount:     2              → 10  
    - Upgrade Amount:   1/2/3          → 2/4/6  
  - Material:         Iron           → Obsidian  
    - Craft Amount:     5              → 4  
    - Upgrade Amount:   3/6/9          → 2/4/6  
- **Serpent Scale Shield:**  
  - Material:         Iron           → Chitin  
    - Upgrade Amount:   2/4/6          → 1/2/4  
- **Porcupine:**  
  - Material:         Iron           → Black Metal  
- **Arbalest:**  
  - Material:         Wood           → Fine Wood  
- **Wolf Armor Chest:**  
  - Material:         Chain          → Wolf Fang  
    - Craft Amount:     1              → 3  
- **Padded Helmet:**  
  - Material:         Iron           → Black Metal  
- **Padded Cuirass:**  
  - Material:         Iron           → Black Metal  
- **Padded Greaves:**  
  - Material:         Iron           → Black Metal  
- **Linen Cape:**  
  - Material:         Silver         → Black Metal  
- **Eitr-Weave Hood:**  
  - Material:         Iron           → Scale Hide  
    - Craft Amount:     2              → 3  
- **Robes of Embla:**  
  - Material:         Flametal       → Sulfur  
- **Ashen Cape:**  
  - Material:         Flametal       → Sulfur  
- **Dundr:**  
  - Material:         Bloodstone     → Iolite  
- **Grappling Hook:**
  - Material:         Mandible       → Chain  

---

### <strong>🔧 Cheaper Build Pieces Amounts</strong>

- Reduces the **amount** of materials required to craft vanilla build pieces.
- Specific details can be found in the **Docs** tab of the **Nexusmods** page.
- Toggling mid-game requires reopening the build menu.
- **Conflicts:** Mods that modify vanilla build piece costs.
  - Does not affect mods that add new build pieces

---

### <strong>🔧 Alternate Build Pieces Materials</strong>

- Alters some **material types** required for specific vanilla build pieces.  
- Pairs well with the Cheaper Build Pieces Amounts option
- **Note:** This will move the Workbench Toolrack extension from the Mountain to Swamp biome
- Toggling mid-game requires reopening the build menu.
- **Conflicts:** Mods that modify vanilla build piece costs.  
  - Compatible with mods that add new build pieces (changes won't apply to them).

**🔹 Changes:**
- **Tool Rack (Workbench Extension):** Obsidian → Coal (This will move this extension one biome earlier)
- **Darkwood Gate:**                   Iron     → Black Metal
- **Bath Tub:**                        Iron     → Black Metal

---

### <strong>🔧 Better Creature Drops</strong>

- Modifies the drop rates and type of items for Fenring, Bat and Dverger.
- Increases drop quantities for Writhan, Barka, Hexen and Moose.
- Increases armor mould drop chances for Krigen and Hexen and disables star scaling for their armor mould drops.
- Increases Memorial Coal drop chances from Krigen and Frostfire and Thunderblood Essence drop chances from Ancestors.
- Respects Automatic Progression Halt when enabled.
- Toggling mid-game will only affect newly spawned creatures.
- **Conflicts:** Incompatible with any mod that modifies creature drop rates and drop types.

**🔹 Changes**
- Fenring:
  - Added Fenris Hair: (between 1 - 2 drops)
  - Replaced Wolf Fang with Fenris Claw
- Bat:
  - Added Blood Bag (50% chance drop, in addition to Leather Scraps)
- Dverger Rogue, Mage and Ashlands Dvergr:
  - Increased Soft Tissue drop chance to 100% (from 25%).
  - Mistlands Dverger: 1–2 Soft Tissue.
  - Ashlands Dvergr: 1–3 Soft Tissue.
- Writhan: Writhan Roots 1 → 2.
- Barka: Frozen Branch 1 → 2.
- Moose: Moose Hide increased to 3–5 from 2.
- Krigen (both variants):
  - Heavy Armor Mould drop chances: **3% → 15%** per mould.
  - Medium Armor Mould drop chances: **3% → 15%** per mould.
  - Memorial Coal drop chance: **20% → 30%**.
- Hexen:
  - Nornathread 1–3 → 2–4.
  - Mage Armor Mould drop chances: **5% → 25%** per mould.
- Ancestors (Fallen Warriors):
  - Frostfire Essence drop chance: **50% → 75%**.
  - Thunderblood Essence drop chance: **50% → 75%**.

Armor mould drop chances are increased to five times their respective vanilla values. Star scaling is disabled for armor mould drops, while original drop quantities remain unchanged. Star scaling for other creature resources remains unchanged.

---

### <strong>🔧 Better Trophy Drop Rates</strong>

- Increases trophy drop rate for some creatures.
- Toggling mid-game will only affect newly spawned creatures.
- **Conflicts:** Incompatible with any mod that modifies creature trophy drop rates.

**🔹 Changes**
| Creature      | Old Drop Chance | New Drop Chance           |
|---------------|-----------------|---------------------------|
| Rancid Remains | 10%            | 20%                       |
| Ghost         | 10%             | 20%                       |
| Bear          | 10%             | 20%                       |
| Surtling      | 5%              | 10%                       |
| Draugr Elite  | 10%             | 20%                       |
| Wraith        | 5%              | 20%                       |
| Cultist       | 10%             | 20%                       |
| Fenring       | 10%             | 20%                       |
| Stone Golem   | 5%              | 20%                       |
| Deathsquito   | 5%              | 10%                       |
| Fuling Berserker | 5%           | 10%                       |
| Vile          | 10%             | 20%                       |
| Tick          | 5%              | 10%                       |
| Dverger       | 5%              | 10%                       |
| Seeker Soldier | 5%             | 20%                       |
| Charred Warlock | 5%            | 20%                       |
| Moose         | 10%             | 20%                       |
| Krigen        | 10%             | 15%                       |
| Hexen         | 10%             | 15%                       |
 
---

### <strong>🔧 More Rare Resources</strong>

- Increases the amount and chance of finding **Jade, Iolite and Bloodstone** in Ashlands Charred Fortress chests.
- Gems now appear in quantities of **2–3** instead of 1, with increased loot weights.
- The chances of finding Molten Cores, Flametal Ore and Idols remain approximately unchanged.
- Chest loot changes apply to newly spawned chests. Previously generated contents are not modified.
- Reduces Bone Fragment drops and increases Soft Tissue drops from flesh piles found in Putrid Holes:
  - **Bone Fragments:** 5–15 → 2–5 per loot roll.
  - **Soft Tissue:** 1–2 → 2–3 per loot roll.
  - Loot weights, number of loot rolls and all other drops remain unchanged.
- Flesh pile changes also affect existing piles that have not yet been destroyed.
- **Conflicts:** Mods that modify Charred Fortress chest loot or Putrid Hole flesh pile drops.

---

### <strong>🔧 Better Wood Yields</strong>

- Changes half-log drops to **30% regular Wood and 70% specialty wood** (Core Wood, Fine Wood, Ashwood and Timberwood).
- Applies to Pine, Birch, Oak, Ashlands and Deep North trees.
- Total wood quantities remain unchanged. Standing trees, full logs, stumps and Yggdrasil Shoots are unaffected.
- Respects Automatic Progression Halt.
- Can be toggled mid-game; existing half-logs may require reloading the area.

---

### <strong>🔧 Food and Mead Modifications</strong>

- Adjusts food and mead recipes.
- Changes recipe amounts, outputs, and ingredients.
- Moves Oat Milk crafting from the Mead Kettil to the level 6 Cauldron.
- All food stack sizes increased to **20**
- Specific details can be found in the **Docs** tab of the **Nexusmods** page.
- Toggling mid-game requires **client** relog. 
- **Conflicts:** Mods that modify vanilla food or mead recipes.  
  - Does not modify new recipes added by other mods.

---

## <strong>⚙️ Balance</strong>

All features below are synced with the server.  
They can be toggled mid-game, unless otherwise specified.

---

### <strong>🔧 Early Linen Cape</strong>

- Moves the Linen Cape to the **Swamp biome**, renames it to **Fine Cape**, and adds **Poison Resistance**.
- Adjusts material and upgrade requirements.
- Toggling mid-game requires reopening the crafting menu to apply changes. If wearing the cape while toggling, a **client relog** is required for the Poison Resist to apply.
- **Conflicts:** Mods that modify back pieces.

**🔹 Changes:**
- **Material:**       Linen thread → Deer Hide
  - **Craft Amount:**   20     → 5
  - **Upgrade Amount:** 4/8/12 → 2/4/6
- **Material:**       Silver → Iron

---

### <strong>🔧 Gear Speed Modifications</strong>

- Removes movement speed penalties from heavy/mage gear and adds small bonuses to light armor sets.
- Toggling mid-game requires **client relog**.
- **Conflicts:** Mods that change gear speed modifiers.

**🔹 Changes:**
- **Heavy Gear:** -5% → 0%  
- **Mage Gear:** -2% → 0%  
- **Light Gear Bonuses:**  
  • Troll, Bear, Vilebone, Lox Fur and Ask: +2%  
  • Root: +1%  
  • Vanguard: +3%
- **Weapon Penalties:**  
  • Battleaxes & Sledgehammers: -15% → -10%  
  • Nord Greataxe and Sledge: -20% → -10%, including Frostfire and Thunderblood variants.
- **Shield Penalties:**  
  • Serpent Scale Shield: -5%

---

### <strong>🔧 Extra Armor Stats</strong>

- Enhances gear with **extra stats** based on armor class:
  - **Heavy Armor:** Adds HP  
  - **Light Armor:** Adds Stamina  
  - **Mage Armor:** Adds Eitr (not regen)
- Toggling mid-game requires **client relog** for tooltip refresh.
- **Conflicts:** Mods that add HP/Stamina/Eitr to armor.  
  - Compatible with custom armor mods — only vanilla gear is affected.

**🔹 Stat Bonuses by Armor Set:**

**HP (Heavy Armor):**

| Set           | Total HP | Breakdown (Head / Chest / Legs)  |
|---------------|----------|----------------------------------|
| Bronze        | 10       | 2 / 4 / 4                        |
| Iron          | 20       | 4 / 8 / 8                        |
| Silver        | 30       | 8 / 12 / 10                      |
| Padded        | 40       | 10 / 16 / 14                     |
| Carapace      | 50       | 12 / 20 / 18                     |
| Flametal      | 60       | 14 / 24 / 22                     |
| Ask           | 25       | 5 / 10 / 10                      |
| Protector     | 75       | 20 / 30 / 25                     |
| Vanguard      | 25       | 5 / 10 / 10                      |

**Stamina (Light Armor):**

| Set       | Total Stamina | Breakdown (Head / Chest / Legs)   |
|-----------|----------------|----------------------------------|
| Troll     | 5              | 1 / 2 / 2                        |
| Bear      | 5              | 1 / 2 / 2                        |
| Root      | 10             | 3 / 4 / 3                        |
| Fenris    | 15             | 4 / 6 / 5                        |
| Vilebone  | 20             | 5 / 8 / 7                        |
| Lox Fur   | 20             | 5 / 8 / 7                        |
| Ask       | 30             | 8 / 12 / 10                      |
| Protector | 25             | 5 / 10 / 10                      |
| Vanguard  | 50             | 12 / 20 / 18                    |

**Eitr (Mage Armor):**

| Set         | Total Eitr | Breakdown (Head / Chest / Legs)  |
|-------------|------------|----------------------------------|
| Eitr-Weave  | 50         | 10 / 20 / 20                     |
| Embla       | 75         | 15 / 30 / 30                     |
| Caller      | 100        | 20 / 40 / 40                     |

---

### <strong>🔧 Gear Upgrade Unlock</strong>

- Gear from Meadows, Black Forest, Mistlands, Ashlands and Deep North can be upgraded to lvl 4 within their respective biomes.  
- This is accomplished by reducing the crafting workstation level requirements.  
- Further reduced station requirements for gemmed Ashlands weapons and Dyrnwyn, allowing quality 4 upgrades at a level 5 Black Forge (within Ashlands progression).
- The Vilebone Set recipe is moved to the Workbench as a crafting station (from Forge).
- Toggling mid-game requires the relevant crafting menu to be reopened.
- **Conflicts:** Mods that modify the required station level for the named sets.

---

### <strong>🔧 Improved Frostfire Damage</strong>

- Rebalances all **12 Frostfire weapons** to deal **80 Frost / 40 Fire** at quality 1 (previously 88 Frost / 12 Fire, or 10 Fire for the Dagger).
- Preserves physical damage and elemental upgrade scaling (+3 Frost / +3 Fire per level).
- Toggling mid-game may require a **client relog** for equipped weapons.
- **Conflicts:** Mods that modify Frostfire weapon damage.

---

### <strong>🔧 Improved Dyrnwyn</strong>

- Increases Dyrnwyn's base Fire damage from **10 to 20** and adds **+5 Fire per upgrade level**.
- Slash damage and upgrade scaling remain unchanged.
- Toggling mid-game may require a **client relog** for equipped weapons.
- **Conflicts:** Mods that modify Dyrnwyn's damage.

---

### <strong>🔧 Forsaken Powers Cooldowns</strong>

- Adjusts **cooldowns** and **durations** of each Forsaken Power for more flexible usage.
- **Conflicts:** Mods that modify Forsaken Powers (e.g. ForsakenPowerOverhaul by JuneGame)
  - Automatically disabled if the above is detected.

**🔹 Power Timing Adjustments:**

| Power      | Cooldown | Duration |
|------------|----------|----------|
| Eikthyr    | 15 min   | 10 min   |
| Elder      | 15 min   | 10 min   |
| Bonemass   | 15 min   | 7.5 min  |
| Moder      | 15 min   | 10 min   |
| Yagluth    | 15 min   | 7.5 min  |
| Queen      | 15 min   | 7.5 min  |
| Fader      | 15 min   | 7.5 min  |

---

### <strong>🔧 Faster Character Speed</strong>

- Boosts overall character movement speeds.
- Terrain is not taken in consideration when modifying movement speed.
- **Conflicts:** Mods that modify player movement speed

**🔹 Changes:**
- **Crouch Speed:** 2.0 → 2.2  
- **Swim Speed:** 2.0 → 2.2  
- **Walk Speed:** 1.6 → 2.5  
- **Run Speed:** Unchanged

---

### <strong>🔧 Shorter Wet & Potion Cooldowns</strong>

- Reduces cooldowns for **potion usage** and the **wet status effect**.
- **Conflicts:** Mods that modify status effects for wetness or potions.

**🔹 Cooldown Changes:**

| Effect / Potion         | Old  | New  |
|-------------------------|------|------|
| Wet                     | 120s | 60s  |
| Minor Eitr Potion       | 120s | 60s  |
| Minor Health Potion     | 120s | 45s  |
| Medium Health Potion    | 120s | 60s  |
| Major Health Potion     | 120s | 75s  |
| Minor Stamina Potion    | 120s | 45s  |
| Medium Stamina Potion   | 120s | 60s  |

---

### <strong>🔧 Less Stamina Usage</strong>

- Reduces all stamina costs across actions (combat, running, building, etc.) by **15%**.
- **Conflicts:** Mods that globally modify player stamina.  
  - Compatible with mods that modify stamina on a per-item basis.

---

### <strong>🔧 Better Death Raiser</strong>

- Modifies the way the Death Raiser summons Skeletons:
  - The primary attack will only spawn melee skeletons. 
  - Adds a secondary attack that spawns archer skeletons.
- **Conflicts:**  Mods that change how the Death Raiser functions or what it summons.  
  - Compatible with other mods that modify skeleton spawn stats or gear.

---

### <strong>🔧 Better Summoned Skeletons</strong>

- Increases summoned skeleton speed and adds better looking gear according to Death Raiser level (Skeleton stats are not affected).
- Specific details can be found in the **Docs** tab of the **Nexusmods** page.
- Toggling mid-game requires **client** relog for Summoned Skeleton speed changes to take effect. New gear is applied immediately for newly Summoned Skeletons without relogging.
- **Conflicts:**  Mods that modify Summoned Skeleton speed stats and gear.

---

### <strong>🔧 Better Frost Staff Accuracy</strong>

- Improves Staff of Frost Accuracy.
- **Conflicts:**  Mods that modify the Staff of Frost.

---

### <strong>🔧 Reduced Crossbows Reload Time</strong>

- Crossbows Reload Time Reduced by 1s (3.5s → 2.5s).
- Deep North Crossbows reduced by 0.5 s (3s → 2.5s).
- Toggling mid-game requires **client** relog.
- **Conflicts:** Mods that modify Crossbows reload time.

---

### <strong>🔧 Keep Crossbows Loaded</strong>

- Fully loaded crossbows, Dundr and the Grappling Hook remain loaded when sheathed or switched to another weapon.
- Each weapon remembers its own loaded state.
- Partial reloads are not preserved when switching weapons.
- Can be enabled/disabled during gameplay.
- **Conflicts:** May conflict with mods that modify weapon loading behavior.

---

### <strong>🔧 Crossbow Reload While Moving</strong>

- Crossbows, Dundr and the Grappling Hook can continue reloading while sprinting or jumping instead of resetting.
- Reloading proceeds at 50% of normal speed while sprinting or airborne and returns to normal speed afterward.
- Can be enabled/disabled during gameplay.
- **Conflicts:** May conflict with mods that modify reload interruptions or weapon loading behavior.

---

### <strong>🔧 Standardized Food Durations</strong>

- Increases food durations based on preparation type and biome progression.
- Raspberries, Blueberries and Yellow Mushrooms last at least **15 minutes**.
- Cooked Asksvin Meat, Cooked Volture Meat, Cooked Moose Meat and Cooked Seal Blubber last at least **25 minutes**.
- Prepared meals from Black Forest through Deep North have a minimum target duration of **30 minutes**, where applicable.
- Other simply cooked meats retain their vanilla durations.
- Durations are only increased, never reduced. Food health, stamina and Eitr stats remain unchanged.
- Feasts are not modified.
- The complete list of modified foods can be found in the readme file in the **Docs** tab of the **Nexusmods** page.

---

### <strong>🔧 Potion Upgrade</strong>

- Converts lower-tier recovery meads into stronger versions at the Cauldron using a **3:1 ratio**.
- **3 Minor Healing → 1 Medium Healing** (Cauldron level 3).
- **3 Minor Stamina → 1 Medium Stamina** (Cauldron level 4).
- **3 Medium Healing → 1 Major Healing** (Cauldron level 5).
- No additional ingredients or fermentation required. Normal brewing remains unchanged.
- Supports mid-game toggling; reopen the Cauldron menu to refresh recipes.
 
---

### <strong>🔧 Black Forest Root Drops</strong>

- Adds resource drops to wild roots found in the alternate **Black Forest** biome.
- Each resource has an independent chance to drop:
  - **Wood:** 50% chance for 1.
  - **Core Wood:** 50% chance for 1.
  - **Resin:** 20% chance for 1.
- Roots summoned by **The Elder** are unaffected.
- Respects Automatic Progression Halt when enabled.
- Toggling mid-game requires reloading the area.
- **Conflicts:** Mods that modify drops from the same wild roots.

---

## <strong>⚙️ Features</strong>

All features below are synced with the server.  
They can be toggled mid-game, unless otherwise specified.

---

### <strong>🔧 Automatic Progression Halt</strong>

- Creatures and destroyable objects do not drop any items unless the previous biome boss has been defeated.  
- Pickable items and chests cannot be picked/opened under the same conditions.  
- Resources from each biome are automatically unlocked when the relevant boss is defeated. There is no need for client relogs or server restarts. However, the immediate area will need to be reloaded by leaving until unloaded by distance.
- Toggling mid-game requires **client** relog or reloading area. 
  - Reloading area means walking/teleporting away from the current zone and coming back. This only applies for destroyable objects like Copper Mines. Pickables and chests will be affected immediately. Creatures will be affected if they are new.
- **Conflicts:** This only applies to vanilla game prefabs. Any mod that adds new prefabs (creatures, resources, pickables) will **not** be included in the Progression Halt system.

**🔹 Specific boss halts**
- Eikthyr: Black Forest objects and creatures
- The Elder: Swamp objects and creatures
- Bonemass: Mountain and Ocean objects and creatures (ocean halted by Bonemass by default)
- Moder: Plains objects and creatures
- Yagluth: Mistlands objects and creatures
- The Queen: Ashlands objects and creatures
- Fader: Deep North objects and creatures

---

### <strong>🔧 Halt Ocean Behind Elder</strong>

- Halts Ocean biome resources (Leviathans and Serpents) behind The Elder instead of Bonemass. Requires Automatic Progression Halt to be enabled.   
- **Note:** Ocean biome resources provide Mountain-tier gear and food (so it makes more sense to halt them behind Bonemass), but this option is here if players still want ocean resources earlier.
- Toggling mid-game requires **client** relog or reloading area. 
- **Conflicts:** Same as above.

---

### <strong>🔧 Admin Only Boss Summon</strong>

- Restricts boss summoning and opening the entrances to the Queen's lair or Aesir's Edge to server admins and the local host.
- All players can still participate in boss fights.
- Useful for multiplayer servers that organize scheduled boss fights and want to prevent premature boss progression.
- Supports character-specific administrator permissions from Server Devcommands.
- Works independently of Automatic Progression Halt.
- Can be changed during gameplay.

**🔹 Available options**

- **AllSummons:** Restrictions apply to all bosses, regardless of whether they have been defeated.
- **FirstSummonOnly (default):** Restrictions apply only to bosses that have not yet been defeated.
- **Off:** No restrictions.

---

### <strong>🔧 Creature Unleveler By Boss</strong>

- Increases chance of creatures to spawn with a star or two after defeating their relevant biome boss.  
- This happens in a staggered way and will not affect creatures from a biome whose boss has not yet been defeated.  
- Changes are automatically applied when a boss is defeated, including when reverting the boss global key with console commands.  
- If defeating bosses in an unordered way, the changes still apply in their natural order.  
- Some creatures that did not have stars will now gain stars (e.g. Abomination, Lox, Deathsquito), but no creature will pass two stars.
- Specific details can be found in the **Docs** tab of the **Nexusmods** page.
- Toggling mid-game will only affect new areas and newly spawned creatures.  
  - For example, if the mod was enabled and a 2-star Troll was spawned, the Troll will retain its level even if the config is toggled OFF afterwards. Same applies when toggling ON, when defeating bosses or reverting with console commands.
- **Conflicts:**  Mods that change creature levels. (e.g. Creature Level And Loot Control)
  - Automatically disabled if the above is detected.

---

### <strong>🔧 No End-game Raids in Early Biomes</strong>

- Seeker and Charred raids do not trigger in the Black Forest biome.
- **Conflicts:** Incompatible with other mods that modify base raids.

---

### <strong>🔧 Stop Nighttime Invasion</strong>

- Fulings, Seeker and Charred do not spawn in early biomes at night when their relevant bosses are defeated.
- Toggling mid-game requires reloading area if there are already night spawns in place.
- **Conflicts:** Incompatible with other mods that modify creature spawner data.

**🔹 Changes**
| Creatures     | Nighttime Biome Spawns |
|---------------|------------------------|
| Fulings       | Mountain               |
| Seeker        | Plains                 |
| Charred       | Plains                 |

---

### <strong>🔧 Nighttime Jotun Spawns</strong>

- Krigen and Hexen can now spawn at night in the Deep North after defeating the first Jotun.
- Nighttime patrols have a slightly higher spawn chance and shorter spawn interval than daytime patrols.
- Daytime spawns remain unchanged.
- Nighttime patrols despawn when morning comes.
- Can be enabled/disabled during gameplay. Disabling this feature does not remove existing patrols.
- **Conflicts:** May conflict with mods that modify Jotun spawning.

**🔹 Nighttime Spawn Changes:**
- Spawn chance: **7%** (compared to 5% during the day).
- Spawn interval: **45 minutes** (compared to 50 minutes during the day).

---

### <strong>🔧 More Serpent Spawns</strong>

- Increases the spawn frequency of regular **Ocean Serpents** as boss progression advances.
- **After defeating Bonemass:**
  - Nighttime Serpent spawn chance: **5% → 8%**.
  - Spawn interval: **1,000 → 800 seconds**.
- **After defeating Moder:**
  - Nighttime Serpent spawn chance: **12%**.
  - Nighttime spawn interval: **700 seconds**.
  - Rain and storm Serpent spawn chance: **5% → 8%**.
  - Rain and storm spawn interval: **1,000 → 800 seconds**.
- Can be enabled/disabled during gameplay.
- Changes apply automatically as bosses are defeated.
- **Conflicts:** Mods that modify Ocean Serpent spawning.

---

### <strong>🔧 Small Serpent Spawns</strong>

- Adds **Sea Wyrms**, smaller and weaker versions of the regular Serpent.
- Sea Wyrms can be encountered in the **Ocean** and in sufficiently deep coastal waters of the Meadows, Black Forest, Swamp, Plains, and Mistlands.
- They can spawn during the day or night, regardless of weather.
- Coastal spawns require a minimum seabed depth of **20 meters**.
- Sea Wyrms become available after defeating **Bonemass**.

**🔹 Sea Wyrm Stats:**
- **Size:** 55% of a regular Serpent.
- **Health:** 200.
- **Damage:** 50% of regular Serpent damage.
- **Drops:** 2–3 Serpent Meat, without Serpent Scales or Trophies.

**🔹 Spawn Progression:**
- **Before Bonemass:** No Sea Wyrms.
- **After Bonemass:** 4% spawn chance, 900-second interval.
- **After Moder:** 8% spawn chance, 700-second interval.

- **Conflicts:** Mods that modify Serpent spawning or add similar creatures.

---

### <strong>🔧 Clear Mistlands After Queen</strong>

- Clears Mistlands mist after defeating the Queen.  
- Changes will be applied immediately when the Queen is defeated. No relogs or restarts needed.
- Disabling mid-game requires **client** relog if the Queen is defeated. Enabling mid-game will apply changes immediately.
- **Conflicts:** Mods that modify Mistlands mist. (e.g. MistBeGone by Azumatt)
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Clearer Weather</strong>

- Reduces the frequency of mist, rain and snowstorm weather conditions across several biomes, including Meadows, Black Forest, Mountains, Plains, Mistlands, Ashlands and Deep North.
- For the Ocean biome, only the mist chance is reduced.
- Preserves custom Alternative Biome weather behavior, such as Dark Meadows.
- Toggling mid-game requires **client** relog.
- **Conflicts:**  Weather or seasons mods (Seasons by shundal or Seasonality by RustyMods).
  - Automatically disabled if the above are detected.

---

### <strong>🔧 Craftable Chain</strong>

- Adds a Chain recipe at the Black Forge.
- Toggling mid-game requires the Black Forge crafting menu to be reopened.
- **Conflicts:** Possibly mods that add the same recipe at the normal Forge (not tested).

---

### <strong>🔧 Brighter Lanterns</strong>

- Makes Dverger Lanterns brighter.  
  - Standing lanterns are a bit brighter than the wall mount lanterns.
- Toggling mid-game requires either **client** relog or reloading area (moving/teleporting away from current zone and coming back).
- **Conflicts:**  Mods that modify Dverger Lanterns luminosity.

---

### <strong>🔧 Less Brazier Smoke</strong>

- Reduces the visual size of smoke by **50%**, sets the emission interval to **2 seconds**, and reduces the initial rising speed by **33%**.
- Affects vanilla standing and hanging braziers, including the custom braziers from **MarsarahBuildPieces** when installed.
- Existing custom braziers are supported even if Extra Lights is disabled in MarsarahBuildPieces.
- Can be enabled/disabled during gameplay. Existing smoke dissipates normally.
- **Conflicts:** Automatically disabled when known conflicting smoke mods are detected, including Smoke Collision, Realistic Smoke Rework, NoSmokeSimplified, NoSmokeStayLit, BreatheEasy and InfiniteFire.

---

### <strong>🔧 Station Extensions Changes</strong>

- Decreases space requirement for workstation extensions and increases build distance to workstations.  
  - This does **not** increase workstations radius.
- Toggling mid-game require reloading the build menu.
- **Conflicts:** Mods that modify station extensions.

---

### <strong>🔧 Hildir Weight Rewards</strong>

- Increases base carry weight by 25 when turning in Hildir chests (for each chest).  
- This will apply for all characters in the world, but will require **client** relogs when a chest is turned in.  
- Changes are **not** applied when defeating the minibosses.
- Toggling mid-game requires **client** relog.
- **Conflicts:** No known conflicts.

---

### <strong>🔧 Stop Running Away</strong>

- Boars and Necks won't flee when alerted.
- Toggling mid-game only affects newly spawned creatures.
- **Conflicts:** Mods that change Boar and Neck AI behavior.

---

### <strong>🔧 Tougher Ships</strong>

- Increases Ships HP by a flat amount.
- Toggling mid-game requires **client** relog or reloading area (moving/teleporting away and back).
- **Conflicts:** Mods that modify ship HP (e.g. Sailing by Smoothbrain).
  - Automatically disabled if the above is detected.

**🔹 HP Changes:**
| Ship      | Old HP | New HP |
|-----------|--------|--------|
| Raft      | 300    | 400    |
| Karve     | 500    | 650    |
| Longship  | 1000   | 1250   |
| Drakkar   | 3000   | 4000   |

---

### <strong>🔧 Max Portals Per Player</strong>

- Sets the number of portals that can be built by each player. This applies separately for each world.
- The limit is tracked individually for each supported portal type. E.g. if the number is set to 5, then a player can build 5 Wood Portals and 5 Stone Portals.
- Supports the vanilla Wood Portal and Stone Portal.
- If **MarsarahBuildPieces** is installed, the **Glacial Stone Portal** is also included in the limit.
- Other modded/custom portal types are not affected.
- Set to **-1** for unlimited portals (default).
- Set to **0** to prevent non-admin players from placing supported portals.
- Server admins and local hosts are exempt from the limit.
- Admin status is first checked through Server Devcommands (if installed), allowing per-character admin permissions to be respected. Otherwise, the check falls back to ServerSync admin data.
- Changes will take effect immediately if the number is changed mid-game.
- **Conflicts:** Incompatible with Rare Magic Portal Plus (or any other mod that sets a limit to portals), unless the value is set to -1.

---

### <strong>🔧 Other Section</strong>

- Tankard costs reduced and Iron Nails crafting output doubled.
- Toggling mid-game requires reloading the crafting menu.
- **Conflicts:** No known conflicts.

**🔹 Changes:**
- **Tankard crafting resource amount:**
  • Fine Wood: 4 → 2
- **Iron Nails**
  • Craft Amounted: 10 → 20

---

## <strong>⚙️ QOL</strong>

All features below are synced with the server.  
They can be toggled mid-game, unless otherwise specified.

---

### <strong>🔧 Lighter Metal Weight</strong>

- Modifies ore and metal weight to match Tin Ore weight.
- Toggling mid-game requires **client** relog or reloading area (moving/teleporting away and back).
- **Conflicts:** No known conflicts.

**🔹 Changes:**
- **All Ores:** 10 → 8
- **All Metals:** 12 → 8
- **Bloodgold and Petrified Tissue:** 14 → 8.

---

### <strong>🔧 Larger Resource Stacks</strong>

- Increases the maximum stack sizes of Amber, Amber Pearl, Ruby, Silver Necklace, Draumyx, Veydris, Solryth and Grimvarn to **50**.
- Increases the maximum stack size of Surtling Cores to **20**.
- Increases the maximum stack sizes of all Deep North moulds to **30**.
- Existing higher maximum stack sizes are not reduced.
- Can be enabled/disabled during gameplay.
- **Conflicts:** May conflict with mods that modify the stack sizes of the same resources.

**🔹 Changes:**

| Resource | Maximum Stack Size |
|----------|--------------------|
| Amber | 50 |
| Amber Pearl | 50 |
| Ruby | 50 |
| Silver Necklace | 50 |
| Draumyx | 50 |
| Veydris | 50 |
| Solryth | 50 |
| Grimvarn | 50 |
| Surtling Core | 20 |
| All Weapon Moulds | 30 |
| All Shield Moulds | 30 |
| All Staff Moulds | 30 |
| All Heavy Armor Moulds | 30 |
| All Medium Armor Moulds | 30 |
| All Mage Armor Moulds | 30 |
| Intricate Key Mould | 30 |

All other resource stack sizes remain unchanged.

⚠️ **WARNING:** Disabling this feature while items are stacked above their original maximum stack sizes will result in item loss. Split all affected stacks to their original maximum stack sizes **BEFORE** disabling this feature.

---

### <strong>🔧 Larger Pickup Area</strong>

- Item auto-pickup area radius increased from 2 to 3.
- **Conflicts:** This config will automatically be disabled if **BiggerPickupRadius** by mtnewton is detected.

---

### <strong>🔧 No Skill Levels Loss On Death</strong>

- Skills will no longer drop in level when dying. However, the progress towards the next level for each skill will still drop. 
- Example: Level 17 Swords, 30% progress → after death, the progress drops to 0%, but the Swords skill stays at level 17.
- Toggling mid-game requires **client** relog.
- **Conflicts:** No known conflicts.

---

### <strong>🔧 Larger Boat Explore Radius</strong>

- Double explore radius on a boat.
- **Conflicts:** Incompatible with any mod that modifies explore radius (e.g. Sailing by Smoothbrain).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Bigger Wisp Radius</strong>

- Increases wisp radius from 15 to 30.
- **Conflicts:** Incompatible with any mod that modifies the Wisplight (e.g. DeezMistyBalls by Azumatt).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Friendly Ballistas</strong>

- Ballistas no longer fire on players and tamed creatures.
- **Conflicts:** Incompatible with any mod that changes Ballista behavior (e.g. ImFriendly Dammit by Azumatt).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Less Fall Damage</strong>

- Reduces fall damage by 40%.
- **Conflicts:** No known conflicts.

---

### <strong>🔧 Faster Resource Drops</strong>

- Enemies drop resources faster when dying.
  - Small creatures: 0.5s
  - Large creatures: 5s
- Toggling mid-game will only be affect newly spawned creatures or creatures in inactive areas.
- **Conflicts:** Incompatible with any mod that changes creature resource drop timers (e.g Instant Monster Loot Drop by cjayride).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Faster Equip</strong>

- Equipping weapons is instant (skips equip animation).  
- Armor equip timers reduced to 1s (from 1s/2s).
- Toggling mid-game requires **client** relog.
- **Conflicts:** Incompatible with any mod that changes equip timers (e.g. InstantEquip by Smoothbrain).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Move Camera Up While Sailing</strong>

- Moves the camera up by a slight amount when controlling a boat (specific for each boat) to provide enough view ahead.
- **Conflicts:** Incompatible with any mod that changes camera angles when sailing (e.g Sailing by Smoothbrain).
  - Automatically disabled if the above is detected.

---

### <strong>🔧 Shorter Rested Delay</strong>

- Reduces the amount of time needed to get the rested buff from 20 to 10 seconds.
- Toggling mid-game requires re-entering the resting area.
- **Conflicts:** Incompatible with any mod that changes resting delay.

---

### <strong>🔧 More Usable Fuel</strong>

- Ancient Bark, Ashwood and Timberwood can be used as fuel for Kilns. Withered Bones can be used in Shield Generators.
- **Conflicts:** No known conflicts.

---

### <strong>🔧 Shield Generator Capacity</strong>

- Increases the maximum fuel capacity of Shield Generators.
- Available values: **10 (Vanilla), 20, 30 (Default), 50**.
- Can be changed during gameplay and affects existing Shield Generators.
- **Conflicts:** Mods that modify Shield Generator fuel capacity.

---

### <strong>🔧 Permanent Lights</strong>

- Keeps fueled light sources permanently lit by automatically replenishing their fuel.
- Offers four configurable modes to choose which pieces receive permanent fuel.

**🔹 Available Modes:**
- **Off:** Disables Permanent Lights.
- **Lights Only:** Keeps torches, sconces, braziers, and other decorative lights fueled.
- **Lights & Fires:** Includes decorative lights, Campfires, Hearths, Bonfires, and other fires. **(Default)**
- **Lights, Fires, Stoves & Hot Tubs:** Also includes the **Stone Oven** and **Hot Tub**.

- Light and fire build costs are adjusted according to the selected mode to account for their maximum fuel amounts (wood, resin, coal, etc.).  
- The **Campfire** max fuel and Wood build cost are set to **5** when fires are included.
- The **Hearth** max fuel and Wood build cost are set to **10** when fires are included.
- Campfire and Hearth Wood is refundable when destroyed.
- Pieces excluded by the selected mode retain their normal fuel behavior and build costs.
- **Conflicts:** Mods that modify light source fuel or build piece costs (Eternal Fire by Digitalroot, FuelEternal by Marf, TorchesEternal by Xenofell, TorchesEternal by wildbill22).  
  - Compatible with mods that add new light sources. They will be kept fueled, but their build costs will not automatically be modified.
  - Automatically disabled if the above conflicting mods are detected.

---

### <strong>🔧 Player Logout Announce</strong>

- Displays a message when a player logs out in the top-left corner of the screen and in the chat window.
- **Conflicts:** No known conflicts.

---

### <strong>🔧 Paving Without Leveling</strong>

- Adds a new **Paving Without Leveling** option to the Hoe.
- Creates paved ground without changing the terrain height or smoothing the surrounding area.
- Costs **1 Stone** and requires a nearby **Stonecutter**, just like normal paving.
- Toggling mid-game adds or removes the option from the Hoe.
- **Conflicts:** Advanced Terrain Modifiers, ValheimTerrainTools, MyDirtyHoe, Paved Road No Level, Pathside Assistance, and Shack Better Paths.
  - Automatically disabled if any of the above are detected.

---

### <strong>🔧 Adjustable Hoe & Cultivator Radius</strong>

- Allows terrain operation radius to be adjusted using the **mouse scroll wheel**.
- Hoe operations: **Level Ground, Pathen, Paved Road, and Paving Without Leveling**.
- Cultivator operations: **Cultivate and Grass**.
- Radius can be adjusted in **1-meter increments**, from **1 to 7 meters**.
  - **Pathen** has a minimum radius of **2 meters**.
- Each operation remembers its own selected radius during the game session, including when switching tools or terrain operations.
- Camera zoom is disabled while adjusting the radius of terrain operations.
- **Conflicts:** Hoe Radius (aedenthorn), TerraHoe, Treadwell, Advanced Terrain Modifiers, ValheimTerraformPlus, SmarterHoe, ValAdvancedHoe, ValheimTerrainTools, and MyDirtyHoe.
  - Automatically disabled if any of the above are detected.

---
---

## <strong> 🔮 Future Plans </strong>

Marsarah Tweaks will continue to receive new gameplay, balance, grind-reduction and quality-of-life options over time.

UI development will continue separately in **MarsarahUI**, while new custom build pieces and functional placeable objects will be developed in **MarsarahBuildPieces**.

The above plans may change as the game and the mods continue to evolve.

---

## <strong> 💬 Feedback </strong>

Suggestions and bug reports are welcome on the [Posts] or [Bugs] tabs of the Nexusmods page.  
Thanks for checking out Marsarah Tweaks!

## <strong> 🧑‍🤝‍🧑 Credits </strong>
Blaxxun-bloop - for ServerSync

## <strong> 📜 Version History </strong>

Check the Changelog tab.