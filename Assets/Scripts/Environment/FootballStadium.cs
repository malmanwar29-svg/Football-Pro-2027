
using UnityEngine;

public class FootballStadium : MonoBehaviour
{
    [Header("Stadium Dimensions")]
    public float pitchWidth = 68f;
    public float pitchLength = 105f;
    public float standHeight = 13f;
    public float standDepth = 17f;

    [Header("Crowd")]
    [Range(100, 3000)]
    public int crowdCount = 1200;

    public Material concreteMaterial;
    public Material seatMaterial;
    public Material[] crowdMaterials;

    [Header("Lighting")]
    public bool createFloodlights = true;

    void Start()
    {
        CreateStands();
        CreateCrowd();
        if (createFloodlights)
            CreateFloodlightsSystem();
    }

    void CreateStands()
    {
        CreateStand("North Stand",
            new Vector3(0, standHeight / 2,
            pitchLength / 2 + standDepth / 2),
            new Vector3(pitchWidth + 2 * standDepth,
            standHeight, standDepth));

        CreateStand("South Stand",
            new Vector3(0, standHeight / 2,
            -pitchLength / 2 - standDepth / 2),
            new Vector3(pitchWidth + 2 * standDepth,
            standHeight, standDepth));

        CreateStand("East Stand",
            new Vector3(pitchWidth / 2 + standDepth / 2,
            standHeight / 2, 0),
            new Vector3(standDepth, standHeight, pitchLength));

        CreateStand("West Stand",
            new Vector3(-pitchWidth / 2 - standDepth / 2,
            standHeight / 2, 0),
            new Vector3(standDepth, standHeight, pitchLength));
    }

    void CreateStand(string name, Vector3 position, Vector3 scale)
    {
        GameObject stand = GameObject.CreatePrimitive(
            PrimitiveType.Cube);

        stand.name = name;
        stand.transform.SetParent(transform);
        stand.transform.localPosition = position;
        stand.transform.localScale = scale;

        if (concreteMaterial != null)
            stand.GetComponent<Renderer>().material =
                concreteMaterial;
    }

    void CreateCrowd()
    {
        if (crowdMaterials == null ||
            crowdMaterials.Length == 0)
            return;

        GameObject crowdParent = new GameObject("Stadium Crowd");
        crowdParent.transform.SetParent(transform);

        for (int i = 0; i < crowdCount; i++)
        {
            int side = i % 4;
            float randomHeight = Random.Range(1.5f, standHeight - 1f);
            float randomPosition = Random.Range(-0.5f, 0.5f);

            Vector3 position;

            if (side == 0 || side == 1)
            {
                float x = Random.Range(
                    -pitchWidth / 2 - standDepth,
                    pitchWidth / 2 + standDepth);

                float z = side == 0
                    ? pitchLength / 2 + standDepth / 2
                    : -pitchLength / 2 - standDepth / 2;

                position = new Vector3(x, randomHeight,
                    z + randomPosition);
            }
            else
            {
                float z = Random.Range(
                    -pitchLength / 2,
                    pitchLength / 2);

                float x = side == 2
                    ? pitchWidth / 2 + standDepth / 2
                    : -pitchWidth / 2 - standDepth / 2;

                position = new Vector3(
                    x + randomPosition,
                    randomHeight,
                    z);
            }

            CreateSpectator(
                crowdParent.transform,
                position,
                crowdMaterials[Random.Range(
                    0, crowdMaterials.Length)]);
        }
    }

    void CreateSpectator(
        Transform parent,
        Vector3 position,
        Material material)
    {
        GameObject spectator = GameObject.CreatePrimitive(
            PrimitiveType.Capsule);

        spectator.name = "Spectator";
        spectator.transform.SetParent(parent);
        spectator.transform.localPosition = position;
        spectator.transform.localScale =
            new Vector3(0.22f, 0.42f, 0.22f);

        Renderer renderer = spectator.GetComponent<Renderer>();
        renderer.sharedMaterial = material;

        Collider col = spectator.GetComponent<Collider>();
        if (col != null)
            Destroy(col);
    }

    void CreateFloodlightsSystem()
    {
        CreateFloodlight(new Vector3(-43, 23, 60));
        CreateFloodlight(new Vector3(43, 23, 60));
        CreateFloodlight(new Vector3(-43, 23, -60));
        CreateFloodlight(new Vector3(43, 23, -60));
    }

    void CreateFloodlight(Vector3 position)
    {
        GameObject pole = GameObject.CreatePrimitive(
            PrimitiveType.Cylinder);

        pole.name = "Stadium Floodlight";
        pole.transform.SetParent(transform);
        pole.transform.localPosition =
            position + Vector3.down * 11.5f;

        pole.transform.localScale =
            new Vector3(0.45f, 11.5f, 0.45f);

        GameObject lamp = new GameObject("Floodlight Lamp");
        lamp.transform.SetParent(transform);
        lamp.transform.localPosition =
            position + Vector3.down * 1.5f;

        Light lightSource = lamp.AddComponent<Light>();
        lightSource.type = LightType.Spot;
        lightSource.range = 65f;
        lightSource.intensity = 5f;
        lightSource.spotAngle = 90f;
    }
}
