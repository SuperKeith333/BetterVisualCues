using BetterVisualCues;
using pworld.Scripts;
using UnityEngine;

public class CursedSkullCodeOverride : BaseCodeOverride
{
    public override void Created(string ItemName, Item item)
    {
        GameObject purpleLightObj = new GameObject("PurpleLight");
        purpleLightObj.transform.SetParent(item.transform, false);
        purpleLightObj.transform.localPosition = new Vector3(0, 1, 0);
        Light purpleLight = purpleLightObj.AddComponent<Light>();
        purpleLight.type = LightType.Point;
        purpleLight.color = Color.purple;
        purpleLight.intensity = 0;
        purpleLight.range = 5f;
        purpleLight.shadows = LightShadows.None;

        item.gameObject.AddComponent<CursedSkullPulseComponent>();
    }
}

public class CursedSkullPulseComponent : MonoBehaviour
{
    public bool movingForward = true;
    public float pulseSpeed = 0.5f;

    public void Update()
    {
        if (!Plugin.boundConfig!.enableCursedSkullPulse!.Value)
            return;
        Light purpleLight = transform.Find("PurpleLight").GetComponent<Light>();
        if (purpleLight.intensity >= 5f)
            movingForward = false;
        else if (purpleLight.intensity <= 0)
            movingForward = true;

        if (movingForward)
            purpleLight.intensity += pulseSpeed * Time.deltaTime;
        if (!movingForward)
            purpleLight.intensity -= pulseSpeed * Time.deltaTime;
    }
}
