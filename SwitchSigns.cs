using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace RailRider
{
    // The native laser target surrounds the whole stand. These two thin targets cover only
    // the upper plates of the stock switch_sign mesh, shared by all four native layouts.
    // Layer 2 keeps them out of DV's interaction rays and ordinary BB/character collisions.
    static class SwitchSigns
    {
        const int TargetLayer = 2; // Unity's built-in Ignore Raycast
        const float PlateHitRadius = .006f; // Give both rifles the original BB plate-hit tolerance.
        static readonly Dictionary<Collider, SwitchSignTarget> targets = new Dictionary<Collider, SwitchSignTarget>();
        static readonly RaycastHit[] hits = new RaycastHit[24];

        internal static void Initialize()
        {
            foreach (var visual in Object.FindObjectsOfType<VisualSwitch>()) Attach(visual);
        }

        internal static void Attach(VisualSwitch visual)
        {
            if (!visual || !visual.transform.parent) return;
            foreach (var filter in visual.transform.parent.GetComponentsInChildren<MeshFilter>(true))
            {
                if (filter.name != "switch_sign" || !filter.sharedMesh || filter.sharedMesh.name != "switch_sign") continue;
                if (filter.GetComponentInChildren<SwitchSignTarget>(true)) return;
                // Bounds are readable even though the shipped mesh's vertex data is not.
                // Unknown/replaced art must not silently receive stock calibrated hitboxes.
                var bounds = filter.sharedMesh.bounds;
                if ((bounds.center - new Vector3(-.22083f, 2.05785f, -.15445f)).sqrMagnitude > .0001f ||
                    (bounds.size - new Vector3(.63509f, 4.04882f, .75395f)).sqrMagnitude > .0001f) continue;

                var go = new GameObject("RailRider_SwitchSignTarget");
                go.layer = TargetLayer;
                go.transform.SetParent(filter.transform, false);
                // Native right-hand layouts mirror Graphical. Counter the negative scale
                // for PhysX boxes, and mirror their local centres back into mesh space.
                var scale = filter.transform.lossyScale;
                var mirror = new Vector3(scale.x < 0 ? -1 : 1, scale.y < 0 ? -1 : 1, scale.z < 0 ? -1 : 1);
                go.transform.localScale = mirror;
                var target = go.AddComponent<SwitchSignTarget>();
                target.visual = visual;
                target.plates = new[]
                {
                    Plate(go, Vector3.Scale(new Vector3(-.24760f, 3.57110f, .04755f), mirror), new Vector3(.58160f, 1.02240f, .00740f)),
                    Plate(go, Vector3.Scale(new Vector3(.04695f, 3.57110f, -.24380f), mirror), new Vector3(.00740f, 1.02240f, .57520f))
                };
                foreach (var plate in target.plates) targets.Add(plate, target);
                return;
            }
        }

        static BoxCollider Plate(GameObject go, Vector3 center, Vector3 size)
        {
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true; box.center = center; box.size = size;
            return box;
        }

        internal static bool Cast(Vector3 origin, float radius, Vector3 direction, float length, ref RaycastHit best, float limit)
        {
            if (!Main.S.shootSwitchSigns || targets.Count == 0) return false;
            float plateRadius = Mathf.Max(radius, PlateHitRadius);
            // Allow edge contact without giving the wider plate sweep a head start over solids.
            limit -= plateRadius - radius;
            radius = plateRadius;
            int n = Physics.SphereCastNonAlloc(origin, radius, direction, hits, length, 1 << TargetLayer, QueryTriggerInteraction.Collide);
            // NonAlloc has no nearest-hit guarantee when full. Never lose a nearer target
            // behind unrelated Ignore Raycast colliders in a crowded scene.
            var results = hits;
            if (n == hits.Length) { results = Physics.SphereCastAll(origin, radius, direction, length, 1 << TargetLayer, QueryTriggerInteraction.Collide); n = results.Length; }
            bool found = false;
            for (int i = 0; i < n; i++)
            {
                var hit = results[i];
                if (!hit.collider || !targets.TryGetValue(hit.collider, out var target) || !target || !target.visual ||
                    !target.visual.isActiveAndEnabled || !target.isActiveAndEnabled) continue;
                if (hit.distance <= 0f && hit.point == Vector3.zero) continue;
                if (hit.distance < limit) { limit = hit.distance; best = hit; found = true; }
            }
            return found;
        }

        internal static bool TryImpact(RaycastHit hit)
        {
            if (!hit.collider || !targets.TryGetValue(hit.collider, out var target)) return false;
            // Recognition consumes the shot even if the native permission check refuses
            // switching. External consumers (e.g. Hunting) do not own these contacts.
            if (Main.S.shootSwitchSigns && target && target.isActiveAndEnabled && target.visual && target.visual.isActiveAndEnabled)
            {
                target.visual.Switch();
                Main.Verbose("switch sign hit: native switch operation requested");
            }
            Fx.Impact(hit.point, hit.normal, RifleAudio.Kind.Tink);
            return true;
        }

        internal static void Remove(SwitchSignTarget target)
        {
            if (target.plates == null) return;
            foreach (var plate in target.plates) targets.Remove(plate);
        }

        internal static void Dispose()
        {
            var owners = new HashSet<SwitchSignTarget>(targets.Values);
            targets.Clear();
            foreach (var target in owners)
                if (target)
                {
                    foreach (var plate in target.plates) if (plate) plate.enabled = false;
                    Object.Destroy(target.gameObject);
                }
        }
    }

    sealed class SwitchSignTarget : MonoBehaviour
    {
        internal VisualSwitch visual;
        internal BoxCollider[] plates;
        void OnDestroy() { SwitchSigns.Remove(this); }
    }

    [HarmonyPatch(typeof(VisualSwitch), nameof(VisualSwitch.Start))]
    static class SwitchSignStartPatch
    {
        static void Postfix(VisualSwitch __instance) { SwitchSigns.Attach(__instance); }
    }
}
