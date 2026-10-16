using UnityEngine;

public class SensorLight : MonoBehaviour
{
    public Material beamMaterial;
    public Material sensorMaterial;
    public Transform startPoint;
    public float baseWidth = 2f;
    public float length = 5f;
    public int segments = 10;
    public LayerMask obstacleLayer;
    [ColorUsage(true, true)]
    public Color detectedColor = Color.red;
    [ColorUsage(true, true)]
    public Color normalColor = Color.green;
    public CloseOpenDoor door;
    public bool isDetecting;

    public float angle = 15f;

    private MeshFilter meshFilter;
    private Mesh mesh;
    private bool detected;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        mesh = new Mesh();
        meshFilter.mesh = mesh;

        MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
        if (beamMaterial != null)
        {
            meshRenderer.material = beamMaterial;
        }

        GenerateBeam();
    }

    private void Update()
    {
        if (isDetecting)
        {
            GenerateBeam();
        }
    }

    void GenerateBeam()
    {
        detected = false;
        int numVertices = (segments + 1) * 2 + 1;
        int numTriangles = segments * 3;
        Vector3[] vertices = new Vector3[numVertices];
        int[] triangles = new int[numTriangles];
        Color[] colors = new Color[numVertices];
        Vector2[] uvs = new Vector2[numVertices];

        vertices[0] = transform.InverseTransformPoint(startPoint.position);
        colors[0] = normalColor;
        uvs[0] = new Vector2(0.5f, 1.0f);

        float step = baseWidth / segments;
        Quaternion rotation = Quaternion.AngleAxis(angle, -transform.forward);

        for (int i = 0; i <= segments; i++)
        {
            float x = -baseWidth / 2 + step * i;

            Vector3 localDirection = new Vector3(x, -length, 0);
            Vector3 worldDirection = transform.TransformDirection(rotation * localDirection);

            RaycastHit hit;
            float hitDistance = length;


            if (Physics.Raycast(startPoint.position, worldDirection.normalized, out hit, length, obstacleLayer))
            {
                detected = true;
                hitDistance = hit.distance;
                colors[i * 2 + 1] = detectedColor;
                colors[i * 2 + 2] = detectedColor;
            }
            else
            {
                colors[i * 2 + 1] = normalColor;
                colors[i * 2 + 2] = normalColor;
            }

            Debug.DrawRay(
    startPoint.position,
    worldDirection.normalized * hitDistance,
    Color.blue,
    20
);

            Vector3 baseVertex = new Vector3(x, 0, 0);
            Vector3 hitVertex = new Vector3(x, -hitDistance, 0);
            vertices[i * 2 + 1] = rotation * hitVertex;
            vertices[i * 2 + 2] = rotation * baseVertex;

            float uvX = (float)i / segments;
            uvs[i * 2 + 1] = new Vector2(uvX, 0);
            uvs[i * 2 + 2] = new Vector2(uvX, 1);
        }

        if (detected)
        {
            beamMaterial.color = detectedColor;
            sensorMaterial.color = detectedColor;
            door.personWaiting = 1;
        }
        else
        {
            beamMaterial.color = normalColor;
            sensorMaterial.color = normalColor;
            door.personWaiting = 0;
        }

        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i * 2 + 1;
            triangles[i * 3 + 2] = i * 2 + 3;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.uv = uvs;

        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
