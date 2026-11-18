# Stackmaster 1.4.5 gravestone exclusion live test checklist

Local test candidate only. It is not release-approved. It adds one product rule on top of 1.4.4: a player gravestone (tombstone) is never sorted and never used as storage — not on open, not on close, not after a Quick Stack deposit, never as a deposit destination, and never as build/craft stock. It shows no auto-sort toggle. Ordinary chests are unchanged.

## Setup

- [ ] Remove or disable 1.4.4, install only `JStack424-Stackmaster-1.4.5.zip`, and fully restart Valheim. **Expected:** the log says `Stackmaster 1.4.5 loading`; no compatibility-gate error appears.
- [ ] Fill your inventory with a deliberately unsorted mix before dying: a few partial stacks and single items in scrambled slots (for example stone, wood, and food in random order, not grouped). Note the exact slot order, or take a screenshot. Keep the BepInEx log for the whole sequence.

## The gravestone sequence

- [ ] Die, respawn, and walk back to your tombstone. **Expected:** the tombstone is there with everything you died with; nothing is missing.
- [ ] Open the tombstone. **Expected:** its contents sit in exactly the order you died with — nothing has been rearranged into sorted order. There is **no "Auto-sort chest" toggle** on the tombstone panel.
- [ ] Close the tombstone without taking anything, then open it again. **Expected:** the order is still exactly as you died with it — closing did not sort it either.
- [ ] Take everything back from the tombstone. **Expected:** you get every item back, nothing lost or duplicated, and your inventory holds them.

## Regression: ordinary chests still sort

- [ ] Open an ordinary chest with unsorted contents. **Expected:** it still auto-sorts on open exactly as before, and the "Auto-sort chest" toggle is still there.
- [ ] With your (now empty) tombstone still standing in the same base, Alt+E while looking at an ordinary chest to deposit a few items that do **not** match anything in the tombstone (for example wood into the wood chest). **Expected:** deposits land in the ordinary chest as usual. Open the tombstone afterward and confirm its stacks are in the same order and quantities as before — it was never re-sorted after the deposit.

## Deposit blocking: the tombstone never receives items

- [ ] With the tombstone open, press Alt+E. **Expected:** a top-left message says gravestones are never used as storage, and nothing moves anywhere — your carried items stay put.
- [ ] With the tombstone closed, look at it and press Alt+E. **Expected:** the same message, and nothing moves.
- [ ] Put a few stone in the tombstone's way: carry stone while the tombstone holds stone, then Alt+E while looking at an ordinary chest that also holds stone. **Expected:** the stone goes to the ordinary chest (or stays carried if no ordinary chest matches) — never into the tombstone. Open the tombstone afterward and confirm its stone stack is unchanged.
- [ ] Optional: with the tombstone holding the only stone in the base, try to build something that needs stone. **Expected:** the build reports the stone as missing (or too far), and the tombstone's stone is untouched — it is not counted as build stock.

## Evidence to return

- Complete `BepInEx/LogOutput.log` covering the sequence.
- Whether the tombstone order stayed exactly as-died through open, close, and the nearby Quick Stack, and whether the toggle was absent.
- Whether Alt+E targeting the tombstone showed the gravestone message and moved nothing, and whether deposits matching the tombstone's contents went elsewhere.
- Whether the ordinary chest still sorted normally.

## Rollback

- **Rollback version:** Stackmaster **1.4.4**, followed by a **full Valheim restart**.
