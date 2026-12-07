# Crazy Balls

Open `Assets/Scenes/Level 1.unity` and press Play to start the three-level campaign with 20 balls and $4.

## How to play

- The mint arrow at the shooter's muzzle shows its initial firing direction. The count below the shooter shows how many balls are queued.
- Spend $4 on a ×2 gate. Drag the middle to move it or an end to rotate it. A ball splits each time its center crosses the face, in either direction. Route balls away from the gate and back through it to build a chain.
- Spend $2 on the splitter to alternate incoming balls between two exits 90° apart. Drag its center to move it and its rim to rotate both exits together. The first ball uses the counterclockwise outlet on each run.
- Balls push the bronze rail bumper along its track. Hits from opposite sides push it toward opposite stops. Test Run restores its original position.
- Drag a turquoise obstacle by its center to move it or by its rim to turn it. Pinned reflectors rotate around their centers. Gray bumpers are fixed during setup.
- **Test Run** rehearses the current layout. When it ends, the board shows the outcome and restores balls, targets and breakaway blocks. Purchased gates, placement, angles and available funds carry over to your next attempt. You can test as often as you like.
- **Launch** commits the shot and locks the layout. Each hit on a pink core consumes one ball. The bottom drain consumes balls. Spend $3 to place a Fire Gate. Passing through any orange Fire Gate gives five seconds of double damage to numbered blocks and cores (2 HP per hit). Another pass refreshes the timer. Multiplied balls inherit the remaining burn time. Ordinary hits deal 1 damage.
- Clearing the last target banks the remaining balls and grants $4. Retry restores the resources from the start of the current level. If a clear leaves zero balls before the final level, retry to carry some forward.

## Campaign

| Level | Target health | Example route |
| --- | --- | --- |
| 1 · Wedge Shot | 24 | Buy a gate and move it across the starting stream. Turn the loose triangle to about 8° and slide its center near (−1.3, −0.4) for an upward bank. |
| 2 · Star Bank | 16 | Put both gates before the pinned star and turn the star to about 48° to bank back toward the target. |
| 3 · The Fork | 8 each | Split the stream before the center star. Use the movable wedge for the upper route and the pinned triangle for the lower route. |

## Build a level

1. Open `Assets/Scenes/Level Builder.unity`. Use **File → Save As** to name your level. The template includes boundaries, bottom drain, shop, controls, results and a playable example.
2. Drag pieces from `Assets/Prefabs/Level Builder` into Scene view. Use Unity's ordinary Move, Rotate and Scale tools. Keep one **Shooter** in the scene. To replace it, delete the example and drop in the prefab. Rotate it on Z in Edit Mode to set the firing direction. Entering Play Mode locks that heading, including during setup.
3. Select the **Shooter** and adjust **Launcher → Starting Balls** in the Inspector. Select each **Numbered Target** and adjust **Goal → Target Health**. Both values have sliders and numeric inputs. Active targets and a replacement shooter are found when play starts.
4. Choose **Fixed Triangle**, **Movable Triangle** or **Pinned Star** to determine what the player can change during setup. The center grip marks pieces that can move, and pale tip markers mark pieces that can turn. Select the **Rail Bumper** root in Edit Mode. The **Rail Bumper (Script) → Movement** fields control distance per hit and slide speed. Move or rotate the root to position the entire track. **90 Degree Splitter**, **Fire Gate** and **Double Gate** each add a free routing piece to the starting board. Purchased gates use the existing shop.
5. Save and press Play. **Play again** and **Retry** reload this standalone board with its own starting resources.
