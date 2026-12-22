## <strong> 📜 Version History </strong>

v1.12.0
- **Updates:**
  - **Automatic Progression Halt**
    - Added full Deep North progression restrictions behind Fader.
    - Expanded progression restrictions across all previous biomes.
    - Restricted Greydwarf drops until Eikthyr is defeated to prevent premature Elder summoning through Ancient Seeds.
    - Removed progression restrictions from Forest Crypt Remains to preserve early access to Bone Fragments.
    - Added progression restrictions for fishing bonus loot without restricting fishing itself.
    - Corrected progression restrictions for objects and resources shared across multiple biomes.

- **New Features:**
  - **Admin Only Boss Summon**
    - Restricts boss summoning and opening the entrances to the Queen's lair or Aesir's Edge to server admins and the local host.
    - AllSummons: Restricts all boss summons.
    - FirstSummonOnly (default): Restricts summons of undefeated bosses. Everyone can summon previously defeated bosses.
    - Off: No restrictions.
    - All players can still participate in boss fights.
    - Supports character-specific administrator permissions from Server Devcommands.
    - Works independently of Automatic Progression Halt.
    - Can be changed during gameplay.

v1.11.1
- **Updates:**
  - **Cheaper Build Pieces Amounts**
    - Added cost reductions for Deep North furniture, lighting, storage, rugs, architectural pieces and crafting stations.
    - Added cost reductions for Long Heavy Table, Bone Throne, Stone Throne, Raven Throne, Dragon Bed and Darkwood Chair.
    - Further reduced the construction costs of Black Marble Throne and Sap Extractor.
    - A total of 21 build pieces have received new or further cost reductions.

v1.11.0
- **Fixes:**
  - **Creature Unleveler By Boss**
    - Fixed an issue where creature level-up changes from previously defeated bosses could be lost when loading into a world with advanced boss progression.
    - Maximum creature levels and minimum level-up distances from earlier boss progression stages are now preserved.

- **Updates:**
  - **Food and Mead Modifications**
    - Added Deep North food recipe and stack size modifications.
    - Increased the amount crafted from 1 to 2 for ten foods and from 3 to 4 for Pancakes.
    - Adjusted ingredient requirements for several Deep North foods.
    - Increased stack sizes from 10 to 20 for 16 Deep North food items, including uncooked variants.
    - Moved Oat Milk crafting from the Mead Kettil to the level 6 Cauldron.

  - **Standardized Food Durations**
    - Added Deep North foods.
    - Increased seven prepared food durations from 25 to 30 minutes.
    - Increased Cooked Moose Meat and Cooked Seal Blubber durations from 20 to 25 minutes.

  - **Better Creature Drops**
    - Increased Memorial Coal drop chance from both Krigen variants from 20% to 30%.
    - Increased Frostfire and Thunderblood Essence drop chances from Ancestors from 50% to 75% each.

  - **Creature Unleveler By Boss**
    - Further increased level-up chances for Mistlands creatures after defeating Fader.
    - Seekers and Ticks: 30%.
    - Seeker Soldiers: 25%.
    - Hares, other-biome Seekers and Seeker Brood: 20%.
    - Gjall: 15%.
    - Increased level-up chances for Ashlands Charred Warriors, Marksmen, Twitchers and Asksvin to 15% after defeating Fader.
    - Enabled one-star Voltures with a 10% level-up chance after defeating Fader.

- **New Features:**
  - **Nighttime Jotun Spawns**
    - Krigen and Hexen can now spawn at night in the Deep North after defeating the first Jotun.
    - Nighttime patrols have a 7% spawn chance and a 45-minute spawn interval.
    - Daytime spawns remain unchanged.

v1.10.0
- **Fixes:**
  - **Better Creature Drops**
    - Fixed Fenris Hair, Soft Tissue and Nornathread drop quantities to correctly include their intended maximum amounts.
  - **Better Creature Drops / Better Trophy Drop Rates**
    - Fixed drop modifications not refreshing when Fader is defeated during gameplay.
  - **Less Brazier Smoke**
    - Fixed compatibility with Valheim 1.0.30. Smoke reduction settings remain unchanged.
  - **More Serpent Spawns**
    - Fixed incorrect restoration of vanilla Serpent spawn values after reloading a world.

