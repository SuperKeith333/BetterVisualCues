using UnityEngine;

public class ChainLauncherCodeOverride : BaseCodeOverride
{
    public override void BeingUsed(string ItemName, Item item, float progress)
    {
        Vector3 offset = new Vector3(
            Random.Range(-progress, progress) / 64,
            Random.Range(-progress, progress) / 64,
            Random.Range(-progress, progress) / 64
        );
        item.transform.Find("RopeCannon (1)").localPosition += offset;
        item.transform.Find("HideOnFire (1)").localPosition += offset;
    }

    public override void UseCanceled(string ItemName, Item item)
    {
        item.transform.Find("RopeCannon (1)").localPosition = new Vector3(0, 0.179f, 0.461f);
        item.transform.Find("HideOnFire (1)").localPosition = new Vector3(0, 0, 0);
    }
}
