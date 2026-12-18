using System.Collections;
using System.Linq;
using BetterVisualCues;
using HarmonyLib;
using Newtonsoft.Json;
using UnityEngine;
using Zorro.Core;

[HarmonyPatch(typeof(BackpackWheel))]
public static class BackpackAnimation
{
    [HarmonyPatch(nameof(BackpackWheel.Hover))]
    [HarmonyPrefix]
    public static void HoverPatch(BackpackWheelSlice.SliceData sliceData, BackpackWheel __instance)
    {
        if (sliceData!.isBackpackWear || sliceData!.isJetpackFuelSlice)
            return;
        ItemSlot itemSlot = __instance.backpack.GetData().itemSlots[sliceData!.slotID];
        if (itemSlot.IsEmpty() && (bool)Character.localCharacter.data.currentItem)
        {
            if ((bool)Character.localCharacter.data.currentItem)
            {
                CreateStashVisualCue(ref __instance.backpack, sliceData!.slotID);
                MoveSlotUp(__instance.backpack.GetVisuals(), sliceData!.slotID);

                BackpackVisualCueData data = new BackpackVisualCueData
                {
                    id = __instance.backpack.GetItemInstanceData().guid,
                    slotID = sliceData!.slotID,
                };
                SteamComms.SendEvent(
                    VisualCueEventType.START_BACKPACK_VISUAL_CUE,
                    JsonConvert.SerializeObject(data),
                    Photon.Realtime.ReceiverGroup.Others
                );
            }
        }
        else
        {
            Item prefab = itemSlot.prefab;
            if (prefab != null)
            {
                MoveSlotUp(__instance.backpack.GetVisuals(), sliceData!.slotID);

                BackpackVisualCueData data = new BackpackVisualCueData
                {
                    id = __instance.backpack.GetItemInstanceData().guid,
                    slotID = sliceData!.slotID,
                };
                SteamComms.SendEvent(
                    VisualCueEventType.START_BACKPACK_VISUAL_CUE,
                    JsonConvert.SerializeObject(data),
                    Photon.Realtime.ReceiverGroup.Others
                );
            }
        }
    }

    [HarmonyPatch(nameof(BackpackWheel.Dehover))]
    [HarmonyPrefix]
    public static void DeHoverPatch(
        BackpackWheelSlice.SliceData sliceData,
        BackpackWheel __instance
    )
    {
        if (sliceData!.isBackpackWear || sliceData!.isJetpackFuelSlice)
            return;
        ItemSlot itemSlot = __instance.backpack.GetData().itemSlots[sliceData!.slotID];
        if (itemSlot.IsEmpty() && (bool)Character.localCharacter.data.currentItem)
        {
            if ((bool)Character.localCharacter.data.currentItem)
            {
                DestroyStashVisualCue();

                MoveSlotDown(__instance.backpack.GetVisuals(), sliceData!.slotID);

                BackpackVisualCueData data = new BackpackVisualCueData
                {
                    id = __instance.backpack.GetItemInstanceData().guid,
                    slotID = sliceData!.slotID,
                };
                SteamComms.SendEvent(
                    VisualCueEventType.STOP_BACKPACK_VISUAL_CUE,
                    JsonConvert.SerializeObject(data),
                    Photon.Realtime.ReceiverGroup.Others
                );
            }
        }
        else
        {
            Item prefab = itemSlot.prefab;
            if (prefab != null)
            {
                MoveSlotDown(__instance.backpack.GetVisuals(), sliceData!.slotID);

                BackpackVisualCueData data = new BackpackVisualCueData
                {
                    id = __instance.backpack.GetItemInstanceData().guid,
                    slotID = sliceData!.slotID,
                };
                SteamComms.SendEvent(
                    VisualCueEventType.STOP_BACKPACK_VISUAL_CUE,
                    JsonConvert.SerializeObject(data),
                    Photon.Realtime.ReceiverGroup.Others
                );
            }
        }
    }

