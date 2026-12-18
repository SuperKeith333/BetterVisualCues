using BetterVisualCues;
using pworld.Scripts;
using UnityEngine;

public class AncientIdolCodeOverride : BaseCodeOverride
{
    public override void Created(string ItemName, Item item)
    {
        // GameObject goldLightObj = new GameObject("GoldLight"); 
        // goldLightObj.transform.SetParent(item.transform, false);
        // // lightObj.transform.localPosition = localOffset; 
        // Light goldLight = goldLightObj.AddComponent<Light>();
        // goldLight.type = LightType.Point;
        // goldLight.color = Color.gold;
        // goldLight.intensity = 4;
        // goldLight.range = 2f;
        // goldLight.shadows = LightShadows.None;

        GameObject redLightObj = new GameObject("RedLight"); 
        redLightObj.transform.SetParent(item.transform, false);
        redLightObj.transform.localPosition = new Vector3(-1, 0, 0); 
        Light redLight = redLightObj.AddComponent<Light>();
        redLight.type = LightType.Point;
        redLight.color = Color.red;
        redLight.intensity = 0;
        redLight.range = 5f;
        redLight.shadows = LightShadows.None;

        GameObject blueLightObj = new GameObject("BlueLight"); 
        blueLightObj.transform.SetParent(item.transform, false);
        blueLightObj.transform.localPosition = new Vector3(1, 0, 0); 
        Light blueLight = blueLightObj.AddComponent<Light>();
        blueLight.type = LightType.Point;
        blueLight.color = Color.blue;
        blueLight.intensity = 0;
        blueLight.range = 5f;
        blueLight.shadows = LightShadows.None;

        item.gameObject.AddComponent<AncientIdolPulseComponent>();
    }
}

public class AncientIdolPulseComponent : MonoBehaviour
{
    public bool movingForward = true;
    public float pulseSpeed = 0.5f;

    public void Update()
    {
        if (!Plugin.enableAncientIdlePulse!.Value)
            return;
        Light redLight = transform.Find("RedLight").GetComponent<Light>();
        Light blueLight = transform.Find("BlueLight").GetComponent<Light>();
        AncientIdolPulseComponent pulseComponent = transform.GetComponent<AncientIdolPulseComponent>();
        if (redLight.intensity >= 1.5f)
            pulseComponent.movingForward = false;
        else if (redLight.intensity <= 0)
            pulseComponent.movingForward = true;
        
        if (pulseComponent.movingForward)
            redLight.intensity += pulseSpeed * Time.deltaTime;
        if (!pulseComponent.movingForward)
            redLight.intensity -= pulseSpeed * Time.deltaTime;
        
        blueLight.intensity = redLight.intensity * 5;
    }
}