Marsarah Tweaks v1.12.0
================================================================
This mod is a port of my previous project, MarsarahMod which is now deprecated. It features numerous code optimizations and fixes, along with ServerSync integration and several new features.
This mod changes many aspects of the game so it's advised to look through and read the description or the config file, to decide which features to enable and which to turn off.  
Each feature is grouped into sections to make this process easier. In addition, the mod scans for already installed mods and automatically disables its own relevant configs if it finds mods that are incompatible or that may cause issues together.  
If any issues or incompatibilities are found, please post them on the mod's Nexus page.

IMPORTANT UPGRADE NOTE
================================================================
The custom build pieces and UI features previously included in Marsarah Tweaks have been moved into their own standalone mods.

MarsarahBuildPieces contains the Pocket Portal, Extra Lights, Glacial Stone Portal, Mystical Light Ward, and other custom build-piece functionality.

MarsarahUI contains the UI features previously included in Marsarah Tweaks.

Both mods are optional and Marsarah Tweaks can still be used on its own.

If updating from an older version of Marsarah Tweaks that still contained the custom build pieces, make a world backup before updating and install MarsarahBuildPieces if you want to continue using those pieces.


DEVELOPMENT NOTES
================================================================

AI USAGE DISCLOSURE:
Marsarah Tweaks grew out of my original MarsarahMod project, whose code I initially wrote myself. AI tools were later used to assist with porting that code into Marsarah Tweaks and are now used as part of my development workflow for tasks such as debugging, refactoring, compatibility updates, researching game API changes, and documentation.

Development remains human-directed: I decide what features are added, how they should behave, and I write code, review and test the changes included in releases. The mod's logo was created using generative AI.


RELATED MARSARAH MODS
================================================================
MarsarahUI
  Standalone UI mod containing the UI features previously included in Marsarah Tweaks.

MarsarahBuildPieces
  Standalone build-piece mod containing the custom build pieces previously included in Marsarah Tweaks, along with new functional pieces.

Neither mod is required to use Marsarah Tweaks. When installed together, the mods automatically use relevant compatibility integrations where available.

PERMISSIONS
================================================================
Reuploading this mod, whether in part or in full, is not permitted.
Anyone is free to take inspiration or implement similar features, but must do so with their own code and assets.

REQUIREMENTS
================================================================
This mod requires BepInEx for Valheim which can be downloaded from Thunderstore:
https://valheim.thunderstore.io/package/denikson/BepInExPack_Valheim/
Note: BepInEx needs to be installed on the dedicated SERVER as well as all CLIENTS.

INSTALLATION
================================================================
1. Unpack the .zip file.
2. Copy MarsarahTweaks.dll into your Valheim/BepInEx/plugins folder.

Or use a mod manager.

NOTE: This mod needs to be installed on the SERVER and all CLIENTS
NOTE: Configs may be renamed or reshuffled upon mod updates, so always check the config file when updating this mod

CONFIGURATION
================================================================
Each feature is grouped into its own section in the config file, which is automatically created on first launch:
Valheim/BepInEx/config/Marsarah.MarsarahTweaks.cfg

Individual features can be enabled or disabled by editing this file or in-game with a config manager.

If you’re using another mod that changes similar gameplay elements, disable the overlapping section in this mod’s config to avoid conflicts. Specific compatibility issues will be mentioned in each config description if known.

This mod uses Server Sync. All clients need to have the same version as the server, otherwise they will be disconnected at login. All configs are synced between server and clients.

NOTE FOR v1.10.0:
- Crown of Roots Changes: Removed as vanilla now allows repairs at a level 1 Workbench. Purchase price returns to 3000 Coins.
- Less Ashlands Enemies: Removed following the vanilla spawn rate reductions in Valheim 1.0.
- Alternate Build Pieces Materials: Grausten Chest modification removed as vanilla now uses the same recipe.

Some configurations have been relocated and reset to their default values. Please review your settings after updating.

MOD CONFIGS
================================================================

========================= [Main Mod] ===========================

--------------------- [Lock Configuration] ---------------------
• If on, only server admins can change the configuration.

====================== [Grind Reduction] =======================
► All configs in this section are synced with server.

-------------------- [Double Bronze Crafting] ------------------

► Description:
  Outputs double the usual amount of Bronze when combining Copper and Tin at a Forge.
  Only affects the crafted output (does not alter resource costs).

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the Forge crafting menu to be reopened to take effect.

► Conflicts:
  Incompatible with TripleBronze by KaceCottam or Triple Bronze JVL by Digitalroot.
  This config is automatically disabled if the above are detected.

----------------- [Cheaper Gear Recipe Amounts] ----------------

► Description:
  Reduces the amount of resources needed to craft/upgrade vanilla gear (especially metal). Resource types remain the same.
  Some recipes shift material balance (e.g. more leather instead of bronze) to preserve game balance.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the relevant crafting menu to be reopened to take effect.

► Conflicts:
  Incompatible with other mods that modify gear recipe resources.

▼ Changes (only modified items/resources are listed):

== Weapons ==

>> Meadows <<
- Club
  • Upgrade (Wood):              0/0/0    → 2/4/6  
  • Upgrade (Bone Fragments):    5/10/15  → 2/4/6

- Stagbreaker
  • Craft (Bone Fragments):      0        → 2
  • Upgrade (Bone Fragments):    10/20/30 → 8/16/24

- Crude Bow
  • Upgrade (Leather Scraps):    4/8/12   → 3/6/9

- Wood Shield
  • Craft (Wood):                10       → 8
  • Craft (Resin):               4        → 0
  • Upgrade (Resin):             2/4/6    → 0/0/0

- Wood Arrow
  • Craft (Wood):                8        → 5

- Fire Arrow
  • Craft (Wood):                8        → 5
  • Craft (Resin):               8        → 5

- Stone Axe
  • Upgrade (Wood):              0/0/0    → 1/2/3

- Flint Knife
  • Upgrade (Wood):              0/0/0    → 1/2/3

- Flint Spear
  • Craft (Wood):                10       → 8

- Flint Axe
  • Craft (Leather Scraps):      0        → 1
  • Upgrade (Wood):              0/0/0    → 1/2/3
  • Upgrade (Leather Scraps):    2/4/6    → 1/2/3

- Flint Arrow
  • Craft (Wood):                8        → 5

>> Black Forest <<
- Paws of the Bear
  • Craft (Leather Scraps):      4        → 2

- Copper Knife
  • Upgrade (Wood):              0/0/0    → 1/2/3
  • Upgrade (Copper):            4/8/12   → 3/6/9
  • Upgrade (Greydwarf Eye):     8/16/24  → 6/12/18

- Bronze Mace
  • Upgrade (Wood):              0/0/0    → 1/2/3
  • Upgrade (Bronze):            4/8/12   → 3/6/9
  • Upgrade (Leather Scraps):    0/0/0    → 1/2/3

- Bronze Sword
  • Craft (Leather Scraps):      2        → 4
  • Upgrade (Bronze):            4/8/12   → 3/6/9

- Bronze Axe
  • Upgrade (Wood):              0/0/0    → 1/2/3
  • Upgrade (Bronze):            4/8/12   → 3/6/9

- Bronze Atgeir
  • Craft (Wood): 				 10 	  → 8
  • Upgrade (Wood): 			 0/0/0 	  → 2/4/6
  • Upgrade (Leather Scraps):    0/0/0    → 1/2/3

- Bronze Buckler
  • Upgrade (Bronze):            5/10/15  → 4/8/12

- Bronze Pickaxe
  • Craft (Bronze):              10       → 7
  • Upgrade (Bronze):            5/10/15  → 4/8/12

- Bronzehead Arrow
  • Craft (Wood):                8        → 5

>> Swamp <<
- Iron Mace
  • Craft (Iron):                20       → 10
  • Upgrade (Wood):              0/0/0    → 2/4/6
  • Upgrade (Iron):              10/20/30 → 5/10/15
  • Upgrade (Leather Scraps):    0/0/0    → 1/2/3

- Iron Sledge
  • Craft (Iron):                30       → 15
  • Craft (Ymir Flesh):          4        → 6
  • Upgrade (Iron):              15/30/45 → 7/14/21
  • Upgrade (Ymir Flesh):        2/4/6    → 0/0/0

- Battleaxe
  • Craft (Ancient Bark):        30       → 20
  • Craft (Iron):                35       → 18
  • Upgrade (Iron):              15/30/45 → 7/14/21
  • Upgrade (Leather Scraps):    0/0/0    → 1/2/3

- Iron Sword
  • Craft (Iron):                20       → 10
  • Upgrade (Wood):              1/2/3    → 2/4/6
  • Upgrade (Iron):              10/20/30 → 5/10/15

- Iron Axe
  • Craft (Iron):                20       → 10
  • Upgrade (Wood):              0/0/0    → 2/4/6
  • Upgrade (Iron):              10/20/30 → 5/10/15
  • Upgrade (Leather Scraps):    1/2/3    → 2/4/6

- Iron Atgeir
  • Craft (Iron):                30       → 15
  • Upgrade (Wood):              0/0/0    → 3/6/9
  • Upgrade (Iron):              15/30/45 → 7/14/21

- Huntsman Bow
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              10/20/30 → 5/10/15

- Iron Buckler
  • Craft (Iron):                10       → 6
  • Upgrade (Iron):              5/10/15  → 3/6/9

- Iron Pickaxe
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              10/20/30 → 5/10/15

- Ironhead Arrow
  • Craft (Wood):                8        → 5

- Shield of Roots
  • Upgrade (Fine Wood):         5/10/15  → 4/8/12

>> Mountains <<
- Silver Knife
  • Craft (Silver):              10       → 7
  • Upgrade (Silver):            5/10/15  → 4/8/12

- Frostner
  • Craft (Ancient Bark):        10       → 15
  • Craft (Silver):              30       → 20
  • Upgrade (Ancient Bark):      0/0/0    → 3/6/9
  • Upgrade (Silver):            15/30/45 → 7/14/21

- Silver Sword
  • Craft (Wood):                2        → 15
  • Craft (Silver):              40       → 20
  • Craft (Leather Scraps):      3        → 5
  • Craft (Iron):                5        → 3
  • Upgrade (Wood):              1/2/3    → 3/6/9
  • Upgrade (Silver):            20/40/60 → 7/14/21
  • Upgrade (Iron):              3/6/9    → 1/2/3

- Flesh Rippers
  • Craft (Silver):              10       → 5

- Draugr Fang
  • Craft (Silver):              20       → 10
  • Craft (Guck):                10       → 7
  • Upgrade (Silver):            10/20/30 → 5/10/15

- Crystal Battle Axe
  • Craft (Silver):              30       → 15
  • Craft (Crystal):             10       → 3
  • Upgrade (Silver):            15/30/45 → 7/14/21
  • Upgrade (Crystal):           0/0/0    → 1/2/3

- Obsidian/Frost/Poison Arrow
  • Craft (Wood):                8        → 5
  • Craft (Obsidian):            4        → 3

- Silver Arrow
  • Craft (Wood):                8        → 5

>> Ocean <<
- Abyssal Razor
  • Craft (Chitin):              20       → 10
  • Upgrade (Fine Wood):         0/0/0    → 2/4/6
  • Upgrade (Chitin):            10/20/30 → 5/10/15
  • Upgrade (Leather Scraps):    0/0/0    → 1/2/3

- Abyssal Harpoon
  • Craft (Chitin):              30       → 15

- Serpent Scale Shield
  • Craft (Fine Wood):           10       → 20
  • Craft (Iron):                4        → 3
  • Upgrade (Iron):              2/4/6    → 1/2/3

>> Plains <<
- Porcupine
  • Craft (Fine Wood):           5        → 4
  • Craft (Iron):                20       → 10
  • Craft (Linen Thread):        10       → 5
  • Upgrade (Fine Wood):         0/0/0    → 2/4/6
  • Upgrade (Linen Thread):      0/0/0    → 5/10/15

- Black Metal Knife
  • Upgrade (Fine Wood):         0/0/0    → 1/2/3

- Black Metal Sword
  • Craft (Fine Wood):           2        → 3
  • Craft (Black Metal):         20       → 10
  • Upgrade (Fine Wood):         0/0/0    → 2/4/6
  • Upgrade (Black Metal):       10/20/30 → 5/10/15

- Black Metal Atgeir
  • Craft (Black Metal):         30       → 15
  • Upgrade (Fine Wood):         0/0/0    → 3/6/9
  • Upgrade (Black Metal):       15/30/45 → 7/14/21

- Black Metal Axe
  • Craft (Black Metal):         20       → 10
  • Upgrade (Fine Wood):         0/0/0    → 2/4/6
  • Upgrade (Black Metal):       10/20/30 → 5/10/15

- Black Metal Battleaxe
  • Craft (Black Metal):         30       → 15
  • Upgrade (Fine Wood):         0/0/0    → 2/4/6
  • Upgrade (Black Metal):       15/30/45 → 7/14/21

- Black Metal Shield
  • Upgrade (Chain):             2/4/6    → 0/0/0

- Black Metal Tower Shield
  • Craft (Chain):               7        → 6
  • Upgrade (Chain):             2/4/6    → 0/0/0

- Needle Arrow
  • Craft (Needle):              4        → 3

>> Mistlands <<
- Jotun Bane
  • Craft (Iron):                15       → 10
  • Upgrade (Yggdrasil Wood):    0/0/0    → 1/2/3
  • Upgrade (Iron):              10/20/30 → 5/10/15
  • Upgrade (Refined Eitr):      1/2/3    → 2/4/6

- Carapace Spear
  • Upgrade (Yggdrasil Wood):    5/10/15  → 2/4/6

- Mistwalker
  • Craft (Fine Wood):           3        → 5
  • Craft (Iron):                15       → 10
  • Upgrade (Fine Wood):         0/0/0    → 1/2/3
  • Upgrade (Iron):              10/20/30 → 5/10/15
  • Upgrade (Refined Eitr):      5/10/15  → 2/4/6

- Himminafl
  • Craft (Refined Eitr):        15       → 10
  • Upgrade (Yggdrasil Wood):    0/0/0    → 2/4/6
  • Upgrade (Refined Eitr):      15/30/45 → 5/10/15

- Skol and Hati
  • Craft (Fine Wood):           4        → 5
  • Upgrade (Fine Wood):         0/0/0    → 1/2/3

- Demolisher
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              15/30/45 → 5/10/15

- Krom
  • Craft (Iron):                30       → 15
  • Craft (Bronze):              20       → 10
  • Upgrade (Iron):              15/30/45 → 5/10/15
  • Upgrade (Bronze):            10/20/30 → 5/10/15

- Skull Splittur
  • Craft (Iron):                30       → 15
  • Craft (Yggdrasil Wood):      15       → 10
  • Upgrade (Iron):              15/30/45 → 5/10/15
  • Upgrade (Yggdrasil Wood):    5/10/15 → 2/4/6

- Carapace Shield
  • Upgrade (Refined Eitr):      3/6/9    → 2/4/6

