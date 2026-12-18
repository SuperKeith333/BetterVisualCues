public class BaseCodeOverride
{
    public virtual void Created(string ItemName, Item item) { }

    public virtual void IdleAnimation(string ItemName, Item item) { }

    public virtual void BeingUsed(string ItemName, Item item, float progress) { }

    public virtual void SecondaryBeingUsed(string ItemName, Item item, float progress) { }

    public virtual void UsedFinished(string ItemName, Item item) { }

    public virtual void SecondaryUsedFinished(string ItemName, Item item) { }

    public virtual void UseCanceled(string ItemName, Item item) { }

    public virtual void SecondaryUseCanceled(string ItemName, Item item) { }

    public virtual void ItemDataUpdated(
        string ItemName,
        ItemInstanceData instanceData,
        Item item
    ) { }
}
