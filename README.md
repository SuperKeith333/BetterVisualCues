# BetterVisualCues

A mod for adding animations to items

***First Aid Kit***

![First Aid Kit](https://raw.githubusercontent.com/SuperKeith333/BetterVisualCueShowCase/main/First%20Aid%20Kit.gif)

***Lollipop***

![Lolipop](https://raw.githubusercontent.com/SuperKeith333/BetterVisualCueShowCase/main/lollipop.gif)

***Anti-Zooka***

![Anti-Zooka](https://raw.githubusercontent.com/SuperKeith333/BetterVisualCueShowCase/main/3527290_4.jpg)

> I AM NOT AN ANIMATOR, this is the best I could do without adding new fully fleshed out animations

### Supported Items

The following items currently have visual support:

| Item | Animation |
| --- | ---|
| Airline Food | Eat Animations |
| Aloevera | Use Animations |
| Ancient Idol | Idle Pulse (can be disabled in config) |
| Rope Cannons | Use Animations |
| Rope Spools | State Changes (changes based on how much is left) |
| Anti-Zooka | New Model & Indicator for Uses Left |
| Antidote | Drink Animations |
| Backpack & Fannypack | Use Animations |
| Balloon & Balloon Bunch | Use Animations |
| Bandages | Use Animations |
| Lolipop | Eat Animations |
| All Clusterberries | Eat Animations |
| All Berrynanas | Eat Animations |
| All Shroomberries | Eat Animations |
| All Mushrooms (besides Weird Shroom) | Eat Animations |
| Coconut Half | Eat Animations |
| Bird | Eat Animations |
| Cure All | Drink Animations & State Changes |
| Cursed Skull | Idle Pulse (can be disabled in config) |
| Eggs (Yolk) | Eat Animations |
| Energy Drink | Drink Animations |
| First Aid Kit | Use Animations |
| Frog Legs | Eat Animations |
| All Prickleberries | Eat Animations |
| Granola Bar | Eat Animations |
| All Crispberries | Eat Animations |
| All Kingberries | Eat Animations |
| Honeycomb | Eat Animations |
| All Hot Dogs | Eat Animations |
| Mandrake & Medicinal Root | Eat Animations |
| Marshmallow | Eat Animations |
| Napberry | Eat Animations |
| All Winterberries | Eat Animations |
| Pandora's Lunchbox | Use Animations |
| Scorchberry | Eat Animations |
| Sports Drink | Drink Animations |
| Trail Mix | Eat Animations |

<details>
<summary>Custom Animations</summary>

All Animations are stored in assets/animations as json files and can be edited while the game is running

The default key for reloading is End, this can be changed in [ModConfig](https://thunderstore.io/c/peak/p/PEAKModding/ModConfig/)

**The following are required for any animations to work**
- ItemName
- Objects (Can be Empty)
- ThirdPersonUseAnim (Usually 'A_Scout_Use_Item')
- Every Action Parameter when calling an action like 'SetMesh' (With the exception of 'SetOriginalMesh' with an optional Tag)

Lollipop.json is a good starting point for most animations, use that as the base

**Valid Animation Actions**
| Action Name | Parameters | 
| --- | --- |
| ClearMaterials | Object(string) |
| SetMaterialSlot | Object(string), Slot(int), Material(string) |
| SetRandomPosition | Object(string), MaxOffset(float) |
| SetObjectPosition | Object(string), X(float), Y(float), Z(float) |
| SetObjectRotation | Object(string), X(float), Y(float), Z(float) |
| SetObjectActive | Object(string), Enabled(bool) |
| SetOriginalMesh, SetOriginalSkinnedMesh | Object(string), Tag(string, optional) |
| SetMesh, SetSkinnedMesh | Object(string),  Mesh(string), RootBone(string, not used in SetMesh) |
| LoadMaterial | Item(string, name of item in Peak's files),  Material(string, exact name of material) |

To load new meshes you must create an assetbundle in unity and package every model without their materials (Mesh->Materials->Material Creation Mode->None). Then a mod with BetterVisualCues as a dependency can call 

```csharp
MeshRegistry.LoadMeshes("assets/");
```

with the name of the assetbundle after the / on startup

To create an animation without the traditional actions you must create an AnimationOverride class on startup

```csharp
public class AntiZookaCodeOverride : BaseCodeOverride
{

}
```

To access specific actions you can override
- Created(string ItemName, Item item)
- BeingUsed(string ItemName, Item item, float progress)
- UsedFinished(string ItemName, Item item)
- SecondaryUsedFinished(string ItemName, Item item)
- UseCanceled(string ItemName, Item item)
- ItemDataUpdated(string ItemName, ItemInstanceData instanceData, Item item)

To register the override call

```csharp
AnimationHandler.registerCodeOverride("Anti-Zooka", new AntiZookaCodeOverride());
```

Replacing the 1st parameter wit the name and the second with the OverrideClass. To use it add

```json
"CodeOverride": "Anti-Zooka"
```

Replacing the name to match your override
</details>

## Feedback & Bug Reports

Found a bug or have an idea for a new visual effect?

Feel free to open an issue on the GitHub repository or dm me at @superkeithvr