- Carapace Buckler
  • Craft (Carapace):            16       → 15
  • Upgrade (Carapace):          8/16/24  → 7/14/21
  • Upgrade (Refined Eitr):      3/6/9    → 2/4/6

- Spinesnap
  • Craft (Bone Fragments):      40       → 30
  • Upgrade (Bone Fragments):    20/40/60 → 15/30/45
  • Upgrade (Refined Eitr):      0/0/0    → 2/4/6

- Carapace Arrow
  • Craft (Carapace):            4        → 2
  • Craft (Wood):                8        → 5

- Blackmetal Bolt
  • Craft (Black Metal):         2        → 1
  • Craft (Wood ):               8        → 5

- Bone Bolt
  • Craft (Bone Fragments):      8        → 5

- Carapace Bolt
  • Craft (Wood):                8        → 5

- Iron Bolt
  • Craft (Wood):                8        → 5

- Dead Raiser
  • Craft (Refined Eitr):        16       → 15
  • Upgrade (Refined Eitr):      8/16/24  → 5/10/15

- Staff of Embers
  • Craft (Yggdrasil Wood):      20       → 15
  • Craft (Refined Eitr):        16       → 15
  • Upgrade (Refined Eitr):      8/16/24  → 5/10/15

- Staff of Frost
  • Craft (Yggdrasil Wood):      20       → 15
  • Craft (Refined Eitr):        16       → 15
  • Upgrade (Refined Eitr):      8/16/24  → 5/10/15

- Staff of Protection
  • Craft (Yggdrasil Wood):      20       → 15
  • Craft (Refined Eitr):        16       → 15
  • Upgrade (Refined Eitr):      8/16/24  → 5/10/15

>> Ashlands <<
- Flametal Mace
  • Craft (Flametal):            15       → 10
  • Upgrade (Flametal):          8/16/24  → 5/10/15

- Flametal Mace (with gemstone)
  • Upgrade (Flametal):          8/16/24  → 5/10/15

- Splintir
  • Craft (Flametal):            6        → 10
  • Upgrade (Flametal):          6/12/18  → 5/10/15
  • Upgrade (Bonemaw Tooth):     3/6/9    → 2/4/6

- Splintir (with gemstone)
  • Upgrade (Flametal):          6/12/18  → 5/10/15

- Nidhogg
  • Craft (Flametal):            12       → 10
  • Upgrade (Charred Bone):      0/0/0    → 1/2/3
  • Upgrade (Flametal):          10/20/30 → 5/10/15

- Nidhogg (with gemstone)
  • Upgrade (Flametal):          6/12/18  → 5/10/15

- Slayer
  • Craft (Flametal):            30       → 15
  • Upgrade (Flametal):          15/30/45 → 7/14/21
  • Upgrade (Asksvin Hide):      5/10/15  → 4/8/12

- Slayer (with gemstone)
  • Upgrade (Flametal):          15/30/45 → 5/14/21

- Berserkir Axes
  • Craft (Flametal):            24       → 15
  • Upgrade (Charred Bone):      0/0/0    → 2/4/6
  • Upgrade (Flametal):          15/30/45 → 7/14/21

- Ash Fang
  • Craft (Charred Bone):        16       → 15
  • Craft (Flametal):            4        → 5
  • Craft (Bonemaw Tooth):       5        → 4
  • Upgrade (Flametal):          5/10/15  → 4/8/12
  • Upgrade (Bonemaw Tooth):     5/10/15  → 4/8/12

- Ripper (with gemstone)
  • Upgrade (Flametal):          8/16/24  → 5/10/15

- Charred Arrow
  • Craft (Ashwood):             8        → 5

- Charred Bolt
  • Craft (Ashwood):             8        → 5

- Staff of the Wild
  • Upgrade (Celestial Feather): 3/6/9    → 2/4/6

- Dundr
  • Upgrade (Celestial Feather): 3/6/9    → 2/4/6

- Trollstav
  • Upgrade (Flametal):          3/6/9    → 2/4/6

== Armor ==

- Rag Tunic
  • Craft (Leather Scraps):      5        → 6
  • Upgrade (Leather Scraps):    5/10/15  → 4/8/12

- Rag Pants
  • Craft (Leather Scraps):      5        → 6
  • Upgrade (Leather Scraps):    5/10/15  → 4/8/12

- Leather Helmet
  • Craft (Deer Hide):           6        → 7
  • Upgrade (Deer Hide):         6/12/18  → 5/10/15
  • Upgrade (Bone Fragments):    5/10/15  → 1/2/4

- Leather Tunic
  • Craft (Deer Hide):           6        → 7
  • Upgrade (Deer Hide):         6/12/18  → 5/10/15
  • Upgrade (Bone Fragments):    5/10/15  → 1/2/4

- Leather Pants
  • Craft (Deer Hide):           6        → 7
  • Upgrade (Deer Hide):         6/12/18  → 5/10/15
  • Upgrade (Bone Fragments):    5/10/15  → 1/2/4

- Deer Leather Cape
  • Craft (Deer Hide):           4        → 5
  • Craft (Bone Fragments):      5        → 0
  • Upgrade (Deer Hide):         4/8/12   → 3/6/9
  • Upgrade (Bone Fragments):    5/10/15  → 1/2/4

- Troll Leather Helmet
  • Craft (Bone Fragments):      3        → 0
  • Upgrade (Bone Fragments):    1/2/3    → 0/0/0

- Troll Leather Tunic
  • Craft (Troll Hide):          5        → 6

- Troll Leather Pants
  • Craft (Troll Hide):          5        → 6

- Troll Hide Cape
  • Craft (Troll Hide):          10       → 4
  • Craft (Bone Fragments):      10       → 5
  • Upgrade (Troll Hide):        5/10/15  → 3/6/9
  • Upgrade (Bone Fragments):    5/10/15  → 3/6/9

- Root Mask
  • Craft (Root):                10       → 5
  • Upgrade (Ancient Bark):      5/10/15  → 4/8/12

- Root Hrnesk
  • Craft (Root):                10       → 5
  • Upgrade (Ancient Bark):      5/10/15  → 4/8/12

- Root Leggings
  • Craft (Root):                10       → 5
  • Upgrade (Ancient Bark):      5/10/15  → 4/8/12

- Iron Helmet
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              5/10/15  → 4/8/12

- Iron Scale Mail
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              5/10/15  → 4/8/12

- Iron Greaves
  • Craft (Iron):                20       → 10
  • Upgrade (Iron):              5/10/15  → 4/8/12

- Fenris Hood
  • Craft (Fenris Hair):         20       → 10
  • Craft (Wolf Pelt):           2        → 3
  • Upgrade (Fenris Hair):       5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         4/8/12   → 1/2/3

- Fenris Coat
  • Craft (Fenris Hair):         20       → 10
  • Craft (Wolf Pelt):           5        → 4
  • Craft (Leather Scraps):      10       → 7
  • Upgrade (Fenris Hair):       5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         3/6/9    → 2/4/6
  • Upgrade (Leather Scraps):    4/8/12   → 3/6/9

- Fenris Leggings
  • Craft (Fenris Hair):         20       → 10
  • Craft (Wolf Pelt):           5        → 4
  • Craft (Leather Scraps):      10       → 7
  • Upgrade (Fenris Hair):       5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         3/6/9    → 2/4/6
  • Upgrade (Leather Scraps):    4/8/12   → 3/6/9

- Drake Helmet
  • Craft (Silver):              20       → 10
  • Craft (Drake Trophy):        2        → 1
  • Upgrade (Silver):            5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         0/0/0    → 1/2/3

- Wolf Armor Chest
  • Craft (Silver):              20       → 10
  • Upgrade (Silver):            5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         2/4/6    → 1/2/3

- Wolf Armor Legs
  • Craft (Silver):              20       → 10
  • Upgrade (Silver):            5/10/15  → 4/8/12
  • Upgrade (Wolf Pelt):         2/4/6    → 1/2/3
  • Upgrade (Wolf Fang):         1/2/3    → 0/0/0

- Wolf Fur Cape
  • Craft (Wolf Pelt):           6        → 5
  • Craft (Silver):              4        → 2
  • Upgrade (Wolf Pelt):         4/8/12   → 1/2/3
  • Upgrade (Silver):            2/4/6    → 1/2/3

- Vilebone Cage
  • Craft (Bear Hide):           4        > 5

- Vilebone Drapes
  • Upgrade (Bear Hide):         5/10/15  > 2/4/6

- Lox Fur Jacket
  • Upgrade (Lox Pelt):          6/12/18  → 4/8/12

- Padded Helmet
  • Craft (Iron):                10       → 5
  • Upgrade (Iron):              5/10/15  → 3/6/9

- Padded Cuirass
  • Craft (Iron):                10       → 5

- Padded Greaves
  • Craft (Iron):                10       → 5

- Linen Cape
  • Craft (Linen Thread):        20       → 10
  • Upgrade (Linen Thread):      4/8/12   → 2/4/6

- Lox Cape
  • Craft (Lox Pelt):            6        → 5

- Eitr-Weave Hood
  • Craft (Linen Thread):        16       → 15
  • Craft (Iron):                2        → 0
  • Upgrade (Linen Thread):      8/16/24  → 5/10/15

- Eitr-Weave Robe
  • Craft (Refined Eitr):        20       → 15

- Eitr-Weave Trousers
  • Craft (Refined Eitr):        20       → 15

- Carapace Helmet
  • Craft (Carapace):            16       → 15
  • Upgrade (Carapace):          8/16/24  → 5/10/15

- Feather Cape
  • Craft (Scale Hide):          5        → 7
  • Craft (Refined Eitr):        20       → 10
  • Upgrade (Scale Hide):        5/10/15  → 3/6/9

- Hood of Embla
  • Craft (Linen Thread):        16       → 15
  • Upgrade (Linen Thread):      8/16/24  → 5/10/15

- Robes of Embla
  • Craft (Refined Eitr):        20       → 15
  • Craft (Flametal):            5        → 0
  • Upgrade (Flametal):          2/4/6    → 0/0/0

- Trousers of Embla
  • Craft (Refined Eitr):        20       → 15

- Hood of Ask
  • Upgrade (Asksvin Hide):      5/10/15  → 4/8/12

- Robes of Ask
  • Upgrade (Asksvin Hide):      5/10/15  → 4/8/12

- Trousers of Ask
  • Upgrade (Asksvin Hide):      5/10/15  → 4/8/12

- Flametal Helmet
  • Craft (Flametal):            16       → 10
  • Craft (Charred Bone):        2        → 3
  • Upgrade (Flametal):          8/16/24  → 5/10/15
  • Upgrade (Charred Bone):      0/0/0    → 1/2/3
  • Upgrade (Refined Eitr):      2/4/6    → 0/0/0

- Flametal Breastplate
  • Craft (Flametal):            20       → 10
  • Upgrade (Flametal):          10/20/30 → 5/10/15
  • Upgrade (Charred Bone):      0/0/0    → 1/2/3

- Flametal Greaves
  • Craft (Flametal):            20       → 10
  • Upgrade (Flametal):          10/20/30 → 5/10/15
  • Upgrade (Charred Bone):      0/0/0    → 1/2/3

- Ashen Cape
  • Craft (Flametal):            5        → 0

== Others ==
- Dvergr Lantern
  • Craft (Bronze):              2        → 1

- Mechanical Spring
  • Craft (Iron):                3        → 1

== Deep North ==

- Nord Sword, Axe, Mace, Spear, Dagger, Knucklechains, Bow and Crossbow:
  • Bloodgold Craft:            20 → 10
  • Bloodgold Upgrade:          10 → 5 per level

- Nord Greatsword, Greataxe, Sledge and Atgeir:
  • Bloodgold Craft:            20 → 15
  • Bloodgold Upgrade:          10 → 7 per level

- Frostfire and Thunderblood variants:
  • Sword, Axe, Mace, Spear, Dagger, Knucklechains, Bow and Crossbow:
    Bloodgold Craft:            20 → 10
    Bloodgold Upgrade:          10 → 5 per level
  • Greatsword, Greataxe, Sledge and Atgeir:
    Bloodgold Craft:            20 → 15
    Bloodgold Upgrade:          10 → 7 per level

- Nord Buckler:
  • Bloodgold Craft:            10 → 8
  • Bloodgold Upgrade:          5 → 4 per level

- Nord Round Shield:
  • Bloodgold Craft:            15 → 10
  • Bloodgold Upgrade:          8 → 5 per level

- Nord Tower Shield:
  • Bloodgold Craft:            20 → 15
  • Bloodgold Upgrade:          10 → 7 per level

- Bloodgold Arrows and Bolts:
  • Timberwood Craft:           8 → 5

- Bloodgold Ballista Bolts:
  • Timberwood Craft:           10 → 5

- Vanguard Chestpiece and Trousers:
  • Bloodgold Craft:            12 → 10
  • Bloodgold Upgrade:          6 → 5 per level

- Protector Helmet, Breastplate and Trousers:
  • Bloodgold Craft:            20 → 12
  • Bloodgold Upgrade:          15 → 6 per level

- Cape of the Caller:
  • Refined Eitr Craft:         15 → 10

- Snow Shovel:
  • Flametal Craft:             4 → 5
  • Flametal Upgrade:           10 → 5 per level

All other material requirements, armor mould costs and staff recipes remain unchanged.

-------------- [Alternate Gear Recipe Materials] ---------------

► Description:
  Changes some gear material requirements for crafting or upgrading vanilla gear to match the biome the item comes from. Thus a player will not need to be pushed back to the previous biome to get the required material to craft it (where possible). Other changes are made as it made sense.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the relevant crafting menu to be reopened to take effect.

► Conflicts:
  Incompatible with other mods that modify gear recipe resources.

▼ Changes (only modified items/resources are listed):

- Club
  • Material:         Bone Fragments → Leather Scraps

- Copper Knife
  • Material:         Greydwarf Eye  → Leather Scraps 
  • Amount Upgrade:   8/16/24        → 2/4/6 

- Silver Knife
  • Material:         Wood           → Fine Wood
  • Material:         Iron           → Obsidian

- Silver Sword
  • Material:         Wood           → Fine Wood
  • Amount Craft:     2              → 10 
  • Amount Upgrade:   1/2/3          → 2/4/6
  • Material:         Iron           → Obsidian
  • Amount Craft:     5              → 4
  • Amount Upgrade:   3/6/9          → 2/4/6

- Serpent Scale Shield
  • Material:         Iron           → Chitin
  • Amount Upgrade:   2/4/6          → 2/4/8

- Porcupine
  • Material:         Iron           → Black Metal

- Arbalest
  • Material:         Wood           → Fine Wood

- Wolf Armor Chest
  • Material:         Chain          → Wolf Fang
  • Amount Craft:     1              → 3

- Padded Helmet
  • Material:         Iron           → Black Metal

- Padded Cuirass
  • Material:         Iron           → Black Metal

