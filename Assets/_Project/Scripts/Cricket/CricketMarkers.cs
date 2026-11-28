using UnityEngine;

namespace MobileRacing.Cricket
{
    public class CricketStumpMarker : MonoBehaviour { }
    public class CricketBailMarker : MonoBehaviour { }
    public class CricketBatMarker : MonoBehaviour { }

    public static class CricketTagUtility
    {
        public static void SafeSetTag(GameObject go, string tagName)
        {
            // Avoid setting go.tag directly to prevent Unity native console errors
            // Marker components (CricketStumpMarker, CricketBailMarker, CricketBatMarker) are used for reliable detection
        }
    }
}
