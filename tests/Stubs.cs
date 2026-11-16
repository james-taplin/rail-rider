using UnityEngine;

// Only the DV/item services outside this physics fixture are substituted. Projectile,
// profile, callback and switch-target code are exact copies of the production sources.
public class VisualSwitch : MonoBehaviour
{
    public bool allowed = true;
    public int requests, changes, selected, branches = 2;
    public event System.Action Switched;
    public void Start() { }
    public void Switch() { requests++; if (allowed) { selected = (selected + 1) % branches; changes++; Switched?.Invoke(); } }
}
namespace DV.CabControls
{
    public class ItemBase : MonoBehaviour
    {
        public bool grabbed, IsSnapped;
        public object InContainer;
        public Rigidbody ItemRigidbody;
        public bool IsGrabbed() => grabbed;
    }
}
public class TrainCar : MonoBehaviour
{
    public static TrainCar Resolve(GameObject value) => value.GetComponentInParent<TrainCar>();
}
namespace RailRider
{
    public class RifleController : MonoBehaviour
    {
        public Transform RifleTransform => transform;
        public Vector3 SafeWorldVelocity;
    }
    public class RifleRefs { public string profileId = "railrider"; public Transform muzzle, chamber, rearSight, frontSight; }
    public class GltfClip { }
    public static class Main
    {
        public class Settings
        {
            public float muzzleSpeed = 90f, zeroRange = 15f, dragK = .0129f, bbMass = .00035f;
            public float maxTargetMass = 5f, powerBoost = 60f, maxDeltaV = 3.5f, eyeRelief = .14f;
            public bool shootSwitchSigns = true;
        }
        public static Settings S = new Settings();
        public static void Log(string text) { }
        public static void Verbose(string text) { }
    }
    public static class RifleAudio { public enum Kind { Can, Loco, Brick, Thud, Wood, Tink } }
    public static class Fx
    {
        public static int impacts;
        public static RifleAudio.Kind lastKind;
        public static void Impact(Vector3 point, Vector3 normal, RifleAudio.Kind kind) { impacts++; lastKind = kind; }
    }
    public class CanTarget : MonoBehaviour { }
    public class RatGallery : MonoBehaviour { public static int shots; public bool TryShot(Vector3 point, Vector3 dir) { shots++; return true; } }
    public class Breakable : MonoBehaviour { public static int shots; public void Break(Vector3 point, Vector3 dir) { shots++; } }
    public class ScatterTag : MonoBehaviour { public void Touch() { } }
}
