# Stackmaster 1.4.5 gravestone exclusion, sort-on-close, and Valheim 1.0.31 live test checklist

Local test candidate only. It is not release-approved. It adds three things on top of 1.4.4: a player gravestone (tombstone) is never sorted and never used as storage — not on open, not on close, not after a Quick Stack deposit, never as a deposit destination, and never as build/craft stock, and it shows no auto-sort toggle; chests sort on close only, never on open, so there is time to uncheck the auto-sort toggle for chests that should stay unsorted; and it runs on Valheim 1.0.31 (and still on 1.0.21). Ordinary chests are otherwise unchanged.

## Setup

- [ ] Remove or disable 1.4.4, install only `JStack424-Stackmaster-1.4.5.zip`, and fully restart Valheim. **Expected:** the log says `Stackmaster 1.4.5 loading`; no compatibility-gate error appears.
- [ ] Fill your inventory with a deliberately unsorted mix before dying: a few partial stacks and single items in scrambled slots (for example stone, wood, and food in random order, not grouped). Note the exact slot order, or take a screenshot. Keep the BepInEx log for the whole sequence.

## The gravestone sequence

- [ ] Die, respawn, and walk back to your tombstone. **Expected:** the tombstone is there with everything you died with; nothing is missing.
- [ ] Open the tombstone. **Expected:** its contents sit in exactly the order you died with — nothing has been rearranged into sorted order. There is **no "Auto-sort chest" toggle** on the tombstone panel.
- [ ] Close the tombstone without taking anything, then open it again. **Expected:** the order is still exactly as you died with it — closing did not sort it either.
- [ ] Take everything back from the tombstone. **Expected:** you get every item back, nothing lost or duplicated, and your inventory holds them.

## Regression: ordinary chests sort on close only

- [ ] Open an ordinary chest with unsorted contents. **Expected:** the order is unchanged while it is open — nothing has been rearranged — and the "Auto-sort chest" toggle is still there.
- [ ] With the toggle left on, close the chest, then open it again. **Expected:** the chest is now sorted, and it stays sorted on reopen.
- [ ] Open another ordinary chest with unsorted contents, uncheck its "Auto-sort chest" toggle, then close it and open it again. **Expected:** the chest is still unsorted after closing — the unchecked toggle was honored — and it stays unsorted on reopen. (The toggle stays off for that chest until you check it again.)
- [ ] With your (now empty) tombstone still standing in the same base, Alt+E while looking at an ordinary chest to deposit a few items that do **not** match anything in the tombstone (for example wood into the wood chest). **Expected:** deposits land in the ordinary chest as usual. Open the tombstone afterward and confirm its stacks are in the same order and quantities as before — it was never re-sorted after the deposit.

## Valheim 1.0.31 compatibility

- [ ] Install on Valheim 1.0.31 (the current Steam version). **Expected:** the log says `Stackmaster 1.4.5 loading` with no compatibility-gate error and no "disabled for safety" message — the mod loads and works.
- [ ] Open the build menu (place mode) with a piece selected. **Expected:** the "Quick Grab Materials" hint row appears in the build menu alongside the vanilla hints, and it disappears when you leave the build menu.
- [ ] Press the Quick Grab shortcut while the build menu is open. **Expected:** it grabs the materials for the selected piece as before.
- [ ] If you can still run it on 1.0.21, repeat the load and build-menu checks there. **Expected:** the same — the mod loads and the hint shows.

## Deposit blocking: the tombstone never receives items

- [ ] With the tombstone open, press Alt+E. **Expected:** a top-left message says gravestones are never used as storage, and nothing moves anywhere — your carried items stay put.
- [ ] With the tombstone closed, look at it and press Alt+E. **Expected:** the same message, and nothing moves.
- [ ] Put a few stone in the tombstone's way: carry stone while the tombstone holds stone, then Alt+E while looking at an ordinary chest that also holds stone. **Expected:** the stone goes to the ordinary chest (or stays carried if no ordinary chest matches) — never into the tombstone. Open the tombstone afterward and confirm its stone stack is unchanged.
- [ ] Optional: with the tombstone holding the only stone in the base, try to build something that needs stone. **Expected:** the build reports the stone as missing (or too far), and the tombstone's stone is untouched — it is not counted as build stock.

## Evidence to return

- Complete `BepInEx/LogOutput.log` covering the sequence.
- Whether the tombstone order stayed exactly as-died through open, close, and the nearby Quick Stack, and whether the toggle was absent.
- Whether Alt+E targeting the tombstone showed the gravestone message and moved nothing, and whether deposits matching the tombstone's contents went elsewhere.
- Whether the ordinary chest stayed unsorted on open, sorted on close with the toggle on, and stayed unsorted on close with the toggle off.
- Whether the mod loaded on Valheim 1.0.31 with no "disabled for safety" message, and whether the "Quick Grab Materials" hint showed in the build menu.

## Rollback

- **Rollback version:** Stackmaster **1.4.4**, followed by a **full Valheim restart**.
