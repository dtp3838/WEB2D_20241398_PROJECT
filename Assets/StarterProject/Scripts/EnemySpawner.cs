
using System.Collections;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;

    [Header("디졸브 스타일")]
    [SerializeField] Material fireMaterial;
    [SerializeField] Material magicMaterial;
    [Range(0f, 1f)]
    [SerializeField] float magicChance = 0.5f;

    [SerializeField] float spawnInterval = 2f;
    [SerializeField] float minSpawnInterval = 0.3f;
    [SerializeField] float spawnRadius = 13f;
    [SerializeField] int maxEnemies = 50;

    [Header("스폰 위치 검사 (v8)")]
    [SerializeField] int spawnAttempts = 12;
    [SerializeField] float clearRadius = 0.45f;
    [SerializeField] float edgeMargin = 2f;

    ObjectPool _pool;
    Transform _player;
    Bounds _area;
    bool _hasArea;

    void Start()
    {
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) _player = p.transform;

        _pool = gameObject.AddComponent<ObjectPool>();
        _pool.Initialize(enemyPrefab, 25);

        CacheSpawnArea();
        StartCoroutine(SpawnLoop());
        StartCoroutine(DiffLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);

            if (_player && _pool.ActiveCount < maxEnemies)
                Spawn();
        }
    }

    IEnumerator DiffLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(60f);
            spawnInterval = Mathf.Max(
                minSpawnInterval, spawnInterval - 0.05f);
        }
    }

    void Spawn()
    {
        if (!TryFindSpawnPos(out var pos)) return;

        var go = _pool.Get();
        if (go == null) return;

        go.transform.position = pos;
        go.GetComponent<Health>()?.Heal(99999f);

        // 화염 또는 마법 스타일 랜덤 적용
        var sr = go.GetComponent<SpriteRenderer>();

        if (sr != null)
        {
            Material selected = Random.value < magicChance
                ? magicMaterial
                : fireMaterial;

            if (selected != null)
            {
                Material instance = sr.material;

                if (instance.shader == selected.shader)
                {
                    instance.CopyPropertiesFromMaterial(selected);
                    instance.SetFloat("_DissolveAmount", 0f);
                    instance.SetFloat("_FlashAmount", 0f);
                }
            }
        }
    }

    void CacheSpawnArea()
    {
        foreach (var map in Object.FindObjectsByType<Tilemap>(
            FindObjectsInactive.Exclude))
        {
            var b = map.localBounds;
            b.center += map.transform.position;

            if (!_hasArea)
            {
                _area = b;
                _hasArea = true;
            }
            else
            {
                _area.Encapsulate(b);
            }
        }

        if (_hasArea)
            _area.Expand(new Vector3(
                -edgeMargin * 2f,
                -edgeMargin * 2f, 0f));
    }

    bool TryFindSpawnPos(out Vector2 pos)
    {
        for (int i = 0; i < spawnAttempts; i++)
        {
            float t = spawnAttempts > 1
                ? i / (float)(spawnAttempts - 1)
                : 0f;

            float r = spawnRadius * Mathf.Lerp(1f, 0.45f, t);
            float a = Random.Range(0f, Mathf.PI * 2f);

            pos = (Vector2)_player.position
                + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;

            if (IsValid(pos)) return true;
        }

        pos = default;
        return false;
    }

    bool IsValid(Vector2 pos)
    {
        if (_hasArea &&
            (pos.x < _area.min.x || pos.x > _area.max.x ||
             pos.y < _area.min.y || pos.y > _area.max.y))
            return false;

        foreach (var hit in Physics2D.OverlapCircleAll(
            pos, clearRadius))
        {
            var rb = hit.attachedRigidbody;

            if (rb != null &&
                rb.bodyType == RigidbodyType2D.Static)
                return false;
        }

        return true;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        if (!_hasArea) return;

        Gizmos.color = new Color(0.3f, 1f, 0.4f, 0.6f);

        Gizmos.DrawWireCube(_area.center,
            new Vector3(_area.size.x, _area.size.y, 0f));
    }
#endif
}
