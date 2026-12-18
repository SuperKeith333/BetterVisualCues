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
            SetUsageMesh(
                item,
                item.GetData<FloatItemData>(DataEntryKey.UseRemainingPercentage).Value
            );
    }

    public override void UsedFinished(string ItemName, Item item)
    {
        item.view.RPC("SetItemInstanceDataRPC", Photon.Pun.RpcTarget.All, item.data);
    }

    public override void ItemDataUpdated(string ItemName, ItemInstanceData instanceData, Item item)
    {
        if (instanceData.HasData(DataEntryKey.ItemUses))
        {
            SetUsageMesh(
                item,
                ((FloatItemData)instanceData.data[DataEntryKey.UseRemainingPercentage]).Value
            );
        }
    }

    public void SetUsageMesh(Item item, float percentage)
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

[HarmonyPatch(typeof(RopeSpool), nameof(RopeSpool.Update))]
public static class RopePatch
{
    [HarmonyPostfix]
    public static void PostFix(RopeSpool __instance)
    {
        if (__instance.item.HasData(DataEntryKey.UseRemainingPercentage))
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