- **Updates:**
  - **Better Creature Drops**
    - Increased Moose Hide drops from 2 to 3–5.
    - Moved Deep North armor mould drop modifications from More Rare Resources to Better Creature Drops.
    - Reduced Heavy and Medium Armor Mould drop chances for both Krigen variants from 20% to 15%.
    - Mage Armor Mould drop chances for Hexen remain at 25%.
    - Armor mould drop chances are now five times their respective vanilla values.
    - Disabled star scaling for armor mould drops. Original drop quantities remain unchanged.
  - **More Rare Resources**
    - Reduced Bone Fragment drops from Putrid Hole flesh piles from 5–15 to 2–5 per loot roll.
    - Increased Soft Tissue drops from 1–2 to 2–3 per loot roll.
    - Loot weights, number of loot rolls and all other drops remain unchanged.
    - Changes also affect existing flesh piles that have not yet been destroyed.
    - Charred Fortress chest modifications remain unchanged.
  - **More Usable Fuel**
    - Ashwood and Timberwood can now be used as fuel for Kilns.
  - **More Serpent Spawns**
    - Reduced modified Serpent spawn chances by 20% following the vanilla spawning fixes introduced in Valheim 1.0.30.
    - Nighttime Serpents after Bonemass: 10% → 8%.
    - Nighttime Serpents after Moder: 15% → 12%.
    - Rain and Storm Serpents after Moder: 10% → 8%.
    - Spawn intervals remain unchanged.
  - **Small Serpent Spawns**
    - Reduced Sea Wyrm spawn chances by 20%.
    - After Bonemass: 5% → 4%.
    - After Moder: 10% → 8%.
    - Spawn intervals, creature stats and drops remain unchanged.

- **New Features:**
  - **Larger Resource Stacks**
    - Increased maximum stack sizes for Amber, Amber Pearl, Ruby, Silver Necklace, Draumyx, Veydris, Solryth and Grimvarn to 50.
    - Increased Surtling Core maximum stack size to 20.
    - Increased all Weapon, Shield, Staff, Heavy Armor, Medium Armor, Mage Armor and Intricate Key Mould maximum stack sizes to 30.
    - Existing higher maximum stack sizes are not reduced.
    - Supports mid-game toggling.
    - **WARNING:** Split oversized stacks to their original maximum stack sizes before disabling this feature to prevent item loss.

- **Other Changes:**
  - **Configuration Restructuring**
    - Moved Better Creature Drops and Better Trophy Drop Rates from Balance to Grind Reduction.
    - Moved Standardized Food Durations and Potion Upgrade from Grind Reduction to Balance.
    - Reorganized configuration ordering.
    - Relocated configuration entries are recreated with their default values. Review these settings after updating.
  - **Alternate Build Pieces Materials**
    - Removed the Grausten Chest modification, as Valheim 1.0.30 now requires Charred Skulls instead of Charred Warrior Trophies.
  - **Crown of Roots Changes**
    - Removed the feature, as the Crown of Roots can now be repaired at a level 1 Workbench in vanilla Valheim.
    - Restored the vanilla purchase price of 3000 Coins.
  - **Less Ashlands Enemies**
    - Removed the feature following the significant vanilla enemy spawn rate reductions introduced in Valheim 1.0.
    - Ashlands enemy spawning is now governed by vanilla population limits and group sizes.
  - **Automatic Progression Halt**
    - Confirmed compatibility with the new Thistle alternate biome in Black Forest and Swamp.
    - Thistle harvesting remains restricted until Eikthyr is defeated.
    - Deep North Progression Halt remains planned for a future update.

