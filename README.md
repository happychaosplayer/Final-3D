# GDIM 31 Final: 3D
## Devlogs
### Milestone 1
A technical problem that I had was when I was in the OnTriggerEnter method inside the Katamari class. I had successfully created an instance of the Collectable class so that we can detect whether or not the component existed in the parameters of my if statement using != null. However, inside the if statement, I was trying to call SetSpherePosition() before adding the Collectable to our list of hit objects using .Add for my List instance variable called _katamariCollection. This created a bug where SetSpherePosition would be called where the new collectable was not added and thus the collectable would not be updated, meaning the item would not get added and have an updated transform.position.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
Report 1's game was very polished in terms of fundamentals as you could move around with an idle, walking, and jumping animation alongside playing the Katamari game. The environment was centered around an open area of items and houses enclosed by stone mountains and a dirt path on the interior of it. My best piece of advice for him is that sometimes when you hit an obstacle the ball drops all the items extremely fast as if hitting the same obstacle several times in a second.

#### Report 2
Report 2's game very similar in terms of fundamentals as well, but also included a more abundant amount of gameObjects, both interactable and not. The player's animations were unique in that they were very distinguishable from each other. The movement and NavMesh also feel very smooth because of this environment that you and the NPC get to move around. My best piece of advise for Report 2 is to try and fix the Katamari rotating in weird ways sometimes.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Ground textures and skybox](https://assetstore.unity.com/packages/3d/environments/landscapes/mountain-stylized-fantasy-environment-307488)
- [Quirky animals and animations](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Building and RPG objects](https://assetstore.unity.com/packages/3d/environments/landscapes/rpg-poly-pack-lite-148410)
- [Dust cloud texture](https://assetstore.unity.com/packages/vfx/particles/fire-explosions/free-stylized-smoke-effects-pack-226406)
- [Sound effects](https://assetstore.unity.com/packages/audio/sound-fx/rpg-essentials-sound-effects-free-227708)
- [Jazz music](https://freesound.org/people/Mrthenoronha/sounds/518918/)