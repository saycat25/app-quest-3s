using System;
using System.Collections;
using System.Globalization;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR;
using QuestApp.Persistence;
using QuestApp.Modules;
using QuestApp.Media;
using QuestApp.UI;
using QuestApp.XR;

namespace QuestApp
{
    [DisallowMultipleComponent]
    public sealed class AppBootstrap : MonoBehaviour
    {
        public static AppBootstrap Instance { get; private set; }

        private enum Page
        {
            Home,
            Modules,
            Media,
            MediaLibrary,
            Device,
            Information,
            Settings,
            Integrations
        }

        private SettingsStore _settingsStore;
        private AppSettings _settings;
        private ThemePalette _theme;
        private Transform _trackingOrigin;
        private Transform _cameraTransform;
        private Transform _panelRoot;
        private Transform _environmentRoot;
        private Transform _distantHalo;
        private Transform _starFieldRoot;
        private Vector3 _uiAnchorPosition = new Vector3(0f, 1.55f, 2.15f);
        private Quaternion _uiAnchorRotation = Quaternion.LookRotation(Vector3.back, Vector3.up);
        private bool _uiAnchorInitialized;
        private TextMesh _clockText;
        private TextMesh _deviceSummaryText;
        private TextMesh _mediaStatusText;
        private TextMesh _informationText;
        private LocalMediaPlayer _mediaPlayer;
        private WorldUiRaycaster _raycaster;
        private Page _currentPage;
        private int _mediaLibraryPageIndex;
        private Material _panelMaterial;
        private Material _buttonMaterial;
        private Material _buttonHoverMaterial;
        private Material _rayMaterial;
        private float _nextClockUpdate;
        private float _nextDeviceUpdate;
        private float _nextMediaUpdate;
        private float _nextInformationUpdate;
        private float _smoothedFramesPerSecond = 72f;
        private int _droppedFramesTotal;
        private string _displayRefreshRate = "Indisponível";
        private string _appGpuTime = "Indisponível";
        private readonly List<XRDisplaySubsystem> _displaySubsystems = new List<XRDisplaySubsystem>();
        private readonly List<Material> _environmentMaterials = new List<Material>();
        private readonly List<Mesh> _environmentMeshes = new List<Mesh>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            Application.targetFrameRate = 72;
            QualitySettings.vSyncCount = 0;

            _settingsStore = new SettingsStore();
            _settings = _settingsStore.Load();
            _theme = ThemePalette.Get(_settings.themeIndex);

            CreateMaterials();
            CreateTrackingOrigin();
            StartCoroutine(ConfigureFloorTrackingOrigin());
            CreateEnvironment();
            CreateOrbitalEnvironment();
            CreateRaycaster();
            InitializeMediaModule();
            ShowPage(Page.Home);
        }

        private void Update()
        {
            if (Time.unscaledDeltaTime > 0f)
            {
                float instantaneousFps = 1f / Time.unscaledDeltaTime;
                _smoothedFramesPerSecond = Mathf.Lerp(
                    _smoothedFramesPerSecond,
                    instantaneousFps,
                    Mathf.Clamp01(Time.unscaledDeltaTime * 2f));
            }

            UpdateXrTelemetry();

            if (_clockText != null && Time.unscaledTime >= _nextClockUpdate)
            {
                _clockText.text = DateTime.Now.ToString("HH:mm:ss", CultureInfo.GetCultureInfo("pt-BR"));
                _nextClockUpdate = Time.unscaledTime + 1f;
            }

            if (_deviceSummaryText != null && Time.unscaledTime >= _nextDeviceUpdate)
            {
                _deviceSummaryText.text = GetDeviceSummary();
                _nextDeviceUpdate = Time.unscaledTime + 3f;
            }

            if (_currentPage == Page.Media && _mediaStatusText != null && _mediaPlayer != null && Time.unscaledTime >= _nextMediaUpdate)
            {
                _mediaStatusText.text = _mediaPlayer.StatusText;
                _nextMediaUpdate = Time.unscaledTime + 0.5f;
            }

            if (_currentPage == Page.Information && _informationText != null && Time.unscaledTime >= _nextInformationUpdate)
            {
                _informationText.text = GetInformationSummary();
                _nextInformationUpdate = Time.unscaledTime + 1f;
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
                SaveSettings();
        }

        private void OnApplicationQuit()
        {
            SaveSettings();
        }

        private void OnDestroy()
        {
            SaveSettings();
            ReleaseMaterial(_panelMaterial);
            ReleaseMaterial(_buttonMaterial);
            ReleaseMaterial(_buttonHoverMaterial);
            ReleaseMaterial(_rayMaterial);

            if (_environmentRoot != null)
                Destroy(_environmentRoot.gameObject);

            for (int i = 0; i < _environmentMaterials.Count; i++)
                ReleaseMaterial(_environmentMaterials[i]);
            _environmentMaterials.Clear();

            for (int i = 0; i < _environmentMeshes.Count; i++)
            {
                if (_environmentMeshes[i] != null)
                    Destroy(_environmentMeshes[i]);
            }
            _environmentMeshes.Clear();

            if (Instance == this)
                Instance = null;
        }

        private void CreateMaterials()
        {
            ReleaseMaterial(_panelMaterial);
            ReleaseMaterial(_buttonMaterial);
            ReleaseMaterial(_buttonHoverMaterial);
            ReleaseMaterial(_rayMaterial);

            _panelMaterial = CreateMaterial(_theme.Panel, _theme.PanelEdge, 0.15f);
            _buttonMaterial = CreateMaterial(_theme.Button, _theme.Accent, 0.18f);
            _buttonHoverMaterial = CreateMaterial(_theme.ButtonHover, _theme.AccentSecondary, 0.6f);
            _rayMaterial = CreateMaterial(_theme.Accent, _theme.Accent, 1.2f);

            if (_raycaster != null)
                _raycaster.SetRayMaterial(_rayMaterial);
        }

        private static void ReleaseMaterial(Material material)
        {
            if (material != null)
                Destroy(material);
        }

        private Material CreateEnvironmentMaterial(Color color, Color emission, float emissionStrength)
        {
            Material material = CreateMaterial(color, emission, emissionStrength);
            _environmentMaterials.Add(material);
            return material;
        }

        private static Material CreateMaterial(Color color, Color emission, float emissionStrength)
        {
            Material template = Resources.Load<Material>("AppBaseMaterial");
            if (template == null)
            {
                Debug.LogError("AppBaseMaterial is missing. Run App Quest 3S > Generate Starter Scene in the Unity Editor.");
                return null;
            }

            Material material = new Material(template);
            if (material.HasProperty("_BaseColor"))
                material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color"))
                material.SetColor("_Color", color);
            if (material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission * emissionStrength);
            }
            return material;
        }