v1.9.0
- **Updates:**
  - **More Rare Resources**
    - Increased Deep North armor mould drop chances from 3% to 20% for both Krigen variants and from 5% to 25% for Hexen.
  - **Better Trophy Drop Rates**
    - Moose trophy chance increased from 10% to 20%.
    - Krigen and Hexen trophy chances increased from 10% to 15%.
  - **Cheaper Gear Recipe Amounts**
    - Added Deep North weapons, Frostfire and Thunderblood variants, shields, armor, projectiles and other equipment.
    - Reduced Bloodgold crafting and upgrade requirements for most weapons and armor, with additional adjustments to Timberwood, Refined Eitr and Flametal costs.
    - Armor mould requirements and staff recipes remain unchanged.
  - **Gear Speed Modifications**
    - Vanguard chest and legs now provide +3% movement speed each.
    - Removed the -2% movement penalty from Caller robes and trousers.
    - Reduced Nord Greataxe and Sledge movement penalties from -20% to -10%, including elemental variants.
  - **Extra Armor Stats**
    - Added Deep North armor bonuses: Protector (+75 HP / +25 Stamina), Vanguard (+25 HP / +50 Stamina) and Caller (+100 Eitr) for full sets.
  - **Gear Upgrade Unlock**
    - Added Deep North equipment, allowing weapons, shields, armor, capes and staves to reach quality 4 using crafting stations available within the biome.
    - Further reduced station requirements for gemmed Ashlands weapon recipes, allowing quality 4 upgrades within Ashlands progression.
  - **Clearer Weather**
    - Reduced Deep North Twilight SnowStorm weight from 0.5 to 0.12, lowering its probability from 20% to approximately 5.66%.
  - **Lighter Metal Weight**
    - Reduced Bloodgold and Petrified Tissue weight from 14 to 8.
  - **Reduced Crossbows Reload Time**
    - Added the Nord Crossbow and its Frostfire and Thunderblood variants, reducing reload time from 3 to 2.5 seconds.
  - **Better Creature Drops**
    - Writhan Roots and Barka Frozen Branch drops increased from 1 to 2.
    - Hexen Nornathread drops increased to 2–4 from 1-3.

- **New Features:**
  - **Better Wood Yields**
    - Changes half-log drops to 30% regular Wood and 70% specialty wood for Pine, Birch, Oak, Ashlands and Deep North trees.
    - Total wood quantities remain unchanged. Standing trees, full logs, stumps and Yggdrasil Shoots are unaffected.
  - **Improved Frostfire Damage**
    - Rebalanced all 12 Frostfire weapons to 80 Frost / 40 Fire at quality 1, retaining their original upgrade scaling.
  - **Improved Dyrnwyn**
    - Increased base Fire damage from 10 to 20 and added +5 Fire damage per upgrade level. Slash damage remains unchanged.
  - **Potion Upgrade**
    - Added three Cauldron recipes to convert lower-tier recovery meads into stronger versions at a 3:1 ratio.
    - Conversions require Cauldron levels 3, 4 or 5, depending on the recipe, without additional ingredients or fermentation.

v1.8.5
- **New Features:**
  - **More Rare Resources**
    - Increased the amount and appearance chance of Jade, Iolite and Bloodstone in Ashlands Charred Fortress chests.
    - Gem quantities increased from 1 to 2–3, with higher loot weights balanced by reducing the chances of common resources.
    - Molten Core, Flametal Ore and Idol drop probabilities remain approximately unchanged.
  - **Shield Generator Capacity**
    - Added a configurable maximum fuel capacity for Shield Generators: 10, 20, 30 or 50, with 30 as the default.

v1.8.4
- **Updates:**
  - **Keep Crossbows Loaded**
    - Added support for Dundr, allowing it to retain its loaded state when sheathed or switched.
  - **Crossbow Reload While Moving**
    - Added support for Dundr. Reloading continues at 50% speed while sprinting or jumping instead of resetting.
  - **Food and Mead Modifications**
    - Anti-Sting Concoction: Reduced the Grouper requirement from 3 to 2.
  - **Alternate Build Pieces Materials**
    - Grausten Chest: Replaced Charred Warrior Trophy with Charred Skull, retaining the original amount of 5.

- **New Features:**
  - **Less Brazier Smoke**
    - Reduces smoke visual size by 50%, sets the emission interval to 2 seconds, and reduces initial rising speed by 33%.
    - Supports vanilla standing and hanging braziers, including custom braziers from MarsarahBuildPieces when installed.
    - Automatically disabled when known conflicting smoke mods are detected.

v1.8.3
- **Updates:**
  - **Keep Crossbows Loaded**
    - Added support for the Grappling Hook, allowing it to retain its loaded state when sheathed or switched.
  - **Crossbow Reload While Moving**
    - Added support for the Grappling Hook. Reloading continues at 50% speed while sprinting or jumping instead of resetting.
  - **Alternate Gear Recipe Materials**
    - Grappling Hook: Replaced Mandible with Chain for crafting, retaining the original material amounts (4 to craft).

v1.8.2
- **New Features:**
  - **Keep Crossbows Loaded**
    - Fully loaded crossbows retain their loaded state when sheathed or switched to another weapon.
    - Each crossbow remembers its own loaded state, eliminating unnecessary reloading when re-equipped.
  - **Crossbow Reload While Moving**
    - Crossbow reloading is no longer interrupted by sprinting or jumping.
    - Reload progress continues at 50% speed while sprinting or airborne and returns to normal speed afterward.

