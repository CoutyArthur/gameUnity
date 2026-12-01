using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Tracer : MonoBehaviour
{
    [SerializeField] private LineRenderer tracer;

    [Header("Raycast")]
    [SerializeField] private float maxDistance = 100f;
    [SerializeField] private LayerMask layerMask = ~0;

    [Header("Points")]
    [SerializeField, Min(1f)] private float pointsPerUnit = 5f;

    [Header("Noise")]
    [SerializeField] private float noiseScale = 1f;
    [SerializeField] private float noisePower = 1f;

    [Header("Timing")]
    [SerializeField] private float dissolveDuration = 1f;
    [SerializeField] private float distortionDuration = 0.25f;

    // Reference du paramètre dans le Shader Graph (Graph Inspector > Reference)
    private const string DissolveProperty = "_Dissolve";

    private MaterialPropertyBlock block;
    private int dissolveId;

    private Vector3[] basePoints;
    private Vector3 right, up;
    private float distance, seed, timer;
    private bool fired;

    void Reset() => tracer = GetComponent<LineRenderer>();

    void Awake()
    {
        if (tracer == null) tracer = GetComponent<LineRenderer>();
        block = new MaterialPropertyBlock();
        dissolveId = Shader.PropertyToID(DissolveProperty);
    }

    public void Fire(Vector3 start, Vector3 direction)
    {
        direction.Normalize();

        distance = maxDistance;
        if (Physics.Raycast(start, direction, out RaycastHit hit, maxDistance, layerMask, QueryTriggerInteraction.Ignore))
            distance = hit.distance;

        Vector3 end = start + direction * distance;

        int count = Mathf.Max(2, Mathf.CeilToInt(distance * pointsPerUnit) + 1);
        basePoints = new Vector3[count];
        for (int i = 0; i < count; i++)
            basePoints[i] = Vector3.Lerp(start, end, i / (count - 1f));

        // Axes perpendiculaires au tir, pour décaler les points
        Vector3 helper = Mathf.Abs(Vector3.Dot(direction, Vector3.up)) > 0.99f ? Vector3.forward : Vector3.up;
        right = Vector3.Cross(helper, direction).normalized;
        up = Vector3.Cross(direction, right).normalized;

        tracer.useWorldSpace = true;
        tracer.positionCount = count;

        seed = Random.value * 100f;
        timer = 0f;
        fired = true;

        UpdateLine(1f);
        ApplyDissolve(0f);
    }

    void Update()
    {
        if (!fired) return;

        timer += Time.deltaTime;

        float distortion = distortionDuration > 0f ? 1f - Mathf.Clamp01(timer / distortionDuration) : 0f;
        UpdateLine(distortion);

        ApplyDissolve(Mathf.Clamp01(timer / dissolveDuration));

        if (timer >= dissolveDuration) Destroy(gameObject);
    }

    private void UpdateLine(float distortion)
    {
        int last = basePoints.Length - 1;
        for (int i = 0; i <= last; i++)
        {
            float s = (float)i / last * distance;            // abscisse le long du tir (indépendante de la densité de points)
            float edge = Mathf.Sin(Mathf.PI * i / last);     // 0 aux extrémités : début et fin restent fixes

            float nx = Mathf.PerlinNoise(s * noiseScale + seed, timer * 8f) * 2f - 1f;
            float ny = Mathf.PerlinNoise(s * noiseScale + seed, timer * 8f + 100f) * 2f - 1f;

            Vector3 offset = (right * nx + up * ny) * (noisePower * distortion * edge);
            tracer.SetPosition(i, basePoints[i] + offset);
        }
    }

    private void ApplyDissolve(float value)
    {
        tracer.GetPropertyBlock(block);
        block.SetFloat(dissolveId, value);
        tracer.SetPropertyBlock(block);
    }
}