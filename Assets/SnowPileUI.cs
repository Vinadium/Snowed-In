using UnityEngine;
using UnityEngine.UI;

public class SnowPileUI : MonoBehaviour
{
    public Image pileFill; 
    public SnowpileSpawner pileReserve;

    void Update()
    {
        if (pileReserve != null && pileFill != null)
        {
            float pilePercent = (float)pileReserve.pilesLeft / pileReserve.maxSnowPiles;
            pileFill.fillAmount = pilePercent;
        }
    }
}