v1.8.1
- **Fixes:**
  - **Small Serpent Spawns**
    - Improved Sea Wyrm prefab registration and lifecycle handling to address intermittent null-reference errors during multiplayer spawning.
    - Added safeguards to validate and restore spawn-entry prefab references, or temporarily disable the affected spawn entry when the prefab is unavailable.

v1.8.0
- **Updates:**
  - **Permanent Lights**
    - Reworked into four configurable modes: Off, Lights Only, Lights & Fires, and Lights, Fires, Stoves & Hot Tubs.
    - Added permanent fuel support for the Stone Oven and Hot Tub in the highest mode.
    - Light and fire build-cost adjustments now follow the selected mode.
    - Default mode is Lights & Fires.
  - **Food and Mead Modifications**
    - Berserkir Mead Base: Mushroom and Yellow Mushroom requirements reduced from 10 to 5 each.
    - Pulled Bear: Health increased from 37 to 45.
  - **Creature Unleveler By Boss**
    - Deer level-up chance increased to 20% after defeating The Elder.
    - Leech level-up chance increased to 30% after defeating Moder.
  - **Cheaper Build Pieces Amounts**
    - Bird's Nest: Acorn requirement reduced from 3 to 1.

- **New Features:**
  - **Standardized Food Durations**
    - Increases the duration of selected foods based on preparation type and biome progression.
    - Raw edible ingredients last 15 minutes, cooked Ashlands meats 25 minutes, and prepared meals at least 30 minutes. Other cooked meats remain on their vanilla 20 minutes duration.
    - Only increases durations where needed, without changing food stats or Deep North foods.
  - **Black Forest Root Drops**
    - Wild roots in the alternate Black Forest biome can drop Wood (50%), Core Wood (50%), and Resin (20%), each with independent chances.
    - Roots summoned by The Elder remain unaffected.
  - **Crown of Roots Changes**
    - Reduced the Crown of Roots purchase price from 3,000 to 2,000 Coins.
    - The Crown of Roots can now be repaired at a level 3 Workbench.
  - **More Serpent Spawns**
    - After Bonemass, nighttime Serpents have a 10% spawn chance and an 800-second interval.
    - After Moder, nighttime Serpents have a 15% spawn chance and a 700-second interval; rain and storm Serpents have a 10% chance and an 800-second interval.
  - **Small Serpent Spawns**
    - Added Sea Wyrms, smaller and weaker Serpents found in deep Ocean and coastal waters after Bonemass.
    - Sea Wyrms have 200 Health, 55% of normal Serpent size, and 50% of normal Serpent damage.
    - They drop 2–3 Serpent Meat, without Scales or Trophies.
    - Spawn chance increases from 5% after Bonemass to 10% after Moder, with intervals decreasing from 900 to 700 seconds.
  - **Paving Without Leveling**
    - Added a new Hoe option for paving terrain without changing its height or smoothing it.
    - Requires 1 Stone and a nearby Stonecutter.
    - Automatically disabled when known incompatible terrain mods are installed.
  - **Adjustable Hoe & Cultivator Radius**
    - Added mouse-wheel radius adjustment for Level Ground, Pathen, Paved Road, Paving, Cultivate, and Grass.
    - Supports radii from 1 to 7 meters in 1-meter increments, with a 2-meter minimum for Pathen.
    - Remembers the radius of each operation separately during the game session and prevents camera zoom while adjusting terrain radius.
    - Automatically disabled when known incompatible terrain mods are installed.

v1.7.6
- **Fixes:**
  - **Move Camera Up While Sailing**
    - Fixed the camera remaining elevated when a ship was destroyed while the player was controlling it.
    - Improved camera state handling so the camera smoothly returns to its normal position when ship control is lost.

v1.7.5
- **Fixes:**
  - **Food and Mead Modifications**
    - Fixed Food and Mead Modifications not being applied on dedicated servers, which could cause modified food stacks to fall back to vanilla stack sizes during server-side inventory operations.

v1.7.4
- **Fixes:**
  - **Better Summoned Skeletons**
    - Fixed an issue where already summoned skeletons would not attack after a complete game reload.

- **Updates:**
  - **Max Portals Per Player**
    - Server admins and local hosts are exempt from the limit.
      - Admin status is first checked through Server Devcommands (if installed), allowing per-character admin permissions to be respected. Otherwise, the check falls back to ServerSync admin data.
    - Config is now a range, allowing it to be displayed as a slider by configuration managers.
  - Reorganized configuration entries to remove numbered setting names and use Configuration Manager ordering instead.

