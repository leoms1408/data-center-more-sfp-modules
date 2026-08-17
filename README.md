# Faster QSFP Modules

This mod adds faster QSFP modules to Data Center.

[![](https://dcbadge.limes.pink/api/server/r3mg4g8Cbg)](https://discord.gg/r3mg4g8Cbg)

## Available Modules

| Module             | Speed      | Color   |
|--------------------|------------|---------|
| QSFP28 100Gbps     | 100 Gbps   | Green   |
| QSFP56 200Gbps     | 200 Gbps   | Orange  |
| QSFP-DD 400Gbps    | 400 Gbps   | Yellow  |
| QSFP-DD 800Gbps    | 800 Gbps   | Red     |
| QSFP-DWDM 1600Gbps | 1600 Gbps  | Purple  |
| QSFP-DWDM 3200Gbps | 3200 Gbps  | Magenta |
| QSFP-DWDM 6400Gbps | 6400 Gbps  | Cyan    |

## Features

- Buyable from the **shop** like any vanilla module
- Fully compatible with QSFP+ switch ports
- 32 module boxes available in the shop
- **Color-coded modules** — each tier gets its own tint so you can tell them apart at a glance
- **Save/load persistent** — modules installed in switch ports survive game restarts

## Compatibility

- **[Cart Item Stacker](https://github.com/Gamareth/DataCenter-CartItemStacker)** — fully supported. Custom QSFP boxes (including 32× boxes) stack on the trolley and rehydrate on save-load like vanilla QSFP+ trays, and cart-wide module insertion works with custom modules. No load order requirement; the compatibility patch activates automatically only when Cart Item Stacker is present.

## Requirements

- [MelonLoader](https://melonwiki.xyz/) v0.7.2 or newer

## Installation

1. Install MelonLoader for Data Center if you haven't already
2. Drop `FasterQSFPModules.dll` into your `Data Center/Mods/` folder
3. Launch the game — the module appears in the shop immediately

## Notes

- Modules use the QSFP+ form factor — they fit any port that accepts a vanilla QSFP+ 40Gbps module