using BetterVisualCues;
using ExitGames.Client.Photon.StructWrapping;
using HarmonyLib;
using UnityEngine;

public class AntiRopeSpoolCodeOverride : BaseCodeOverride
{
    public override void Created(string ItemName, Item item)
    {
        if (MeshRegistry.GetOriginal("Anti Rope Spool") == null)
            MeshRegistry.SetOriginal(
                "Anti Rope Spool",
                item.transform.Find("Mesh").GetComponent<MeshFilter>().sharedMesh
            );

        if (item.HasData(DataEntryKey.UseRemainingPercentage))
            RopePatch.SetUsageMesh(
                item,
                item.GetComponent<RopeSpool>().ropeFuel
                    / item.GetComponent<RopeSpool>().ropeStartFuel
            );
    }

    public override void UsedFinished(string ItemName, Item item)
    {
        item.view.RPC("SetItemInstanceDataRPC", Photon.Pun.RpcTarget.All, item.data);
    }

    public override void ItemDataUpdated(string ItemName, ItemInstanceData instanceData, Item item)
    {
        if (item.HasData(DataEntryKey.ItemUses))
        {
            RopePatch.SetUsageMesh(
                item,
                item.GetComponent<RopeSpool>().ropeFuel
                    / item.GetComponent<RopeSpool>().ropeStartFuel
            );
        }
    }
}

[HarmonyPatch(typeof(RopeSpool))]
public static class RopePatch
{
    [HarmonyPatch(nameof(RopeSpool.Update))]
    [HarmonyPostfix]
    public static void Update_PostFix(RopeSpool __instance)
    {
        if (
            __instance.item.HasData(DataEntryKey.UseRemainingPercentage)
            && __instance.item.itemState == ItemState.Held
        )
            SetUsageMesh(
                __instance.item,
                (
                    (
                        (FloatItemData)
                            __instance.item.GetData<FloatItemData>(
                                DataEntryKey.UseRemainingPercentage
                            )
                    ).Value
                )
            );
    }

    [HarmonyPatch(nameof(RopeSpool.OnDestroy))]
    [HarmonyPostfix]
    public static void OnDestroy_PostFix(RopeSpool __instance) { }

    public static void SetUsageMesh(Item item, float percentage)
    {
        if (percentage == 1)
        {
            // Placeholder litteraly does nothing
        }
        else if (percentage >= 0.75f)
        {
            item.transform.Find("Mesh").GetComponent<MeshFilter>().sharedMesh = MeshRegistry.Get(
                "Anti_Rope_Use_2"
            );
        }
        else if (percentage >= 0.50f)
        {
            item.transform.Find("Mesh").GetComponent<MeshFilter>().sharedMesh = MeshRegistry.Get(
                "Anti_Rope_Use_3"
            );
        }
        else
        {
            item.transform.Find("Mesh").GetComponent<MeshFilter>().sharedMesh = MeshRegistry.Get(
                "Anti_Rope_Use_4"
            );
        }
    }
}