v1.7.3
- **Clearer Weather:**
  - Fixed Clearer Weather for Valheim 1.0's new Alternative Biome weather system.
  - Clearer Weather now preserves custom Alternative Biome weather behavior, such as Dark Meadows, while still modifying normal biome weather.

- **Better Death Raiser:**
  - Fixed summoned skeletons having no gear or weapons when summoned with a level 5+ Death Raiser, preventing them from attacking.

v1.7.1 & 1.7.2
- Fixed the internal mod version incorrectly reporting as 1.6.0.

v1.7.0
- **Standalone Mod Split:**
  - Removed all UI features from Marsarah Tweaks and moved them to the standalone **MarsarahUI** mod.
  - **Player Logout Announce** remains in Marsarah Tweaks and has moved to the QOL section.
  - The custom build pieces previously removed from Tweaks are now available in the standalone **MarsarahBuildPieces** mod.
  - Max Portals Per Player now recognizes the **Glacial Stone Portal** when MarsarahBuildPieces is installed.

- **Permanent Lights:**
  - Campfire max fuel reduced from 10 to 5 while Permanent Lights is enabled.
  - Campfire Wood build cost is now 5.
  - Hearth max fuel reduced from 20 to 10 while Permanent Lights is enabled.
  - Hearth Wood build cost is now 10.
  - Campfire and Hearth Wood remains refundable when the pieces are destroyed.

- **Cheaper Gear Recipe Amounts:**
  - Shield of Roots Fine Wood upgrade cost: 5/10/15 → 4/8/12.
  - Lox Fur Jacket Lox Pelt upgrade cost: 6/12/18 → 4/8/12.

- **Cheaper Build Pieces Amounts:**
  - Decorative Boulder: Stone 10 → 5.
  - Ornamental Boulder: Stone 25 → 8.
  - Roundpole Gate: Wood 4 → 2.
  - Stone Fence: Stone 4 → 3.
  - Darkwood Raven: Fine Wood 10 → 6.
  - Darkwood Wolf: Fine Wood 10 → 6.
  - Black Marble Throne: Copper 5 → 4.
  - Ashwood Decowall 2x2: Ashwood 4 → 2.
  - Ashwood Decowall Divider: Ashwood 2 → 1.
  - Ashwood Decowall Tree: Ashwood 2 → 1.
  - Removed obsolete overrides for several Ashwood floors, beams and poles where Valheim 1.0 now matches the mod's previous values.

- **Food and Mead Modifications:**
  - Added Pulled Bear.
  - Cooked Bear Meat: 1 → 2.
  - Blueberries: 1 → 2.
  - Amount crafted: 1 → 2.
  - Stack size follows the mod's standard food stack size of 20.

- **Gear Speed Modifications:**
  - Added Lox Fur Jacket and Lox Fur Trousers to the +2% light-armor movement bonuses.
  - Removed obsolete movement-speed overrides for vanilla Tower Shields whose Valheim 1.0 values now match the mod's previous target.

- **Extra Armor Stats:**
  - Added the Lox Fur set to the light-armor Stamina bonuses.
  - Lox Fur Hood: +5 Stamina.
  - Lox Fur Jacket: +8 Stamina.
  - Lox Fur Trousers: +7 Stamina.

- **Progression Halt:**
  - Fixed creature halting for Valheim 1.0.
  - Added Writhan to Swamp progression.
  - Added additional Ashlands prefabs to progression handling.
  - Added compatibility support allowing MarsarahUI to detect progression-sealed containers and hide their contents.

- **Creature Unleveler:**
  - Added Bjorn day/night progression.
  - Added Writhan progression.
  - Added Unbjorn (Vile Bear) progression.
  - Fixed spawn backup/restoration when multiple spawn entries share the same name but use different vanilla values.
  - Creature spawn backups are now reset correctly when loading another world in the same game session.
  - Verified that Valheim 1.0 alternate-biome level-up multipliers continue to apply correctly to the mod's level-up chances.

- **Less Ashlands Enemies:**
  - Updated the feature against Valheim 1.0's new Ashlands spawn baselines.
  - Removed spawn-chance overrides where the new vanilla values already match the mod's intended values.
  - Retained the mod's reduced maximum spawn and group-size changes where still applicable.