    [HarmonyPatch(nameof(BackpackWheel.Choose))]
    [HarmonyPrefix]
    public static bool ChoosePatch(BackpackWheel __instance)
    {
        if (
            !__instance.chosenSlice.IsSome || !__instance.chosenSlice.Value.backpackReference.exists
        )
        {
            return false;
        }

        bool deletedVisualCue = false;
        if (__instance.chosenSlice.Value.slotID < 4)
        {
            __instance
                .chosenSlice.Value.backpackReference.GetVisuals()
                .TryGetSpawnedItem(__instance.chosenSlice.Value.slotID, out Item visualItem);
            string name = Character.localCharacter.view.OwnerActorNr.ToString();
            if (visualItem != null && visualItem.gameObject.name.Contains(name))
            {
                DestroyStashVisualCue();

                var (b, backpackReference) = visualItem.backpackReference.Value;
                BackpackVisualCueData data = new BackpackVisualCueData
                {
                    id = __instance.backpack.GetItemInstanceData().guid,
                    slotID = b,
                };
                SteamComms.SendEvent(
                    VisualCueEventType.STOP_BACKPACK_VISUAL_CUE,
                    JsonConvert.SerializeObject(data),
                    Photon.Realtime.ReceiverGroup.Others
                );

                deletedVisualCue = true;
            }
        }

        Item item;
        if (__instance.chosenSlice.Value.isBackpackWear)
        {
            if (
                __instance.chosenSlice.Value.backpackReference.TryGetBackpackItem(out var backpack)
                && !backpack.blockInteraction
            )
            {
                backpack.Wear(Character.localCharacter);
            }
        }
        else if (__instance.chosenSlice.Value.isStashSlice)
        {
            __instance.TryStash(__instance.chosenSlice.Value.slotID);

            MoveSlotDown(__instance.backpack.GetVisuals(), __instance.chosenSlice.Value.slotID);

            BackpackVisualCueData data = new BackpackVisualCueData
            {
                id = __instance.backpack.GetItemInstanceData().guid,
                slotID = __instance.chosenSlice.Value.slotID,
            };
            SteamComms.SendEvent(
                VisualCueEventType.STOP_BACKPACK_VISUAL_CUE,
                JsonConvert.SerializeObject(data),
                Photon.Realtime.ReceiverGroup.Others
            );
        }
        else if (__instance.chosenSlice.Value.isJetpackFuelSlice)
        {
            __instance.TryFuel();
        }
        else if (
            __instance
                .chosenSlice.Value.backpackReference.GetVisuals()
                .TryGetSpawnedItem(__instance.chosenSlice.Value.slotID, out item)
            && !deletedVisualCue
        )
        {
            item.Interact(Character.localCharacter);

            MoveSlotDown(__instance.backpack.GetVisuals(), __instance.chosenSlice.Value.slotID);

            BackpackVisualCueData data = new BackpackVisualCueData
            {
                id = __instance.backpack.GetItemInstanceData().guid,
                slotID = __instance.chosenSlice.Value.slotID,
            };
            SteamComms.SendEvent(
                VisualCueEventType.STOP_BACKPACK_VISUAL_CUE,
                JsonConvert.SerializeObject(data),
                Photon.Realtime.ReceiverGroup.Others
            );
        }
        else if ((bool)Character.localCharacter.data.currentItem)
        {
            __instance.TryStash(__instance.chosenSlice.Value.slotID);

            MoveSlotDown(__instance.backpack.GetVisuals(), __instance.chosenSlice.Value.slotID);
        }

        return false;
    }