- Padded Greaves
  • Material:         Iron           → Black Metal

- Linen Cape
  • Material:         Silver         → Black Metal

- Eitr-Weave Hood
  • Material:         Iron           → Scale Hide
  • Amount Craft:     2              → 3

- Robes of Embla
  • Material:         Flametal       → Sulfur

- Ashen Cape
  • Material:         Flametal       → Sulfur

- Dundr
  • Material:         Bloodstone     → Iolite

- Grappling Hook
  • Material:         Mandible       → Chain


--------------- [Cheaper Build Pieces Amounts] -----------------

► Description:
  Reduces the amount of resources needed for vanilla build pieces

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the build menu to be reopened to take effect.

► Conflicts:
  Incompatible with other mods that modify vanilla build pieces costs.
  Works with mods that add new build pieces, but will not apply changes to them.

▼ Changes (only modified build pieces are listed):

- Decorative Boulder
  • Stone:        10 → 5

- Ornamental Boulder
  • Stone:        25 → 8

- Roundpole Gate
  • Wood:         4  → 2

- Stone Fence
  • Stone:        4  → 3

- Bird's Nest
  • Acorn:        3 → 1

- Iron cooking Station 
  • Iron:         3  → 2
  • Chain:        3  → 2

- Item Stand Vertical and Horizontal
  • Fine Wood:    4  → 2

- Blast Furnace
  • Iron:         10 → 5

- Oven
  • Iron:         15 → 5

- Grinding Wheel
  • Wood:         25 → 15

- Smith's Anvil
  • Iron:         20 → 7

- Forge Cooler
  • Fine Wood:    25 → 10

- Forge Toolrack
  • Iron:         15 → 5

- Wood Window
  • Wood:         4  → 2

- Darkwood Gate
  • Iron:         4  → 3

- Darkwood Raven
  • Fine Wood:    10 → 6

- Darkwood Wolf
  • Fine Wood:    10 → 6

- Iron Gate
  • Iron:         4  → 3

- Iron Chest
  • Iron:         2  → 1

- Private Chest
  • Iron:         8  → 4

- Blackmetal Chest
  • Black Metal:  6  → 4

- Chandelier
  • Bronze:       5  → 3

- Portal 
  • Fine Wood:    20 → 10

- All Rugs
  • Their respective hide: 4 → 3

- All Banners
  • Leather Scraps: 6 → 5

- Fermenter
  • Fine Wood:    30 → 15

- Bath Tub
  • Iron:         10 → 5

- Crystal Wall
  • Crystal:      2  → 1

- Incinerator
  • Iron:         8  → 5

- Stone Wall 1x1
  • Stone:        3  → 2

- Stone Wall 2x1
  • Stone:        4  → 3

- Stone Pillar
  • Stone:        5  → 3

- Stone Arch
  • Stone:        4  → 3

- Stone Floor
  • Stone:        6  → 4

- Stone Stair
  • Stone:        8  → 3

- Black Marble Throne
  • Black Marble:  20 → 10
  • Copper:        5  → 2

- Black Marble 2x1x1
  • Black Marble: 4  → 3

- Black Marble Stair
  • Black Marble: 8  → 3

- Black Marble Plinth
  • Black Marble: 5  → 4

- Black Marble Plinth Corner
  • Black Marble: 6  → 5

- Black Marble Cornice
  • Black Marble: 5  → 4

- Black Marble Cornice Corner
  • Black Marble: 6  → 5

- Black Marble Arch
  • Black Marble: 5  → 4

- Dvergr Stake Wall
  • Yggdrasil Wood: 8 → 4
  • Iron:           8 → 2

- Sharp Stakes
  • Wood:         6  → 4
  • Core Wood:    4  → 2

- Dvergr Sharp Stakes
  • Yggdrasil Wood: 5 → 4
  • Iron:           2 → 1

- Trap 
  • Black Metal:    5  → 3
  • Bronze Nails:   10 → 5

- Turret 
  • Black Metal:       10 → 7
  • Yggdrasil Wood:    10 → 7
  • Mechanical Spring: 3  → 2

- Eitr Refinery
  • Black Marble:   20 → 10

- Vice
  • Copper:         8  → 5

- Sap Collector
  • Yggdrasil Wood: 10 → 5
  • Black Metal:    5  → 2

- Galdr Table
  • Yggdrasil Wood: 20 → 10
  • Black Metal:    10 → 5

- Rune Table
  • Black Marble:   10 → 5
  • Refined Eitr:   10 → 5

- Unfading Candles
  • Black Marble:   10 → 5
  • Refined Eitr:   10 → 5

- Hexagonal Gate
  • Copper:         8  → 4

- Dvergr Spiral Stair Left
  • Yggdrasil Wood: 5  → 3
  • Copper:         2  → 1

- Dvergr Spiral Stair Right
  • Yggdrasil Wood: 5  → 3
  • Copper:         2  → 1

- Black Marble Bench
  • Black Marble:   6  → 5
  • Copper:         3  → 2

- Round Table
  • Iron Nails:     20 → 10

- Black Marble Table
  • Black Marble:   6  → 5
  • Copper:         3  → 2

- Standing Brazier
  • Bronze:         5  → 3
  • Fenris Claw:    3  → 2

- Blue Standing Brazier
  • Bronze:         5  → 3
  • Fenris Claw:    3  → 2

- Red Jute Carpet
  • Red Jute:       4  → 3

- Blue Jute Carpet
  • Blue Jute:      4  → 3

- Hare Rug
  • Scale Hide:     4  → 2

- Sconce
  • Bronze:         2  → 1

- Standing Iron Torch
  • Iron            2  → 1

- Standing Green Torch
  • Iron            2  → 1

- Standing Blue Torch
  • Iron            2  → 1

- Dvergr Wall Lantern
  • Copper:         2  → 1

- Dvergr Pole Lantern
  • Copper:         3  → 2

- Red Jute Curtain
  • Red Jute:       4  → 3

- Blue Jute Drapes
  • Blue Jute:      4  → 3

- Blue Jute Curtain
  • Blue Jute:      4  → 3

- Stone portal 
  • Grausten:       30 → 20

- Feathery Wreath 
  • Refined Eitr:   10 → 5

- Ashwood Arched Wall 
  • Ashwood:        2  → 1

- Ashwood Decowall 2x2
  • Ashwood:        4  → 2

- Ashwood Decowall Divider
  • Ashwood:        2  → 1

- Ashwood Decowall Tree
  • Ashwood:        2  → 1

- Grausten Steep Stairs 
  • Grausten:       5  → 3

- Grausten Stairs 
  • Grausten:       8  → 3

- Grausten Floor 1x1 
  • Grausten:       2  → 1

- Grausten Medium Pillar 
  • Grausten:       3  → 2

- Grausten Tapered Pillar 
  • Grausten:       5  → 4

- Grausten Tapered Pillar Inverted 
  • Grausten:       5  → 4

- Grausten Medium Beam 
  • Grausten:       3  → 2

- Grausten Wall 1x2 
  • Grausten:       4  → 2

- Grausten Wall 2x2 
  • Grausten:       6  → 4

- Grausten Wall 4x2 
  • Grausten:       12 → 8

- Grausten Window 4x2 
  • Grausten:       10 → 8

- Grausten Roof Corner 
  • Grausten:       5  → 4

- Grausten Roof Corner 
  • Grausten:       5  → 4

- Grausten Roof Arched Corner 
  • Grausten:       5  → 4

- Grausten Roof Arched Corner 
  • Grausten:       5  → 4

- Flametal Gate 
  • Flametal:       16 → 8

- Asksvin Rug 
  • Hide:           4  → 3

- Hooded Lantern
  • Timber:         3  → 1

- Wardrobe
  • Black Metal:    6  → 4

- Long Carved Table
  • Timber:         20 → 10
  • Iron Nails:     20 → 10

- Long Heavy Table
  • Fine Wood:      20 → 10
  • Iron Nails:     20 → 10

- Square Carved Table
  • Iron Nails:     6  → 4

- Moose Throne
  • Timber:         15 → 10

- Bone Throne
  • Grausten:       20 → 10

- Stone Throne
  • Stone:          20 → 10

- Raven Throne
  • Fine Wood:      20 → 10

- Dragon Bed
  • Fine Wood:      40 → 20

- Darkwood Chair
  • Iron Nails:     5  → 4

- Sealskin Rug
  • Seal Pelt:      4  → 3

- Moose Hide Carpet
  • Moose Hide:     4  → 3

- Timber Wall
  • Timber:         4  → 2

- Lathed Timber Wall
  • Timber:         4  → 2

- Timberwood Gate
  • Timber:         24 → 20

- Timberwood Drawbridge
  • Timber:         24 → 20

- Frost Foundry
  • Iron:           15 → 10

- Galdr Table Extension (Deep North)
  • Nornathread:    10 → 5


------------- [Alternate Build Pieces Materials] ---------------

► Description:
  Modifies some material requirements for vanilla build pieces. Complementary to Cheaper Build Pieces Amounts.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the build menu to be reopened to take effect.

► Conflicts:
  Incompatible with other mods that modify vanilla build pieces costs.
  Works with mods that add new build pieces.

▼ Changes (only modified build pieces are listed):

- Tool Rack (Workbench Extension): Obsidian → Coal (This will move this extension one biome earlier)
- Darkwood Gate:                   Iron     → Black Metal
- Bath Tub:                        Iron     → Black Metal


-------------------- [Better Creature Drops] -------------------

► Description:
  Modifies the drop rates and type of items for Fenring, Bat and Dverger.
  Increases drop quantities for Writhan, Barka, Hexen and Moose.
  Increases armor mould drop chances for Krigen and Hexen and disables star scaling for their armor mould drops.
  Increases Memorial Coal drop chances from Krigen and Frostfire and Thunderblood Essence drop chances from Ancestors.
  Respects Automatic Progression Halt when enabled.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but the changes will only apply to newly spawned creatures.

► Conflicts:
  Incompatible with any mod that modifies creature drop rates and drop types.

▼ Changes:

- Fenring:
  - Added Fenris Hair: (between 1 - 2 drops)
  - Replaced Wolf Fang with Fenris Claw
- Bat:
  - Added Blood Bag (50% chance drop, in addition to Leather Scraps)
- Dverger Rogue, Mage and Ashlands Dvergr:
  - Increased Soft Tissue drop chance to 100% (from 25%)
  - Mistlands Dverger: 1–2 Soft Tissue
  - Ashlands Dvergr: 1–3 Soft Tissue
- Writhan:
  - Writhan Roots: 1 → 2 (retains creature level scaling)
- Barka:
  - Frozen Branch: 1 → 2
- Moose:
  - Moose Hide: 2 → 3–5
- Krigen (both variants):
  - Heavy Armor Moulds: 3% → 15% per mould
  - Medium Armor Moulds: 3% → 15% per mould
  - Memorial Coal drop chance: 20% → 30%
- Hexen:
  - Nornathread: 1–3 → 2–4
  - Mage Armor Moulds: 5% → 25% per mould
- Ancestors (Fallen Warriors):
  - Frostfire Essence drop chance: 50% → 75%
  - Thunderblood Essence drop chance: 50% → 75%

  Armor mould drop chances are increased to five times their respective vanilla values.
  Star scaling is disabled for all armor mould drops, regardless of creature level.
  Original armor mould drop quantities remain unchanged.


------------------ [Better Trophy Drop Rates] ------------------

► Description:
  Increases trophy drop rate for some creatures.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but the changes will only apply to newly spawned creatures.

► Conflicts:
  Incompatible with any mod that modifies creature trophy drop rates.

▼ Changes:

- Rancid Remains:   10% → 20% 
- Ghost:            10% → 20% 
- Bear:             10% → 20% 
- Surtling:         5%  → 10% 
- Draugr Elite:     10% → 20% 
- Wraith:           5%  → 20% 
- Cultist:          10% → 20% 
- Fenring:          10% → 20% 
- Stone Golem:      5%  → 20% 
- Deathsquito:      5%  → 10% 
- Fuling Berserker: 5%  → 10% 
- Vile:             10% → 20% 
- Tick:             5%  → 10% 
- Dverger:          5%  → 10% 
- Seeker Soldier:   5%  → 20% 
- Charred Warlock:  5%  → 20% 
- Moose:            10% → 20%
- Krigen:           10% → 15% (both variants)
- Hexen:            10% → 15%


-------------------- [More Rare Resources] --------------------

► Description:
  Increases the amount and appearance chance of Jade, Iolite and Bloodstone in Ashlands Charred Fortress chests.
  Reduces Bone Fragment drops and increases Soft Tissue drops from flesh piles found in Putrid Holes.

▼ Changes:

>> Charred Fortress Chests <<

  Gem quantities:
  - Jade:                   1–1 → 2–3
  - Iolite:                 1–1 → 2–3
  - Bloodstone:             1–1 → 2–3

  Loot weights:
  - Jade:                  0.50 → 0.75
  - Iolite:                0.50 → 0.75
  - Bloodstone:            0.50 → 0.75
  - Coins:                 1.00 → 0.66
  - Charred Bone:          1.00 → 0.66
  - Charred Skull:         1.00 → 0.66

  Other loot weights and quantities remain unchanged.
  Molten Core, Flametal Ore and Idol appearance probabilities remain approximately the same as vanilla.

>> Putrid Hole Flesh Piles <<

  Resource quantities per loot roll:
  - Bone Fragments:        5–15 → 2–5
  - Soft Tissue:           1–2  → 2–3

  Loot weights, number of loot rolls and all other drops remain unchanged.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Chest loot changes apply to newly spawned chests.
  Previously generated chest contents are not modified or rerolled.
  Flesh pile changes also affect existing piles that have not yet been destroyed.

► Conflicts:
  May conflict with mods that modify Charred Fortress chest loot or Putrid Hole flesh pile drops.


--------------------- [Better Wood Yields] ---------------------

► Description:
  Changes half-log wood drops to 30% regular Wood and 70% specialty wood.
  Total wood quantities remain unchanged.

▼ Changes:
  - Pine: Core Wood
  - Birch and Oak: Fine Wood
  - Ashlands trees: Ashwood
  - Deep North trees: Timberwood

  Only affects half-logs. Standing trees, full logs, stumps
  and Yggdrasil Shoots remain unchanged.
  Respects Automatic Progression Halt.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Changes affect newly spawned half-logs. Existing half-logs
  may require reloading the area.

► Conflicts:
  May conflict with mods that modify the same wood drop tables.


---------------- [Food And Mead Modifications] -----------------

► Description:
  Modifies recipe amounts, amounts crafted, and material requirements for some food and mead recipes.
  Changes the stack size of all foods to 20.
  Moves Oat Milk crafting from the Mead Kettil to the level 6 Cauldron.

► Mid-Game Toggling:
  Toggling requires a CLIENT relog for food stack changes to fully take effect.

► Conflicts:
  Incompatible with other mods that modify vanilla foods and meads.
  Does not modify new recipes addded by other mods.

▼ Changes (only modified foods are listed):

