# Crazy Balls

Open `Assets/Scenes/Level 1.unity` and press Play to start the three-level campaign with 20 balls and $4.

## How to play

- The mint arrow at the shooter's muzzle shows its initial firing direction. The count below the shooter shows how many balls are queued.
- Spend $4 on a ×2 gate. Drag the middle to move it or an end to rotate it. A ball splits each time its center crosses the face, in either direction. Route balls away from the gate and back through it to build a chain.
- Spend $2 on the splitter to alternate incoming balls between two exits 90° apart. Drag its center to move it and its rim to rotate both exits together. The first ball uses the counterclockwise outlet on each run.
- Before launch, drag either pale tip of the bronze rail to rotate it around its fixed center. During a run, ball hits push the plate along the chosen angle. Ending a test returns the plate to its starting point and preserves the rail angle.
- Drag a turquoise obstacle by its center to move it or by its rim to turn it. Pinned reflectors rotate around their centers. Gray bumpers are fixed during setup.
- **Test Run** rehearses the current layout. When it ends, the board shows the outcome and restores balls, targets and breakaway blocks. Purchased gates, placement, angles and available funds carry over to your next attempt. You can test as often as you like. During a test, **End Test** immediately returns to setup with your purchases and placement intact.
- **Launch** commits the shot and locks the layout. Each hit on a pink core consumes one ball. The bottom drain consumes balls. Spend $3 to place a Fire Gate. Passing through any orange Fire Gate gives five seconds of double damage to numbered blocks and cores (2 HP per hit). Another pass refreshes the timer. Multiplied balls inherit the remaining burn time. Ordinary hits deal 1 damage.
- Clearing the last target banks the remaining balls and grants $4 plus the marked value of each broken gold brick. Gold bricks bounce balls like other numbered bricks. Test Run previews the bonus. A restart restores the entry balance. During a launch, **Restart Level** reloads the current level with the balls, funds and layout it started with. **Retry** does the same from the results screen. If a clear leaves zero balls before the final level, retry to carry some forward.

## Campaign

| Level | Core health | Direct route | Bonus route |
| --- | --- | --- | --- |
| 1 · Wedge Shot | 10 | Lift the right tip of the bronze rail to roughly 28°. The stream pushes the slider and banks toward the core. | A shallower rail near 24° sends more shots into the gold pockets. |
| 2 · Star Bank | 10 | Turn a white star tip about 10° clockwise. Alternatively, leave the star alone and move the upright turquoise bar just to the right of the fire gate, across the incoming stream. | Turn the star about 16° counterclockwise and move the upper-left ×2 into midfield between the fire gate and the star for extra balls. A smaller counterclockwise turn of about 12° can break both gold bricks. |
| 3 · The Fork | 6 each | Slide the purple fork right, toward the rotating triangle. Its two exits feed the upper and lower cores. | Lower the free ×2 across the incoming stream, then set the fork nearer the middle. The extra balls can break the upper gold brick and still reach both cores. |

Each board has five numbered breakaway blocks, including one gold brick worth $1 and one worth $2. Destroying gold is optional. All three direct routes work without buying a gate, including in a continuous campaign with the balls carried from the previous board.

## Build a level

1. Open `Assets/Scenes/Level Builder.unity`. Use **File → Save As** to name your level. The template includes boundaries, bottom drain, shop, controls, results and a playable example.
2. Drag pieces from `Assets/Prefabs/Level Builder` into Scene view. Use Unity's ordinary Move, Rotate and Scale tools. Keep one **Shooter** in the scene. To replace it, delete the example and drop in the prefab. Rotate it on Z in Edit Mode to set the firing direction. Entering Play Mode locks that heading, including during setup.
3. Select the **Shooter** and adjust **Launcher → Starting Balls** in the Inspector. Select each **Numbered Target** and adjust **Goal → Target Health**. Both values have sliders and numeric inputs. Active targets and a replacement shooter are found when play starts.
4. Choose **Fixed Triangle**, **Movable Triangle** or **Pinned Star** to determine what the player can change during setup. The center grip marks pieces that can move, and pale tip markers mark pieces that can turn. Select the **Rail Bumper** root in Edit Mode. The **Rail Bumper (Script) → Movement** fields control distance per hit and slide speed. Move or rotate the root to position the entire track. **90 Degree Splitter**, **Fire Gate** and **Double Gate** each add a free routing piece to the starting board. Purchased gates use the existing shop.
5. On a **Breakaway Block**, set **Health** for durability and **Cash Reward** for its bonus on clear. Duplicate a gold block from a campaign scene to reuse its colors.
6. Save and press Play. **Play again** and **Retry** reload this standalone board with its own starting resources.
