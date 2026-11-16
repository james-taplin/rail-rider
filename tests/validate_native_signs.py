"""Read installed DV scene data; export no game assets. Requires locally installed UnityPy."""
import argparse
import hashlib
import json
import re
from pathlib import Path

import UnityPy
from UnityPy.helpers.MeshHelper import MeshHandler


def run(root):
    data = root / "DerailValley_Data"
    env = UnityPy.load(str(data / "level520"))
    wanted = {"junc-left", "junc-right", "junc-left-outer-sign", "junc-right-outer-sign"}
    found = {}
    checks = []
    source = (Path(__file__).resolve().parents[1] / "SwitchSigns.cs").read_text()
    plate_text = re.findall(r"Plate\(go, Vector3.Scale\(new Vector3\((.*?)\), mirror\), new Vector3\((.*?)\)\)", source)
    plates = [tuple(tuple(float(n.strip().rstrip("f")) for n in group.split(",")) for group in pair) for pair in plate_text]
    assert len(plates) == 2, "Expected two calibrated production plates"

    def check(ok, name):
        checks.append({"check": name, "passed": bool(ok)})

    def children(go):
        transform = next(p.component.read() for p in go.m_Component if p.component.type.name == "Transform")
        return [p.read().m_GameObject.read() for p in transform.m_Children]

    def descendants(go):
        for child in children(go):
            yield child
            yield from descendants(child)

    for obj in list(env.objects):
        if obj.type.name != "GameObject":
            continue
        go = obj.read()
        if go.m_Name not in wanted or go.m_Name in found:
            continue
        nodes = list(descendants(go))
        trigger = next(n for n in nodes if n.m_Name == "SwitchTrigger")
        sign = next(n for n in nodes if n.m_Name == "switch_sign")
        mesh_filter = next(p.component.read() for p in sign.m_Component if p.component.type.name == "MeshFilter")
        mesh = mesh_filter.m_Mesh.read()
        types = []
        for pair in trigger.m_Component:
            reader = pair.component.deref()
            component = reader.read(check_read=False)
            types.append(component.m_Script.read().m_ClassName if reader.type.name == "MonoBehaviour" else reader.type.name)
        check("VisualSwitch" in types and "JunctionSwitchRemoteControllable" in types, go.m_Name + ": native switch lives on sibling SwitchTrigger")
        check(not any("Collider" in p.component.type.name for p in sign.m_Component), go.m_Name + ": visible sign has no native collider")
        check(trigger.m_Layer == 15, go.m_Name + ": broad native remote target uses excluded layer 15")
        check(mesh.m_Name == "switch_sign" and not mesh.m_IsReadable, go.m_Name + ": shared stock mesh identity and unreadable runtime geometry")
        bounds = mesh.m_LocalAABB
        values = [bounds.m_Center.x, bounds.m_Center.y, bounds.m_Center.z, bounds.m_Extent.x * 2, bounds.m_Extent.y * 2, bounds.m_Extent.z * 2]
        expected = [-.22083, 2.05785, -.15445, .63509, 4.04882, .75395]
        check(all(abs(a-b) < .0001 for a, b in zip(values, expected)), go.m_Name + ": runtime bounds calibration matches exact native export")
        handler = MeshHandler(mesh)
        handler.process()
        vertices = handler.m_Vertices
        # Main head surfaces are flat at x or z ~= .0475. Validate measured face
        # rectangles independently against the native triangles, allowing the BB's
        # 6 mm sweep radius at the rounded perimeter. No geometry is stored here.
        head = [v for v in vertices if v[1] >= 3.0598 and (v[0] > .043 or v[2] > .043)]
        covered = lambda v: any(all(abs(v[i]-center[i]) <= size[i]/2 + .006 for i in range(3)) for center, size in plates)
        check(len(head) > 30 and all(covered(v) for v in head), go.m_Name + ": upper face vertices covered within projectile-radius tolerance")
        check(all(center[1] - size[1]/2 > 3.05 for center, size in plates), go.m_Name + ": target rectangles exclude lower pole and mechanism")
        found[go.m_Name] = {"sceneObject": obj.path_id, "meshFile": mesh_filter.m_Mesh.deref().assets_file.name, "meshId": mesh_filter.m_Mesh.path_id}
        if set(found) == wanted:
            break
    check(set(found) == wanted, "all four standard layouts inspected")
    result = {"unity": "2019.4.40f1", "layouts": found, "checks": checks,
              "failures": sum(not c["passed"] for c in checks), "sourceSHA256": hashlib.sha256(source.encode()).hexdigest(),
              "provenance": {name: hashlib.sha256((data/name).read_bytes()).hexdigest() for name in ("level520", "sharedassets520.assets", "Managed/Assembly-CSharp.dll", "Managed/DV.RailTrack.dll")}}
    print(json.dumps(result, indent=2))
    return result["failures"]


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--dv-root", type=Path, default=Path(r"B:\SteamLibrary\steamapps\common\Derail Valley"))
    raise SystemExit(1 if run(parser.parse_args().dv_root) else 0)
