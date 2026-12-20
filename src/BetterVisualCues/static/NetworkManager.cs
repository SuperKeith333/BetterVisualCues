using System.Linq;
using BetterVisualCues;
using Newtonsoft.Json;
using Photon.Pun;

public class NetworkManager
{
    public NetworkManager()
    {
        SteamComms.Init(OnEvent);
    }

    private void OnEvent(string sender, VisualCueEventType eventType, string json)
    {
        var player = PlayerHandler.GetPlayerCharacter(
            PhotonNetwork.PlayerList.FirstOrDefault(p => p.NickName == sender)
        );

        switch (eventType)
        {
            case VisualCueEventType.PLAY_USE_ANIM:
                if (player.data.currentItem == null)
                    break;
                AnimationData? animData = JsonConvert.DeserializeObject<AnimationData>(json);
                AnimationHandler.ItemAnimationsToPlay[player.data.currentItem] = 0;

                if (animData != null)
                    player.refs.animator.Play(animData.ThirdPersonUseAnim, 0, 0);
                break;
            case VisualCueEventType.CANCEL_USE_ANIM:
                if (player.data.currentItem == null)
                    break;
                animData = JsonConvert.DeserializeObject<AnimationData>(json);
                AnimationHandler.ItemAnimationsToPlay.Remove(player.data.currentItem);

                if (animData != null)
                    player.refs.animator.Play("A_Scout_Land", 0, 0);

                if (AnimationHandler.IsItemSupported(player.data.currentItem.name))
                    AnimationHandler.CancelAnimation(
                        player.data.currentItem.name,
                        player.data.currentItem
                    );
                break;
            case VisualCueEventType.PLAY_SECONDARY_USE_ANIM:
                if (player.data.currentItem == null)
                    break;
                animData = JsonConvert.DeserializeObject<AnimationData>(json);
                AnimationHandler.SecondaryItemAnimationsToPlay[player.data.currentItem] = 0;

                if (animData != null)
                    player.refs.animator.Play(animData.ThirdPersonUseAnim, 0, 0);
                break;
            case VisualCueEventType.CANCEL_SECONDARY_USE_ANIM:
                if (player.data.currentItem == null)
                    break;
                animData = JsonConvert.DeserializeObject<AnimationData>(json);
                AnimationHandler.SecondaryItemAnimationsToPlay.Remove(player.data.currentItem);

                if (animData != null)
                    player.refs.animator.Play("A_Scout_Land", 0, 0);

                if (AnimationHandler.IsItemSupported(player.data.currentItem.name))
                    AnimationHandler.CancelSecondaryAnimation(
                        player.data.currentItem.name,
                        player.data.currentItem
                    );
                break;
            case VisualCueEventType.START_BACKPACK_VISUAL_CUE:
                BackpackVisualCueData backpackVisualCueData =
                    JsonConvert.DeserializeObject<BackpackVisualCueData>(json)!;

                BackpackReference reference = new();
                foreach (Item item in Item.ALL_ITEMS)
                {
                    if (item == null)
                        continue;

                    if (
                        item is Backpack
                        && item.data != null
                        && item.data.guid == backpackVisualCueData.id
                    )
                    {
                        reference = BackpackReference.GetFromBackpackItem(item);
                        break;
                    }
                }

                if (reference.view == null)
                    reference = BackpackReference.GetFromEquippedBackpack(player);

                if (reference.view == null)
                    break;

                reference
                    .GetVisuals()
                    .TryGetSpawnedItem(backpackVisualCueData.slotID, out Item visualItem);
                string name = player.view.OwnerActorNr.ToString();
                reference.TryGetBackpackItem(out Backpack bag);
                if (visualItem != null && visualItem.gameObject.name.Contains(name))
                {
                    BackpackAnimation.DestroyStashVisualCue(ref player);

                    BackpackAnimation.MoveSlotDown(
                        reference.GetVisuals(),
                        backpackVisualCueData.slotID
                    );
                }

                if (reference.GetData().itemSlots[backpackVisualCueData.slotID].IsEmpty())
                {
                    BackpackAnimation.CreateStashVisualCue(
                        ref reference,
                        backpackVisualCueData.slotID,
                        ref player
                    );
                }
                BackpackAnimation.MoveSlotUp(reference.GetVisuals(), backpackVisualCueData.slotID);
                break;
            case VisualCueEventType.STOP_BACKPACK_VISUAL_CUE:
                backpackVisualCueData = JsonConvert.DeserializeObject<BackpackVisualCueData>(json)!;

                reference = new();
                foreach (Item item in Item.ALL_ITEMS)
                {
                    if (item == null)
                        continue;

                    if (
                        item is Backpack
                        && item.data != null
                        && item.data.guid == backpackVisualCueData.id
                    )
                    {
                        reference = BackpackReference.GetFromBackpackItem(item);
                        break;
                    }
                }

                if (reference.view == null)
                    reference = BackpackReference.GetFromEquippedBackpack(player);

                if (reference.view == null)
                    break;

                reference
                    .GetVisuals()
                    .TryGetSpawnedItem(backpackVisualCueData.slotID, out visualItem);
                name = player.view.OwnerActorNr.ToString();
                if (visualItem != null && visualItem.gameObject.name.Contains(name))
                {
                    BackpackAnimation.DestroyStashVisualCue(ref player);

                    BackpackAnimation.MoveSlotDown(
                        reference.GetVisuals(),
                        backpackVisualCueData.slotID
                    );
                }
                else if (visualItem != null && !visualItem.gameObject.name.Contains(name))
                {
                    BackpackAnimation.MoveSlotDown(
                        reference.GetVisuals(),
                        backpackVisualCueData.slotID
                    );
                }

                break;
        }
    }

    public void Unload()
    {
        SteamComms.Unload();
    }
}