>> Food <<

- Queen's Jam 
  • Resource amounts:
    - Raspberries:         8  → 5
    - Blueberries:         6  → 5

- Turnip Stew 
  • Amount crafted:        1  → 2

- Pulled Bear
  • Resource amounts:
    - Cooked Bear Meat:    1 → 2
    - Blueberries:         1 → 2
  • Amount crafted:        1 → 2
  • Health:                37 → 45

- Black Soup
  • Resource amounts:
    - Bloodbag:            1  → 2
    - Honey:               1  → 2
    - Turnip:              1  → 2
  • Amount crafted:        1  → 2

- Carrot Soup 
  • Amount crafted:        1  → 2

- Deer Stew 
  • Resource amounts:
    - Bueberries:          1  → 2
    - Carrot:              1  → 2
    - Cooked Deer Meat:    1  → 2
  • Amount crafted:        1  → 2

- Muckshake
  • Amount crafted:        1  → 2

- Mince Meat Sauce 
  • Resource amounts:
    - Boar Meat:           1  → 2
    - Neck Tail:           1  → 2
    - Carrot:              1  → 2
  • Amount crafted:        1  → 2

- Eyescream
  • Amount crafted:        1  → 2

- Onion soup
  • Amount crafted:        1  → 2

- Wolf Skewer
  • Resource amounts:
    - Wolf Meat:           1  → 2
    - Onion:               1  → 2
  • Amount crafted:        1  → 2

- Serpent Stew
  • Resource amounts:
    - Mushroom:            1  → 2
    - Cooked Serpent Meat: 1  → 2
  • Amount crafted:        1  → 2

- Blood Pudding
  • Amount crafted:        1  → 2

- Fish Wraps
  • Amount crafted:        1  → 2

- Unbaked Lox Pie
  • Amount crafted:        1  → 2

- Bread Dough
  • Resource amounts:
    - Barley flour:        10 → 6

- Uncooked Fish & Bread
  • Amount crafted:        1  → 2

- Uncooked Honey Glazed Chicken
  • Resource amounts:
    - Chicken Meat:        1  → 2
  • Amount crafted:        1  → 2

- Uncooked Stuffed Mushroom
  • Resource amounts:
    - Blood Clot:          1  → 2
  • Amount crafted:        1  → 2

- Uncooked Meat Platter
  • Resource amounts:
    - Seeker Meat:         1  → 2
    - Lox Meat:            1  → 2
    - Hare Meat:           1  → 2
  • Amount crafted:        1  → 2

- Uncooked Misthare Supreme
  • Resource amounts:
    - Hare Meat:           1  → 2
  • Amount crafted:        1  → 2

- Mushroom Omelette
  • Resource amounts:
    - Egg:                 3  → 2
  • Amount crafted:        1  → 2

- Yggdrasil Porridge
  • Resource amounts:
    - Sap:                 4  → 2
    - Barley:              3  → 2
  • Amount crafted:        1  → 2

- Salad
  • Resource amounts:
    - Jotun Puffs:         3  → 4
    - Onion:               3  → 4
    - Cloudberries:        3  → 4
  • Amount crafted:        3  → 4

- Fiery Svinstew
  • Resource amounts:
    - Asksvin Tail:        1  → 2
    - Smoke Puff:          1  → 2
  • Amount crafted:        1  → 2

- Marinated Greens
  • Resource amounts:
    - Sap:                 3  → 2
  • Amount crafted:        1  → 2

- Mashed Meat
  • Resource amounts:
    - Asksvin Tail:        1  → 2
    - Volture Meat:        1  → 2
    - Fiddlehead:          1  → 2
  • Amount crafted:        1  → 2

- Scorching Medley
  • Resource amounts:
    - Jotun Puffs:         3  → 4
    - Onion:               3  → 4
    - Fiddlehead:          3  → 4
  • Amount crafted:        3  → 4

- Sizzling Berry Broth
  • Resource amounts:
    - Sap:                 3  → 2
  • Amount crafted:        1  → 2

- Sparkling Shroomshake
  • Resource amounts:
    - Sap:                 4  → 2
  • Amount crafted:        1  → 2

- Spicy Marmalade
  • Resource amounts:
    - Vineberry Cluster:   3  → 2
    - Honey:               1  → 2
    - Fiddlehead:          1  → 2
  • Amount crafted:        1  → 2

- Uncooked Roasted Crust Pie
  • Resource amounts:
    - Volture Egg:         1  → 2
  • Amount crafted:        1  → 2

- Uncooked Piquant Pie
  • Amount crafted:        1  → 2

- Unbaked Poteitr
  • Resource amounts:
    - Seal Blubber:        1  → 2
    - Poteitr:             1  → 2
  • Amount crafted:        1  → 2

- Oven Pancake Batter
  • Resource amounts:
    - Moose Meat:          1  → 2
  • Amount crafted:        1  → 2

- Meat in Bread
  • Resource amounts:
    - Moose Meat:          1  → 2
    - Oat Flour:           1  → 2

- Seal Meat Soup
  • Resource amounts:
    - Seal Blubber:        2  → 3
  • Amount crafted:        1  → 2

- Smoked Moose Meat
  • Resource amounts:
    - Moose Meat:          1  → 2
  • Amount crafted:        1  → 2

- Lingonberry Juice
  • Amount crafted:        1  → 2

- Pancakes
  • Resource amounts:
    - Oat Milk:            1  → 2
  • Amount crafted:        3  → 4

- Meatballs and Poteitr
  • Resource amounts:
    - Moose Meat:          1  → 2
  • Amount crafted:        1  → 2

- Smoked Fish
  • Resource amounts:
    - Raw Fish:            1  → 2
    - Kale:                1  → 2
    - Poteitr:             1  → 2
  • Amount crafted:        1  → 2

- Fish Soup
  • Resource amounts:
    - Raw Fish:            3  → 2
  • Amount crafted:        1  → 2

- Oatmeal
  • Resource amounts:
    - Oat Milk:            1  → 2
  • Amount crafted:        1  → 2

- Oat Milk
  • Amount crafted:        1  → 2
  • Crafting Station:      Mead Kettil → Cauldron
  • Required Cauldron Level: 6

>> Mead <<

- Mead Base: Lingering Eitr
  • Sap:                   10 → 5
  • Vineberry Cluster:     10 → 5
  • Magecap:               10 → 5

- Mead Base: Lingering Health
  • Sap:                   10 → 5
  • Vineberry Cluster:     10 → 5
  • Smoke Puff:            10 → 5

- Mead Base: Lingering Stamina
  • Sap:                   10 → 5
  • Cloudberries:          10 → 5
  • Jotun Puff:            10 → 5

- Mead Base: Minor Eitr
  • Honey:                 10 → 5
  • Sap:                   5  → 3
  • Magecap:               5  → 3

- Mead Base: Major Healing
  • Honey:                 10 → 5
  • Blod Clot:             4  → 2
  • Royal Jelly → Jotun Puffs : 5 → 3

- Mead Base: Medium Healing
  • Honey:                 10 → 5
  • Blodbag:               4  → 3
  • Raspberries:           10 → 5

- Mead Base: Minor Healing
  • Honey:                 10 → 5
  • Raspberries:           10 → 5

- Barley Wine Base: Fire Resistance
  • Barley:                10 → 5
  • Cloudberries:          10 → 5 

- Mead Base: Frost Resistance
  • Honey:                 10 → 5
  • Thistle:               5  → 3

- Mead Base: Poison Resistance
  • Honey:                 10 → 5
  • Thistle:               5  → 3
  • Coal:                  10 → 5

- Mead Base: Medium Stamina
  • Honey:                 10 → 5
  • Cloudberries:          10 → 5

- Mead Base: Minor Stamina
  • Honey:                 10 → 5
  • Raspberries:           10 → 5

- Mead Base: Tasty
  • Honey:                 10 → 5
  • Raspberries:           10 → 5

- Berserkir Mead Base
  • Mushroom:              10 → 5
  • Yellow Mushroom:       10 → 5

- Mead Base: Anti-Sting Concoction
  • Grouper:               3 → 2


>> Food stacks <<
The following foods have the stack size increased to 20

- Queens Jam
- Carrot Soup
- Deer Stew
- Turnip Stew
- Pulled Bear
- Black Soup
- Eyescream
- Muckshake
- Mince Meat Sauce
- Onion Soup
- Serpent Stew
- Blood Pudding
- Fish Wraps
- Fish And Bread
- Lox Pie
- Mushroom Omelette
- Yggdrasil Porridge
- Salad
- Seeker Aspic
- Honey Glazed Chicken
- Magically Stuffed Mushroom
- Meat Platter
- Misthare Supreme
- Fiery Svinstew
- Marinated Greens
- Mashed Meat
- Scorching Medley
- Sizzling Berry Broth
- Spicy Marmalade
- Sparkling Shroomshake
- Roasted CrustPie
- Piquant Pie
- Uncooked Fish And Bread
- Uncooked Lox Pie
- Uncooked Honey Glazed Chicken
- Uncooked Magically Stuffed Mushroom
- Uncooked Meat Platter
- Uncooked Misthare Supreme
- Uncooked Roasted Crust Pie
- Uncooked Piquant Pie  
- Unbaked Poteitr
- Baked Poteitr
- Raw Kale Chips
- Kale Chips
- Oven Pancake Batter
- Oven Pancake
- Meat in Bread
- Seal Meat Soup
- Smoked Moose Meat
- Lingonberry Juice
- Pancakes
- Meatballs and Poteitr
- Smoked Fish
- Fish Soup
- Oatmeal
- Oat Milk


========================= [Balance] ============================
► All configs in this section are synced with server.

--------------------- [Early Linen Cape] -----------------------

► Description:
  Renames Linen Cape to Fine Cape.
  Moves it to the Swamp biome.
  Adds Poison resistance.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the crafting menu to be reopened to take effect.
  If wearing the item when toggling, a CLIENT relog is needed to refresh the poison resist modifier.

► Conflicts:
  Incompatible with other mods that modify back pieces.

▼ Changes:
- Material:       Linen thread → Deer Hide
- Craft Amount:   20     → 5
- Upgrade Amount: 4/8/12 → 2/4/6
- Material:       Silver → Iron


------------------ [Gear Speed Modifications] ------------------

► Description:
  Removes speed penalty for heavy and mage armors.
  Adds speed bonus to light armor.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog as speed changes won't take effect immediately.

► Conflicts:
  Incompatible with other mods that modify vanilla gear speed modifiers.

▼ Changes:
- All metal chest and leg pieces speed penalty:               -5%  → 0%
- All mage chest and leg pieces speed penalty:                -2%  → 0%
- Troll, Bear, Vilebone, Lox Fur & Ask chest/legs speed bonus: 0%  → 2%
- Root armor chest and leg pieces speed bonus:                 0%  → 1%
- Vanguard chest and leg pieces speed bonus:                   0%  → 3%
- Battleaxes and Sledgehammers speed penalty:                 -15% → -10%
- Nord Greataxe and Sledge:                                   -20% → -10%
- Serpent Scale Shield speed modifier:                        -10% → -5%
  

---------------------- [Extra Armor Stats] ---------------------

► Description:
  Heavy armor provides extra HP. 
  Light armor provides extra Stamina.
  Mage armor provides extra Eitr (Not Eitr regen).

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that add hp/stamina/eitr to armor.
  Compatible with custom armor mods, since this only modifies vanilla gear.

▼ Changes:
- HP values:       total (head, chest, legs):
  • Bronze set:    10    (2,    4,     4)
  • Iron set:      20    (4,    8,     8)
  • Silver set:    30    (8,    12,    10)
  • Padded set:    40    (10,   16,    14)
  • Carapace set:  50    (12,   20,    18)
  • Flametal set:  60    (14,   24,    22)
  • Ask set:       25    (5,    10,    10)
  • Protector set: 75    (20,   30,    25)
  • Vanguard set:  25    (5,    10,    10)
- Stamina values:  total (head, chest, legs):
  • Troll set:     5     (1,    2,     2)
  • Bear set:      5     (1,    2,     2)
  • Root set:      10    (3,    4,     3)
  • Fenris set:    15    (4,    6,     5)
  • Vilebone set:  20    (5,    8,     7)
  • Lox Fur set:   20    (5,    8,     7)
  • Ask set:       30    (8,    12,    10)
  • Protector set: 25    (5,    10,    10)
  • Vanguard set:  50    (12,   20,    18)
- Eitr values:     total (head, chest, legs):
  • Eitr-Weave:    50    (10,   20,    20)
  • Embla set:     75    (15,   30,    30)
  • Caller set:    100   (20,   40,    40)


-------------------- [Gear Upgrade Unlock] ---------------------

► Description:
  Gear from Meadows, Black Forest, Mistlands, Ashlands and Deep North can be upgraded to lvl 4 within their respective biomes.
  This is accomplished by reducing the required crafting station levels.
  Gemmed Ashlands weapons and Dyrnwyn can now reach quality level 4 at a level 5 Black Forge (within Ashlands progression).

  The Vilebone Set recipe is moved to the Workbench as a crafting station (from Forge).
  Gemmed Ashlands weapons, including Dyrnwyn can now reach level 4 at a level 5 Black Forge (within Ashlands progression).

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the relevant crafting menu to be reopened to take effect.

► Conflicts:
  Incompatible with other mods that modify the required station level for the named sets.


------------------ [Improved Frostfire Damage] -----------------

► Description:
  Rebalances all 12 Deep North Frostfire weapons to provide more Fire damage while retaining most of their Frost damage.

▼ Changes:
  - Base Frost damage:       88 → 80
  - Base Fire damage:        12 → 40
  - Frostfire Dagger Fire:   10 → 40

  Elemental upgrade scaling remains +3 Frost and +3 Fire per level.
  Physical damage and other weapon stats remain unchanged.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Equipped weapons require a CLIENT relog.

► Conflicts:
  May conflict with mods that modify Frostfire weapon damage.


--------------------- [Improved Dyrnwyn] -----------------------

► Description:
  Improves Dyrnwyn's Fire damage and adds Fire damage scaling when upgrading the weapon.

▼ Changes:
  - Base Fire damage:        10 → 20
  - Fire damage per level:    0 → 5

  Quality 1: 145 Slash + 20 Fire
  Quality 2: 151 Slash + 25 Fire
  Quality 3: 157 Slash + 30 Fire
  Quality 4: 163 Slash + 35 Fire

  Slash damage and its +6 per-level scaling remain unchanged.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Equipped weapons require a CLIENT relog.

► Conflicts:
  May conflict with mods that modify Dyrnwyn's damage.


------------------ [Forsaken Powers Cooldowns] -----------------

► Description:
  Modifies Forsaken Powers cooldown and duration timers individually.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify Forsaken Powers.

▼ Changes:
- Eikthyr power: 
  • Cooldown: 15 mins
  • Duration: 10 mins

- Elder power: 
  • Cooldown: 15 mins
  • Duration: 10 mins

