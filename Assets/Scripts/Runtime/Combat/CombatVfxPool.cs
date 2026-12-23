using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ChronoCoalition.Runtime.Combat
{
    public class CombatVfxPool : MonoBehaviour
    {
        private const int PrewarmRingCount = 32;
        private const int PrewarmSparkCount = 128;

        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        private static bool _quitting;

        public static CombatVfxPool Instance { get; private set; }

        private struct RingEffect
        {
            public GameObject Go;
            public Transform Tr;
            public MeshRenderer Renderer;
            public Color BaseColor;
            public float Elapsed;
            public float Duration;
            public float StartScale;
            public float EndScale;
        }

        private struct SparkEffect
        {
            public GameObject Go;
            public Transform Tr;
            public MeshRenderer Renderer;
            public Vector3 Velocity;
            public Vector3 SpinDegPerSec;
            public Color BaseColor;
            public float Gravity;
            public float Drag;
            public float Elapsed;
            public float Duration;
            public float StartScale;
            public float EndScale;
        }

        private readonly List<RingEffect> _freeRings = new List<RingEffect>(PrewarmRingCount);
        private readonly List<RingEffect> _activeRings = new List<RingEffect>(PrewarmRingCount + 16);
        private readonly List<SparkEffect> _freeSparks = new List<SparkEffect>(PrewarmSparkCount);
        private readonly List<SparkEffect> _activeSparks = new List<SparkEffect>(PrewarmSparkCount + 32);

        private Material _transparentMat;
        private Mesh _ringMesh;
        private Mesh _discMesh;
        private Mesh _shardMesh;
        private Mesh _lineMesh;
        private MaterialPropertyBlock _mpb;
        private Transform _poolRoot;
        private bool _initialized;

        public Material SharedTransparentMaterial
        {
            get
            {
                EnsureInitialized();
                return _transparentMat;
            }
        }

        public Mesh SharedRingMesh
        {
            get
            {
                EnsureInitialized();
                return _ringMesh;
            }
        }

        public Mesh SharedDiscMesh
        {
            get
            {
                EnsureInitialized();
                return _discMesh;
            }
        }

        public Mesh SharedLineMesh
        {
            get
            {
                EnsureInitialized();
                return _lineMesh;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ResetStaticState()
        {
            _quitting = false;
            Instance = null;
        }

        public static CombatVfxPool EnsureInScene()
        {
            if (_quitting)
            {
                return null;
            }

            if (Instance != null)
            {
                Instance.EnsureInitialized();
                return Instance;
            }

            CombatVfxPool existing = FindFirstObjectByType<CombatVfxPool>();
            if (existing != null)
            {
                Instance = existing;
                existing.EnsureInitialized();
                return existing;
            }

            GameObject go = new GameObject("CombatVfxPool");
            CombatVfxPool created = go.AddComponent<CombatVfxPool>();
            created.EnsureInitialized();
            return created;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                DestroySafe(gameObject);
                return;
            }

            Instance = this;
            EnsureInitialized();
        }

        private void OnApplicationQuit()
        {
            _quitting = true;
        }

        private void OnDestroy()
        {
            if (_transparentMat != null)
            {
                DestroySafe(_transparentMat);
                _transparentMat = null;
            }

            if (_ringMesh != null)
            {
                DestroySafe(_ringMesh);
                _ringMesh = null;
            }

            if (_discMesh != null)
            {
                DestroySafe(_discMesh);
                _discMesh = null;
            }

            if (_shardMesh != null)
            {
                DestroySafe(_shardMesh);
                _shardMesh = null;
            }

            if (_lineMesh != null)
            {
                DestroySafe(_lineMesh);
                _lineMesh = null;
            }

            _freeRings.Clear();
            _activeRings.Clear();
            _freeSparks.Clear();
            _activeSparks.Clear();

            if (Instance == this)
            {
                Instance = null;
            }
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f)
            {
                return;
            }

            UpdateRings(dt);
            UpdateSparks(dt);
        }

        // Anel rapido + 4 fagulhas radiais (~0.18 s) na paleta da Biblia.
        public void SpawnHitSpark(Vector3 pos, Color color, float scale = 0.7f)
        {
            EnsureInitialized();
            if (_transparentMat == null)
            {
                return;
            }

            float safeScale = Mathf.Max(0.1f, scale);
            float flashMult = GetFlashMultiplier();

            Color ringCol = color;
            ringCol.a = Mathf.Clamp01((color.a > 0.01f ? color.a : 1f) * 0.85f * flashMult);
            SpawnRingInternal(pos, ringCol, 0.18f, 0.18f * safeScale, 0.95f * safeScale);

            Color sparkCol = color;
            sparkCol.a = Mathf.Clamp01((color.a > 0.01f ? color.a : 1f) * 0.95f * flashMult);

            float baseAngle = Random.Range(0f, Mathf.PI * 2f);
            for (int i = 0; i < 4; i++)
            {
                float angle = baseAngle + i * (Mathf.PI * 0.5f) + Random.Range(-0.28f, 0.28f);
                float speed = Random.Range(3.6f, 5.4f) * safeScale;
                Vector3 vel = new Vector3(
                    Mathf.Cos(angle) * speed,
                    Random.Range(1.4f, 2.8f) * safeScale,
                    Mathf.Sin(angle) * speed);
                Vector3 spin = new Vector3(
                    Random.Range(-420f, 420f),
                    Random.Range(-420f, 420f),
                    Random.Range(-420f, 420f));
                float dur = Random.Range(0.15f, 0.20f);
                SpawnSparkInternal(pos, vel, spin, sparkCol, 12f, 3.5f, dur, 0.26f * safeScale, 0.04f * safeScale);
            }
        }

        // Explosao de dissipacao para inimigos (anel + 6 estilhacos ~0.32 s) ou torres (onda r=5.5 m + 10 destrocos ~0.65 s).
        public void SpawnDeathBurst(Vector3 pos, Color primaryColor, Color accentColor, float scale = 1.0f, bool isTower = false)
        {
            EnsureInitialized();
            if (_transparentMat == null)
            {
                return;
            }

            float safeScale = Mathf.Max(0.15f, scale);
            float flashMult = GetFlashMultiplier();
            float pAlpha = primaryColor.a > 0.01f ? primaryColor.a : 1f;
            float aAlpha = accentColor.a > 0.01f ? accentColor.a : 1f;

            if (isTower)
            {
                Vector3 groundPos = new Vector3(pos.x, Mathf.Max(0.12f, pos.y * 0.25f), pos.z);
                Color outerRingCol = primaryColor;
                outerRingCol.a = Mathf.Clamp01(pAlpha * 0.92f * flashMult);
                SpawnRingInternal(groundPos, outerRingCol, 0.65f, 0.75f, 5.5f);

                Color innerRingCol = accentColor;
                innerRingCol.a = Mathf.Clamp01(aAlpha * 0.78f * flashMult);
                SpawnRingInternal(groundPos + Vector3.up * 0.05f, innerRingCol, 0.42f, 0.45f, 3.8f);

                float baseAngle = Random.Range(0f, Mathf.PI * 2f);
                for (int i = 0; i < 10; i++)
                {
                    float angle = baseAngle + (i / 10f) * Mathf.PI * 2f + Random.Range(-0.2f, 0.2f);
                    float speed = Random.Range(3.6f, 6.8f) * safeScale;
                    Vector3 vel = new Vector3(
                        Mathf.Cos(angle) * speed,
                        Random.Range(5.2f, 8.6f) * safeScale,
                        Mathf.Sin(angle) * speed);
                    Vector3 spin = new Vector3(
                        Random.Range(-360f, 360f),
                        Random.Range(-360f, 360f),
                        Random.Range(-360f, 360f));
                    Color col = (i % 2 == 0) ? primaryColor : accentColor;
                    col.a = Mathf.Clamp01(((i % 2 == 0) ? pAlpha : aAlpha) * 0.95f * flashMult);
                    float dur = Random.Range(0.55f, 0.72f);
                    SpawnSparkInternal(
                        pos + Vector3.up * 0.55f,
                        vel,
                        spin,
                        col,
                        16f,
                        1.1f,
                        dur,
                        0.48f * safeScale,
                        0.08f * safeScale);
                }

                return;
            }

            Vector3 ringPos = new Vector3(pos.x, Mathf.Max(0.08f, pos.y * 0.2f), pos.z);
            Color deathRingCol = primaryColor;
            deathRingCol.a = Mathf.Clamp01(pAlpha * 0.88f * flashMult);
            SpawnRingInternal(ringPos, deathRingCol, 0.32f, 0.32f * safeScale, 2.05f * safeScale);

            float enemyBaseAngle = Random.Range(0f, Mathf.PI * 2f);
            for (int i = 0; i < 6; i++)
            {
                float angle = enemyBaseAngle + (i / 6f) * Mathf.PI * 2f + Random.Range(-0.25f, 0.25f);
                float speed = Random.Range(2.6f, 4.6f) * safeScale;
                Vector3 vel = new Vector3(
                    Mathf.Cos(angle) * speed,
                    Random.Range(3.2f, 5.2f) * safeScale,
                    Mathf.Sin(angle) * speed);
                Vector3 spin = new Vector3(
                    Random.Range(-420f, 420f),
                    Random.Range(-420f, 420f),
                    Random.Range(-420f, 420f));
                Color col = (i % 2 == 0) ? primaryColor : accentColor;
                col.a = Mathf.Clamp01(((i % 2 == 0) ? pAlpha : aAlpha) * 0.95f * flashMult);
                float dur = Random.Range(0.28f, 0.38f);
                SpawnSparkInternal(
                    pos + Vector3.up * 0.2f,
                    vel,
                    spin,
                    col,
                    14f,
                    1.8f,
                    dur,
                    0.34f * safeScale,
                    0.05f * safeScale);
            }
        }

        private void EnsureInitialized()
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;
            _mpb = new MaterialPropertyBlock();

            GameObject rootGo = new GameObject("VfxPoolItems");
            rootGo.transform.SetParent(transform, false);
            _poolRoot = rootGo.transform;

            _ringMesh = CreateFlatRingMesh(0.72f, 1.0f, 32);
            _discMesh = CreateFlatDiscMesh(1.0f, 24);
            _shardMesh = CreateOctaShardMesh(0.55f);
            _lineMesh = CreateAimLineMesh();
            _transparentMat = CreateTransparentUnlitMaterial();

            if (_transparentMat == null)
            {
                return;
            }

            for (int i = 0; i < PrewarmRingCount; i++)
            {
                _freeRings.Add(CreateRingEntry(i));
            }

            for (int i = 0; i < PrewarmSparkCount; i++)
            {
                _freeSparks.Add(CreateSparkEntry(i));
            }
        }

        private RingEffect CreateRingEntry(int index)
        {
            GameObject go = new GameObject("VfxRing_" + index);
            go.transform.SetParent(_poolRoot, false);

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = _ringMesh;

            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = _transparentMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off;
            mr.reflectionProbeUsage = ReflectionProbeUsage.Off;

            go.SetActive(false);
            return new RingEffect
            {
                Go = go,
                Tr = go.transform,
                Renderer = mr
            };
        }

        private SparkEffect CreateSparkEntry(int index)
        {
            GameObject go = new GameObject("VfxSpark_" + index);
            go.transform.SetParent(_poolRoot, false);

            MeshFilter mf = go.AddComponent<MeshFilter>();
            mf.sharedMesh = _shardMesh;

            MeshRenderer mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = _transparentMat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            mr.lightProbeUsage = LightProbeUsage.Off;
            mr.reflectionProbeUsage = ReflectionProbeUsage.Off;

            go.SetActive(false);
            return new SparkEffect
            {
                Go = go,
                Tr = go.transform,
                Renderer = mr
            };
        }

        private void SpawnRingInternal(Vector3 pos, Color color, float duration, float startScale, float endScale)
        {
            RingEffect item;
            if (_freeRings.Count > 0)
            {
                int last = _freeRings.Count - 1;
                item = _freeRings[last];
                _freeRings.RemoveAt(last);
            }
            else if (_activeRings.Count > 0)
            {
                // Recicla o efeito mais antigo para manter zero alocacoes em combate intenso.
                item = _activeRings[0];
                _activeRings.RemoveAt(0);
            }
            else
            {
                return;
            }

            if (item.Go == null)
            {
                return;
            }

            item.BaseColor = color;
            item.Elapsed = 0f;
            item.Duration = Mathf.Max(0.05f, duration);
            item.StartScale = startScale;
            item.EndScale = endScale;

            item.Tr.position = pos;
            item.Tr.rotation = Quaternion.identity;
            item.Tr.localScale = new Vector3(startScale, 1f, startScale);
            ApplyColor(item.Renderer, color);
            item.Go.SetActive(true);

            _activeRings.Add(item);
        }

        private void SpawnSparkInternal(
            Vector3 pos,
            Vector3 velocity,
            Vector3 spinDegPerSec,
            Color color,
            float gravity,
            float drag,
            float duration,
            float startScale,
            float endScale)
        {
            SparkEffect item;
            if (_freeSparks.Count > 0)
            {
                int last = _freeSparks.Count - 1;
                item = _freeSparks[last];
                _freeSparks.RemoveAt(last);
            }
            else if (_activeSparks.Count > 0)
            {
                item = _activeSparks[0];
                _activeSparks.RemoveAt(0);
            }
            else
            {
                return;
            }

            if (item.Go == null)
            {
                return;
            }

            item.Velocity = velocity;
            item.SpinDegPerSec = spinDegPerSec;
            item.BaseColor = color;
            item.Gravity = gravity;
            item.Drag = drag;
            item.Elapsed = 0f;
            item.Duration = Mathf.Max(0.05f, duration);
            item.StartScale = startScale;
            item.EndScale = endScale;

            item.Tr.position = pos;
            item.Tr.rotation = Quaternion.Euler(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f));
            item.Tr.localScale = new Vector3(startScale, startScale, startScale);
            ApplyColor(item.Renderer, color);
            item.Go.SetActive(true);

            _activeSparks.Add(item);
        }

        private void UpdateRings(float dt)
        {
            for (int i = _activeRings.Count - 1; i >= 0; i--)
            {
                RingEffect item = _activeRings[i];
                if (item.Go == null)
                {
                    _activeRings.RemoveAt(i);
                    continue;
                }

                item.Elapsed += dt;
                if (item.Elapsed >= item.Duration)
                {
                    item.Go.SetActive(false);
                    _activeRings.RemoveAt(i);
                    _freeRings.Add(item);
                    continue;
                }

                float t = item.Elapsed / item.Duration;
                float easeOut = 1f - (1f - t) * (1f - t);
                float radius = Mathf.Lerp(item.StartScale, item.EndScale, easeOut);
                item.Tr.localScale = new Vector3(radius, 1f, radius);

                Color c = item.BaseColor;
                c.a = item.BaseColor.a * (1f - t);
                ApplyColor(item.Renderer, c);

                _activeRings[i] = item;
            }
        }

        private void UpdateSparks(float dt)
        {
            for (int i = _activeSparks.Count - 1; i >= 0; i--)
            {
                SparkEffect item = _activeSparks[i];
                if (item.Go == null)
                {
                    _activeSparks.RemoveAt(i);
                    continue;
                }

                item.Elapsed += dt;
                if (item.Elapsed >= item.Duration)
                {
                    item.Go.SetActive(false);
                    _activeSparks.RemoveAt(i);
                    _freeSparks.Add(item);
                    continue;
                }

                Vector3 vel = item.Velocity;
                vel.y -= item.Gravity * dt;
                if (item.Drag > 0f)
                {
                    float damp = Mathf.Exp(-item.Drag * dt);
                    vel.x *= damp;
                    vel.z *= damp;
                }
                item.Velocity = vel;

                Vector3 pos = item.Tr.position + vel * dt;
                if (pos.y < 0.04f)
                {
                    pos.y = 0.04f;
                }
                item.Tr.position = pos;
                item.Tr.Rotate(item.SpinDegPerSec * dt, Space.Self);

                float t = item.Elapsed / item.Duration;
                float s = Mathf.Lerp(item.StartScale, item.EndScale, t);
                item.Tr.localScale = new Vector3(s, s, s);

                Color c = item.BaseColor;
                c.a = item.BaseColor.a * (1f - t * t);
                ApplyColor(item.Renderer, c);

                _activeSparks[i] = item;
            }
        }

        private void ApplyColor(MeshRenderer renderer, Color color)
        {
            if (renderer == null)
            {
                return;
            }

            _mpb.Clear();
            _mpb.SetColor(BaseColorId, color);
            _mpb.SetColor(ColorId, color);
            renderer.SetPropertyBlock(_mpb);
        }

        private static float GetFlashMultiplier()
        {
            return (GameApp.HasInstance && GameApp.Instance.Settings != null && GameApp.Instance.Settings.ReducedFlash)
                ? 0.5f
                : 1.0f;
        }

        private static Material CreateTransparentUnlitMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                return null;
            }

            Material mat = new Material(shader);
            mat.name = "Mat_CombatVfxPool_Runtime";
            mat.hideFlags = HideFlags.DontSave;
            mat.SetColor(BaseColorId, Color.white);
            if (mat.HasProperty(ColorId))
            {
                mat.SetColor(ColorId, Color.white);
            }
            if (mat.HasProperty("_Surface"))
            {
                mat.SetFloat("_Surface", 1f);
            }
            if (mat.HasProperty("_Blend"))
            {
                mat.SetFloat("_Blend", 0f);
            }
            if (mat.HasProperty("_SrcBlend"))
            {
                mat.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            }
            if (mat.HasProperty("_DstBlend"))
            {
                mat.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            }
            if (mat.HasProperty("_ZWrite"))
            {
                mat.SetFloat("_ZWrite", 0f);
            }
            if (mat.HasProperty("_Cull"))
            {
                mat.SetFloat("_Cull", (float)CullMode.Off);
            }

            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "Transparent");
            mat.renderQueue = (int)RenderQueue.Transparent + 10;
            mat.enableInstancing = true;
            return mat;
        }

        private static Mesh CreateFlatRingMesh(float innerRadius, float outerRadius, int segments)
        {
            Vector3[] verts = new Vector3[segments * 2];
            Vector3[] normals = new Vector3[segments * 2];
            Vector2[] uvs = new Vector2[segments * 2];
            int[] tris = new int[segments * 6];

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;
                float ang = t * Mathf.PI * 2f;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);

                verts[i * 2] = new Vector3(ca * innerRadius, 0f, sa * innerRadius);
                verts[i * 2 + 1] = new Vector3(ca * outerRadius, 0f, sa * outerRadius);
                normals[i * 2] = Vector3.up;
                normals[i * 2 + 1] = Vector3.up;
                uvs[i * 2] = new Vector2(t, 0f);
                uvs[i * 2 + 1] = new Vector2(t, 1f);

                int next = (i + 1) % segments;
                int a = i * 2;
                int b = i * 2 + 1;
                int c = next * 2;
                int d = next * 2 + 1;
                int ti = i * 6;

                tris[ti] = a;
                tris[ti + 1] = c;
                tris[ti + 2] = b;
                tris[ti + 3] = b;
                tris[ti + 4] = c;
                tris[ti + 5] = d;
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CombatVfxRing_Runtime";
            mesh.hideFlags = HideFlags.DontSave;
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateFlatDiscMesh(float radius, int segments)
        {
            Vector3[] verts = new Vector3[segments + 1];
            Vector3[] normals = new Vector3[segments + 1];
            Vector2[] uvs = new Vector2[segments + 1];
            int[] tris = new int[segments * 3];

            verts[0] = Vector3.zero;
            normals[0] = Vector3.up;
            uvs[0] = new Vector2(0.5f, 0.5f);

            for (int i = 0; i < segments; i++)
            {
                float t = i / (float)segments;
                float ang = t * Mathf.PI * 2f;
                float ca = Mathf.Cos(ang);
                float sa = Mathf.Sin(ang);

                int vi = i + 1;
                verts[vi] = new Vector3(ca * radius, 0f, sa * radius);
                normals[vi] = Vector3.up;
                uvs[vi] = new Vector2(0.5f + ca * 0.5f, 0.5f + sa * 0.5f);

                int next = (i + 1) % segments;
                int ti = i * 3;
                tris[ti] = 0;
                tris[ti + 1] = next + 1;
                tris[ti + 2] = vi;
            }

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CombatVfxDisc_Runtime";
            mesh.hideFlags = HideFlags.DontSave;
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateOctaShardMesh(float radius)
        {
            Vector3[] verts =
            {
                new Vector3(0f, radius * 1.15f, 0f),
                new Vector3(0f, -radius * 1.15f, 0f),
                new Vector3(radius * 0.72f, 0f, 0f),
                new Vector3(-radius * 0.72f, 0f, 0f),
                new Vector3(0f, 0f, radius * 0.72f),
                new Vector3(0f, 0f, -radius * 0.72f)
            };

            int[] tris =
            {
                0, 4, 2,
                0, 3, 4,
                0, 5, 3,
                0, 2, 5,
                1, 2, 4,
                1, 4, 3,
                1, 3, 5,
                1, 5, 2
            };

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CombatVfxShard_Runtime";
            mesh.hideFlags = HideFlags.DontSave;
            mesh.vertices = verts;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh CreateAimLineMesh()
        {
            Vector3[] verts =
            {
                new Vector3(-0.5f, 0f, 0f),
                new Vector3(0.5f, 0f, 0f),
                new Vector3(-0.5f, 0f, 1f),
                new Vector3(0.5f, 0f, 1f)
            };

            Vector3[] normals =
            {
                Vector3.up,
                Vector3.up,
                Vector3.up,
                Vector3.up
            };

            Vector2[] uvs =
            {
                new Vector2(0f, 0f),
                new Vector2(1f, 0f),
                new Vector2(0f, 1f),
                new Vector2(1f, 1f)
            };

            int[] tris = { 0, 2, 1, 1, 2, 3 };

            Mesh mesh = new Mesh();
            mesh.name = "Mesh_CombatVfxAimLine_Runtime";
            mesh.hideFlags = HideFlags.DontSave;
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void DestroySafe(Object obj)
        {
            if (obj == null)
            {
                return;
            }

            if (Application.isPlaying)
            {
                Destroy(obj);
            }
            else
            {
                DestroyImmediate(obj);
            }
        }
    }
}
