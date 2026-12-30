# MenuSkitModule — the television behind the main menu

Read the [root AGENTS.md](../../../../AGENTS.md) first (game, rules, module map). Change this module's description
here, not in the root file.

**Status (2026-12-27): four programmes, each one reworked.** The
first set of skits (players flying past, a van, a black hole) was thrown away: only the television was liked.

## What it does
A television stands behind the menu, right of the buttons, and shows static. A click on it hits it: it is pushed back, swells, shakes, the
screen goes black and opens again with a random programme. When the programme is over, static comes back; a click during a
programme hits the set and changes to another one. (Until 2026-12-27 the television flew up from the backdrop by itself every 12-25 s.)
`GameResources/Prefabs/MenuSkits` stands in `MenuScene` at the pose of `MenuBackdrop/Camera`; everything in
a skit is placed in that camera's space (move both when the shot changes).
- `MenuTelevisionClick`: a left click whose ray meets the television's body (`_body`, a box without the antenna) and no window.
- `MenuSkitStage` plays one skit at a time, picked at random by the slot's weight, never the same twice in a row. `StandingTelevision`
  (material `MenuTelevisionStatic`) is hidden while a skit plays: every skit brings its own television, which begins and ends exactly in
  the standing one's place (0.6, 0.02, 1.15, facing the camera). Moving the place means baking the skits' motions again.
- `MenuTelevisionMotion` adds the slow sway and the shake of a hit (`TelevisionWobble`, its numbers are on the prefab) to whichever television
  is shown, after the timeline has placed it, so both go on through a swap. The motions in the timelines hold no sway.
- A skit plays the `_span` of its timeline: from just before the screen is switched on until static has covered the picture.
- `MenuSkitKeys`: the digit keys (numpad too) play the skit of that number, for judging them. Only in the editor and in
  development builds, not while the address is typed. The menu has no debug window, so this is not a debug action.
- Heroes wear random suit and skin colours of the customization palette, everybody in one skit another suit;
  `MenuSkitActor`'s twin (the same hero on the screen and out of it) wears the same.

| Key | Programme |
|---|---|
| 1 TvDisco | three dancers on a lit floor: a dance, the lead's break dance while the others clap, all three in step, a last pose with an arm up; the television sways to the beat |
| 2 TvShop | an advert of the drill: the seller shows the goods, swings at the price board, smashes it with both hands and the price drops, 999, 499, "OK, TAKE IT"; he dances and offers the drill |
| 3 TvMenu | the menu itself on the screen, a television within a television, closer and closer; a cursor strolls over its buttons and clicks Exit, and the set goes off |
| 4 TvBreakOut | he notices us, knocks, the glass turns out to be soft, he puts a hand through it, takes a run, sticks in the screen to the waist, wriggles out and flies away |