    public static void CreateStashVisualCue(ref BackpackReference reference, byte slotID)
    {
        GameObject gameObject = GameObject.Instantiate(
            Character.localCharacter.data.currentItem.gameObject,
            new Vector3(0f, -500f, 0f),
            Quaternion.identity
        );
        gameObject.name += $" BackpackVisualCue[{Character.localCharacter.view.Owner}]";

        Item item = gameObject.GetComponent<Item>();
        Transform[] backpackSlots = reference.GetVisuals().backpackSlots;
        item.backpackReference = Optionable<(byte, BackpackReference)>.Some((slotID, reference));
        item.backpackSlotTransform = backpackSlots[slotID];
        item.SetState(ItemState.InBackpack);

        reference.GetVisuals().SetSpawnedBackpackItem(slotID, item);
        reference
            .GetVisuals()
            .visualItems.Add(
                slotID,
                (gameObject, Character.localCharacter.data.currentItem.itemID)
            );
    }

    public static void CreateNetworkedStashVisualCue(
        ref BackpackReference reference,
        byte slotID,
        ref Character character
    )
    {
        GameObject gameObject = GameObject.Instantiate(
            character.data.currentItem.gameObject,
            new Vector3(0f, -500f, 0f),
            Quaternion.identity
        );
        gameObject.name += $" BackpackVisualCue[{character.view.Owner}]";

        Item item = gameObject.GetComponent<Item>();
        Transform[] backpackSlots = reference.GetVisuals().backpackSlots;
        item.backpackReference = Optionable<(byte, BackpackReference)>.Some((slotID, reference));
        item.backpackSlotTransform = backpackSlots[slotID];
        item.SetState(ItemState.InBackpack);

        reference.GetVisuals().SetSpawnedBackpackItem(slotID, item);
        reference
            .GetVisuals()
            .visualItems.Add(slotID, (gameObject, character.data.currentItem.itemID));
    }

    public static void DestroyStashVisualCue()
    {
        GameObject? gameObject = null;
        foreach (
            GameObject obj in GameObject
                .FindObjectsByType<GameObject>(FindObjectsSortMode.None)
                .Where(obj => obj.name.Contains("BackpackVisualCue"))
                .ToArray()
        )
        {
            if (obj.name.Contains(Character.localCharacter.view.OwnerActorNr.ToString()))
            {
                gameObject = obj;
                break;
            }
        }
        if (!gameObject)
            return;

        var (b, backpackReference) = gameObject.GetComponent<Item>().backpackReference.Value;
        backpackReference.GetData().itemSlots[b].EmptyOut();
        GameObject.Destroy(gameObject);
        backpackReference.GetVisuals().visualItems.Remove(b);
    }

    public static void DestroyNetworkedStashVisualCue(ref Character player)
    {
        GameObject? gameObject = null;
        foreach (
            GameObject obj in GameObject
                .FindObjectsByType<GameObject>(FindObjectsSortMode.None)
                .Where(obj => obj.name.Contains("BackpackVisualCue"))
                .ToArray()
        )
        {
            if (obj.name.Contains(player.view.OwnerActorNr.ToString()))
            {
                gameObject = obj;
                break;
            }
        }
        if (!gameObject)
            return;

        var (b, backpackReference) = gameObject.GetComponent<Item>().backpackReference.Value;
        backpackReference.GetData().itemSlots[b].EmptyOut();
        GameObject.Destroy(gameObject);
        backpackReference.GetVisuals().visualItems.Remove(b);
    }

    public static void MoveSlotUp(BackpackVisuals visuals, int slotID)
    {
        visuals.backpackSlots[slotID].localPosition = new Vector3(
            visuals.backpackSlots[slotID].localPosition.x,
            visuals.backpackSlots[slotID].localPosition.y + 1,
            visuals.backpackSlots[slotID].localPosition.z
        );
    }

    public static void MoveSlotDown(BackpackVisuals visuals, int slotID)
    {
        visuals.backpackSlots[slotID].localPosition = new Vector3(
            visuals.backpackSlots[slotID].localPosition.x,
            visuals.backpackSlots[slotID].localPosition.y - 1,
            visuals.backpackSlots[slotID].localPosition.z
        );
    }
}