- Bonemass power: 
  • Cooldown: 15 mins
  • Duration: 7.5 mins

- Moder power: 
  • Cooldown: 15 mins
  • Duration: 10 mins

- Yagluth power: 
  • Cooldown: 15 mins
  • Duration: 7.5 mins

- Queen power: 
  • Cooldown: 15 mins
  • Duration: 7.5 mins

- Fader power: 
  • Cooldown: 15 mins
  • Duration: 7.5 mins


------------------- [Faster Character Speed] -------------------

► Description:
  Increases player character movement speeds. Terrain is not taken in consideration when modifying movement speed.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify player speed.

▼ Changes:
- Crouch Speed: 2   → 2.2
- Swim Speed:   2   → 2.2
- Walk Speed:   1.6 → 2.5
- Run Speed:    Unchanged


-------------- [Shorter Wet And Potion Cooldowns] --------------

► Description:
  Modifies the cooldown timers for potions.
  Reduces the wet effect cooldown timer.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify Status Effects related to potions and being wet.

▼ Changes:
- Wet Status Effect:     120s → 60s
- Minor Eitr Potion:     120s → 60s
- Major Health Potion:   120s → 75s
- Medium Health Potion:  120s → 60s
- Minor Health Potion:   120s → 45s
- Medium Stamina Potion: 120s → 60s
- Minor Stamina Potion:  120s → 45s


-------------------- [Less Stamina Usage]-----------------------

► Description:
  Reduces stamina use of all actions (combat, running, building) by 15%

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify all player stamina usage generally.
  Compatible with mods that modify stamina values independently for weapons for example.


------------------- [Better Death Raiser] ----------------------

► Description:
  The primary attack will only spawn melee skeletons.
  Adds a secondary attack that spawns archer skeletons.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify how the Death Raiser functions or what it summons.
  Compatible with other mods that modify skeleton spawn stats or gear.


------------------ [Better Summoned Skeletons] -----------------

► Description:
  Increases summoned skeleton speed.
  Adds better looking gear according to Death Raiser level (Skeleton stats are not affected)

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog for Summoned Skeleton speed changes to take effect.
  Toggling mid-game works immediately for the Summoned Skeleton gear when summoning new Skeletons.

► Conflicts:
  Incompatible with other mods that modify Summoned Skeleton speed stats and gear. 

▼ Changes:
- Summoned Skeleton Speed:
  • Speed:     1 → 4
  • Run speed: 4 → 8

- Summoned Skeleton Gear:
  • Lvl 1 Death Raiser:
    - Melee gear: 
      - Weapons: Bronze Sword, Bronze Mace
      - Shields: Wood Shield,  Bronze Buckler
      - Chest:   Bronze Chest
      - Legs:    Bronze Legs
      - Cape:    Deer Hide Cape
    - Archer gear: 
      - Weapons: Finewood Bow
      - Chest:   Troll Leather Chest
      - Legs:    Troll Leather Legs
      - Cape:    Troll Leather Cape
  • Lvl 2 Death Raiser:
    - Melee gear: 
      - Weapons: Iron Sword,   Iron Mace
      - Shields: Iron Buckler, Banded Shield
      - Chest:   Iron Chest
      - Legs:    Iron Legs
      - Cape:    Linen Cape
    - Archer gear: 
      - Weapons: Huntsman Bow
      - Chest:   Root Chest
      - Legs:    Root Legs
      - Cape:    Deer Hide Cape
  • Lvl 3 Death Raiser:
    - Melee gear: 
      - Weapons: Silver Sword, Frostner
      - Shields: Silver Shield, Serpent Scale Shield
      - Chest:   Wolf Armor Chest
      - Legs:    Wolf Armor Legs
      - Cape:    Wolf Cape
    - Archer gear: 
      - Weapons: Draugr Fang
      - Chest:   Fenring Chest
      - Legs:    Fenring Legs
      - Cape:    Linen Cape
  • Lvl 4 Death Raiser:
    - Melee gear: 
      - Weapons: Blackmetal Sword, Porcupine
      - Shields: Blackmetal Shield, Carapace Shield
      - Chest:   Carapace Chest
      - Legs:    Carapace Legs
      - Cape:    Lox Cape
    - Archer gear: 
      - Weapons: Draugr Fang, Spinesnap
      - Chest:   Padded Cuirass
      - Legs:    Padded Greaves
      - Cape:    Feather Cape


---------------- [Better Frost Staff Accuracy] -----------------

► Description:
  Improves Staff of Frost Accuracy.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify the Staff of Frost.


---------------- [Reduced Crossbows Reload Time] ---------------

► Description:
  Crossbows Reload Time Reduced by 1s (3.5s → 2.5s).
  Deep North Crossbows are reduced by 0.5 (3s → 2.5s).

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog.

► Conflicts:
  Incompatible with other mods that modify Crossbows reload time.


-------------------- [Keep Crossbows Loaded] -------------------

► Description:
  Fully loaded crossbows, Dundr and the Grappling Hook remain loaded when sheathed or switched to another weapon.
  Each weapon remembers its own loaded state.
  Partial reloads are not preserved when switching weapons.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  May conflict with mods that modify weapon loading behavior.


---------------- [Crossbow Reload While Moving] ----------------

► Description:
  Crossbows, Dundr and the Grappling Hook can continue reloading while sprinting or jumping instead of resetting.
  Reloading proceeds at 50% of normal speed while sprinting or airborne and returns to normal speed afterward.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  May conflict with mods that modify reload interruptions or weapon loading behavior.


------------------- [Standardized Food Durations] ---------------

► Description:
  Increases the duration of foods based on preparation type and biome progression.
  Only increases durations where necessary. Foods already meeting or exceeding the target duration remain unchanged.
  Does not modify Health, Stamina, Eitr or Health Regeneration stats.
  Feasts are not modified.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires a CLIENT relog for food already in inventory.

► Conflicts:
  Incompatible with other mods that modify the duration of the same foods.

▼ Changes (only foods with modified durations are listed):

>> Raw Edible Ingredients: 15 Minutes <<

- Raspberries
- Blueberries
- Yellow Mushrooms

>> Simply Cooked Ashlands and Deep North Meats: 25 Minutes <<

- Cooked Asksvin Meat
- Cooked Volture Meat
- Cooked Moose Meat
- Cooked Seal Blubber

>> Prepared Meals: 30 Minutes <<

Black Forest:
- Queen's Jam
- Deer Stew
- Mince Meat Sauce
- Carrot Soup

Swamp:
- Black Soup
- Muckshake
- Sausages
- Turnip Stew

Mountains:
- Onion Soup
- Wolf Meat Skewer
- Eyescream

Plains:
- Fish Wraps
- Bread

Mistlands:
- Misthare Supreme
- Mushroom Omelette
- Salad
- Yggdrasil Porridge
- Magically Stuffed Mushroom

Ashlands:
- Fiery Svinstew
- Mashed Meat
- Spicy Marmalade
- Scorching Medley
- Sizzling Berry Broth
- Sparkling Shroomshake

Deep North:
- Smoked Moose Meat
- Oat Milk
- Kale Chips
- Lingonberry Juice
- Meatballs and Poteitr
- Baked Poteitr
- Smoked Fish


----------------------- [Potion Upgrade] -----------------------

► Description:
  Converts surplus lower-tier recovery meads into stronger versions
  at the Cauldron, using a 3:1 conversion ratio.
  No additional ingredients or fermentation are required.

▼ New Recipes:
  - 3 Minor Healing Meads → 1 Medium Healing Mead
    • Required Cauldron Level: 3

  - 3 Minor Stamina Meads → 1 Medium Stamina Mead
    • Required Cauldron Level: 4

  - 3 Medium Healing Meads → 1 Major Healing Mead
    • Required Cauldron Level: 5

  Normal mead recipes and brewing remain unchanged.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Reopen the Cauldron crafting menu to refresh the recipes.

► Conflicts:
  May conflict with mods that add equivalent conversion recipes.
  

------------------- [Black Forest Root Drops] -------------------

► Description:
  Adds resource drops to wild roots found in the alternate Black Forest biome.
  Each resource has an independent chance to drop, so multiple resources may drop from the same root.

  Roots summoned by The Elder are unaffected.
  Respects Automatic Progression Halt when enabled.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Requires reloading the area.

► Conflicts:
  Incompatible with other mods that modify wild root drops.

▼ Changes:

- Wild Roots
  • Wood:       1 at 50% chance
  • Core Wood:  1 at 50% chance
  • Resin:      1 at 20% chance


========================= [Features] ===========================
► All configs in this section are synced with server.

----------------- [Automatic Progression Halt] -----------------

► Description:
  Creatures and destroyable objects do not drop any items unless the previous biome boss has been defeated.
  Pickable items and chests cannot be picked/opened under the same conditions.
  Resources from each biome are automatically unlocked when the relevant boss is defeated. There is no need for CLIENT relogs or SERVER restarts. However, the immediate area will need to be reloaded by leaving until unloaded by distance.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog or reloading area. Reloading area means walking/teleporting away from the current zone and coming back. This only applies for destroyable objects like Copper Mines. Pickables and chests will be affected immediately. Creatures will be affected if they are new.

► Conflicts:
  This only applies to vanilla game prefabs. Any mod that adds new prefabs (creatures, resources, pickables) will NOT be included in the Progression Halt system.

► Specific boss halts

- Eikthyr: Black Forest objects and creatures
- The Elder: Swamp objects and creatures
- Bonemass: Mountain and Ocean objects and creatures (ocean halted by Bonemass by default)
- Moder: Plains objects and creatures
- Yagluth: Mistlands objects and creatures
- The Queen: Ashlands objects and creatures
- Fader: Deep North objects and creatures


------------------- [Halt Ocean Behind Elder] ------------------

► Description:
  Halts Ocean biome resources (Leviathans and Serpents) behind The Elder instead of Bonemass. Requires Automatic Progression Halt to be enabled.   
  NOTE: Ocean biome resources provide Mountain-tier gear and food (so it makes more sense to halt them behind Bonemass), but this option is here if players still want ocean resources earlier.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog or reloading area.

► Conflicts:
  Same as above.


---------------- [Admin Only Boss Summon] -----------------------

► Description:
  Restricts boss summoning and opening the entrances to the Queen's lair or Aesir's Edge to server admins and the local host.
  All players can still participate in boss fights.
  Useful for multiplayer servers that organize scheduled boss fights and want to prevent premature boss progression.
  Works independently of Automatic Progression Halt.

► Available Options:
  - AllSummons:
    Restrictions apply to all bosses, regardless of whether they have been defeated.

  - FirstSummonOnly (default):
    Restrictions apply only to bosses that have not yet been defeated.
    Everyone can summon previously defeated bosses or open their respective entrances.
    Resetting a boss's defeat status restores its restrictions.

  - Off:
    No restrictions.

► Compatibility:
  Supports character-specific administrator permissions from Server Devcommands.
  Server Devcommands is not required to use this feature.

► Mid-Game Toggling:
  Can be changed during gameplay.


------------------ [Creature Unleveler By Boss] ----------------

► Description:
  Increases chance of creatures to spawn with a star or two after defeating their relevant biome boss.
  This happens in a staggered way and will not affect creature from a biome whose boss has not been defeated.
  Changes are automatically applied when a boss is defeated, including when reverting the boss global key with console commands.
  NOTE: If defeating bosses in an unordered way, the changes still apply in their natural order.
  NOTE: Some creatures that did not have stars will now gain stars (e.g. Abomination, Lox, Deathsquito)

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but changes will only be applied to new areas and newly spawned creatures.
  For example, if the mod was enabled and a 2-star Troll was spawned, the Troll will retain its level even if the config is toggled OFF afterwards. Same applies when toggling ON, when defeating bosses or reverting with console commands.

► Conflicts:
  Incompatible with any mod that changes creature levels. (e.g. Creature Level And Loot Control)
  This config is automatically disabled if the above is detected.

▼ Changes:

- Eikthyr Defeated
  • Deer 
    - Level up chance: 10% → 15%

  • Boar & Neck
    - Level up chance: 10% → 15%
    - Level up center distance: 800 → 400

  • Greyling
    - Level up chance: 10% → 15%
    - Max stars:       0   → 1

- Elder Defeated
  • Deer
    - Level up chance: 15% → 20%

  • Greydwarf
    - Level up chance: 10% → 20%

  • Boar, Neck, Troll
    - Level up chance: 10%/15% → 20%
    - Level up center distance: 800/400 → 0

  • Greyling
    - Level up chance: 15% → 20%
    - Max stars:       1   → 2

  • Greydwarf, Greydwarf Brute, Greydwarf Shaman
    - Level up chance: 10% → 20%

  • Bjorn DAY & Bjorn NIGHT
    - Level up chance: 20%

- Bonemass Defeated
  • Draugr, Leech, Skeleton, Draugr Elite, Surtling
    - Level up chance: 10% → 20%

  • Boar, Neck, All Greydwarves
    - Level up chance: 20% → 30%

  • Bjorn DAY & Bjorn NIGHT
    - Level up chance: 30%

  • Writhan
    - Level up chance: 20%

- Moder Defeated
  • Leech
    - Level up chance: 20% → 30%

  • Fenring
    - Level up chance: 0% → 10%
    - Max stars:       0  → 1

  • Wolf
    - Level up chance: 10% → 20%

  • Troll, Skeleton, Draugr, Surtling
    - Level up chance: 20% → 30%

  • Writhan
    - Level up chance: 30%

- Yagluth Defeated
  • Berserker, Fuling
    - Level up chance: 10% → 20%

  • Blob, Oozer, Wraith, Abomination, Stone Golem, Drake
    - Level up chance: 0% → 20%
    - Max stars:       0  → 1

  • Fenring
    - Level up chance: 10% → 20%
    - Max stars:       1   → 2

  • Wolf
    - Level up chance: 20% → 30%

  • Unbjorn (Vile Bear)
    - Level up chance: 20%
    - Max stars:       1

- Queen Defeated
  • Dverger, Seeker Soldier, Tick
    - Level up chance: 10% → 20%

  • Seeker Brood
    - Level up chance: 0% → 10%
    - Max stars:       0  → 1

  • Seeker
    - Level up chance: 10% → 20%

  • Lox, Deathsquito
    - Level up chance: 0% → 20%
    - Max stars:       0  → 1

  • Fuling, Berserker
    - Level up chance: 20% → 30%

- Fader Defeated
  • Dverger, Seeker, Tick
    - Level up chance: 20% → 30%

  • Seeker Soldier
    - Level up chance: 20% → 25%

  • Seeker (that spawn in other biomes), Seeker Brood
    - Level up chance: 10% → 20%

  • Hare
    - Level up chance: 10% → 20%

  • Gjall
    - Level up chance: 10% → 15%

  • Charred Warrior, Charred Marksman, Charred Twitcher
    - Level up chance: 10% → 15%

  • Asksvin (Day & Night)
    - Level up chance: 10% → 15%

  • Volture
    - Level up chance: 0% → 10%
    - Max stars:       0  → 1

  • Charred Warrior & Archer (that spawn in other biomes)
    - Level up chance: 0% → 10%
    - Max stars:       0  → 1