        private void CreateTrackingOrigin()
        {
            GameObject originObject = new GameObject("XR Tracking Origin");
            _trackingOrigin = originObject.transform;

            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(_trackingOrigin, false);
            cameraObject.transform.localPosition = Vector3.zero;
            _cameraTransform = cameraObject.transform;

            Camera camera = cameraObject.AddComponent<Camera>();
            camera.nearClipPlane = 0.03f;
            camera.farClipPlane = 80f;
            camera.fieldOfView = OrthoSafeFieldOfView();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = _theme.Background;
            camera.allowHDR = false;
            camera.allowMSAA = true;

            cameraObject.AddComponent<AudioListener>();

            TrackedPoseDriver poseDriver = cameraObject.AddComponent<TrackedPoseDriver>();
            poseDriver.positionInput = new InputActionProperty(
                new InputAction("Head Position", InputActionType.PassThrough, "<XRHMD>/centerEyePosition", expectedControlType: "Vector3"));
            poseDriver.rotationInput = new InputActionProperty(
                new InputAction("Head Rotation", InputActionType.PassThrough, "<XRHMD>/centerEyeRotation", expectedControlType: "Quaternion"));
            poseDriver.trackingType = TrackedPoseDriver.TrackingType.RotationAndPosition;
            poseDriver.updateType = TrackedPoseDriver.UpdateType.UpdateAndBeforeRender;
            poseDriver.ignoreTrackingState = true;
        }

        private static float OrthoSafeFieldOfView()
        {
            return 70f;
        }

        private IEnumerator ConfigureFloorTrackingOrigin()
        {
            var inputSubsystems = new List<XRInputSubsystem>();

            for (int attempt = 0; attempt < 12; attempt++)
            {
                inputSubsystems.Clear();
                SubsystemManager.GetInstances(inputSubsystems);

                for (int i = 0; i < inputSubsystems.Count; i++)
                {
                    XRInputSubsystem subsystem = inputSubsystems[i];
                    if (subsystem == null || !subsystem.running)
                        continue;

                    if (subsystem.TrySetTrackingOriginMode(TrackingOriginModeFlags.Floor))
                    {
                        Debug.Log("Quest tracking origin set to Floor.");
                        yield return null;
                        yield return null;
                        AnchorInitialInterfaceToHead();
                        yield break;
                    }
                }

                yield return new WaitForSeconds(0.25f);
            }

            Debug.LogWarning("Floor tracking origin was not available. The runtime default will be used.");
            AnchorInitialInterfaceToHead();
        }

        private void AnchorInitialInterfaceToHead()
        {
            if (_uiAnchorInitialized || _cameraTransform == null || _panelRoot == null)
                return;

            Vector3 forward = _cameraTransform.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.forward;

            forward.Normalize();

            Vector3 anchorPosition = _cameraTransform.position + forward * 2.15f;
            if (anchorPosition.y < 0.7f)
                anchorPosition.y = 1.55f;

            _uiAnchorPosition = anchorPosition;
            _uiAnchorRotation = Quaternion.LookRotation(-forward, Vector3.up);
            _uiAnchorInitialized = true;

            _panelRoot.position = _uiAnchorPosition;
            _panelRoot.rotation = _uiAnchorRotation;

            if (_distantHalo != null)
            {
                _distantHalo.position = _uiAnchorPosition + forward * 2.3f;
                _distantHalo.rotation = _uiAnchorRotation * Quaternion.Euler(90f, 0f, 0f);
            }

            if (_starFieldRoot != null)
                _starFieldRoot.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }

        private void RebuildEnvironment()
        {
            if (_environmentRoot != null)
                Destroy(_environmentRoot.gameObject);

            for (int i = 0; i < _environmentMaterials.Count; i++)
                ReleaseMaterial(_environmentMaterials[i]);
            _environmentMaterials.Clear();

            for (int i = 0; i < _environmentMeshes.Count; i++)
            {
                if (_environmentMeshes[i] != null)
                    Destroy(_environmentMeshes[i]);
            }
            _environmentMeshes.Clear();

            _distantHalo = null;
            _starFieldRoot = null;

            CreateEnvironment();
            CreateOrbitalEnvironment();

            if (_uiAnchorInitialized)
            {
                Vector3 forward = _uiAnchorRotation * Vector3.back;

                if (_distantHalo != null)
                {
                    _distantHalo.position = _uiAnchorPosition + forward * 2.3f;
                    _distantHalo.rotation = _uiAnchorRotation * Quaternion.Euler(90f, 0f, 0f);
                }

                if (_starFieldRoot != null)
                    _starFieldRoot.rotation = Quaternion.LookRotation(forward, Vector3.up);
            }
        }

        private void RecenterInterface()
        {
            if (_cameraTransform == null)
                return;

            Vector3 forward = _cameraTransform.forward;
            forward.y = 0f;

            if (forward.sqrMagnitude < 0.0001f)
                forward = Vector3.forward;

            forward.Normalize();

            _uiAnchorPosition = _cameraTransform.position + forward * 2.15f;
            _uiAnchorRotation = Quaternion.LookRotation(-forward, Vector3.up);
            _uiAnchorInitialized = true;

            if (_panelRoot != null)
            {
                _panelRoot.position = _uiAnchorPosition;
                _panelRoot.rotation = _uiAnchorRotation;
            }

            if (_distantHalo != null)
            {
                _distantHalo.position = _uiAnchorPosition + forward * 2.3f;
                _distantHalo.rotation = _uiAnchorRotation * Quaternion.Euler(90f, 0f, 0f);
            }

            if (_starFieldRoot != null)
                _starFieldRoot.rotation = Quaternion.LookRotation(forward, Vector3.up);
        }

