
using UnityEngine;

public class FootballGoal : MonoBehaviour
{
    public float width = 7.32f;
    public float height = 2.44f;
    public float depth = 2f;
    public float poleThickness = 0.15f;

    public Material goalMaterial;

    void Start()
    {
        CreatePost("Left Post",
            new Vector3(-width / 2, height / 2, 0),
            new Vector3(poleThickness, height, poleThickness));

        CreatePost("Right Post",
            new Vector3(width / 2, height / 2, 0),
            new Vector3(poleThickness, height, poleThickness));

        CreatePost("Crossbar",
            new Vector3(0, height, 0),
            new Vector3(width, poleThickness, poleThickness));

        CreatePost("Net Back",
            new Vector3(0, height / 2, depth),
            new Vector3(width, 0.08f, 0.08f));
    }

    void CreatePost(
        string objectName,
        Vector3 position,
        Vector3 scale)
    {
        GameObject post = GameObject.CreatePrimitive(
            PrimitiveType.Cube);

        post.name = objectName;
        post.transform.SetParent(transform);
        post.transform.localPosition = position;
        post.transform.localScale = scale;

        if (goalMaterial != null)
            post.GetComponent<Renderer>().material =
                goalMaterial;
    }
}
