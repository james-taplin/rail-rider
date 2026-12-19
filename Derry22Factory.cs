using System;
using System.IO;
using System.Linq;
using custom_item_mod;
using DV.CabControls.Spec;
using DV.Items.Snapping;
using HarmonyLib;
using UnityEngine;

namespace RailRider
{
    [HarmonyPatch(typeof(ItemModsFinder), "FinalizeItems")]
    static class Derry22Factory
    {
        public const string ItemName = "Dad's Derry-22 Magnum";
        public const string ResourcePath = "custom_item_mod/" + ItemName + "/prefab";
        const string ProfileId = RifleProfile.Derry22Id;
        static CustomItem item;
        public static bool OwnsRegistration { get; private set; }

        // DV Hunting 0.8.0 registers at normal priority. Keep its existing entry
        // when present so CIM sees one item with the original save identity.
        [HarmonyPriority(Priority.Last)]
        static void Prefix()
        {
            OwnsRegistration = false;
            var existing = ItemModsFinder.CustomItems.FirstOrDefault(candidate => candidate.Name == ItemName);
            if (existing != null)
            {
                OwnsRegistration = ReferenceEquals(existing, item);
                // Older DV Hunting packages already registered the same item.
                // Adjust its rifle-side anchor before CIM finalizes either prefab.
                if (existing.ItemPrefab.TryGetComponent<RifleRefs>(out var refs) && refs.rackDock)
                    FitRackDock(refs.rackDock);
                ShelfDisplay.Place(existing, ShelfDisplay.Rifle);
                return;
            }

            try
            {
                if (item == null) item = Build();
                ItemModsFinder.CustomItems.Add(item);
                OwnsRegistration = true;
                Main.Log("Registered " + ItemName + " in stores");
            }
            catch (Exception ex) { Main.Mod.Logger.LogException("Derry-22 item injection failed", ex); }
        }

        static void FitRackDock(Transform dock)
        {
            // Seat the Derry-22 fore-end and buttstock on the existing two hooks.
            dock.localPosition = new Vector3(0f, -.0211f, .1200f);
            dock.localRotation = Quaternion.Euler(.076f, 0f, 0f);
        }

        static CustomItem Build()
        {
            var rifle = new GameObject("Derry22");
            rifle.transform.SetParent(Placeholders.Holder(), false);
            RifleProfile profile = null;
            try
            {
                string path = Path.Combine(Main.Mod.Path, "Models", "sidelever52.glb");
                if (!GltfLoader.TryLoad(path, rifle.transform))
                    throw new InvalidOperationException("Derry-22 model could not be loaded: " + path);
                var clips = GltfLoader.LastClips;
                if (clips == null || new[] { "Cock", "SafetyOff", "Fire" }.Any(name => !clips.Any(c => c.name == name && c.duration > 0f)))
                    throw new InvalidOperationException("Derry-22 mechanism clips are incomplete");

                var refs = rifle.AddComponent<RifleRefs>();
                refs.profileId = ProfileId;
                refs.ResolveByName();
                if (!refs.Valid || !refs.rackDock)
                    throw new InvalidOperationException("Derry-22 reference nodes are incomplete");
                refs.holdLocalPos = new Vector3(.170f, -.132f, .522f);
                refs.holdLocalEuler = new Vector3(3.4f, -5.7f, -.3f);
                refs.cockLocalPos = new Vector3(.102f, -.058f, .273f);
                refs.cockLocalEuler = new Vector3(13.9f, -11.9f, 65.2f);
                if (!Placeholders.TryIconFile(Path.Combine("icons", "icon_sidelever52.png"), out var icon, out var dropped))
                    throw new InvalidOperationException("Derry-22 icon could not be loaded");

                FitRackDock(refs.rackDock);
                refs.rackDock.gameObject.AddComponent<SnapPointAnchor>().ForceSetType(SnapPointTypes.LongCylinder);
                rifle.AddComponent<RifleHoldAnchor>();
                rifle.AddComponent<RifleController>();
                var box = rifle.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, -.06f, .194f);
                box.size = new Vector3(.06f, .20f, 1.104f);
                var info = new CustomItemInfo
                {
                    Name = ItemName,
                    Description = "Side-lever air rifle. Cock with U, raise/lower with Y, left-click to fire. The automatic safety releases when shouldered.",
                    Amount = 3, Price = 3000,
                    ShelfBounds = new Vector3(.44f, .20f, .2f),
                    ShelfScale = new Vector3(.35f, .35f, .35f)
                };
                var tuning = new RifleProfile
                {
                    Id = ProfileId, SoundPrefix = "D52_", AudioDirectory = Path.Combine(Main.Mod.Path, "Audio"),
                    MuzzleSpeed = 281f, ProjectileMass = .00103f, DragK = .00425f,
                    PowerBoost = 8f, MaxDeltaV = 5f, MaxTargetMass = 12f, ZeroRange = 25f, Radius = .004f,
                    EyeRelief = .52f, RecoilBack = .045f, RecoilFlip = 4.5f, RecoilTwist = 1.6f,
                    RecoilTime = .30f, AudioRange = 45f, Rattles = false
                };
                // CIM clones the supplied object in its constructor. Its rifle controller
                // needs the clips when Awake runs on that clone.
                RifleProfile.Register(tuning, clips);
                profile = tuning;
                var customItem = new CustomItem(info, rifle, icon, dropped);
                ShelfDisplay.Place(customItem, ShelfDisplay.Rifle);
                var spec = customItem.ItemPrefab.GetComponent<Item>();
                spec.itemUseApproach = ItemUseApproach.OneShot;
                spec.allowedSnapPointTypes = SnapPointTypes.LongCylinder;
                spec.rigidbodyMass = 4f;
                return customItem;
            }
            catch
            {
                if (profile != null) RifleProfile.Unregister(profile);
                UnityEngine.Object.Destroy(rifle);
                throw;
            }
        }
    }
}
