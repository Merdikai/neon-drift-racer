using UnityEngine;
using UnityEngine.Rendering;
using System.Collections.Generic;

/// <summary>
/// Builds multi-tier covered motorsport grandstands around the circuit with
/// stepped seating decks, colorful roof canopies, steel trusses, and VIP skyboxes.
/// Also exposes seat anchor points so CheeringCrowd can pack fans right onto the bleachers!
/// </summary>
public static class StadiumBuilder
{
    public struct SeatSpot
    {
        public Vector3 position;
        public Vector3 lookDir;
    }

    public static List<SeatSpot> BuildGrandstands(Transform parent, TrackWaypoints tw)
    {
        var spots = new List<SeatSpot>();
        if (tw == null || tw.waypoints.Count < 12) return spots;

        var root = new GameObject("StadiumGrandstands");
        root.transform.SetParent(parent);

        var concreteMat = CyberMaterialFactory.SolidLit("M_StandConcrete", new Color(0.84f, 0.86f, 0.89f), 0.05f, 0.25f);
        var steelMat = CyberMaterialFactory.SolidLit("M_StandSteel", new Color(0.22f, 0.25f, 0.31f), 0.72f, 0.55f);
        var glassMat = CyberMaterialFactory.GlassCanopyMat();
        var seatMat = CyberMaterialFactory.GrandstandSeatMat();

        Color[] roofColors = { Palette.CurbRed, Palette.RoyalBlue, Palette.ScoreGold, Palette.NeonCyan, Palette.NeonMagenta };

        int n = tw.waypoints.Count;
        // Place 10 large covered grandstands evenly around the outside of the track
        int standCount = 10;
        for (int s = 0; s < standCount; s++)
        {
            int wpIdx = (s * (n / standCount) + 4) % n;
            var wp = tw.waypoints[wpIdx];
            Vector3 right = Vector3.Cross(Vector3.up, wp.forward).normalized;

            // Alternate outward side to safely frame the whole circuit like a real arena
            float offsetDist = tw.roadHalfWidth + 14.5f;
            Vector3 pos = wp.pos + right * offsetDist;
            pos.y = -0.1f;

            var standGO = new GameObject($"Grandstand_{s}");
            standGO.transform.SetParent(root.transform);
            standGO.transform.position = pos;
            standGO.transform.rotation = Quaternion.LookRotation(-right, Vector3.up); // face the track!

            float width = 26f;
            int tiers = 6;
            float tierHeight = 1.25f;
            float tierDepth = 1.45f;

            var roofMat = CyberMaterialFactory.SolidLit($"M_Roof_{s}", roofColors[s % roofColors.Length], 0.25f, 0.45f);

            // Base plinth
            var plinth = GameObject.CreatePrimitive(PrimitiveType.Cube);
            plinth.transform.SetParent(standGO.transform, false);
            plinth.transform.localPosition = new Vector3(0f, 0.9f, -tiers * tierDepth * 0.5f);
            plinth.transform.localScale = new Vector3(width + 1f, 1.8f, tiers * tierDepth + 2f);
            Object.Destroy(plinth.GetComponent<Collider>());
            plinth.GetComponent<Renderer>().sharedMaterial = concreteMat;

            // Front fascia banner facing track
            var fascia = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fascia.transform.SetParent(standGO.transform, false);
            fascia.transform.localPosition = new Vector3(0f, 1.15f, 0.95f);
            fascia.transform.localScale = new Vector3(width + 0.6f, 1.6f, 0.25f);
            Object.Destroy(fascia.GetComponent<Collider>());
            fascia.GetComponent<Renderer>().sharedMaterial = CyberMaterialFactory.SponsorBoardMat(s);

            // Stepped Seating Tiers
            for (int t = 0; t < tiers; t++)
            {
                float y = 1.8f + t * tierHeight;
                float z = -t * tierDepth;

                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.transform.SetParent(standGO.transform, false);
                step.transform.localPosition = new Vector3(0f, y, z);
                step.transform.localScale = new Vector3(width, tierHeight * 0.9f, tierDepth);
                Object.Destroy(step.GetComponent<Collider>());
                var sRend = step.GetComponent<Renderer>();
                sRend.sharedMaterial = seatMat;
                sRend.shadowCastingMode = ShadowCastingMode.Off;

                // Record crowd seat spots along each tier
                int fansInRow = 11;
                for (int f = 0; f < fansInRow; f++)
                {
                    float fx = Mathf.Lerp(-width * 0.44f, width * 0.44f, (float)f / (fansInRow - 1));
                    Vector3 localSeat = new Vector3(fx, y + tierHeight * 0.45f, z + 0.15f);
                    spots.Add(new SeatSpot
                    {
                        position = standGO.transform.TransformPoint(localSeat),
                        lookDir = -right
                    });
                }
            }

            // Back Wall + VIP Skybox Glass
            float backZ = -tiers * tierDepth;
            float roofY = 1.8f + tiers * tierHeight + 3.2f;

            var backWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backWall.transform.SetParent(standGO.transform, false);
            backWall.transform.localPosition = new Vector3(0f, roofY * 0.5f, backZ - 0.8f);
            backWall.transform.localScale = new Vector3(width + 1f, roofY, 0.7f);
            Object.Destroy(backWall.GetComponent<Collider>());
            backWall.GetComponent<Renderer>().sharedMaterial = concreteMat;

            var vip = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vip.transform.SetParent(standGO.transform, false);
            vip.transform.localPosition = new Vector3(0f, roofY - 1.6f, backZ + 0.25f);
            vip.transform.localScale = new Vector3(width * 0.82f, 2.2f, 1.4f);
            Object.Destroy(vip.GetComponent<Collider>());
            vip.GetComponent<Renderer>().sharedMaterial = glassMat;

            // Cantilevered Colorful Stadium Roof
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.transform.SetParent(standGO.transform, false);
            roof.transform.localPosition = new Vector3(0f, roofY + 0.5f, -tiers * tierDepth * 0.42f);
            roof.transform.localRotation = Quaternion.Euler(6f, 0f, 0f);
            roof.transform.localScale = new Vector3(width + 2.4f, 0.65f, tiers * tierDepth + 4.5f);
            Object.Destroy(roof.GetComponent<Collider>());
            roof.GetComponent<Renderer>().sharedMaterial = roofMat;

            // Roof Steel Support Columns
            for (int side = -1; side <= 1; side += 2)
            {
                var col = GameObject.CreatePrimitive(PrimitiveType.Cube);
                col.transform.SetParent(standGO.transform, false);
                col.transform.localPosition = new Vector3(side * (width * 0.48f), roofY * 0.5f, 0.1f);
                col.transform.localScale = new Vector3(0.55f, roofY, 0.55f);
                Object.Destroy(col.GetComponent<Collider>());
                col.GetComponent<Renderer>().sharedMaterial = steelMat;
            }
        }

        return spots;
    }
}