v1.6.0
- **Valheim 1.0 Compatibility:**
  - Updated the mod for the Valheim 1.0 release.
  - Updated ServerSync to the Valheim 1.0 compatible version.
  - Fixed Extra Armor Stats tooltips after changes to the game's tooltip methods.
  - Fixed Detailed Hover Information for Cooking Stations and Cooking Ovens after changes to CookingStation slot data.
  - Fixed the Weather Forecast Indicator after changes to Valheim's biome and environment systems.
  - Fixed weather icon loading after dependency changes.

- **Build Pieces:**
  - Removed the custom Build Pieces section from Marsarah Tweaks.
  - Removed Pocket Portal and Extra Lights from this mod. These features are planned to move into a separate build-pieces mod.
  - Removed the Jotunn dependency. Marsarah Tweaks now only requires BepInEx.
  - Max Portals Per Player now explicitly applies only to the vanilla Wood Portal and Stone Portal.

v1.5.1
- **Fixes:**
  - Attempt to fix Null reference error with Detailed Hover Information for Cooking Stations in combination with other mods.
  - Attempt to fix index out of bounds error in Item Durability Bar patch in combination with Azu Extended Player Inventory.

v1.5.0
- **Fixes:**
  - Fixed Blue Silver Hanging Brazier flame and coal position to avoid shadow flickers under it.
  - Fixed Clearer Weather feature to apply defined weather weights properly every time the weather is calculated (initially they were applied only at logon).
  - Fixed the text and symbol spacing for the Summons Counter that was broken during the Call to Arms update.

- **Updates:**
  - Mod now automatically detects known conflicting mods and disables related configs, preventing incompatibilities. Those configs cannot be toggled back on as long as the conflicting mod is installed. Logs are printed to know exactly which mod overlaps with which config when this happens. This will be updated as more incompatible or conflicting mods are found.
  - Converted the **Alternate UI Layout** config toggle into a multiple choice config named **UI Layout Mode** to make it more obvious as to what that config was doing.
    - Options: **New**, **Old**. 
    - The UI can still be toggled with the **Insert** key (and **Home** key for online player list) like before.
  - Merged configs: **Show Online Players** and **Show Online Players Under Minimap**. Can now choose the mode from a single multiple choice config.
  - The configs: **Show Time And Day** and **Time - 24 Hour Format** were restructured. **Show Time And Day** is now split into **Show Current Day** and **Show Current Time**. They can now be toggled individually and the position for the respective texts is adjusted accordingly when only one is shown. **Show Current Time** now includes options for digital clock or day sections.

- **New UI features**
  - Added **Better Enemy Nameplates**
  - Added **Better Item Quality Indicator** (and other relevant configs to stylize it)
  - Added **Better Item Durability Bar**
  - Added **Detailed Hover Information** for the following entities:
    - Chest, Beehive, Fermenter, Cooking Station, Cooking Oven, Plants, Kiln, Smelter, Blast Furnace, Spinning Wheel, Windmill, Eitr Refinery and Eggs.
  - Added **Show Weather Forecast Indicator**
    - With this occasion, the emojis next to the time of day (present on the New style UI) were removed to avoid confusion and UI bloat.

v1.4.2
- **Fixes:**
  - More Usable Fuel error message fixed when building or being nearby any Shield Generators.
  - Fixed UI emoji font issue after Valheim Unity Engine update.