## How a skit is made
A prefab `MenuSkit<N>_<Name>` with a Timeline (`Timelines/`): one motion clip for all objects (`Motions/`), the heroes' humanoid
clips, activation tracks. What the screen shows is a small set (`Studio`) under the skit, far from the backdrop, filmed by its
own camera into a render texture (`Textures/MenuTelevision`, 1024x768, the 4:3 of the screen).
The television is `Prefabs/MenuTelevision` (since 2026-12-27 the Moonlight Deluxe 1959, before it the dive's Moonlight 1956 prop
with a made up screen laid over its glass): the cabinet, two knobs and the `Screen`, the model's own mesh of the tube with 4:3
UVs, which carries the picture through the shader `MenuSkits/Television Screen` (`_Power`, `_Noise` are animated; the material's
own `_Power` is 0, so a television nobody animates is off). `MenuBackdrop`'s nearest television and DioramaModule's moat (with a material of its own) use the same prefab; the far ones and
the dive keep the old prop. Meshes, textures and the body's material are in
`Assets/Global/Packages/PLX/Props02/Television/Moonlight1959` (the pack's installer, FBX, own CRT shader and Built-in variant were left out).
The screen's shader draws an old tube: scan lines, colour stripes, a rolling bar, bursts of tearing, a ghost, colour
fringes, halation (from the texture's mip levels, so the texture keeps them) and the glass. Its numbers are on
`Materials/MenuTelevisionScreen`, shared by all programmes. Lines finer than a pixel fade out instead of shimmering.
The disco and the advert carry their channel's logo in the top right corner (since 2026-12-27: MOON MUSIC and MOON SHOP, `Textures/ChannelLogo*`);
the menu and the runaway have none. The screen's shader lays it into the picture (`_Logo`, `_LogoShown`, `_LogoPlace`), so it gets the tears and the
lines too. A programme with a logo has its own variant of the screen's material (`Materials/MenuTelevisionScreenMoonMusic`, `...MoonShop`); all other
numbers come from `MenuTelevisionScreen`. Keep that corner of a shot free of texts (the advert's swing is filmed from further back for that).
What a programme does with the television (a bob to the beat, a throw) is a baked spring motion.

## The disco's set (programme 1, the first one reworked)
- `MenuSkitStudioCamera` on its cameras: while it films, the menu's daylight is off and the ambient light is its own, so only the
  studio's lamps light the dancers (a warm key, a violet fill, a pink and a blue lamp behind that pulse on the beat).
- The wall of lamps, the floor, the mirror ball and the beams are shaders (`MenuDisco*`, `MenuMirrorBall`, `MenuLightBeam`); the
  timeline drives the wall's and the floor's `_Beat` (120 beats a minute).
- The reflection in the floor is a second set of dancers and a second wall upside down under the half clear floor;
  `MenuSkitReflection` copies every bone of a dancer to its reflection each frame.
- The dancers are active ragdolls (`Prefabs/MenuSkitDancerLead`, a variant of `MenuSkitDancer`: the `Hero` of `DummyPlayer` with the
  player's baked limbs at scale 1 and only the ActiveRagdollModule parts a body needs). The dances play from
  `Animators/MenuSkitDancerLead` and `MenuSkitDancerBackup` (the sampler evaluates the animator itself, a timeline track would
  take it away).
- `MenuSkitDancerFollower` carries the hips exactly along the animation and gives every other limb a share of the speed it
  is missing (less toward the hands), so it trails without snapping. The player's own followers beat the break dance against the floor
  and flipped limbs. The hips are driven by speed with a mass of 500 (a kinematic move is cancelled by the pose sampler, which writes
  the bones back: they stood still and then jumped); joints have no limits and no drives, the colliders are off. The legs are bones exactly in
  the animation (`MenuSkitAnimatedLegs`), so the feet do not slide. The two at the sides are made the same way since 2026-12-27
  (they stood on soft legs, slid and danced each on their own).
- `MenuSkitDancerCuts` changes the dances at the cameras' cuts (4.4 and 8.4 s, 0.05 s ahead, under the burst of noise): the
  body stands in the new pose at once; the keys of the dancers' places jump at the same time. Change the times together with the cameras.
- `Clips/DiscoFlair` is the way down into the flair and three rounds of it in one clip; `DiscoClap` and `DiscoPoint` are written by
  hand on the beat (see "Clips written by hand").
- `MenuSkitUpright` on the studio: the skit is turned like the menu's camera, the ragdolls need the world's up. The studio's
  `Ground` is their floor.
- The light the screen throws on the television's body changes its colour every two beats.

## The advert's set (programme 2, reworked 2026-12-27)
- Five shots with cuts: the studio, the drill, the swing (hits at 6.62 s), the smash (9.13 s), the dance. A burst of noise hides
  each cut. The camera and the television do **not** jolt on a slap (they did, and it looked like a fault); the hit is shown by
  the board, which swings on its rods (a baked damped swing), and by its lamps.
- The seller is `MenuSkitDancerLead` with `Animators/MenuSkitSeller`; `MenuSkitDancerCuts` starts each shot's state. His clips
  `SellerTalk`, `SellerSwing`, `SellerSmash`, `SellerOffer` (and `SellerDance`, a copy of the pack's hip hop) are written by hand: a wind-up, the hit, a follow-through and a look at the result.
  The board's swing, its flash and the price change stand on the times of the hits: move them together with the clips.
- `MenuShopWall`, `MenuShopFloor`, `MenuShopBoard` are shaders, the timeline drives their `_Beat` and the board's `_Flash`; the reflection in the floor
  works as in the disco. Lit by lamps only (`MenuSkitStudioCamera`).

## Clips written by hand
The `Disco*` and `Seller*` clips are humanoid muscle curves over the first pose of the pack's idle. The body leans, turns and
crouches through the root curves, and the feet stay where they stand: the foot goals are counted back from the body, and the
animator states have Foot IK on. Without Foot IK the feet swing with the body.
The hero's hands are big and his arms long: a pose with a hand on the hip or an arm across the chest sinks into the body. In the
`Seller*` clips the arms were moved out frame by frame until no vertex of a hand or a forearm was inside the trunk, the legs or the
head (they were up to 17 cm deep). The seller's limbs follow the animation closer than the dancers' (`MenuSkitDancerFollower`:
0.8 / 0.65 / 20 against 0.5 / 0.25 / 12), or the lag puts the arms back inside.
The seller stands closer to the camera than the price board while he points at the drill (`Talk`, `Offer`): his arm passes in
front of the board, not through it.

## The menu inside the menu (programme 3, reworked 2026-12-27)
- Its camera films the television its own picture is shown on. The screen is brighter than the picture it gets, so every pass
  through the camera made it brighter again, up to a white glare once the set was close. `MenuSkitSelfFilmingCamera` sets the
  global `_MenuSkitScreenFilmed` while it draws, and `MenuTelevisionScreen` then gives back a little less than it got.
- The buttons, the title and the cursor are a copy in the studio (an overlay camera on top of the filming one), not the real
  window: a button moved or renamed in `MenuWindow` is changed here by hand.

## The runaway (programme 4, reworked 2026-12-27)
- The screen is a real window: `MenuSkitWindowCamera` films the studio from where the player's camera looks through the glass,
  with the glass as the edges of the picture (off-centre projection, near plane on the glass), on every frame, so this studio
  has no `MenuSkitCameraRate`. `Glass` (in the television, scaled .42) and `Pane` (in the studio) are the same place.
- One body: a ragdoll (`Animators/MenuSkitRunaway`, poses in `Clips/Runaway*`) in the living room (`MenuRoomWall`, `MenuRoomFloor`) and
  its copy at the television, which repeats every bone (`MenuSkitReflection`). The picture shows only what is behind the glass;
  the copy's shader (`MenuHeroThroughGlass`, materials `Glass_*`) cuts off everything behind it (`_MenuSkitGlassPlane`). Measured in
  Play: the two bodies meet on the glass within 0.03 px.
- He turns with a real turn clip and walks and runs at the clips' own speed: the keys of his root follow the path the planted
  foot of the animator gives, so a foot stays where it steps. After a change of the clips, their speeds or the transitions of
  `MenuSkitRunaway` those keys must be made again, or he slides.
- His legs are not limbs of the ragdoll but bones exactly in the animation (`MenuSkitAnimatedLegs`): soft legs trailed behind the
  steps and slid. The upper body is still the ragdoll.
- He stands close to the glass while he knocks and reaches, with his feet behind it: the floor is lower than the screen's edge.
- He comes out over the lower edge of the screen as over a window sill (from 10.7 s to 14.6 s): dives in up to the waist, hangs, puts both
  hands on the frame, pushes twice and slips back, gets out on the third push. `MenuSkitHandGrip` (on the copy, which has no
  physics) keeps the wrists on `GripLeft` / `GripRight` by bending the arms, so the body moves between fixed hands; its weights are
  keyed by the timeline. The television tips forward under his weight.
- Where he goes through the glass, both glow: `MenuSkitGlassContact` draws the slice of his body by the glass into a small picture
  on every frame (`MenuGlassSlice`), only around the places where one of his bones crosses it: his meshes have holes. The screen's shader makes a halo of that shape (`_ContactColor`), the copy's shader lights the
  same edge (`_EdgeLight`). The brightness is the component's `_glow`, keyed by the timeline; 0 in the other programmes.
- `MenuTelevisionScreen` draws rings on the glass from a touched place (`_RippleX`, `_RippleY`, `_RippleAge`, `_RippleForce`), keyed by the
  timeline; other programmes leave the force at 0. The television jerks only when he knocks, dives or wriggles.

## Frame time
Measured 2026-12-27 in the editor (RTX 4060, 2219x1248, medians of alternated variants): the menu 5.6 ms, the disco 7.0 ms; the
studio's camera drawn on every frame made it 8.4 ms. So `MenuSkitCameraRate` films the programmes 30 times a second (all but the runaway). The ragdolls cost
about 0.65 ms. After the dances were reworked, the same day: the menu with static 6.3 ms, the disco 7.7 ms, the advert 7.2 ms. Drawing the backdrop's far rocks instanced (1145 draw calls down to 459) made the frame 1.7 ms slower and was
taken out again. The first show after the assets were rebuilt froze for 3.6 s once; the first show in a later Play took a
39 ms frame. The first show in a build is not checked.

## Tests
`Features.MenuSkitModule.Editor.Tests`: the random pick (weights, never the last one), the shake of a hit (it moves at
once, comes to rest, stays small under many clicks).