        private void CreateEnvironment()
        {
            GameObject environmentObject = new GameObject("Environment Root");
            _environmentRoot = environmentObject.transform;

            Material floorMaterial = CreateEnvironmentMaterial(_theme.Background, _theme.Background, 0.02f);
            Material platformMaterial = CreateEnvironmentMaterial(_theme.Panel, _theme.Accent, 0.12f);
            Material starMaterial = CreateEnvironmentMaterial(_theme.AccentSecondary, _theme.AccentSecondary, 1.8f);

            RenderSettings.ambientLight = new Color(0.25f, 0.22f, 0.34f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = _theme.Background;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.012f;

            GameObject lightObject = new GameObject("Environment Key Light");
            lightObject.transform.SetParent(_environmentRoot, false);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.75f;
            light.color = new Color(0.78f, 0.74f, 1f);
            lightObject.transform.rotation = Quaternion.Euler(48f, -28f, 0f);

            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Infinite Dark Floor";
            floor.transform.SetParent(_environmentRoot, true);
            floor.transform.position = new Vector3(0f, -0.035f, 0f);
            floor.transform.localScale = new Vector3(30f, 1f, 30f);
            floor.GetComponent<Renderer>().sharedMaterial = floorMaterial;
            Collider floorCollider = floor.GetComponent<Collider>();
            if (floorCollider != null)
                Destroy(floorCollider);

            GameObject platform = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            platform.name = "Central Platform";
            platform.transform.SetParent(_environmentRoot, true);
            platform.transform.position = new Vector3(0f, -0.06f, 0f);
            platform.transform.localScale = new Vector3(3.7f, 0.045f, 3.7f);
            platform.GetComponent<Renderer>().sharedMaterial = platformMaterial;
            Collider platformCollider = platform.GetComponent<Collider>();
            if (platformCollider != null)
                Destroy(platformCollider);

            CreateAmbientStarField(starMaterial);
        }

        private void CreateAmbientStarField(Material starMaterial)
        {
            Vector3[] baseVertices =
            {
                new Vector3(0f, 1f, 0f),
                new Vector3(0f, -1f, 0f),
                new Vector3(-1f, 0f, 0f),
                new Vector3(1f, 0f, 0f),
                new Vector3(0f, 0f, 1f),
                new Vector3(0f, 0f, -1f)
            };

            int[] baseTriangles =
            {
                0, 4, 3, 0, 3, 5, 0, 5, 2, 0, 2, 4,
                1, 3, 4, 1, 5, 3, 1, 2, 5, 1, 4, 2
            };

            var vertices = new List<Vector3>(70 * baseVertices.Length);
            var triangles = new List<int>(70 * baseTriangles.Length);

            UnityEngine.Random.InitState(31415);
            for (int i = 0; i < 70; i++)
            {
                Vector3 position = new Vector3(
                    UnityEngine.Random.Range(-12f, 12f),
                    UnityEngine.Random.Range(1f, 8f),
                    UnityEngine.Random.Range(3f, 22f));

                float size = UnityEngine.Random.Range(0.012f, 0.035f);
                int vertexOffset = vertices.Count;

                for (int vertexIndex = 0; vertexIndex < baseVertices.Length; vertexIndex++)
                    vertices.Add(position + baseVertices[vertexIndex] * size);

                for (int triangleIndex = 0; triangleIndex < baseTriangles.Length; triangleIndex++)
                    triangles.Add(vertexOffset + baseTriangles[triangleIndex]);
            }

            Mesh mesh = new Mesh
            {
                name = "Combined Ambient Star Field",
                vertices = vertices.ToArray(),
                triangles = triangles.ToArray()
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            _environmentMeshes.Add(mesh);

            GameObject starField = new GameObject("Combined Ambient Star Field");
            starField.transform.SetParent(_environmentRoot, true);
            _starFieldRoot = starField.transform;
            AmbientRotation starAnimation = starField.AddComponent<AmbientRotation>();
            starAnimation.Initialize(Vector3.up, 0.06f);
            MeshFilter filter = starField.AddComponent<MeshFilter>();
            filter.sharedMesh = mesh;

            MeshRenderer renderer = starField.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = starMaterial;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        private void CreatePanelDecorations()
        {
            float halfWidth = 1.08f;
            float halfHeight = 0.72f;
            float frontZ = 0.052f;

            CreatePanelLine("Holographic Panel Frame", new[]
            {
                new Vector3(-halfWidth, -halfHeight, frontZ),
                new Vector3(-halfWidth, halfHeight, frontZ),
                new Vector3(halfWidth, halfHeight, frontZ),
                new Vector3(halfWidth, -halfHeight, frontZ),
                new Vector3(-halfWidth, -halfHeight, frontZ)
            }, 0.006f);

            CreatePanelLine("Header Accent", new[]
            {
                new Vector3(-1.0f, 0.43f, frontZ),
                new Vector3(1.0f, 0.43f, frontZ)
            }, 0.004f);

            CreatePanelLine("Left Accent", new[]
            {
                new Vector3(-1.035f, -0.59f, frontZ),
                new Vector3(-1.035f, 0.30f, frontZ)
            }, 0.003f);

            CreatePanelLine("Right Accent", new[]
            {
                new Vector3(1.035f, -0.59f, frontZ),
                new Vector3(1.035f, 0.30f, frontZ)
            }, 0.003f);
        }

        private void CreatePanelLine(string objectName, Vector3[] points, float width)
        {
            GameObject lineObject = new GameObject(objectName);
            lineObject.transform.SetParent(_panelRoot, false);

            LineRenderer line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.positionCount = points.Length;
            line.SetPositions(points);
            line.startWidth = width;
            line.endWidth = width;
            line.numCapVertices = 2;
            line.sharedMaterial = _rayMaterial;
            line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            line.receiveShadows = false;
        }

        private void CreateOrbitalEnvironment()
        {
            CreateTorus("Primary Ground Halo", new Vector3(0f, -0.005f, 0f),
                Quaternion.identity, 2.2f, 0.018f, _theme.Accent, 2.5f);

            CreateTorus("Secondary Ground Halo", new Vector3(0f, 0.012f, 0f),
                Quaternion.identity, 1.82f, 0.009f, _theme.AccentSecondary, -4f);

            CreateTorus("Distant Vertical Halo", new Vector3(0f, 1.75f, 4.4f),
                Quaternion.Euler(90f, 0f, 0f), 1.55f, 0.014f, _theme.AccentSecondary, 1.2f);
        }

        private void CreateTorus(string objectName, Vector3 position, Quaternion rotation, float radius, float tubeRadius, Color color, float rotationSpeed)
        {
            GameObject torus = new GameObject(objectName);
            torus.transform.SetParent(_environmentRoot, false);
            torus.transform.position = position;
            torus.transform.rotation = rotation;

            if (objectName == "Distant Vertical Halo")
                _distantHalo = torus.transform;

            MeshFilter filter = torus.AddComponent<MeshFilter>();
            Mesh torusMesh = BuildTorusMesh(radius, tubeRadius, 72, 10);
            filter.sharedMesh = torusMesh;
            _environmentMeshes.Add(torusMesh);

            MeshRenderer renderer = torus.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = CreateEnvironmentMaterial(color, color, 1.1f);
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;

            AmbientRotation animation = torus.AddComponent<AmbientRotation>();
            animation.Initialize(Vector3.right, rotationSpeed);
        }

        private static Mesh BuildTorusMesh(float radius, float tubeRadius, int segments, int tubeSegments)
        {
            int ringSize = tubeSegments + 1;
            Vector3[] vertices = new Vector3[(segments + 1) * ringSize];
            Vector2[] uv = new Vector2[vertices.Length];
            int[] triangles = new int[segments * tubeSegments * 6];

            for (int i = 0; i <= segments; i++)
            {
                float theta = (float)i / segments * Mathf.PI * 2f;
                float cosTheta = Mathf.Cos(theta);
                float sinTheta = Mathf.Sin(theta);

                for (int j = 0; j <= tubeSegments; j++)
                {
                    float phi = (float)j / tubeSegments * Mathf.PI * 2f;
                    float cosPhi = Mathf.Cos(phi);
                    float sinPhi = Mathf.Sin(phi);

                    int index = i * ringSize + j;
                    float radial = radius + tubeRadius * cosPhi;

                    vertices[index] = new Vector3(
                        radial * cosTheta,
                        tubeRadius * sinPhi,
                        radial * sinTheta);

                    uv[index] = new Vector2((float)i / segments, (float)j / tubeSegments);
                }
            }

            int triangleIndex = 0;
            for (int i = 0; i < segments; i++)
            {
                for (int j = 0; j < tubeSegments; j++)
                {
                    int a = i * ringSize + j;
                    int b = (i + 1) * ringSize + j;
                    int c = (i + 1) * ringSize + j + 1;
                    int d = i * ringSize + j + 1;

                    triangles[triangleIndex++] = a;
                    triangles[triangleIndex++] = d;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = b;
                    triangles[triangleIndex++] = d;
                    triangles[triangleIndex++] = c;
                }
            }

            Mesh mesh = new Mesh
            {
                name = "Procedural Torus",
                vertices = vertices,
                uv = uv,
                triangles = triangles
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private void CreateRaycaster()
        {
            GameObject raycasterObject = new GameObject("Controller UI Interaction");
            raycasterObject.transform.SetParent(_trackingOrigin, false);
            _raycaster = raycasterObject.AddComponent<WorldUiRaycaster>();
            _raycaster.Initialize(_trackingOrigin, _rayMaterial, HandleControllerBack, _settings.hapticsEnabled);
        }

        private void HandleControllerBack()
        {
            switch (_currentPage)
            {
                case Page.MediaLibrary:
                    ShowPage(Page.Media);
                    break;
                case Page.Media:
                case Page.Device:
                case Page.Information:
                case Page.Settings:
                    ShowPage(Page.Home);
                    break;
                case Page.Integrations:
                    ShowPage(Page.Modules);
                    break;
                case Page.Modules:
                    ShowPage(Page.Home);
                    break;
            }
        }

        private void InitializeMediaModule()
        {
            AudioSource audioSource = gameObject.AddComponent<AudioSource>();
            _mediaPlayer = gameObject.AddComponent<LocalMediaPlayer>();
            _mediaPlayer.Initialize(audioSource);

            GameObject receiverObject = new GameObject("MediaImportReceiver");
            receiverObject.AddComponent<MediaImportReceiver>();
            DontDestroyOnLoad(receiverObject);
        }

        public void HandleMediaImported(string path)
        {
            if (_mediaPlayer == null)
                return;

            bool imported = _mediaPlayer.AddImportedFile(path);
            if (_mediaStatusText != null)
                _mediaStatusText.text = _mediaPlayer.StatusText;

            if (imported && _currentPage == Page.MediaLibrary)
                ShowPage(Page.MediaLibrary);
        }

        public void HandleMediaImportMessage(string message)
        {
            if (_mediaPlayer != null)
                _mediaPlayer.SetMessage(message);

            if (_mediaStatusText != null && _mediaPlayer != null)
                _mediaStatusText.text = _mediaPlayer.StatusText;
        }

        private void ShowPage(Page page)
        {
            _currentPage = page;
            _clockText = null;
            _deviceSummaryText = null;
            _mediaStatusText = null;
            _informationText = null;

            if (_panelRoot != null)
                Destroy(_panelRoot.gameObject);

            GameObject rootObject = new GameObject("Application Interface");
            _panelRoot = rootObject.transform;
            _panelRoot.position = _uiAnchorPosition;
            _panelRoot.rotation = _uiAnchorRotation;
            _panelRoot.localScale = Vector3.one * _settings.uiScale;

            GameObject panelSurface = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panelSurface.name = "Interface Background";
            panelSurface.transform.SetParent(_panelRoot, false);
            panelSurface.transform.localPosition = Vector3.zero;
            panelSurface.transform.localScale = new Vector3(2.2f, 1.48f, 0.075f);
            panelSurface.GetComponent<Renderer>().sharedMaterial = _panelMaterial;
            CreatePanelDecorations();

            CreateText("APP QUEST 3S", new Vector3(0f, 0.57f, 0.055f), 90, 0.0017f, _theme.Text, TextAnchor.MiddleCenter, TextAlignment.Center);

            switch (page)
            {
                case Page.Home: DrawHome(); break;
                case Page.Modules: DrawModules(); break;
                case Page.Media: DrawMedia(); break;
                case Page.MediaLibrary: DrawMediaLibrary(); break;
                case Page.Device: DrawDevice(); break;
                case Page.Information: DrawInformation(); break;
                case Page.Settings: DrawSettings(); break;
                case Page.Integrations: DrawIntegrations(); break;
            }

            if (page != Page.MediaLibrary && page != Page.Media)
            {
                float footerY = page == Page.Media ? -0.73f : -0.64f;
                CreateText("QUEST 3S  •  STANDALONE  •  v" + Application.version, new Vector3(0f, footerY, 0.055f), 30, 0.00105f, _theme.MutedText, TextAnchor.MiddleCenter, TextAlignment.Center);
            }
        }

        private void DrawHome()
        {
            CreateText("CENTRAL DE FERRAMENTAS", new Vector3(0f, 0.36f, 0.055f), 48, 0.0013f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);
            _clockText = CreateText(DateTime.Now.ToString("HH:mm:ss"), new Vector3(0f, 0.08f, 0.055f), 86, 0.0017f, _theme.Text, TextAnchor.MiddleCenter, TextAlignment.Center);
            CreateText("APONTE + GATILHO: SELECIONAR   •   B/Y: VOLTAR",
                new Vector3(0f, -0.075f, 0.055f), 24, 0.00095f,
                _theme.MutedText, TextAnchor.MiddleCenter, TextAlignment.Center);

            CreateButton("MÓDULOS", new Vector3(-0.49f, -0.22f, 0.055f), new Vector2(0.9f, 0.22f), () => ShowPage(Page.Modules));
            CreateButton("DISPOSITIVO", new Vector3(0.49f, -0.22f, 0.055f), new Vector2(0.9f, 0.22f), () => ShowPage(Page.Device));
            CreateButton("INFORMAÇÕES", new Vector3(-0.49f, -0.49f, 0.055f), new Vector2(0.9f, 0.22f), () => ShowPage(Page.Information));
            CreateButton("CONFIGURAÇÕES", new Vector3(0.49f, -0.49f, 0.055f), new Vector2(0.9f, 0.22f), () => ShowPage(Page.Settings));
        }

        private void DrawModules()
        {
            CreateText("BIBLIOTECA DE MÓDULOS", new Vector3(0f, 0.34f, 0.055f), 48, 0.0013f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);

            IReadOnlyList<AppModuleDefinition> modules = AppModuleCatalog.All;
            for (int i = 0; i < modules.Count; i++)
            {
                AppModuleDefinition module = modules[i];
                int column = i % 2;
                int row = i / 2;
                float x = column == 0 ? -0.49f : 0.49f;
                float y = row == 0 ? 0.04f : -0.31f;

                CreateButton(module.Title, new Vector3(x, y, 0.055f), new Vector2(0.9f, 0.2f),
                    () => OpenModule(module.Id));
                CreateText(module.Status, new Vector3(x, y - 0.14f, 0.055f), 24, 0.001f,
                    _theme.MutedText, TextAnchor.MiddleCenter, TextAlignment.Center);
            }

            CreateButton("VOLTAR", new Vector3(0f, -0.55f, 0.055f), new Vector2(0.72f, 0.17f),
                () => ShowPage(Page.Home));
        }

        private void OpenModule(AppModuleId moduleId)
        {
            switch (moduleId)
            {
                case AppModuleId.Media:
                    ShowPage(Page.Media);
                    break;
                case AppModuleId.Device:
                    ShowPage(Page.Device);
                    break;
                case AppModuleId.Information:
                    ShowPage(Page.Information);
                    break;
                case AppModuleId.Integrations:
                    ShowPage(Page.Integrations);
                    break;
                default:
                    ShowPage(Page.Modules);
                    break;
            }
        }

        private void DrawMedia()
        {
            CreateText("BIBLIOTECA DE ÁUDIO LOCAL", new Vector3(0f, 0.34f, 0.055f), 48, 0.00125f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);

            if (_mediaPlayer != null)
                _mediaPlayer.RefreshLibrary();

            _mediaStatusText = CreateText(
                _mediaPlayer != null ? _mediaPlayer.StatusText : "Mecanismo de áudio indisponível.",
                new Vector3(-0.82f, 0.17f, 0.055f), 28, 0.0010f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);

            CreateButton("ABRIR BIBLIOTECA", new Vector3(0f, -0.13f, 0.055f), new Vector2(1.35f, 0.15f),
                () => ShowPage(Page.MediaLibrary));

            CreateButton("IMPORTAR", new Vector3(-0.49f, -0.31f, 0.055f), new Vector2(0.9f, 0.16f), () =>
            {
                if (!MediaFilePicker.OpenAudioPicker() && _mediaPlayer != null)
                    _mediaPlayer.SetMessage("Importação disponível no build Android/Quest.");
            });
            CreateButton("PLAY / PAUSA", new Vector3(0.49f, -0.31f, 0.055f), new Vector2(0.9f, 0.16f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.PlayPause();
            });
            CreateButton("ANT.", new Vector3(-0.77f, -0.47f, 0.055f), new Vector2(0.48f, 0.15f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.PlayPrevious();
            });
            CreateButton("-10S", new Vector3(-0.25f, -0.47f, 0.055f), new Vector2(0.42f, 0.15f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.SeekRelative(-10f);
            });
            CreateButton("+10S", new Vector3(0.25f, -0.47f, 0.055f), new Vector2(0.42f, 0.15f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.SeekRelative(10f);
            });
            CreateButton("PRÓX.", new Vector3(0.77f, -0.47f, 0.055f), new Vector2(0.48f, 0.15f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.PlayNext();
            });
            CreateButton("VOL -", new Vector3(-0.7f, -0.64f, 0.055f), new Vector2(0.65f, 0.13f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.AdjustVolume(-0.1f);
            });
            CreateButton("PARAR", new Vector3(0f, -0.64f, 0.055f), new Vector2(0.65f, 0.13f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.Stop();
            });
            CreateButton("VOL +", new Vector3(0.7f, -0.64f, 0.055f), new Vector2(0.65f, 0.13f), () =>
            {
                if (_mediaPlayer != null)
                    _mediaPlayer.AdjustVolume(0.1f);
            });
        }

        private void DrawMediaLibrary()
        {
            CreateText("MINHA BIBLIOTECA", new Vector3(0f, 0.34f, 0.055f), 48, 0.00125f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);

            if (_mediaPlayer == null)
            {
                CreateText("O mecanismo de mídia não está disponível.", new Vector3(-0.82f, 0.14f, 0.055f),
                    34, 0.0011f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);
                CreateButton("VOLTAR", new Vector3(0f, -0.58f, 0.055f), new Vector2(0.8f, 0.17f),
                    () => ShowPage(Page.Media));
                return;
            }

            _mediaPlayer.RefreshLibrary();

            if (_mediaPlayer.TrackCount == 0)
            {
                CreateText("Nenhuma faixa foi importada.\n\nUse o botão abaixo para escolher\narquivos MP3, WAV ou OGG do headset.",
                    new Vector3(-0.82f, 0.16f, 0.055f), 36, 0.00115f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);

                CreateButton("IMPORTAR ÁUDIO", new Vector3(-0.43f, -0.48f, 0.055f), new Vector2(0.95f, 0.18f),
                    () => MediaFilePicker.OpenAudioPicker());
                CreateButton("VOLTAR", new Vector3(0.5f, -0.48f, 0.055f), new Vector2(0.8f, 0.18f),
                    () => ShowPage(Page.Media));
                return;
            }

            const int tracksPerPage = 4;
            int pageCount = Mathf.Max(1, Mathf.CeilToInt((float)_mediaPlayer.TrackCount / tracksPerPage));
            _mediaLibraryPageIndex = Mathf.Clamp(_mediaLibraryPageIndex, 0, pageCount - 1);
            int startIndex = _mediaLibraryPageIndex * tracksPerPage;
            int endIndex = Mathf.Min(startIndex + tracksPerPage, _mediaPlayer.TrackCount);

            for (int index = startIndex; index < endIndex; index++)
            {
                int trackIndex = index;
                string label = (trackIndex == _mediaPlayer.SelectedTrackIndex ? "> " : "") +
                               (trackIndex + 1).ToString("00") + "  " + ShortenTrackName(_mediaPlayer.GetTrackName(trackIndex), 24);
                float y = 0.12f - (trackIndex - startIndex) * 0.17f;

                CreateButton(label, new Vector3(0f, y, 0.055f), new Vector2(1.92f, 0.14f),
                    () =>
                    {
                        _mediaPlayer.SelectTrack(trackIndex);
                        ShowPage(Page.Media);
                    });
            }

            CreateText("PÁGINA " + (_mediaLibraryPageIndex + 1) + " / " + pageCount +
                       "     •     " + _mediaPlayer.TrackCount + " FAIXA(S)",
                       new Vector3(0f, -0.56f, 0.055f), 25, 0.00095f,
                       _theme.MutedText, TextAnchor.MiddleCenter, TextAlignment.Center);

            CreateButton("ANT.", new Vector3(-0.68f, -0.66f, 0.055f), new Vector2(0.56f, 0.14f),
                () =>
                {
                    _mediaLibraryPageIndex = Mathf.Max(0, _mediaLibraryPageIndex - 1);
                    ShowPage(Page.MediaLibrary);
                });
            CreateButton("VOLTAR", new Vector3(0f, -0.66f, 0.055f), new Vector2(0.62f, 0.14f),
                () => ShowPage(Page.Media));
            CreateButton("PRÓX.", new Vector3(0.68f, -0.66f, 0.055f), new Vector2(0.56f, 0.14f),
                () =>
                {
                    _mediaLibraryPageIndex = Mathf.Min(pageCount - 1, _mediaLibraryPageIndex + 1);
                    ShowPage(Page.MediaLibrary);
                });
        }

        private static string ShortenTrackName(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
                return value ?? string.Empty;

            return value.Substring(0, Mathf.Max(1, maxLength - 1)) + "…";
        }

        private void DrawDevice()
        {
            CreateText("MONITOR DO QUEST", new Vector3(0f, 0.34f, 0.055f), 48, 0.00125f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);
            _deviceSummaryText = CreateText(GetDeviceSummary(), new Vector3(-0.82f, 0.16f, 0.055f), 30, 0.0010f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);
            CreateButton("ATUALIZAR", new Vector3(-0.42f, -0.5f, 0.055f), new Vector2(0.72f, 0.2f), () =>
            {
                if (_deviceSummaryText != null)
                    _deviceSummaryText.text = GetDeviceSummary();
            });
            CreateButton("VOLTAR", new Vector3(0.42f, -0.5f, 0.055f), new Vector2(0.72f, 0.2f), () => ShowPage(Page.Home));
        }

        private void DrawInformation()
        {
            CreateText("INFORMAÇÕES LOCAIS", new Vector3(0f, 0.34f, 0.055f), 48, 0.00125f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);
            _informationText = CreateText(
                GetInformationSummary(),
                new Vector3(-0.82f, 0.16f, 0.055f),
                38,
                0.00115f,
                _theme.Text,
                TextAnchor.UpperLeft,
                TextAlignment.Left);

            CreateButton("VOLTAR", new Vector3(0f, -0.5f, 0.055f), new Vector2(0.85f, 0.2f), () => ShowPage(Page.Home));
        }

        private static string GetNetworkStatus()
        {
            switch (Application.internetReachability)
            {
                case NetworkReachability.NotReachable:
                    return "Sem conexão detectada";
                case NetworkReachability.ReachableViaLocalAreaNetwork:
                    return "Rede local / Wi-Fi detectada";
                case NetworkReachability.ReachableViaCarrierDataNetwork:
                    return "Rede móvel detectada";
                default:
                    return "Indisponível";
            }
        }

        private string GetInformationSummary()
        {
            DateTime now = DateTime.Now;
            TimeSpan offset = TimeZoneInfo.Local.GetUtcOffset(now);
            string sign = offset < TimeSpan.Zero ? "-" : "+";
            string timeZone = "UTC" + sign + offset.Duration().ToString(@"hh\:mm");

            string network = GetNetworkStatus();

            return "DATA: " + now.ToString("dd/MM/yyyy", CultureInfo.GetCultureInfo("pt-BR")) +
                   "\\nHORA LOCAL: " + now.ToString("HH:mm:ss") +
                   "\\nFUSO: " + timeZone +
                   "\\nDIA: " + now.ToString("dddd", CultureInfo.GetCultureInfo("pt-BR")) +
                   "\\n\\nREDE: " + network +
                   "\\nCLIMA: serviço online não configurado." +
                   "\\n\\nData e hora vêm do sistema do headset.";
        }

        private void DrawSettings()
        {
            CreateText("PERSONALIZAÇÃO", new Vector3(0f, 0.34f, 0.055f), 48, 0.00125f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);
            CreateText("Tema atual: " + (_settings.themeIndex == 0 ? "VIOLETA" : "CIANO") +
                       "\nEscala da interface: " + Mathf.RoundToInt(_settings.uiScale * 100f) + "%" +
                       "\nResposta háptica: " + (_settings.hapticsEnabled ? "ATIVADA" : "DESATIVADA") +
                       "\n\nAs preferências são salvas localmente no headset.",
                       new Vector3(-0.82f, 0.16f, 0.055f), 38, 0.00115f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);

            CreateButton("TEMA", new Vector3(-0.65f, -0.25f, 0.055f), new Vector2(0.7f, 0.22f), () =>
            {
                _settings.themeIndex = (_settings.themeIndex + 1) % 2;
                SaveSettings();
                _theme = ThemePalette.Get(_settings.themeIndex);
                CreateMaterials();
                RebuildEnvironment();
                ShowPage(Page.Settings);
            });
            CreateButton("UI +", new Vector3(0f, -0.25f, 0.055f), new Vector2(0.55f, 0.22f), () =>
            {
                _settings.uiScale = Mathf.Min(1.2f, _settings.uiScale + 0.05f);
                SaveSettings();
                ShowPage(Page.Settings);
            });
            CreateButton("HAPTIC: " + (_settings.hapticsEnabled ? "ON" : "OFF"),
                new Vector3(0.7f, -0.25f, 0.055f), new Vector2(0.75f, 0.22f), () =>
            {
                _settings.hapticsEnabled = !_settings.hapticsEnabled;
                SaveSettings();
                if (_raycaster != null)
                    _raycaster.SetHapticsEnabled(_settings.hapticsEnabled);
                ShowPage(Page.Settings);
            });
            CreateButton("UI -", new Vector3(-0.68f, -0.51f, 0.055f), new Vector2(0.62f, 0.18f), () =>
            {
                _settings.uiScale = Mathf.Max(0.85f, _settings.uiScale - 0.05f);
                SaveSettings();
                ShowPage(Page.Settings);
            });
            CreateButton("RECENTRALIZAR", new Vector3(0f, -0.51f, 0.055f), new Vector2(0.88f, 0.18f), () =>
            {
                RecenterInterface();
                ShowPage(Page.Settings);
            });
            CreateButton("VOLTAR", new Vector3(0.68f, -0.51f, 0.055f), new Vector2(0.62f, 0.18f), () => ShowPage(Page.Home));
        }

        private void DrawIntegrations()
        {
            CreateText("INTEGRAÇÕES OPCIONAIS", new Vector3(0f, 0.34f, 0.055f), 46, 0.0012f, _theme.AccentSecondary, TextAnchor.MiddleCenter, TextAlignment.Center);
            CreateText(
                "O aplicativo funciona sem outros apps.\n\nConectores externos serão adicionados apenas\nquando houver API oficial e compatível com o Quest.\n\nNão há dependência de PC, SteamVR ou VRChat.",
                new Vector3(-0.82f, 0.16f, 0.055f), 40, 0.0012f, _theme.Text, TextAnchor.UpperLeft, TextAlignment.Left);
            CreateButton("VOLTAR AOS MÓDULOS", new Vector3(0f, -0.5f, 0.055f), new Vector2(1.45f, 0.2f), () => ShowPage(Page.Modules));
        }

        private string GetDeviceSummary()
        {
            string battery = SystemInfo.batteryLevel < 0f
                ? "Indisponível"
                : Mathf.RoundToInt(SystemInfo.batteryLevel * 100f) + "%";

            string model = string.IsNullOrWhiteSpace(SystemInfo.deviceModel) ? "Não informado" : SystemInfo.deviceModel;
            string os = string.IsNullOrWhiteSpace(SystemInfo.operatingSystem) ? "Não informado" : SystemInfo.operatingSystem;
            string graphics = string.IsNullOrWhiteSpace(SystemInfo.graphicsDeviceName)
                ? SystemInfo.graphicsDeviceType.ToString()
                : SystemInfo.graphicsDeviceName;

            string leftBattery = GetControllerBattery(XRNode.LeftHand);
            string rightBattery = GetControllerBattery(XRNode.RightHand);

            string memory = SystemInfo.systemMemorySize > 0
                ? SystemInfo.systemMemorySize + " MB"
                : "Indisponível";
            string graphicsMemory = SystemInfo.graphicsMemorySize > 0
                ? SystemInfo.graphicsMemorySize + " MB"
                : "Indisponível";
            string network = GetNetworkStatus();
            string processorFrequency = SystemInfo.processorFrequency > 0
                ? SystemInfo.processorFrequency + " MHz"
                : "frequência indisponível";
            string processor = SystemInfo.processorCount > 0
                ? SystemInfo.processorCount + " núcleo(s), " + processorFrequency
                : "Indisponível";

            string displayInfo = GetDisplayTelemetry();

            return "HEADSET: " + model +
                   "\nHORIZON OS: " + os +
                   "\nBATERIA: " + battery + " (" + SystemInfo.batteryStatus + ")" +
                   "\nCONTROLE ESQ.: " + leftBattery +
                   "\nCONTROLE DIR.: " + rightBattery +
                   "\n\nCPU: " + processor +
                   "\nGPU: " + graphics +
                   "\nMEMÓRIA GRÁFICA (INFO): " + graphicsMemory +
                   "\nRAM TOTAL (INFO): " + memory +
                   "\nREDE: " + network +
                   "\nTEMPO DA SESSÃO: " + GetSessionDuration() +
                   "\nFPS DO APP: " + Mathf.RoundToInt(_smoothedFramesPerSecond) +
                   "\n" + displayInfo +
                   "\n\nMétricas dependem das APIs que o runtime expõe.";
        }

        private static string GetSessionDuration()
        {
            TimeSpan elapsed = TimeSpan.FromSeconds(Math.Max(0d, Time.realtimeSinceStartupAsDouble));
            int totalHours = (int)Math.Floor(elapsed.TotalHours);
            return totalHours.ToString("00", CultureInfo.InvariantCulture) + ":" +
                   elapsed.Minutes.ToString("00", CultureInfo.InvariantCulture) + ":" +
                   elapsed.Seconds.ToString("00", CultureInfo.InvariantCulture);
        }

        private void UpdateXrTelemetry()
        {
            _displaySubsystems.Clear();
            SubsystemManager.GetInstances(_displaySubsystems);

            bool foundRunningDisplay = false;
            for (int i = 0; i < _displaySubsystems.Count; i++)
            {
                XRDisplaySubsystem display = _displaySubsystems[i];
                if (display == null || !display.running)
                    continue;

                foundRunningDisplay = true;

                if (display.TryGetDisplayRefreshRate(out float rate))
                    _displayRefreshRate = rate.ToString("0") + " Hz";

                if (display.TryGetAppGPUTimeLastFrame(out float seconds))
                    _appGpuTime = (seconds * 1000f).ToString("0.0") + " ms";

                if (display.TryGetDroppedFrameCount(out int droppedFrames))
                    _droppedFramesTotal += Mathf.Max(0, droppedFrames);

                break;
            }

            if (!foundRunningDisplay)
            {
                _displayRefreshRate = "Indisponível";
                _appGpuTime = "Indisponível";
            }
        }

        private string GetDisplayTelemetry()
        {
            return "TAXA DE ATUALIZAÇÃO: " + _displayRefreshRate +
                   "\nTEMPO DE GPU: " + _appGpuTime +
                   "\nFRAMES PERDIDOS REPORTADOS: " + _droppedFramesTotal;
        }

        private static string GetControllerBattery(XRNode node)
        {
            InputDevice device = InputDevices.GetDeviceAtXRNode(node);
            if (!device.isValid)
                return "Não conectado";

            if (device.TryGetFeatureValue(CommonUsages.batteryLevel, out float level) && level >= 0f)
                return Mathf.RoundToInt(level * 100f) + "%";

            return "Não exposta";
        }

        private TextMesh CreateText(string value, Vector3 localPosition, int fontSize, float characterSize, Color color, TextAnchor anchor, TextAlignment alignment)
        {
            GameObject textObject = new GameObject("Text - " + value.Split('\n')[0]);
            textObject.transform.SetParent(_panelRoot, false);
            textObject.transform.localPosition = localPosition;
            textObject.transform.localRotation = Quaternion.identity;

            TextMesh text = textObject.AddComponent<TextMesh>();
            text.text = value;
            text.fontSize = fontSize;
            text.characterSize = characterSize;
            text.anchor = anchor;
            text.alignment = alignment;
            text.color = color;
            text.richText = false;
            text.lineSpacing = 1.15f;

            MeshRenderer renderer = textObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }

            return text;
        }

        private void CreateButton(string label, Vector3 localPosition, Vector2 size, Action onPressed)
        {
            GameObject buttonObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
            buttonObject.name = "Button - " + label;
            buttonObject.transform.SetParent(_panelRoot, false);
            buttonObject.transform.localPosition = localPosition;
            buttonObject.transform.localScale = new Vector3(size.x, size.y, 0.055f);
            buttonObject.GetComponent<Renderer>().sharedMaterial = _buttonMaterial;

            WorldButton button = buttonObject.AddComponent<WorldButton>();
            button.Initialize(_buttonMaterial, _buttonHoverMaterial, onPressed);

            CreateButtonLabel(label, localPosition + new Vector3(0f, 0f, 0.035f));
        }

        private void CreateButtonLabel(string value, Vector3 localPosition)
        {
            GameObject labelObject = new GameObject("Button Label - " + value);
            labelObject.transform.SetParent(_panelRoot, false);
            labelObject.transform.localPosition = localPosition;
            labelObject.transform.localRotation = Quaternion.identity;
            labelObject.transform.localScale = Vector3.one;

            TextMesh text = labelObject.AddComponent<TextMesh>();
            text.text = value;
            text.fontSize = 64;
            text.characterSize = 0.00125f;
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.color = _theme.Text;
            text.richText = false;

            MeshRenderer renderer = labelObject.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        private void SaveSettings()
        {
            if (_settingsStore != null && _settings != null)
                _settingsStore.Save(_settings);
        }
    }
}
