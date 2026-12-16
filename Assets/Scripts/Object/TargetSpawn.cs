using UnityEngine;
using TMPro;
using System.Globalization;

public class TargetSpawn : MonoBehaviour
{
    [SerializeField] GameObject _spawnArea;
    [SerializeField] GameObject _target;

    [SerializeField] float _heightOffset = -2f;

    private float width;
    private float height;
    private float depth;

    [SerializeField, Range(0.2f, 1f)] float widthScale = 1f;
    [SerializeField, Range(0.2f, 0.5f)] float heightScale = 1f;
    [SerializeField, Range(0.2f, 1f)] float depthScale = 1f;

    [SerializeField] private TMP_InputField newWidthScale;
    [SerializeField] private TMP_InputField newHeightScale;
    [SerializeField] private TMP_InputField newDepthScale;

    void Start()
    {
        Bounds b = _spawnArea.GetComponent<Renderer>().bounds;
        width = b.max.x - b.min.x;
        height = b.max.y - b.min.y;
        depth = b.max.z - b.min.z;
    }

    public Vector3 GetRandomPosition()
    {
        Bounds b = _spawnArea.GetComponent<Renderer>().bounds;

        float minX = b.center.x - width * (widthScale / 2);
        float maxX = b.center.x + width * (widthScale / 2);
        float minY = b.center.y - height * (heightScale / 2) + _heightOffset;
        float maxY = b.center.y + height * (heightScale / 2) + _heightOffset;
        float minZ = b.center.z - depth * (depthScale / 2);
        float maxZ = b.center.z + depth * (depthScale / 2);

        return new Vector3(
        Random.Range(minX, maxX),
        Random.Range(minY, maxY),
        Random.Range(minZ, maxZ)
        );
    }

    public GameObject SpawnAt(Vector3 position)
    {
        return Instantiate(_target, position, Quaternion.identity);
    }

    private static bool TryReadFloat(string text, out float value)
    {
        text = text.Replace(',', '.');   // accepte "0,5" et "0.5"
        return float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }

    public void changePosition()
    {
        if (TryReadFloat(newWidthScale.text, out float widthValue))
        {
            Debug.Log("si si");
            widthScale = Mathf.Clamp(widthValue, 0.2f, 1f);
            newWidthScale.text = widthScale.ToString("0.00", CultureInfo.InvariantCulture);
        }

        if (TryReadFloat(newHeightScale.text, out float heightValue))
        {
            heightScale = Mathf.Clamp(heightValue, 0.2f, 0.5f);
            newHeightScale.text = heightScale.ToString("0.00", CultureInfo.InvariantCulture);
        }

        if (TryReadFloat(newDepthScale.text, out float depthValue))
        {
            depthScale = Mathf.Clamp(depthValue, 0.2f, 1f);
            newDepthScale.text = depthScale.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}
