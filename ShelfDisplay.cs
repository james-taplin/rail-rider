using UnityEngine;
using custom_item_mod;

namespace RailRider
{
    static class ShelfDisplay
    {
        public static readonly Quaternion Rifle = Quaternion.Euler(0, 90, 90);

        public static void Place(CustomItem item, Quaternion rotation)
        {
            // CIM creates the sample before adding the scanner. Only move that clone.
            var shelf = item.ShopData.shelfItem.transform;
            if (shelf.childCount == 0) return;
            var sample = shelf.GetChild(0);
            if (sample.name == "ScanItem") return;
            sample.localRotation = rotation;
            sample.localPosition = Vector3.zero;

            var bounds = new Bounds();
            bool first = true;
            foreach (var filter in sample.GetComponentsInChildren<MeshFilter>(true))
            {
                var mesh = filter.sharedMesh;
                if (!mesh || !filter.TryGetComponent<MeshRenderer>(out var renderer) || !renderer.enabled) continue;
                var matrix = shelf.worldToLocalMatrix * filter.transform.localToWorldMatrix;
                // The runtime GLBs are readable. Use corners for imported non-readable meshes.
                if (mesh.isReadable)
                {
                    foreach (var vertex in mesh.vertices) Include(matrix.MultiplyPoint3x4(vertex));
                }
                else
                {
                    var b = mesh.bounds;
                    for (int i = 0; i < 8; i++)
                        Include(matrix.MultiplyPoint3x4(new Vector3(
                            (i & 1) == 0 ? b.min.x : b.max.x,
                            (i & 2) == 0 ? b.min.y : b.max.y,
                            (i & 4) == 0 ? b.min.z : b.max.z)));
                }
            }
            // ShelfPlacer centres X at the front lip. Stock extends into negative Z.
            if (!first) sample.localPosition = new Vector3(-bounds.center.x, -bounds.min.y, -.025f - bounds.max.z);

            void Include(Vector3 point)
            {
                if (first) { bounds = new Bounds(point, Vector3.zero); first = false; }
                else bounds.Encapsulate(point);
            }
        }
    }
}
