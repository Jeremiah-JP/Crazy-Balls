# Crazy Balls

Open `Assets/Scenes/Level 1.unity` and press Play. The three numbered scenes form one run.

## How to play

- Start with six balls and $4. Buy a green ×2 gate for $4. Drag its middle to move it, or drag either end to turn it.
- On a turquoise obstacle, drag the central cross to move the piece and drag its rim to rotate it. A blue-violet piece with a round pin turns about its center. Gray obstacles are fixed. Select any adjustable piece to use Q/E or the turn buttons.
- Launch releases the ball supply in the marked direction and locks the layout. Each gate doubles an incoming ball once. Balls rebound off the actual edges of the triangles and stars.
- A gold target displays its remaining health. Each hit consumes one ball and one health. Balls that reach the red drain disappear. The existing ball lifetime also ends stray shots.
- Clearing the last target immediately banks all active and queued balls and awards $4. Unspent funds carry forward. Retry restores the resources and layout from entry into that level. A clear with zero survivors offers Retry so the player can bring balls forward. Restart run returns to Level 1 with six balls and $4.

## Level design and example routes

| Level | Puzzle | Example setup |
| --- | --- | --- |
| 1 · Wedge Shot | An 8-health target sits high behind a fixed triangle. | Double the stream before the loose wedge. Slide the wedge into the stream and tilt its long face upward to bank over the guard. |
| 2 · Star Bank | The 6-health target sits below the incoming lane, back toward the launcher. | Put the gates before the star, then turn the pinned star until a face sends balls back down the board. Two left turns from its initial angle work. |
| 3 · The Fork | A fixed star divides the approach to two 3-health targets. | Place the narrow gate first and the wide gate second. Use the movable wedge for the upper bank and adjust the pinned triangle for the lower lane. |

The numbered scenes share the existing launcher, balls, physics materials and gate shop. The two bumper silhouettes are defined in `Assets/Sprites`.
