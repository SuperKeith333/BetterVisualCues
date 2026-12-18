using BetterVisualCues;
using UnityEngine;

public class BalloonBunchCodeOverride : BaseCodeOverride
{
    public override void BeingUsed(string ItemName, Item item, float progress)
    {
        if (progress >= 0.2f && progress <= 0.3f)
        {
            Object.Destroy(
                item.holderCharacter.GetBodypartRig(BodypartType.Hand_R).GetComponent<FixedJoint>()
            );
            Object.Destroy(
                item.holderCharacter.GetBodypartRig(BodypartType.Hand_L).GetComponent<FixedJoint>()
            );
        }
    }

    public override void UseCanceled(string ItemName, Item item)
    {
        item.holderCharacter.GetBodypartRig(BodypartType.Hand_R).transform.position = item
            .transform.Find("Hand_R")
            .position;
        item.holderCharacter.GetBodypartRig(BodypartType.Hand_L).transform.position = item
            .transform.Find("Hand_L")
            .position;
        item
            .holderCharacter.GetBodypartRig(BodypartType.Hand_R)
            .gameObject.AddComponent<FixedJoint>()
            .connectedBody = item.rig;
        item
            .holderCharacter.GetBodypartRig(BodypartType.Hand_L)
            .gameObject.AddComponent<FixedJoint>()
            .connectedBody = item.rig;
    }

    public override void SecondaryBeingUsed(string ItemName, Item item, float progress)
    {
        if (progress >= 0.2f && progress <= 0.3f)
        {
            Object.Destroy(
                item.holderCharacter.GetBodypartRig(BodypartType.Hand_R).GetComponent<FixedJoint>()
            );
            Object.Destroy(
                item.holderCharacter.GetBodypartRig(BodypartType.Hand_L).GetComponent<FixedJoint>()
            );
        }
    }

    public override void SecondaryUseCanceled(string ItemName, Item item)
    {
        item.holderCharacter.GetBodypartRig(BodypartType.Hand_R).transform.position = item
            .transform.Find("Hand_R")
            .position;
        item.holderCharacter.GetBodypartRig(BodypartType.Hand_L).transform.position = item
            .transform.Find("Hand_L")
            .position;
        item
            .holderCharacter.GetBodypartRig(BodypartType.Hand_R)
            .gameObject.AddComponent<FixedJoint>()
            .connectedBody = item.rig;
        item
            .holderCharacter.GetBodypartRig(BodypartType.Hand_L)
            .gameObject.AddComponent<FixedJoint>()
            .connectedBody = item.rig;
    }
}