- **Updates:**
  - Cheaper Gear Recipe Amounts: 
     - Added Vilebone set and the Paws of the Bear to the list of changes (no changes made for Bear set, or Vilebone Maulclaws)
       - Vilebone Cage: Bear Hide craft: 4 > 5
       - Vilebone Drapes: Bear Hide upgrade: 5/10/15 > 2/4/6
       - Paws of the Bear: Leather Scraps craft: 4 > 2 
     - Revisited Troll set costs
       - Troll Leather Helmet: Troll Hide upgrade: 3/6/9 > 2/4/6 (back to vanilla values)
       - Troll Leather Tunic: Troll Hide upgrade: 3/6/9 > 2/4/6 (back to vanilla values)
       - Troll Leather Pants: Troll Hide upgrade: 3/6/9 > 2/4/6 (back to vanilla values)
     - Black Metal Battleaxe
       - Fine Wood upgrade: 0/0/0 > 2/4/6
       - Black Metal craft: 30 > 15
       - Black Metal upgrade: 15/30/45 > 7/14/21
     - Skull Splittur
       - Iron craft: 30 > 15
       - Iron upgrade: 15/30/45 > 5/10/15
       - Yggdrasil Wood craft: 15 > 10
       - Yggdrasil Wood upgrade: 5/10/15 > 2/4/6

  - Gear Speed Modifications:
    - Patterns of the Bear: 0% > 2%
    - Loincloth of the Bear: 0% > 2%
    - Vilebone Cage: 0% > 2%
    - Vilebone Drapes: 0% > 2%
    - Stagbreaker: -15% > -10%
    - Iron Sledge: -15% > -10%
    - Demolisher: -15% > -10%
    - Battleaxe: -15% > -10%
    - Crystal Battleaxe: -15% > -10%
    - Black Metal Battleaxe: -15% > -10%
    - Skull Splittur: -15% > -10%

  - Extra Armor Stats (Stamina):
    - Headdress of the Bear: 1
    - Patterns of the Bear: 2
    - Loincloth of the Bear: 2
    - Vilebone Visage: 5
    - Vilebone Cage: 8
    - Vilebone Drapes: 7
    - Hood of Ask: 5 > 8
    - Robes of Ask: 8 > 12
    - Trousers of Ask: 7 > 10

  - Smart Biome Indicator:
    - Added the Bear and Vilebone sets to the list of gear to calculate the biome difficulty indicator

  - Gear Upgrade Unlock:
    - Included the Bear set to match Troll and Bronze upgrade unlocks
    - Moved the Vilebone set recipe from the Forge to the Workbench

  - Forsaken Powers Cooldowns:
    - Bonemass: reduced CD from 17.5 mins to 15 mins
    - Yagluth: reduced CD from 17.5 mins to 15 mins
    - Note: Now all powers have a cooldown of 15 mins

  - Better Trophy Drop Rates:
    - Increased the trophy drop rates for the following creatures from 10% to 20%: Ghost, Bear, Vile

  - Progression Halt:
    - Added Ghost, Bear and Vile to the halt list of their respective bosses

  - Clearer Weather:
    - Further reduced chance of Snowstorms in the Mountain biome from a weight of 0.5 to 0.2 (originally 1) and Snow from weight 2.5 to 1.5 (originally 5)

- **New Balance Features:**
  - Better Creature Drops
    - Fenring: Added Fenris Hair 1-2, Added Fenris Claw (replacing Wolf Fang)
    - Bat: Added Blood Bag 50% chance drop
    - Dverger Rogue, Mage and Ashlands Dvergr: Increased Soft Tissue chance to 100% (from 25%)

- **New Features:**
  - No end-game raids in early biomes
    - Seeker and Charred raids do not trigger in the Black Forest biome

  - Stop Nighttime Invasion
    - Fulings, Seeker and Charred do not spawn in early biomes at night when their relevant bosses are defeated
    - Fulings: Mountain
    - Seeker: Plains
    - Charred: Plains

- **New Build Pieces:**
  - Green Standing Brazier 
    - Added a green version of the Standing Brazier

  - Silver Sconce
    - Added 3 types of Silver Sconces (red, blue and green flame) available in the Mountain biome
    - Fuel lasts longer than the normal sconce
    - Build Cost: Silver, Ancient Bark and the respective fuel: Resin, Greydwarf Eye or Guck
        
  - Silver Hanging Brazier
    - Added 3 types of Silver Hanging Braziers (red, blue and green flame) available in the Mountain biome
    - Fuel lasts longer than the normal hanging brazier
    - Build Cost: Silver, Chain and the respective fuel: Coal, Greydwarf Eye or Guck
        
  - Blue and Green Dverger Lanterns
    - Added blue and green versions of the Dverger Lantern (both wall and standing)
    - Build costs are the same as the normal Dverger Lantern build pieces


v1.3.2
- **Fixes:**
  - Progression Halt: 
    - Fixed broken gravestones dropping Grausten
    - Fixed Ashlands trees dropping Ashwood and Charcoal Resin when initially cut down (either by player or environmental damage)
  - Creature Unleveler:
    - Fixed an issue where hopping worlds in the same game session does not reset/reapply creature spawner data properly.
  - Show Heat Meter in Ashlands
    - Heat meter now only shows when in the Ashlands biome
  - Pocket Portal compatibility fix:
    - Fixed an incompatibility with the XPortal mod, where the tags for the Pocket Portal would be reset when reloading a world