-------------- [No End-game Raids in Early Biomes] -------------

► Description:
  Seeker and Charred raids do not trigger in the Black Forest biome.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with other mods that modify base raids.


------------------- [Stop Nighttime Invasion] -------------------

► Description:
  Fulings, Seeker and Charred do not spawn in early biomes at night when their relevant bosses are defeated.

► Mid-Game Toggling:
  Toggling mid-game requires reloading area if there are already night spawns in place.

► Conflicts:
  Incompatible with other mods that modify creature spawner data.

▼ Changes:

- Fulings: Can spawn in the Mountain biome
- Seeker: Can spawn in the Plains biome
- Charred: Can spawn in the Plains biome


------------------- [Nighttime Jotun Spawns] --------------------

► Description:
  Krigen and Hexen can now spawn at night in the Deep North after defeating the first Jotun.
  Nighttime patrols have a slightly higher spawn chance and shorter spawn interval than daytime patrols.
  Daytime spawns remain unchanged.
  Nighttime patrols despawn when morning comes.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Existing patrols are not removed when the feature is disabled.

► Conflicts:
  May conflict with other mods that modify Jotun spawning.

▼ Changes:

- Krigen & Hexen
  • Daytime (unchanged):
    - Spawn chance:   5%
    - Spawn interval: 50 minutes

  • Nighttime:
    - Spawn chance:   7%
    - Spawn interval: 45 minutes


-------------------- [More Serpent Spawns] ----------------------

► Description:
  Increases the spawn frequency of regular Ocean Serpents based on defeated bosses.
  Serpents become more common as the world progresses.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Changes are automatically applied when the relevant boss is defeated.

► Conflicts:
  Incompatible with other mods that modify Ocean Serpent spawning.

▼ Changes:

- Bonemass Defeated
  • Nighttime Serpents:
    - Spawn chance:   5% → 8%
    - Spawn interval: 1000s → 800s

- Moder Defeated
  • Nighttime Serpents:
    - Spawn chance:   8% → 12%
    - Spawn interval: 800s → 700s

  • Rain and Storm Serpents:
    - Spawn chance:   5% → 8%
    - Spawn interval: 1000s → 800s


-------------------- [Small Serpent Spawns] ---------------------

► Description:
  Adds Sea Wyrms, smaller and weaker versions of regular Serpents.
  Sea Wyrms appear in deep Ocean and coastal waters after Bonemass is defeated.
  They can spawn during the day or night, in any weather.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Spawn rates automatically increase after defeating Moder.
  Existing Sea Wyrms are not removed when the feature is disabled.

► Conflicts:
  Incompatible with other mods that modify Serpent spawning or add similar creatures.

▼ Sea Wyrm Stats:

- Size:    55% of a regular Serpent
- Health:  200
- Damage:  50% of regular Serpent damage
- Drops:   2–3 Serpent Meat
           No Serpent Scales or Trophies

▼ Spawn Areas:

- Ocean
- Coastal Meadows
- Coastal Black Forest
- Coastal Swamp
- Coastal Plains
- Coastal Mistlands

  • Minimum seabed depth: 20 meters
  • Time: Day and Night
  • Weather: Any

▼ Spawn Progression:

- Before Bonemass
  • Spawn chance: 0% (disabled)

- Bonemass Defeated
  • Spawn chance:   4%
  • Spawn interval: 900s

- Moder Defeated
  • Spawn chance:   8%
  • Spawn interval: 700s


----------------- [Clear Mistlands After Queen] ----------------

► Description:
  Clears Mistlands mist after defeating the Queen.
  Changes will be applied immediately when the Queen is defeated. No relogs or restarts needed.

► Mid-Game Toggling:
  Disabling mid-game requires CLIENT relog if the Queen is defeated.
  Enabling mid-game will apply changes immediately.

► Conflicts:
  Incompatible with other mods that modify Mistlands mist (e.g. MistBeGone by Azumatt).
  This config is automatically disabled if the above mod is detected.


----------------------- [Clearer Weather] ----------------------

► Description:
  Reduces the frequency of mist, rain and snowstorm weather conditions across several biomes, including Meadows, Black Forest, Mountains, Plains, Mistlands, Ashlands and Deep North.
  For the Ocean biome, only the mist chance is reduced.
  Preserves custom Alternative Biome weather behavior, such as Dark Meadows.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog.

► Conflicts:
  Incompatible with any weather or seasons mod (Seasons by shundal or Seasonality by RustyMods).
  This config is automatically disabled if the above mods are detected.


----------------------- [Craftable Chain] ----------------------

► Description:
  Adds a Chain recipe at the Black Forge.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires the Black Forge crafting menu to be reopened to take effect.

► Conflicts:
  Possibly incompatible with mods that add the same recipe at the normal Forge (not tested).


----------------------- [Brighter Lanterns] --------------------

► Description:
  Makes Dverger Lanterns brighter.
  NOTE: Standing lanterns are a bit brighter than the wall mount lanterns.

► Mid-Game Toggling:
  Toggling mid-game requires either CLIENT relog or reloading area (moving/teleporting away from current zone and coming back).

► Conflicts:
  Incompatible with other mods that modify Dverger Lanterns luminosity.


---------------------- [Less Brazier Smoke] --------------------

► Description:
  Reduces smoke from standing and hanging braziers without changing their fire or lighting effects.

  Changes:
  - Visual smoke size reduced by 50%.
  - Smoke emission interval set to 2 seconds.
  - Initial smoke rising speed reduced by 33%.
  - Smoke collision size and lifetime remain unchanged.

  Affects the following vanilla build pieces:
  - Standing Brazier
  - Blue Standing Brazier
  - Hanging Brazier

  Also supports the following pieces from MarsarahBuildPieces, if installed:
  - Green Standing Brazier
  - Silver Hanging Brazier
  - Blue-burning Silver Hanging Brazier
  - Green-burning Silver Hanging Brazier

  Existing custom braziers remain supported even when Extra Lights is disabled in MarsarahBuildPieces.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.
  Smoke emission intervals update immediately.
  Newly emitted smoke uses the applicable size and rising speed.
  Previously modified smoke can return to its original visual size when the feature is disabled.

► Conflicts:
  Automatically disabled if any of the following mods are detected:
  - Smoke Collision
  - Enigma's Realistic Smoke Rework
  - NoSmokeSimplified
  - NoSmokeStayLit
  - BreatheEasy
  - ValheimInfiniteFire


----------------- [Station Extensions Changes] -----------------

► Description:
  Decreases space requirement for workstation extensions and increases build distance to workstations.
  NOTE: This does not increase workstations radius.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires reloading the build menu.

► Conflicts:
  Incompatible with any mod that modifies station extensions.


------------------ [Hildir Weight Rewards] ---------------------

► Description:
  Increases base carry weight by 25 when turning in Hildir chests (for each chest).
  This will apply for all characters in the world, but will require CLIENT relogs.
  NOTE: Changes are NOT applied when defeating the minibosses, but when turning in the chests.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog.

► Conflicts:
  No known conflicts.


--------------------- [Stop Running Away] ----------------------

► Description:
  Boars and Necks won't flee when alerted.

► Mid-Game Toggling:
  Toggling mid-game only affects newly spawned creatures.

► Conflicts:
  Incompatible with any mod that changes Boar and Neck AI behavior.


----------------------- [Tougher Ships] ------------------------

► Description:
  Increases Ships HP by a flat amount.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog or reloading area (moving/teleporting away and back).

► Conflicts:
  Incompatible with any sailing mod that modifies ship HP (e.g. Sailing by Smoothbrain).
  This config is automatically disabled if the above mod is detected.

▼ HP Changes:
- Raft:     300  → 400
- Karve:    500  → 650
- Longship: 1000 → 1250
- Drakkar:  3000 → 4000


------------------ [Max Portals Per Player] --------------------

► Description:
  Sets the number of portals that can be built by each player. This applies separately for each world.
  The limit is tracked individually for each supported portal type.
  Supports the vanilla Wood Portal and Stone Portal.
  If MarsarahBuildPieces is installed, the Glacial Stone Portal is also included in the limit.
  Other modded/custom portal types are not affected.
  Set to -1 for unlimited portals (default).
  Set to 0 to prevent non-admin players from placing supported portals.
  Server admins and local hosts are exempt from the limit.
  Admin status is first checked through Server Devcommands (if installed), allowing per-character admin permissions to be respected. Otherwise, the check falls back to ServerSync admin data.

► Mid-Game Toggling:
  Changes take effect immediately if the number is changed mid-game.

► Conflicts:
  Incompatible with Rare Magic Portal Plus or other mods that impose portal limits, unless the value is set to -1.


----------------------- [Other Section] ------------------------

► Description:
  Tankard costs reduced and Iron Nails crafting output doubled.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but requires crafting menu reload.

► Conflicts:
  No known conflicts.

▼ Changes:

- Tankard crafting resource amount:
  • Fine Wood:      4  → 2

- Iron Nails 
  • Amount crafted: 10 → 20


======================== [QOL] ========================
► All configs in this section are synced with server.

------------------ [Lighter Metal Weight] ----------------------

► Description:
  Modifies metal weight to match Tin Ore weight.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog or reloading area (moving/teleporting away and back).

► Conflicts:
  No known conflicts.

▼ Changes:

- All Ores:   10 → 8
- All Metals: 12 → 8
- Deep North Petrified Tissue and Bloodgold: 14 → 8


------------------- [Larger Resource Stacks] -------------------

► Description:
  Increases the maximum stack sizes of Amber, Amber Pearl, Ruby, Silver Necklace, Draumyx, Veydris, Solryth and Grimvarn to 50.
  Increases the maximum stack size of Surtling Cores to 20.
  Increases the maximum stack sizes of all Deep North moulds to 30.
  Existing maximum stack sizes that are equal to or higher than these values are not reduced.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

  WARNING:
  Disabling this feature while items are stacked above their original maximum stack sizes will result in item loss.
  Split all affected stacks to their original maximum stack sizes BEFORE disabling this feature.

► Conflicts:
  May conflict with mods that modify the stack sizes of the same resources.

▼ Changes:

>> Valuables - Maximum Stack Size: 50 <<

- Amber
- Amber Pearl
- Ruby
- Silver Necklace
- Draumyx
- Veydris
- Solryth
- Grimvarn

>> Cores - Maximum Stack Size: 20 <<

- Surtling Core

>> Moulds - Maximum Stack Size: 30 <<

- All Weapon Moulds
- All Shield Moulds
- All Staff Moulds
- All Heavy Armor Moulds
- All Medium Armor Moulds
- All Mage Armor Moulds
- Intricate Key Mould

All other resource stack sizes remain unchanged.


-------------------- [Larger Pickup Area] ----------------------

► Description:
  Item auto-pickup area slightly increased.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  This config will automatically be disabled if BiggerPickupRadius by mtnewton is detected.


---------------- [No Skill Levels Loss On Death] ---------------

► Description:
  Skills will no longer drop in level when dying. However, the progress towards the next level for each skill will still drop. 
  For example, if a player has level 17 in the Swords skill and 30% progress in it towards the next level, when the player dies, the percentage progress will drop, but the main level will not go below 17.

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog.

► Conflicts:
  No known conflicts.


----------------- [Larger Boat Explore Radius] -----------------

► Description:
  Double explore radius on a boat.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with any mod that modifies explore radius (e.g. Sailing by Smoothbrain).
  This config is automatically disabled if the above mod is detected.


-------------------- [Bigger Wisp Radius] ----------------------

► Description:
  Increases wisp radius.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with any mod that modifies the Wisplight (e.g. DeezMistyBalls by Azumatt).
  This config is automatically disabled if the above mod is detected.


--------------------- [Friendly Ballistas] ---------------------

► Description:
  Ballistas no longer fire on players and tamed creatures.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with any mod that changes Ballista behaviour (e.g. ImFriendly Dammit by Azumatt).
  This config is automatically disabled if the above mod is detected.


--------------------- [Less Fall Damage] -----------------------

► Description:
  Reduces fall damage by 40%

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  No known conflicts.


------------------- [Faster Resource Drops] --------------------

► Description:
  Enemies drop resources faster when dying
  - Small creatures: 0.5s
  - Large creatures: 5s

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay, but changes will only be applied to newly spawned creatures or creatures in inactive areas.

► Conflicts:
  Incompatible with anymod that changes creature resource drops timer (e.g Instant Monster Loot Drop by cjayride).
  This config is automatically disabled if the above mod is detected.


----------------------- [Faster Equip] -------------------------

► Description:
  Equipping weapons is instant (skips equip animation). 
  Armor equip timers reduced to 1s (from 1s/2s).

► Mid-Game Toggling:
  Toggling mid-game requires CLIENT relog.

► Conflicts:
  Incompatible with any mod that changes equip timers (e.g. InstantEquip by Smoothbrain).
  This config is automatically disabled if the above mod is detected.


--------------- [Move Camera Up While Sailing] -----------------

► Description:
  Moves the camera up by a slight amount when controlling a boat (specific for each boat) to provide enough view ahead.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Incompatible with any mod that changes camera angles when sailing (e.g Sailing by Smoothbrain).
  This config is automatically disabled if the above mod is detected.


------------------- [Shorter Rested Delay] ---------------------

► Description:
  Reduces the amount of time needed to get the rested buff from 20 to 10 seconds.

► Mid-Game Toggling:
  Toggling mid-game requires re-entering the resting area.

► Conflicts:
  Incompatible with any mod that changes resting delay.


--------------------- [More Usable Fuel] -----------------------

► Description:
  Ancient Bark, Ashwood and Timberwood can be used as fuel for Kilns. Withered Bones can be used in Shield Generators.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  No known conflicts.


------------------ [Shield Generator Capacity] -----------------

► Description:
  Sets the maximum fuel capacity of Shield Generators.

  Available values:
  - 10 (Vanilla)
  - 20
  - 30 (DEFAULT)
  - 50

► Mid-Game Toggling:
  Can be changed during gameplay.
  Changes apply to existing and newly placed Shield Generators.
  Does not directly modify stored fuel amounts.

► Conflicts:
  May conflict with mods that modify Shield Generator fuel capacity.


---------------------- [Permanent Lights] ----------------------

► Description:
  Keeps fueled light sources permanently lit by automatically replenishing their fuel.
  Modifies the build costs of light-source pieces to include their respective maximum fuel amount (wood, resin, coal, etc.).

  Four modes are available to control which pieces receive permanent fuel.

▼ Modes:

- Off
  • Disables Permanent Lights.
  • Lights, fires and other pieces use fuel normally.

- Lights Only
  • Keeps torches, sconces, braziers and other decorative lights permanently fueled.
  • Campfires, Hearths and other fires still consume fuel.

