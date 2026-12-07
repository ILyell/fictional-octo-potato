This is a small rough draft of a isometric turnbased RPG. It is heavly based off DnD rpgs such as Bauldur's Gate, and it designed as a 4 party tactical game. 

Currently in progress, only the inventory, party and movement systems are currently working.

### Architecture 

The main architecture revolves around a set of top level, singleton controllers. These controllers are designed to control the main game systems, such as the party composition, and tracking combat rounds. 

All other pieces, such as items, players, enemies and interactables are handled through an observer pattern utilizing c# actions, to inform relevant entities when things have occured. 

An example of this is how stats are updated and calculated. When an item is equiped in a certain slot, that item is first removed from the general invetory, added to the equiped item slot, and then an event is fired to a stats component on the entity, in this case the player, that calculates the current set of stats, and then fires an event to update the UI.

The map is designed as a gridbased isometric game, with verticality. It creates a grid for each level in the map, and uses an AStar system to navigate between the levels. Objects such as stairs, are given a script type that allows them to function as path ways between each grid level, while floors and walls act as expected on each level.