- **Section additions:**
   - Alternate Gear Recipe Materials:
     - Serpent Scale Shield: Increased Chitin upgrade cost from 1 to 2 per level
   - Cheaper Gear Recipe Amounts:
     - Leather Helmet: Bone Fragments craft/upgrade: 0/1 (from 0/5)
     - Leather Tunic: Bone Fragments craft/upgrade: 0/1 (from 0/5)
     - Leather Pants: Bone Fragments craft/upgrade: 0/1 (from 0/5)
     - Deer Leather Cape: Bone Fragments craft/upgrade: 0/1 (from 5/5)
   - Food And Mead Modifications: Reduced resource amounts for the following recipes:
     - Mead base: Ratatosk: Honey 10 > 5; Blueberries 10 > 5
     - Mead base: Troll Endurance: Honey 10 > 5
     - Mead base: Vananidir: Dandelion 10 > 7
     - Mead base: Animal Whispers: Carrot 10 > 5


v1.3.1
- All UI configs are no longer synced with server. Players can individually configure this mod's UI elements individually.
- Show Online Players Under Minimap cannot be toggled on with Minimal Status Effects installed.


v1.3.0
- **Mod now requires Jotunn**  
- Fixed an issue with Player Logout Announce not working in certain situations.
- Moved position of the Boat Speed Indicator in the Alternate UI mode to be above the wind indicator for no-map game modifier or when Minimal Status Effects in installed.
- Added symbols for the Time of Day widget according to day section in Alternate UI mode.  
- Modified symbols for Enemy Detector in Alternate UI mode according to the number of nearby enemies.
- Updated compatibility notes for: Show Owned Resources In Build Menu and Creature Unleveler By Boss.
- Updated descriptions to include specific changes for the following sections: Alternate Gear Recipe Materials, Alternate Build Piece Materials, Early Linen Cape.
- Renamed section 'Clear Mistlands' to 'Clear Mistlands After Queen'.
- **Feature addition:** Alternate Gear Recipes - Changed Dundr to use Iolite instead of Bloodstone for crafting and upgrading.
- **New Feature:** Pocket Portal
- **New Feature:** Max Portals Per Player


v1.2.0
- Fixed an issue with Progression Halt where players could get the contents of halted chests by simply destroying them.
- Fixed an issue with the Move Camera Up While Sailing section, where if a player would log out while controlling a ship, then the camera would be stuck in a high position when logging back in.
- Fixed an issue with UI widgets (Time and day; online players) not showing on worlds with no map enabled. Now they display properly with the No Map global setting on.
- **Feature change:** Show Boat Speed - Removed the letter "F" when displaying boat forward speed (kept "R" for reverse);
- **Feature change:** Show Online Players - Now also shows the total number of players logged in. Swapped the order of header and player list when displayed at the botom right corner (header is now below the player list).
- **Feature change:** Show Online Players - Added key toggle (Home key) to show/hide the player list (the total number of online players will always be displayed if the config is enabled - this toggle just hides the player list).
- **New QOL feature:** Shorter Rested Delay
- **New QOL feature:** More Usable Fuel
- **New UI feature:** Show Owned Resources In Build Menu
- **New UI feature:** Show Boss Power Expiration Message
- **New UI feature:** Player Logout Announce
- **New UI feature:** Show Heat Meter in Ashlands
- **New UI feature:** Alternate UI Layout


v1.1.2
- Modified the way Progressionn Halt reads prefab names. This change is specifically targeting a previous incompatibility with Ventrure Location Reset mod where it was changing parts of prefab names after resetting dungeons. This patch makes these two mods compatible.
- **New Feature:** Halt Ocean Behind Elder. This provides an extra option for players and sever admins if they prefer Ocean resources to be available earlier. Ocean-tier items and food are equal to Mountain-tier items and food, which is why this option is disabled by default, but still available if wanted.
- Rearranged config entries in the config file, which means that old configs will have extra unused config entries (those can be safely deleted)


v1.1.1
- Added Draugr Archers to Progression Halt (previous oversight)
- Removed Pickable Bone Piles found in Meadows from Progression Halt


v1.1.0
- **New QOL feature:** Move Camera Up While Sailing
- Added forgotten items from old mod port to Cheaper Build Piece Amounts (all banners Leather Scraps: 6 → 5)
- Added Shipwreck to Progression Halt (halted by Eikthyr)


v1.0.1
- Fixed a bug where features that were dependent on checking global keys (Progression Halt, Creature Unleveler) were dependent on having Clear Mistlands section enabled. Now these sections work as intended even if that option is off.
- Made UI sections server synced like the rest of the configs.


v1.0.0
- Initial Upload