using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Builds the realistic Motorsport Circuit mesh from waypoints:
/// Racing tarmac with lane markings, FIA red-and-white rumble curbs,
/// warm gravel runoff aprons, and concrete safety walls with colorful racing stripes.
/// </summary>
public static class TrackMeshGenerator
{
    public static GameObject BuildTrack(List<TrackWaypoints.WP> wps, float roadWidth = 20f)
    {
        if (wps == null || wps.Count < 3) return null;

        var root = new GameObject("NeonTrack");

        var roadGO = new GameObject("RoadSurface");
        roadGO.transform.SetParent(root.transform);
        var roadMF = roadGO.AddComponent<MeshFilter>();
        var roadMR = roadGO.AddComponent<MeshRenderer>();
        var roadMC = roadGO.AddComponent<MeshCollider>();
        roadMR.sharedMaterial = CyberMaterialFactory.RoadAsphaltMat();

        var leftCurbGO = new GameObject("LeftFIACurb");
        leftCurbGO.transform.SetParent(root.transform);
        var leftMF = leftCurbGO.AddComponent<MeshFilter>();
        var leftMR = leftCurbGO.AddComponent<MeshRenderer>();
        leftMR.sharedMaterial = CyberMaterialFactory.NeonRumbleCurbMat(false);

        var rightCurbGO = new GameObject("RightFIACurb");
        rightCurbGO.transform.SetParent(root.transform);
        var rightMF = rightCurbGO.AddComponent<MeshFilter>();
        var rightMR = rightCurbGO.AddComponent<MeshRenderer>();
        rightMR.sharedMaterial = CyberMaterialFactory.NeonRumbleCurbMat(true);

        var gravelGO = new GameObject("GravelRunoff");
        gravelGO.transform.SetParent(root.transform);
        var gravelMF = gravelGO.AddComponent<MeshFilter>();
        var gravelMR = gravelGO.AddComponent<MeshRenderer>();
        gravelMR.sharedMaterial = CyberMaterialFactory.GravelRunoffMat();

        var barrierGO = new GameObject("TrackBarriers");
        barrierGO.transform.SetParent(root.transform);
        var barrierMF = barrierGO.AddComponent<MeshFilter>();
        var barrierMR = barrierGO.AddComponent<MeshRenderer>();
        var barrierMC = barrierGO.AddComponent<MeshCollider>();
        barrierMR.sharedMaterial = CyberMaterialFactory.TrackBarriersMat();

        int n = wps.Count;
        float halfW = roadWidth * 0.5f;

        var roadVerts = new List<Vector3>(); var roadUVs = new List<Vector2>(); var roadTris = new List<int>();
        var leftVerts = new List<Vector3>(); var leftUVs = new List<Vector2>(); var leftTris = new List<int>();
        var rightVerts = new List<Vector3>(); var rightUVs = new List<Vector2>(); var rightTris = new List<int>();
        var gravVerts = new List<Vector3>(); var gravUVs = new List<Vector2>(); var gravTris = new List<int>();
        var barVerts = new List<Vector3>(); var barUVs = new List<Vector2>(); var barTris = new List<int>();

        for (int i = 0; i <= n; i++)
        {
            var wp = wps[i % n];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;
            Vector3 center = wp.pos;

            Vector3 lRoad = center - right * halfW;
            Vector3 rRoad = center + right * halfW;
            Vector3 lCurbOuter = lRoad - right * 1.4f + Vector3.up * 0.14f;
            Vector3 rCurbOuter = rRoad + right * 1.4f + Vector3.up * 0.14f;
            Vector3 lGravOuter = lCurbOuter - right * 4.2f - Vector3.up * 0.08f;
            Vector3 rGravOuter = rCurbOuter + right * 4.2f - Vector3.up * 0.08f;

            float vRoad = (float)i / n * 48f;
            float vCurb = (float)i / n * 70f;
            float vWall = (float)i / n * 32f;

            roadVerts.Add(lRoad); roadVerts.Add(rRoad);
            roadUVs.Add(new Vector2(0f, vRoad)); roadUVs.Add(new Vector2(1f, vRoad));

            leftVerts.Add(lRoad); leftVerts.Add(lCurbOuter);
            leftUVs.Add(new Vector2(0f, vCurb)); leftUVs.Add(new Vector2(1f, vCurb));

            rightVerts.Add(rRoad); rightVerts.Add(rCurbOuter);
            rightUVs.Add(new Vector2(0f, vCurb)); rightUVs.Add(new Vector2(1f, vCurb));

            // Gravel strips on both outer sides
            gravVerts.Add(lCurbOuter); gravVerts.Add(lGravOuter);
            gravVerts.Add(rCurbOuter); gravVerts.Add(rGravOuter);
            gravUVs.Add(new Vector2(0f, vRoad)); gravUVs.Add(new Vector2(1f, vRoad));
            gravUVs.Add(new Vector2(0f, vRoad)); gravUVs.Add(new Vector2(1f, vRoad));

            // Concrete safety walls outside gravel
            barVerts.Add(lGravOuter);
            barVerts.Add(lGravOuter + Vector3.up * 2.0f);
            barVerts.Add(rGravOuter);
            barVerts.Add(rGravOuter + Vector3.up * 2.0f);
            barUVs.Add(new Vector2(vWall, 0f)); barUVs.Add(new Vector2(vWall, 1f));
            barUVs.Add(new Vector2(vWall, 0f)); barUVs.Add(new Vector2(vWall, 1f));

            if (i < n)
            {
                int rB = i * 2;
                roadTris.Add(rB); roadTris.Add(rB + 1); roadTris.Add(rB + 2);
                roadTris.Add(rB + 1); roadTris.Add(rB + 3); roadTris.Add(rB + 2);

                leftTris.Add(rB); leftTris.Add(rB + 1); leftTris.Add(rB + 2);
                leftTris.Add(rB + 1); leftTris.Add(rB + 3); leftTris.Add(rB + 2);

                rightTris.Add(rB); rightTris.Add(rB + 2); rightTris.Add(rB + 1);
                rightTris.Add(rB + 1); rightTris.Add(rB + 2); rightTris.Add(rB + 3);

                int gB = i * 4;
                gravTris.Add(gB); gravTris.Add(gB + 1); gravTris.Add(gB + 4);
                gravTris.Add(gB + 1); gravTris.Add(gB + 5); gravTris.Add(gB + 4);
                gravTris.Add(gB + 2); gravTris.Add(gB + 6); gravTris.Add(gB + 3);
                gravTris.Add(gB + 3); gravTris.Add(gB + 6); gravTris.Add(gB + 7);

                int bB = i * 4;
                barTris.Add(bB); barTris.Add(bB + 4); barTris.Add(bB + 1);
                barTris.Add(bB + 1); barTris.Add(bB + 4); barTris.Add(bB + 5);
                barTris.Add(bB + 2); barTris.Add(bB + 3); barTris.Add(bB + 6);
                barTris.Add(bB + 3); barTris.Add(bB + 7); barTris.Add(bB + 6);
            }
        }

        AssignMesh(roadMF, roadMC, "RoadMesh", roadVerts, roadUVs, roadTris);
        AssignMesh(leftMF, null, "LeftCurbMesh", leftVerts, leftUVs, leftTris);
        AssignMesh(rightMF, null, "RightCurbMesh", rightVerts, rightUVs, rightTris);
        AssignMesh(gravelMF, null, "GravelMesh", gravVerts, gravUVs, gravTris);
        AssignMesh(barrierMF, barrierMC, "BarrierMesh", barVerts, barUVs, barTris);

        return root;
    }

    static void AssignMesh(MeshFilter mf, MeshCollider mc, string name, List<Vector3> verts, List<Vector2> uvs, List<int> tris)
    {
        var mesh = new Mesh { name = name };
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mf.mesh = mesh;
        if (mc != null) mc.sharedMesh = mesh;
    }
}
