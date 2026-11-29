# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
I ran into this one problem i had while I was jumping. At first in Player I set _isGrounded to true in OnCollisionEnter2D whenever the cat touched anything tagged Ground, and then set it false when you jump. But if you walked off the edge of a shelf you never jumped so _isGrounded stayed true and you could jump in mid air while falling. also the shelves are tagged Ground so if you hit the side of one while in the air it counted as landing and you got another jump.

For the the falling one i added OnCollisionExit2D so when the cat leaves something tagged Ground it sets _isGrounded to false. for the side of the shelf thing i looked at the collision contact normal with collision.GetContact(0).normal.y and only count it as grounded if its more than 0.5. So you'll land on top of it and not the side. i tested it by walking off every shelf and spamming W and jumping into the sides of the shelves and it seemed to work.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Played well, the level looked nice and kicking stuff felt good. Only thing is the explosions were super loud. No other bugs found though.

#### Report 2
jumps felt a bit strange, collision and placement of the walls felt weird some areas you couldnt jump properly through.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)