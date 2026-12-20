using UnityEngine;

public class ProfessionalFootballPitch : MonoBehaviour
{
    public float width = 68f;
    public float length = 105f;
    public float lineWidth = 0.12f;
    public Material grassMaterial;
    public Material lineMaterial;

    private void Start()
    {
        BuildPitch();
    }

    [ContextMenu("Build Pitch")]
    public void BuildPitch()
    {
        Transform old = transform.Find("GeneratedPitch");
        if (old != null)
        {
            if (Application.isPlaying) Destroy(old.gameObject);
            else DestroyImmediate(old.gameObject);
        }

        GameObject root = new GameObject("GeneratedPitch");
        root.transform.SetParent(transform, false);

        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Grass";
        ground.transform.SetParent(root.transform, false);
        ground.transform.localPosition = Vector3.zero;
        ground.transform.localScale = new Vector3(width / 10f, 1f, length / 10f);
        if (grassMaterial != null) ground.GetComponent<Renderer>().sharedMaterial = grassMaterial;

        float x = width * 0.5f;
        float z = length * 0.5f;
        Line(root.transform, new Vector3(-x, .03f, -z), new Vector3(x, .03f, -z));
        Line(root.transform, new Vector3(-x, .03f, z), new Vector3(x, .03f, z));
        Line(root.transform, new Vector3(-x, .03f, -z), new Vector3(-x, .03f, z));
        Line(root.transform, new Vector3(x, .03f, -z), new Vector3(x, .03f, z));
        Line(root.transform, new Vector3(-x, .03f, 0), new Vector3(x, .03f, 0));
        Circle(root.transform, Vector3.zero, 9.15f, 64);

        Box(root.transform, "CenterSpot", new Vector3(0f, .04f, 0f), new Vector3(.22f, .04f, .22f));

        float boxHalf = 20.16f;
        float boxDepth = 16.5f;
        DrawPenaltyBox(root.transform, z, boxHalf, boxDepth);
        DrawPenaltyBox(root.transform, -z, boxHalf, boxDepth);
    }

    private void DrawPenaltyBox(Transform root, float endZ, float halfWidth, float depth)
    {
        float innerZ = endZ > 0 ? endZ - depth : endZ + depth;
        Line(root, new Vector3(-halfWidth, .03f, endZ), new Vector3(halfWidth, .03f, endZ));
        Line(root, new Vector3(-halfWidth, .03f, endZ), new Vector3(-halfWidth, .03f, innerZ));
        Line(root, new Vector3(halfWidth, .03f, endZ), new Vector3(halfWidth, .03f, innerZ));
        Line(root, new Vector3(-halfWidth, .03f, innerZ), new Vector3(halfWidth, .03f, innerZ));
    }

    private void Circle(Transform root, Vector3 center, float radius, int segments)
    {
        for (int i = 0; i < segments; i++)
        {
            float a = i * Mathf.PI * 2f / segments;
            float b = (i + 1) * Mathf.PI * 2f / segments;
            Vector3 p1 = center + new Vector3(Mathf.Cos(a) * radius, .03f, Mathf.Sin(a) * radius);
            Vector3 p2 = center + new Vector3(Mathf.Cos(b) * radius, .03f, Mathf.Sin(b) * radius);
            Line(root, p1, p2);
        }
    }

    private void Line(Transform root, Vector3 a, Vector3 b)
    {
        GameObject go = new GameObject("PitchLine");
        go.transform.SetParent(root, false);
        LineRenderer lr = go.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, a);
        lr.SetPosition(1, b);
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.useWorldSpace = false;
        if (lineMaterial != null) lr.sharedMaterial = lineMaterial;
        else lr.material = new Material(Shader.Find("Sprites/Default"));
    }

    private void Box(Transform root, string objectName, Vector3 position, Vector3 scale)
    {
        GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = objectName;
        go.transform.SetParent(root, false);
        go.transform.localPosition = position;
        go.transform.localScale = scale;
    }
}
