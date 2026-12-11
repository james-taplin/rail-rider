#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Text;
using HarmonyLib;
using RailRider;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

[InitializeOnLoad]
public static class SwitchSignChecks
{
    static readonly MethodInfo tick = typeof(Ballistics).GetMethod("Tick", BindingFlags.Static | BindingFlags.NonPublic);
    static readonly FieldInfo live = typeof(Ballistics).GetField("live", BindingFlags.Static | BindingFlags.NonPublic);
    static readonly FieldInfo host = typeof(Ballistics).GetField("host", BindingFlags.Static | BindingFlags.NonPublic);
    static readonly StringBuilder report = new StringBuilder();
    static int checks, failures, offers, discharges, events;
    static GameObject world;
    static RifleController rifle;
    static IDisposable registration;
    static Mesh mesh;

    static SwitchSignChecks() { EditorApplication.playModeStateChanged += StateChanged; }
    public static void Begin() { SessionState.SetBool("RailRider.BaselineOnly", false); StartChecks(); }
    public static void BeginBaseline() { SessionState.SetBool("RailRider.BaselineOnly", true); StartChecks(); }
    static void StartChecks() { SessionState.SetBool("RailRider.SwitchChecks", true); EditorApplication.isPlaying = true; }
    static void StateChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.EnteredPlayMode && SessionState.GetBool("RailRider.SwitchChecks", false))
        {
            SessionState.SetBool("RailRider.SwitchChecks", false);
            Run();
        }
    }
    static void Check(bool ok, string label) { checks++; if (!ok) failures++; report.AppendLine((ok ? "PASS " : "FAIL ") + label); }
    static GameObject Child(string name, Transform parent)
    {
        var go = new GameObject(name); go.transform.SetParent(parent, false); return go;
    }
    static void Setup()
    {
        world = new GameObject("fixture");
        rifle = Child("rifle", world.transform).AddComponent<RifleController>();
        var shotHost = Child("RailRider_BBs", world.transform); host.SetValue(null, shotHost);
        Main.S = new Main.Settings(); offers = discharges = events = Fx.impacts = Fx.shatters = RatGallery.shots = 0;
        mesh = new Mesh { name = "switch_sign", bounds = new Bounds(new Vector3(-.2208331f, 2.0578463f, -.154451f), new Vector3(.6350911f, 4.0488172f, .7539503f)) };
        mesh.UploadMeshData(true);
    }
    static void Cleanup()
    {
        registration?.Dispose(); registration = null;
        ((IList)live.GetValue(null)).Clear();
        Object.DestroyImmediate(world); Object.DestroyImmediate(mesh); host.SetValue(null, null);
        SwitchSigns.Dispose();
    }
    static VisualSwitch Sign(bool mirror, float rotation, out Transform sign, Vector3 offset = default(Vector3))
    {
        var root = Child("junc", world.transform); root.transform.position = offset;
        var visual = Child("SwitchTrigger", root.transform).AddComponent<VisualSwitch>();
        var capsule = visual.gameObject.AddComponent<CapsuleCollider>();
        visual.gameObject.layer = 15; capsule.isTrigger = true; capsule.center = new Vector3(0, 2.06f, 0); capsule.height = 4.3f; capsule.radius = .55f;
        var graphical = Child("Graphical", root.transform); graphical.transform.localScale = new Vector3(mirror ? -1 : 1, 1, 1);
        sign = Child("switch_sign", graphical.transform).transform; sign.localRotation = Quaternion.Euler(0, rotation, 0);
        sign.gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
        visual.Switched += () => events++;
        return visual;
    }
    static void Register(bool accept)
    {
        registration = ContactCallbacks.Register(p => discharges++, (c, p, d) => { offers++; return accept; });
    }
    static Transform Node(string name, Vector3 position)
    {
        var t = Child(name, rifle.transform).transform; t.position = position; return t;
    }
    static void Shoot(Vector3 point, Vector3 direction, float distance = 4f, bool bore = false, string profile = "railrider")
    {
        direction.Normalize();
        var origin = point - direction * distance;
        var refs = new RifleRefs { profileId = profile,
            muzzle = Node("muzzle", bore ? point + direction * .1f : origin),
            chamber = Node("chamber", bore ? point - direction * .1f : origin - direction * .2f),
            rearSight = Node("rear", origin - direction * .4f), frontSight = Node("front", origin - direction * .1f) };
        Physics.SyncTransforms(); Ballistics.Fire(rifle, refs);
        if (!bore) tick.Invoke(null, new object[] { .12f });
    }
    static GameObject Solid(Vector3 point, string name = "wall", int layer = 0)
    {
        var go = Child(name, world.transform); go.layer = layer; go.transform.position = point;
        var box = go.AddComponent<BoxCollider>(); box.size = new Vector3(.5f, .5f, .05f); return go;
    }
    static void Baseline()
    {
        Setup(); Main.S.shootSwitchSigns = false; Register(true);
        Solid(Vector3.zero); Shoot(Vector3.zero, Vector3.forward);
        tick.Invoke(null, new object[] { .2f });
        Check(discharges == 1 && offers == 1 && Fx.impacts == 0, "handled callback receives and consumes one actual projectile contact");
        bool rejected = false; try { ContactCallbacks.Register(p => { }, (c, p, d) => false); } catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "external callback remains single-owner"); Cleanup();

        Setup(); var item = Solid(Vector3.zero).AddComponent<DV.CabControls.ItemBase>(); item.gameObject.AddComponent<RatGallery>();
        Shoot(Vector3.zero, Vector3.forward); Check(RatGallery.shots == 1 && Fx.impacts == 0, "existing gallery route still handles a shot"); Cleanup();
        Setup(); item = Solid(Vector3.zero).AddComponent<DV.CabControls.ItemBase>(); item.gameObject.AddComponent<Breakable>();
        Shoot(Vector3.zero, Vector3.forward);
        bool historical = SessionState.GetBool("RailRider.BaselineOnly", false);
        Check(historical ? Fx.shatters == 1 && Fx.impacts == 0 : Fx.shatters == 0 && Fx.impacts == 1,
              historical ? "historical BB shatters bottle" : "BB does not shatter bottle"); Cleanup();
        Setup(); Solid(Vector3.zero, "wood_crate"); Shoot(Vector3.zero, Vector3.forward);
        Check(Fx.impacts == 1 && Fx.lastKind == RifleAudio.Kind.Wood, "ordinary solid impact and surface sound preserved without callbacks"); Cleanup();
        Setup(); var prop = Solid(Vector3.zero); var rb = prop.AddComponent<Rigidbody>(); rb.mass = 1f; rb.useGravity = false;
        Shoot(Vector3.zero, Vector3.forward); Physics.Simulate(.02f);
        Check(rb.velocity.z > .1f && rb.velocity.magnitude <= Main.S.maxDeltaV + .01f, "existing loose-prop impulse remains bounded"); Cleanup();
        Setup(); item = Solid(Vector3.zero).AddComponent<DV.CabControls.ItemBase>(); item.grabbed = true;
        Shoot(Vector3.zero, Vector3.forward); Check(Fx.impacts == 0, "held item still blocks ordinary prop handling"); Cleanup();
        Setup(); Register(false); var ignored = Solid(new Vector3(0, 0, -2), "trigger"); ignored.GetComponent<BoxCollider>().isTrigger = true;
        Solid(Vector3.zero); Shoot(Vector3.zero, Vector3.forward);
        Check(offers == 1 && Fx.impacts == 1, "unrelated trigger is ignored before the solid impact"); Cleanup();
    }
    static void Layouts()
    {
        foreach (bool mirror in new[] { false, true }) foreach (float rotation in new[] { 90f, 270f })
        {
            Setup(); Transform sign; var visual = Sign(mirror, rotation, out sign); Register(true);
            SwitchSigns.Initialize(); SwitchSigns.Attach(visual);
            Check(sign.GetComponentsInChildren<BoxCollider>().Length == 2, "two plates only after repeated attachment: mirror=" + mirror + " yaw=" + rotation);
            foreach (var plate in sign.GetComponentsInChildren<BoxCollider>())
                Check(plate.isTrigger && plate.gameObject.layer == 2 && plate.transform.lossyScale.x > 0 && plate.transform.lossyScale.y > 0 && plate.transform.lossyScale.z > 0,
                    "non-solid plate has positive PhysX scale and isolated layer");
            int wanted = 0;
            foreach (bool faceX in new[] { false, true }) foreach (float side in new[] { -1f, 1f })
            {
                Vector3 local = faceX ? new Vector3(.04695f, 3.5711f, -.2438f) : new Vector3(-.2476f, 3.5711f, .04755f);
                var direction = sign.TransformDirection(faceX ? Vector3.right : Vector3.forward) * side;
                Shoot(sign.TransformPoint(local), direction);
                wanted++;
                Check(visual.changes == wanted && events == wanted && Fx.impacts == wanted && offers == 0,
                    "actual projectile switches once from plate " + (faceX ? "X" : "Z") + " side=" + side + " mirror=" + mirror + " yaw=" + rotation);
            }
            tick.Invoke(null, new object[] { .2f });
            Check(visual.requests == 4 && discharges == 4, "spent shots cannot repeat and all discharges still notify external consumer");
            Cleanup();
        }
    }
    static void EdgeCases()
    {
        Setup(); Transform sign; var visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        Shoot(new Vector3(0, 2f, 0), Vector3.forward);
        Shoot(new Vector3(-.3f, 3.55f, -.3f), Vector3.down);
        Check(visual.changes == 0 && Fx.impacts == 0, "post and empty space between plates do not trigger switching");
        Main.S.shootSwitchSigns = false; Shoot(new Vector3(-.2476f, 3.57f, .04755f), Vector3.forward);
        Check(visual.changes == 0 && Fx.impacts == 0, "setting off removes sign targets from projectile detection");
        Main.S.shootSwitchSigns = true; visual.allowed = false; Shoot(new Vector3(-.2476f, 3.57f, .04755f), Vector3.forward);
        Check(visual.requests == 1 && visual.changes == 0 && Fx.impacts == 1, "native permission refusal still consumes the shot and rings the plate");
        visual.allowed = true; visual.enabled = false; Shoot(new Vector3(-.2476f, 3.57f, .04755f), Vector3.forward);
        Check(visual.requests == 1 && Fx.impacts == 1, "disabled switch is not targeted");
        visual.enabled = true; visual.branches = 3;
        for (int i = 0; i < 3; i++) Shoot(new Vector3(-.2476f, 3.57f, .04755f), Vector3.forward);
        Check(visual.changes == 3 && visual.selected == 0, "native cycling supports more than two branches");
        sign.parent.parent.position += new Vector3(250, 50, -100);
        sign.localRotation = Quaternion.Euler(0, 35, 0);
        Shoot(sign.TransformPoint(new Vector3(-.2476f, 3.57f, .04755f)), sign.forward);
        Check(visual.changes == 4, "targets follow native sign rotation and shifted parent");
        SwitchSigns.Dispose(); Physics.SyncTransforms();
        Shoot(sign.TransformPoint(new Vector3(-.2476f, 3.57f, .04755f)), sign.forward);
        Check(visual.changes == 4, "unload immediately disables and unregisters targets"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual); Register(false);
        var point = new Vector3(-.2476f, 3.57f, .04755f);
        var wall = Solid(point - Vector3.forward * 2, "train-wall", 11);
        Shoot(point, Vector3.forward);
        Check(visual.changes == 0 && offers == 1 && Fx.impacts == 1, "nearer Train_Walkable solid blocks the sign");
        wall.transform.position = point + Vector3.forward;
        Shoot(point, Vector3.forward);
        Check(visual.changes == 1 && offers == 1 && Fx.impacts == 2, "sign before a farther solid wins and bypasses external callback"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual); Register(true);
        Shoot(point, Vector3.forward, bore: true);
        tick.Invoke(null, new object[] { .2f });
        Check(visual.changes == 1 && Fx.impacts == 1 && offers == 0 && discharges == 1, "bore obstruction path switches exactly once without external interception"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        Object.DestroyImmediate(sign.gameObject); Shoot(point, Vector3.forward);
        Check(visual.changes == 0, "destroyed native sign removes targets safely"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); mesh.bounds = new Bounds(Vector3.zero, Vector3.one); SwitchSigns.Attach(visual);
        Check(sign.GetComponentsInChildren<BoxCollider>().Length == 0, "unknown replacement mesh does not receive stock hitboxes"); Cleanup();
    }
    static void CrowdedAndProfiles()
    {
        RifleProfile.Register(new RifleProfile { Id = RifleProfile.Derry22Id, MuzzleSpeed = 281, ProjectileMass = .00103f, DragK = .00425f, PowerBoost = 8, MaxDeltaV = 5, MaxTargetMass = 12, ZeroRange = 25, Radius = .004f, RecoilTime = .3f }, null);
        Setup(); Transform sign; var visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        var point = new Vector3(-.2476f, 3.57f, .04755f);
        for (int i = 0; i < 35; i++) { var go = Solid(point - Vector3.forward * (.2f + i * .025f), "unrelated", 2); go.GetComponent<BoxCollider>().isTrigger = true; }
        Shoot(point, Vector3.forward, 1.5f, profile: RifleProfile.Derry22Id);
        Check(visual.changes == 1 && Fx.impacts == 1, "external rifle profile reaches marked target through saturated unrelated layer-2 results"); Cleanup();
        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        for (int i = 0; i < 35; i++) Solid(point - Vector3.forward * (.2f + i * .025f));
        Shoot(point, Vector3.forward, 1.5f, profile: RifleProfile.Derry22Id);
        Check(visual.changes == 0 && Fx.impacts == 1, "saturated solid query still prevents shooting through nearer scenery"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        var edge = new Vector3(-.2476f - .5816f / 2f - .005f, 3.57f, .04755f);
        Shoot(edge, Vector3.forward, profile: RifleProfile.Derry22Id);
        Check(visual.changes == 1 && Fx.lastKind == RifleAudio.Kind.Tink,
              "Derry-22 uses the BB plate tolerance on a grazing hit"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign); SwitchSigns.Attach(visual);
        Shoot(edge - Vector3.right * .005f, Vector3.forward, profile: RifleProfile.Derry22Id);
        Check(visual.changes == 0 && Fx.impacts == 0, "Derry-22 still misses outside the shared plate tolerance"); Cleanup();

        Setup(); visual = Sign(false, 0, out sign);
        var harmony = new Harmony("railrider.offline.signchecks"); harmony.PatchAll(typeof(SwitchSigns).Assembly);
        visual.Start(); harmony.UnpatchAll("railrider.offline.signchecks");
        Shoot(point, Vector3.forward);
        Check(visual.changes == 1, "real Harmony Start postfix attaches a late-created native-style switch"); Cleanup();
    }
    static void ImpactSounds()
    {
        Setup(); var cup = Solid(Vector3.zero, "PaperCup");
        cup.transform.SetParent(Child("wooden shelf", world.transform).transform);
        Shoot(Vector3.zero, Vector3.forward);
        Check(Fx.impacts == 1 && Fx.lastKind == RifleAudio.Kind.Thud, "paper prop uses neutral thud even under wood hierarchy");
        Cleanup();

        Setup(); Solid(Vector3.zero, "unidentified prop");
        Shoot(Vector3.zero, Vector3.forward, profile: RifleProfile.Derry22Id);
        Check(Fx.impacts == 1 && Fx.lastKind == RifleAudio.Kind.Thud, "unknown pellet impact uses neutral thud");
        Cleanup();

        Setup(); var metal = Solid(Vector3.zero).GetComponent<Collider>();
        var material = new PhysicMaterial("Metal");
        metal.sharedMaterial = material;
        Shoot(Vector3.zero, Vector3.forward);
        Check(Fx.impacts == 1 && Fx.lastKind == RifleAudio.Kind.Tink, "identified metal still rings");
        Cleanup(); Object.DestroyImmediate(material);
    }
    static Rigidbody Target(string name, float height, float radius, float mass)
    {
        var go = Child(name, world.transform);
        var capsule = go.AddComponent<CapsuleCollider>();
        capsule.height = height; capsule.radius = radius; capsule.center = Vector3.up * height / 2f;
        var body = go.AddComponent<Rigidbody>();
        body.isKinematic = true; body.mass = mass;
        go.AddComponent<DV.CabControls.ItemBase>().ItemRigidbody = body;
        return body;
    }
    static void PlinkingShot(float height, float distance, float holdover, string profile)
    {
        Shoot(Vector3.up * (height + holdover), Vector3.forward, distance, profile: profile);
        tick.Invoke(null, new object[] { .6f });
        Physics.Simulate(.02f);
    }
    static void Floor()
    {
        var floor = Solid(new Vector3(0, -.05f, 1f), "Plinking ground");
        floor.GetComponent<BoxCollider>().size = new Vector3(4f, .1f, 8f);
    }
    static float TiltAfterHalfSecond(Rigidbody body)
    {
        float tilt = 0f;
        for (int step = 0; step < 25; step++)
        {
            Physics.Simulate(.02f);
            tilt = Mathf.Max(tilt, Vector3.Angle(body.transform.up, Vector3.up));
        }
        return tilt;
    }
    static void DropOntoFloor(Rigidbody body)
    {
        body.position = Vector3.up * .6f;
        body.rotation = Quaternion.identity;
        body.velocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        Physics.SyncTransforms();
        Physics.Simulate(.02f);
        body.velocity = Vector3.down * 6f;
        for (int step = 0; step < 8; step++) Physics.Simulate(.02f);
    }
    static void Plinking()
    {
        const string bb = RifleProfile.RailRiderId, derry = RifleProfile.Derry22Id;
        foreach (float mass in new[] { .10f, .12f, .14f, .16f })
        {
            Setup(); var can = Target("Can", .12f, .033f, mass); can.gameObject.AddComponent<CanTarget>();
            PlinkingShot(.06f, 4f, -.03f, bb);
            Check(Fx.lastKind == RifleAudio.Kind.Can && Mathf.Abs(can.velocity.z - 1.5f) < .1f,
                  "BB close can receives a bounded knock, mass=" + mass); Cleanup();

            Setup(); can = Target("Can", .12f, .033f, mass); can.gameObject.AddComponent<CanTarget>();
            PlinkingShot(.06f, 27.432f, .312f, bb);
            Check(Fx.impacts == 1 && Mathf.Abs(can.velocity.z - .25f) < .02f,
                  "BB distant can receives a small displacement impulse, mass=" + mass); Cleanup();

            Setup(); can = Target("Can", .12f, .033f, mass); can.gameObject.AddComponent<CanTarget>();
            PlinkingShot(.06f, 4f, -.005f, derry);
            float nearImpulse = can.velocity.z * mass;
            Check(Fx.impacts == 1 && nearImpulse > .27f && nearImpulse < .30f,
                  "Derry-22 close can receives its incoming momentum, mass=" + mass); Cleanup();

            Setup(); can = Target("Can", .12f, .033f, mass); can.gameObject.AddComponent<CanTarget>();
            PlinkingShot(.06f, 45f, .068f, derry);
            float farImpulse = can.velocity.z * mass;
            Check(Fx.impacts == 1 && farImpulse > .07f && farImpulse < .10f,
                  "Derry-22 distant can receives a reduced impulse, mass=" + mass); Cleanup();
        }

        Setup(); Floor();
        var closeCan = Target("Can", .12f, .033f, .12f); closeCan.gameObject.AddComponent<CanTarget>();
        PlinkingShot(.09f, 4f, -.03f, bb);
        float closeTilt = TiltAfterHalfSecond(closeCan);
        Check(closeTilt > 55f, "BB upper hit can topple close can, tilt=" + closeTilt.ToString("0")); Cleanup();

        Setup(); Floor();
        var farCan = Target("Can", .12f, .033f, .12f); farCan.gameObject.AddComponent<CanTarget>();
        PlinkingShot(.06f, 27.432f, .312f, bb);
        float farTilt = TiltAfterHalfSecond(farCan);
        Check(farCan.position.z > .01f && farCan.position.z < .12f,
              $"BB distant centre hit gives a short grounded nudge (travel={farCan.position.z:0.000}m, tilt={farTilt:0})"); Cleanup();

        Setup(); Floor(); var bottle = Target("Bottle", .26f, .031f, .35f); bottle.gameObject.AddComponent<Breakable>();
        PlinkingShot(.17f, 4f, -.03f, bb);
        float bottleTilt = TiltAfterHalfSecond(bottle);
        Check(Fx.shatters == 0 && bottleTilt > 55f,
              "BB close bottle topples without shattering, tilt=" + bottleTilt.ToString("0"));
        var breakable = bottle.GetComponent<Breakable>();
        typeof(Breakable).GetField("born", BindingFlags.Instance | BindingFlags.NonPublic).SetValue(breakable, Time.time - 4f);
        DropOntoFloor(bottle);
        Check(Fx.shatters == 0, "BB knock protects a bottle during a hard follow-on collision");
        bottle.Sleep();
        typeof(Breakable).GetMethod("FixedUpdate", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(breakable, null);
        DropOntoFloor(bottle);
        Check(Fx.shatters == 1, "an ordinary later drop shatters a settled bottle again"); Cleanup();

        Setup(); bottle = Target("Bottle", .26f, .031f, .35f); bottle.gameObject.AddComponent<Breakable>();
        PlinkingShot(.17f, 14f, 0f, bb);
        Check(Fx.shatters == 0 && Fx.impacts == 1 && Fx.lastKind == RifleAudio.Kind.Tink && bottle.isKinematic
              && bottle.velocity == Vector3.zero, "BB distant bottle plinks without waking or shattering"); Cleanup();

        foreach (float range in new[] { 4f, 45f })
        {
            Setup(); bottle = Target("Bottle", .26f, .031f, .35f); bottle.gameObject.AddComponent<Breakable>();
            PlinkingShot(.17f, range, range < 10f ? -.005f : .068f, derry);
            Check(Fx.shatters == 1, "Derry-22 shatters bottle at " + range + "m"); Cleanup();
        }
    }
    static void Run()
    {
        Physics.autoSimulation = false;
        try
        {
            Check(Application.isPlaying && Application.unityVersion == "2019.4.40f1", "isolated Unity 2019.4.40f1 Play Mode physics fixture");
            Baseline();
            if (!SessionState.GetBool("RailRider.BaselineOnly", false)) { Layouts(); EdgeCases(); CrowdedAndProfiles(); ImpactSounds(); Plinking(); }
        }
        catch (Exception ex) { failures++; report.AppendLine("EXCEPTION " + ex); }
        finally { if (world) Cleanup(); }
        report.AppendLine("CHECKS=" + checks + " FAILURES=" + failures);
        File.WriteAllText(Path.Combine(Application.dataPath, "../checks.txt"), report.ToString());
        Debug.Log(report.ToString());
        EditorApplication.Exit(failures == 0 ? 0 : 1);
    }
}
#endif