- Lights & Fires (DEFAULT)
  • Includes all decorative lights.
  • Also keeps Campfires, Hearths, Bonfires and other fires permanently fueled.
  • Stone Ovens and Hot Tubs still consume fuel normally.

- Lights, Fires, Stoves & Hot Tubs
  • Includes all decorative lights and fires.
  • Also permanently fuels Stone Ovens and Hot Tubs.

▼ Build Cost Changes:

  Light and fire build costs are adjusted to include their maximum fuel amounts when covered by the selected mode.

  Campfire (when fires are included):
  • Max fuel:        10 → 5
  • Wood build cost: 2  → 5

  Hearth (when fires are included):
  • Max fuel:        20 → 10
  • Wood build cost: 0  → 10

  Campfire and Hearth Wood remains refundable when destroyed.
  Pieces excluded by the selected mode retain their normal fuel behavior and build costs.

► Mid-Game Toggling:
  Modes can be changed during gameplay.
  Fuel behavior and applicable build costs update according to the selected mode.

► Conflicts:
  Incompatible with other mods that modify light-source fuel or build-piece costs.
  Automatically disabled when Eternal Fire, FuelEternal or TorchesEternal are detected.
  Compatible with mods that add new light sources. Their build costs are not automatically adjusted.


-------------------- [Player Logout Announce] -------------------

► Description:
  Displays a message when a player logs out in the top-left corner of the screen and in the chat window.
  NOTE: The text in the chat will not bring the chat window up automatically, but will show when it's manually brought up. This is to make it easier to notice if someone left and avoid sending messages thinking they're still online.

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  No known conflicts.


------------------- [Paving Without Leveling] -------------------

► Description:
  Adds an additional Paving option to the Hoe.
  Creates paved ground without changing terrain height or smoothing the surrounding area.

  • Cost: 1 Stone
  • Required Station: Stonecutter

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Automatically disabled if any of the following mods are installed:
  - Advanced Terrain Modifiers
  - ValheimTerrainTools
  - MyDirtyHoe
  - Paved Road No Level
  - Pathside Assistance
  - Shack Better Paths


--------------- [Adjustable Hoe & Cultivator Radius] ------------

► Description:
  Allows adjusting the radius of supported Hoe and Cultivator terrain operations using the mouse scroll wheel.

  Each terrain operation remembers its selected radius independently during the game session.
  Radius settings are retained when switching between operations or tools.
  Camera zoom is disabled while using the mouse wheel to adjust supported terrain operations.

▼ Supported Operations:

  Hoe:
  - Level Ground
  - Pathen
  - Paved Road
  - Paving Without Leveling

  Cultivator:
  - Cultivate
  - Grass

▼ Radius Settings:

  • Minimum radius: 1 meter
  • Maximum radius: 7 meters
  • Adjustment step: 1 meter
  • Pathen minimum radius: 2 meters

► Mid-Game Toggling:
  Can be enabled/disabled during gameplay.

► Conflicts:
  Automatically disabled if any of the following mods are installed:
  - Hoe Radius (aedenthorn)
  - TerraHoe
  - Treadwell
  - Advanced Terrain Modifiers
  - ValheimTerraformPlus
  - SmarterHoe
  - ValAdvancedHoe
  - ValheimTerrainTools
  - MyDirtyHoe


VERSION HISTORY
================================================================

v1.12.0
- Updates:
  - Automatic Progression Halt
    - Added full Deep North progression restrictions behind Fader.
    - Expanded progression restrictions across all previous biomes.
    - Restricted Greydwarf drops until Eikthyr is defeated to prevent premature Elder summoning through Ancient Seeds.
    - Removed progression restrictions from Forest Crypt Remains to preserve early access to Bone Fragments.
    - Added progression restrictions for fishing bonus loot without restricting fishing itself.
    - Corrected progression restrictions for objects and resources shared across multiple biomes.

- New Features:
  - Admin Only Boss Summon
    - Restricts boss summoning and opening the entrances to the Queen's lair or Aesir's Edge to server admins and the local host.
    - AllSummons: Restricts all boss summons.
    - FirstSummonOnly (default): Restricts summons of undefeated bosses. Everyone can summon previously defeated bosses.
    - Off: No restrictions.
    - All players can still participate in boss fights.
    - Supports character-specific administrator permissions from Server Devcommands.
    - Works independently of Automatic Progression Halt.
    - Can be changed during gameplay.

v1.11.1
- Updates:
  - Cheaper Build Pieces Amounts
    - Added cost reductions for Deep North furniture, lighting, storage, rugs, architectural pieces and crafting stations.
    - Added cost reductions for Long Heavy Table, Bone Throne, Stone Throne, Raven Throne, Dragon Bed and Darkwood Chair.
    - Further reduced the construction costs of Black Marble Throne and Sap Extractor.
    - A total of 21 build pieces have received new or further cost reductions.

v1.11.0
- Fixes:
  - Creature Unleveler By Boss
    - Fixed an issue where creature level-up changes from previously defeated bosses could be lost when loading into a world with advanced boss progression.
    - Maximum creature levels and minimum level-up distances from earlier boss progression stages are now preserved.

- Updates:
  - Food and Mead Modifications
    - Added Deep North food recipe and stack size modifications.
    - Increased the amount crafted from 1 to 2 for ten foods and from 3 to 4 for Pancakes.
    - Adjusted ingredient requirements for several Deep North foods.
    - Increased stack sizes from 10 to 20 for 16 Deep North food items, including uncooked variants.
    - Moved Oat Milk crafting from the Mead Kettil to the level 6 Cauldron.

  - Standardized Food Durations
    - Added Deep North foods.
    - Increased seven prepared food durations from 25 to 30 minutes.
    - Increased Cooked Moose Meat and Cooked Seal Blubber durations from 20 to 25 minutes.

  - Better Creature Drops
    - Increased Memorial Coal drop chance from both Krigen variants from 20% to 30%.
    - Increased Frostfire and Thunderblood Essence drop chances from Ancestors from 50% to 75% each.

  - Creature Unleveler By Boss
    - Further increased level-up chances for Mistlands creatures after defeating Fader.
    - Seekers and Ticks: 30%.
    - Seeker Soldiers: 25%.
    - Hares, other-biome Seekers and Seeker Brood: 20%.
    - Gjall: 15%.
    - Increased level-up chances for Ashlands Charred Warriors, Marksmen, Twitchers and Asksvin to 15% after defeating Fader.
    - Enabled one-star Voltures with a 10% level-up chance after defeating Fader.

- New Features:
  - Nighttime Jotun Spawns
    - Krigen and Hexen can now spawn at night in the Deep North after defeating the first Jotun.
    - Nighttime patrols have a 7% spawn chance and a 45-minute spawn interval.
    - Daytime spawns remain unchanged.

v1.10.0
- Fixes:
  - Better Creature Drops
    - Fixed Fenris Hair, Soft Tissue and Nornathread drop quantities to correctly include their intended maximum amounts.
  - Better Creature Drops / Better Trophy Drop Rates
    - Fixed drop modifications not refreshing when Fader is defeated during gameplay.
  - Less Brazier Smoke
    - Fixed compatibility with Valheim 1.0.30. Smoke reduction settings remain unchanged.
  - More Serpent Spawns
    - Fixed incorrect restoration of vanilla Serpent spawn values after reloading a world.

- Updates:
  - Better Creature Drops
    - Increased Moose Hide drops from 2 to 3–5.
    - Moved Deep North armor mould drop modifications from More Rare Resources to Better Creature Drops.
    - Reduced Heavy and Medium Armor Mould drop chances for both Krigen variants from 20% to 15%.
    - Mage Armor Mould drop chances for Hexen remain at 25%.
    - Armor mould drop chances are now five times their respective vanilla values.
    - Disabled star scaling for armor mould drops. Original drop quantities remain unchanged.
  - More Rare Resources
    - Reduced Bone Fragment drops from Putrid Hole flesh piles from 5–15 to 2–5 per loot roll.
    - Increased Soft Tissue drops from 1–2 to 2–3 per loot roll.
    - Loot weights, number of loot rolls and all other drops remain unchanged.
    - Changes also affect existing flesh piles that have not yet been destroyed.
    - Charred Fortress chest modifications remain unchanged.
  - More Usable Fuel
    - Ashwood and Timberwood can now be used as fuel for Kilns.
  - More Serpent Spawns
    - Reduced modified Serpent spawn chances by 20% following the vanilla spawning fixes introduced in Valheim 1.0.30.
    - Nighttime Serpents after Bonemass: 10% → 8%.
    - Nighttime Serpents after Moder: 15% → 12%.
    - Rain and Storm Serpents after Moder: 10% → 8%.
    - Spawn intervals remain unchanged.
  - Small Serpent Spawns
    - Reduced Sea Wyrm spawn chances by 20%.
    - After Bonemass: 5% → 4%.
    - After Moder: 10% → 8%.
    - Spawn intervals, creature stats and drops remain unchanged.

- New Features:
  - Larger Resource Stacks
    - Increased maximum stack sizes for Amber, Amber Pearl, Ruby, Silver Necklace, Draumyx, Veydris, Solryth and Grimvarn to 50.
    - Increased Surtling Core maximum stack size to 20.
    - Increased all Weapon, Shield, Staff, Heavy Armor, Medium Armor, Mage Armor and Intricate Key Mould maximum stack sizes to 30.
    - Existing higher maximum stack sizes are not reduced.
    - Supports mid-game toggling.
    - WARNING: Split oversized stacks to their original maximum stack sizes before disabling this feature to prevent item loss.

- Other Changes:
  - Configuration Restructuring
    - Moved Better Creature Drops and Better Trophy Drop Rates from Balance to Grind Reduction.
    - Moved Standardized Food Durations and Potion Upgrade from Grind Reduction to Balance.
    - Reorganized configuration ordering.
    - Relocated configuration entries are recreated with their default values. Review these settings after updating.
  - Alternate Build Pieces Materials
    - Removed the Grausten Chest modification, as Valheim 1.0.30 now requires Charred Skulls instead of Charred Warrior Trophies.
  - Crown of Roots Changes
    - Removed the feature, as the Crown of Roots can now be repaired at a level 1 Workbench in vanilla Valheim.
    - Restored the vanilla purchase price of 3000 Coins.
  - Less Ashlands Enemies
    - Removed the feature following the significant vanilla enemy spawn rate reductions introduced in Valheim 1.0.
    - Ashlands enemy spawning is now governed by vanilla population limits and group sizes.
  - Automatic Progression Halt
    - Confirmed compatibility with the new Thistle alternate biome in Black Forest and Swamp.
    - Thistle harvesting remains restricted until Eikthyr is defeated.
    - Deep North Progression Halt remains planned for a future update.

v1.9.0
- Updates:
  - More Rare Resources
    - Krigen armor mould drop chances: 3% → 20%. Hexen: 5% → 25%.
  - Better Trophy Drop Rates
    - Moose: 10% → 20%. Krigen and Hexen: 10% → 15%.
  - Cheaper Gear Recipe Amounts
    - Added Deep North weapons, elemental variants, armor, shields, projectiles and equipment, with reduced Bloodgold and other material costs.
  - Gear Speed Modifications
    - Vanguard chest/legs: +3% each; Caller chest/legs: -2% → 0%; Nord Greataxe/Sledge: -20% → -10%.
  - Extra Armor Stats
    - Protector: +75 HP/+25 Stamina; Vanguard: +25 HP/+50 Stamina; Caller: +100 Eitr for full sets.
  - Gear Upgrade Unlock
    - Added Deep North equipment for quality 4 upgrades within the biome.
    - Further reduced Ashlands gemmed weapon station requirements to allow quality 4.
  - Clearer Weather
    - Deep North Twilight SnowStorm weight: 0.5 → 0.12 (20% → 5.66%).
  - Lighter Metal Weight
    - Bloodgold and Petrified Tissue: 14 → 8.
  - Reduced Crossbows Reload Time
    - Nord Crossbow and elemental variants: 3 → 2.5 seconds.
  - Better Creature Drops
    - Writhan Roots and Barka Frozen Branch: 1 → 2; Hexen Nornathread: 1–3 → 2–4.

- New Features:
  - Better Wood Yields
    - Half-log drops: 30% regular Wood / 70% specialty wood, with unchanged total quantities.
  - Improved Frostfire Damage
    - All 12 Frostfire weapons: 80 Frost / 40 Fire at quality 1.
  - Improved Dyrnwyn
    - Fire damage: 10 → 20, with +5 Fire per upgrade level.
  - Potion Upgrade
    - Added three 3:1 recovery-mead conversion recipes at Cauldron levels 3, 4 and 5.

v1.8.5
- New Features:
  - More Rare Resources
    - Increased Jade, Iolite and Bloodstone quantities from 1 to 2–3 and increased their appearance chances in Ashlands Charred Fortress chests.
    - Adjusted common resource weights to keep Molten Core, Flametal Ore and Idol drop probabilities approximately unchanged.
  - Shield Generator Capacity
    - Added configurable maximum fuel capacity for Shield Generators: 10, 20, 30 or 50, with 30 as the default.

v1.8.4
- Updates:
  - Keep Crossbows Loaded
    - Added support for Dundr, allowing it to retain its loaded state when sheathed or switched.
  - Crossbow Reload While Moving
    - Added support for Dundr. Reloading continues at 50% speed while sprinting or jumping instead of resetting.
  - Food and Mead Modifications
    - Anti-Sting Concoction: Reduced the Grouper requirement from 3 to 2.
  - Alternate Build Pieces Materials
    - Grausten Chest: Replaced Charred Warrior Trophy with Charred Skull, retaining the original amount of 5.

- New Features:
  - Less Brazier Smoke
    - Reduces smoke visual size by 50%, sets the emission interval to 2 seconds, and reduces initial rising speed by 33%.
    - Supports vanilla standing and hanging braziers, including custom braziers from MarsarahBuildPieces when installed.
    - Automatically disabled when known conflicting smoke mods are detected.

v1.8.3
- Updates:
  - Keep Crossbows Loaded
    - Added support for the Grappling Hook, allowing it to retain its loaded state when sheathed or switched.
  - Crossbow Reload While Moving
    - Added support for the Grappling Hook. Reloading continues at 50% speed while sprinting or jumping instead of resetting.
  - Alternate Gear Recipe Materials
    - Grappling Hook: Replaced Mandible with Chain for crafting, retaining the original material amounts (4 to craft).

v1.8.2
- New Features:
  - Keep Crossbows Loaded
    - Fully loaded crossbows retain their loaded state when sheathed or switched to another weapon.
    - Each crossbow remembers its own loaded state, eliminating unnecessary reloading when re-equipped.
  - Crossbow Reload While Moving
    - Crossbow reloading is no longer interrupted by sprinting or jumping.
    - Reload progress continues at 50% speed while sprinting or airborne and returns to normal speed afterward.

