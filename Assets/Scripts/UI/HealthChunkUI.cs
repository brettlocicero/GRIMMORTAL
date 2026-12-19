using UnityEngine;
using UnityEngine.UI;

public class HealthChunkUI : MonoBehaviour
{
    [SerializeField] Image fillColor;

    public void SetHealthChunkStatus(bool healthy)
    {
        if (healthy)
        {
            fillColor.color = Color.red;
        }

        else
        {
            fillColor.color = Color.black;
        }
    }
}