v1.8.1
- Fixes:
  - Small Serpent Spawns
    - Improved Sea Wyrm prefab registration and lifecycle handling to address intermittent null-reference errors during multiplayer spawning.
    - Added safeguards to validate and restore spawn-entry prefab references, or temporarily disable the affected spawn entry when the prefab is unavailable.

v1.8.0
- Updates:
  - Permanent Lights
    - Reworked into four modes: Off, Lights Only, Lights & Fires, and Lights, Fires, Stoves & Hot Tubs.
    - Added permanent fuel support for Stone Ovens and Hot Tubs.
    - Build-cost adjustments now follow the selected mode.
    - Default mode is Lights & Fires.

  - Food and Mead Modifications
    - Berserkir Mead Base: Mushroom and Yellow Mushroom costs reduced from 10 to 5 each.
    - Pulled Bear: Health increased from 37 to 45.

  - Creature Unleveler By Boss
    - Deer level-up chance increased to 20% after The Elder.
    - Leech level-up chance increased to 30% after Moder.

  - Cheaper Build Pieces Amounts
    - Bird's Nest Acorn cost reduced from 3 to 1.

- New Features:
  - Standardized Food Durations
    - Increases raw ingredients to at least 15 minutes.
    - Increases cooked Ashlands meats to at least 25 minutes.
    - Increases prepared meals to at least 30 minutes.
    - Does not change other food stats or Deep North foods.

  - Black Forest Root Drops
    - Wild roots in the alternate Black Forest can drop Wood (50%), Core Wood (50%), and Resin (20%) independently.
    - Roots summoned by The Elder are unaffected.

  - Crown of Roots Changes
    - Purchase price reduced from 3000 to 2000 Coins.
    - Can now be repaired at a level 3 Workbench.

  - More Serpent Spawns
    - Increased nighttime Serpent spawn chance and frequency after Bonemass.
    - Further increased nighttime Serpent spawns and rain/storm Serpent spawns after Moder.

  - Small Serpent Spawns
    - Added Sea Wyrms to deep Ocean and coastal waters after Bonemass.
    - Sea Wyrms have 55% of normal Serpent size, 200 Health and 50% damage.
    - Drop 2–3 Serpent Meat without Scales or Trophies.
    - Spawn frequency increases after Moder.

  - Paving Without Leveling
    - Added a Hoe option that paves terrain without changing height or smoothing it.
    - Automatically disabled when known incompatible terrain mods are installed.

  - Adjustable Hoe & Cultivator Radius
    - Added mouse-wheel radius adjustment for six terrain operations.
    - Supports a 1–7 meter range, with a 2-meter minimum for Pathen.
    - Each operation remembers its radius separately during the game session.
    - Automatically disabled when known incompatible terrain mods are installed.

v1.7.6
- Fixes:
  - Move Camera Up While Sailing
    - Fixed the camera remaining elevated when a ship was destroyed while the player was controlling it.
    - Improved camera state handling so the camera smoothly returns to its normal position when ship control is lost.

v1.7.5
- Fixes:
  - Food and Mead Modifications
    - Fixed Food and Mead Modifications not being applied on dedicated servers, which could cause modified food stacks to fall back to vanilla stack sizes during server-side inventory operations.

v1.7.4
- Fixes:
  - Better Summoned Skeletons
    - Fixed an issue where already summoned skeletons would not attack after a complete game reload.

- Updates:
  - Max Portals Per Player
    - Server admins and local hosts are exempt from the limit.
      - Admin status is first checked through Server Devcommands (if installed), allowing per-character admin permissions to be respected. Otherwise, the check falls back to ServerSync admin data.
    - Config is now a range, allowing it to be displayed as a slider by configuration managers.
  - Reorganized configuration entries to remove numbered setting names and use Configuration Manager ordering instead.

v1.7.3
- Clearer Weather:
  - Fixed Clearer Weather for Valheim 1.0's new Alternative Biome weather system.
  - Clearer Weather now preserves custom Alternative Biome weather behavior, such as Dark Meadows, while still modifying normal biome weather.

- Better Death Raiser:
  - Fixed summoned skeletons having no gear or weapons when summoned with a level 5+ Death Raiser, preventing them from attacking.

v1.7.1 & 1.7.2
- Fixed the internal mod version incorrectly reporting as 1.6.0.

v1.7.0
- Standalone Mod Split:
  - Removed all UI features from Marsarah Tweaks and moved them to the standalone MarsarahUI mod.
  - Player Logout Announce remains in Marsarah Tweaks and has moved to the QOL section.
  - The custom build pieces previously removed from Tweaks are now available in the standalone MarsarahBuildPieces mod.
  - Max Portals Per Player now recognizes the Glacial Stone Portal when MarsarahBuildPieces is installed.

- Permanent Lights:
  - Campfire max fuel reduced from 10 to 5 while Permanent Lights is enabled.
  - Campfire Wood build cost is now 5.
  - Hearth max fuel reduced from 20 to 10 while Permanent Lights is enabled.
  - Hearth Wood build cost is now 10.
  - Campfire and Hearth Wood remains refundable when the pieces are destroyed.

- Cheaper Gear Recipe Amounts:
  - Shield of Roots Fine Wood upgrade cost: 5/10/15 → 4/8/12.
  - Lox Fur Jacket Lox Pelt upgrade cost: 6/12/18 → 4/8/12.

- Cheaper Build Pieces Amounts:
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

- Food and Mead Modifications:
  - Added Pulled Bear.
  - Cooked Bear Meat: 1 → 2.
  - Blueberries: 1 → 2.
  - Amount crafted: 1 → 2.
  - Stack size follows the mod's standard food stack size of 20.

- Gear Speed Modifications:
  - Added Lox Fur Jacket and Lox Fur Trousers to the +2% light-armor movement bonuses.
  - Removed obsolete movement-speed overrides for vanilla Tower Shields whose Valheim 1.0 values now match the mod's previous target.

- Extra Armor Stats:
  - Added the Lox Fur set to the light-armor Stamina bonuses.
  - Lox Fur Hood: +5 Stamina.
  - Lox Fur Jacket: +8 Stamina.
  - Lox Fur Trousers: +7 Stamina.

- Progression Halt:
  - Fixed creature halting for Valheim 1.0.
  - Added Writhan to Swamp progression.
  - Added additional Ashlands prefabs to progression handling.
  - Added compatibility support allowing MarsarahUI to detect progression-sealed containers and hide their contents.

- Creature Unleveler:
  - Added Bjorn day/night progression.
  - Added Writhan progression.
  - Added Unbjorn (Vile Bear) progression.
  - Fixed spawn backup/restoration when multiple spawn entries share the same name but use different vanilla values.
  - Creature spawn backups are now reset correctly when loading another world in the same game session.
  - Verified that Valheim 1.0 alternate-biome level-up multipliers continue to apply correctly to the mod's level-up chances.

- Less Ashlands Enemies:
  - Updated the feature against Valheim 1.0's new Ashlands spawn baselines.
  - Removed spawn-chance overrides where the new vanilla values already match the mod's intended values.
  - Retained the mod's reduced maximum spawn and group-size changes where still applicable.

v1.6.0
- Valheim 1.0 Compatibility:
  - Updated the mod for the Valheim 1.0 release.
  - Updated ServerSync to the Valheim 1.0 compatible version.
  - Fixed Extra Armor Stats tooltips after changes to the game's tooltip methods.
  - Fixed Detailed Hover Information for Cooking Stations and Cooking Ovens after changes to CookingStation slot data.
  - Fixed the Weather Forecast Indicator after changes to Valheim's biome and environment systems.
  - Fixed weather icon loading after dependency changes.

- Build Pieces:
  - Removed the custom Build Pieces section from Marsarah Tweaks.
  - Removed Pocket Portal and Extra Lights from this mod. These features are planned to move into a separate build-pieces mod.
  - Removed the Jotunn dependency. Marsarah Tweaks now only requires BepInEx.
  - Max Portals Per Player now explicitly applies only to the vanilla Wood Portal and Stone Portal.

v1.5.1
- Fixes:
  - Attempt to fix Null reference error with Detailed Hover Information for Cooking Stations in combination with other mods.
  - Attempt to fix index out of bounds error in Item Durability Bar patch in combination with Azu Extended Player Inventory.

v1.5.0
- Fixes:
  - Fixed Blue Silver Hanging Brazier flame and coal position to avoid shadow flickers under it.
  - Fixed Clearer Weather feature to apply defined weather weights properly every time the weather is calculated (initially they were applied only at logon).
  - Fixed the text and symbol spacing for the Summons Counter that was broken during the Call to Arms update.

- Updates:
  - Mod now automatically detects known conflicting mods and disables related configs, preventing incompatibilities. Those configs cannot be toggled back on as long as the conflicting mod is installed. Logs are printed to know exactly which mod overlaps with which config when this happens. This will be updated as more incompatible or conflicting mods are found.
  - Converted the "Alternate UI Layout" config toggle into a multiple choice config named "UI Layout Mode" to make it more obvious as to what that config was doing.
    - Options: New, Old. 
    - The UI can still be toggled with the Insert key (and Home key for online player list) like before.
  - Merged configs: "Show Online Players" and "Show Online Players Under Minimap". Can now choose the mode from a single multiple choice config.
  - The configs: "Show Time And Day" and "Time - 24 Hour Format" were restructured. "Show Time And Day" is now split into "Show Current Day" and "Show Current Time". They can now be toggled individually and the position for the respective texts is adjusted accordingly when only one is shown. "Show Current Time" now includes options for digital clock or day sections.

- New UI features
  - Added "Better Enemy Nameplates"
  - Added "Better Item Quality Indicator" (and other relevant configs to stylize it)
  - Added "Better Item Durability Bar"
  - Added "Detailed Hover Information" for the following entities:
    - Chest, Beehive, Fermenter, Cooking Station, Cooking Oven, Plants, Kiln, Smelter, Blast Furnace, Spinning Wheel, Windmill, Eitr Refinery and Eggs.
  - Added "Show Weather Forecast Indicator"
    - With this occasion, the emojis next to the time of day (present on the New style UI) were removed to avoid confusion and UI bloat.

v1.4.2
- Fixes:
  - More Usable Fuel error message fixed when building or being nearby any Shield Generators
  - Fixed UI emoji font issue after Valheim Unity Engine update

- Updates:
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

- New Balance Features
  - Better Creature Drops
    - Fenring: Added Fenris Hair 1-2, Added Fenris Claw (replacing Wolf Fang)
    - Bat: Added Blood Bag 50% chance drop
    - Dverger Rogue, Mage and Ashlands Dvergr: Increased Soft Tissue chance to 100% (from 25%)

- New Features
  - No end-game raids in early biomes
    - Seeker and Charred raids do not trigger in the Black Forest biome

  - Stop Nighttime Invasion
    - Fulings, Seeker and Charred do not spawn in early biomes at night when their relevant bosses are defeated
    - Fulings: Mountain
    - Seeker: Plains
    - Charred: Plains

- New Build Pieces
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
- Fixes:
  - Progression Halt: 
    - Fixed broken gravestones dropping Grausten
    - Fixed Ashlands trees dropping Ashwood and Charcoal Resin when initially cut down (either by player or environmental damage)
  - Creature Unleveler:
    - Fixed an issue where hopping worlds in the same game session does not reset/reapply creature spawner data properly.
  - Show Heat Meter in Ashlands
    - Heat meter now only shows when in the Ashlands biome
  - Pocket Portal compatibility fix:
    - Fixed an incompatibility with the XPortal mod, where the tags for the Pocket Portal would be reset when reloading a world
 
- Section additions:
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
- All UI configs are no longer synced with server. Players can individually configure this mod's UI elements.
- Show Online Players Under Minimap cannot be toggled on with Minimal Status Effects installed.

v1.3.0
- Mod now requires Jotunn

- Fixed an issue with Player Logout Announce not working in certain situations.  
- Moved position of the Boat Speed Indicator in the Alternate UI mode to be above the wind indicator for no-map game modifier or when Minimal Status Effects in installed.  
- Added symbols for the Time of Day widget according to day section in Alternate UI mode.  
- Modified symbols for Enemy Detector in Alternate UI mode according to the number of nearby enemies.  
- Updated compatibility notes for Show Owned Resources In Build Menu, Creature Unleveler By Boss.  
- Updated descriptions to include specific changes for the following sections: Alternate Gear Recipe Materials, Alternate Build Piece Materials, Early Linen Cape.  
- Renamed section 'Clear Mistlands' to 'Clear Mistlands After Queen'.  

- Section addition: Alternate Gear Recipes - Changed Dundr to use Iolite instead of Bloodstone for crafting and upgrading.  
- New Feature: Pocket Portal  
- New Feature: Max Portals Per Player  

v1.2.0
- Fixed an issue with Progression Halt where players could get the contents of halted chests by simply destroying them.
- Fixed an issue with the Move Camera Up While Sailing section, where if a player would log out while controlling a ship, then the camera would be stuck in a high position when logging back in.
- Fixed an issue with UI widgets (Time and day; online players) not showing on worlds with no map enabled. Now they display properly with the No Map global setting on.

- Feature change: Show Boat Speed - Removed the letter "F" when displaying boat forward speed (kept "R" for reverse);
- Feature change: Show Online Players - Now also shows the total number of players logged in. Swapped the order of header and player list when displayed at the botom right corner (header is now below the player list).
- Feature change: Show Online Players - Added key toggle (Home key) to show/hide the player list (the total number of online players will always be displayed if the config is enabled - this toggle just hides the player list).

- New QOL feature: Shorter Rested Delay
- New QOL feature: More Usable Fuel
- New UI feature: Show Owned Resources In Build Menu
- New UI feature: Show Boss Power Expiration Message
- New UI feature: Player Logout Announce 
- New UI feature: Show Heat Meter in Ashlands
- New UI feature: Alternate UI Layout

v1.1.2
- Modified the way Progressionn Halt reads prefab names. This change is specifically targeting a previous incompatibility with Ventrure Location Reset mod where it was changing parts of prefab names after resetting dungeons. This patch makes these two mods compatible.
- New Feature: Halt Ocean Behind Elder. This provides an extra option for players and sever admins if they prefer Ocean resources to be available earlier. Ocean-tier items and food are equal to Mountain-tier items and food, which is why this option is disabled by default, but still available if wanted.
- Rearranged config entries in the config file, which means that old configs will have extra unused config entries (those can be safely deleted)

v1.1.1
- Added Draugr Archers to Progression Halt (previous oversight)
- Removed Pickable Bone Piles found in Meadows from Progression Halt

v1.1.0
- New QOL feature: Move Camera Up While Sailing
- Added forgotten items from old mod port to Cheaper Build Piece Amounts (all banners Leather Scraps: 6 → 5)
- Added Shipwreck to Progression Halt (halted by Eikthyr)

v1.0.1
- Fixed a bug where features that were dependent on checking global keys (Progression Halt, Creature Unleveler) were dependent on having Clear Mistlands section enabled. Now these sections work as intended even if that option is off.
- Made UI sections server synced like the rest of the configs.

v1.0.0
- Initial Upload