using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace XRShowcase
{
    /// <summary>Wires the world-space uGUI demo panel to scene objects (light, spinner, spawner).</summary>
    public class UIDemoController : MonoBehaviour
    {
        public Toggle lightToggle;
        public Slider hueSlider;
        public Slider speedSlider;
        public TMP_Dropdown shapeDropdown;
        public Button spawnButton;
        public Button clearButton;
        public TMP_InputField nameField;
        public TMP_Text status;

        public Light targetLight;
        public Spinner spinner;
        public Renderer spinnerRenderer;
        public Transform spawnPoint;
        public Material spawnMaterial;

        int m_Spawned;
        readonly System.Collections.Generic.List<GameObject> m_Objects = new();

        void Start()
        {
            lightToggle?.onValueChanged.AddListener(on =>
            {
                if (targetLight != null)
                    targetLight.enabled = on;
                Log($"Light {(on ? "on" : "off")}");
            });
            hueSlider?.onValueChanged.AddListener(h =>
            {
                var c = Color.HSVToRGB(h, 0.7f, 1f);
                if (targetLight != null)
                    targetLight.color = c;
                if (spinnerRenderer != null)
                {
                    var block = new MaterialPropertyBlock();
                    block.SetColor("_BaseColor", c);
                    spinnerRenderer.SetPropertyBlock(block);
                }
            });
            speedSlider?.onValueChanged.AddListener(v =>
            {
                if (spinner != null)
                    spinner.SetSpeed(v);
            });
            spawnButton?.onClick.AddListener(Spawn);
            clearButton?.onClick.AddListener(() =>
            {
                foreach (var o in m_Objects)
                    if (o != null)
                        Destroy(o);
                m_Objects.Clear();
                Log("Cleared");
            });
            Log("Ready - use your ray, poke or pinch.");
        }

        void Spawn()
        {
            var type = PrimitiveType.Cube;
            if (shapeDropdown != null)
                type = shapeDropdown.value switch { 1 => PrimitiveType.Sphere, 2 => PrimitiveType.Capsule, 3 => PrimitiveType.Cylinder, _ => PrimitiveType.Cube };
            var go = GameObject.CreatePrimitive(type);
            var label = nameField != null && !string.IsNullOrWhiteSpace(nameField.text) ? nameField.text : $"{type} {++m_Spawned}";
            go.name = label;
            go.transform.position = (spawnPoint != null ? spawnPoint.position : Vector3.up) + Random.insideUnitSphere * 0.1f;
            go.transform.localScale = Vector3.one * 0.12f;
            if (spawnMaterial != null)
                go.GetComponent<Renderer>().sharedMaterial = spawnMaterial;
            var block = new MaterialPropertyBlock();
            block.SetColor("_BaseColor", Color.HSVToRGB(Random.value, 0.6f, 1f));
            go.GetComponent<Renderer>().SetPropertyBlock(block);
            go.AddComponent<Rigidbody>();
            go.AddComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            m_Objects.Add(go);
            Log($"Spawned '{label}'");
        }

        void Log(string msg)
        {
            if (status != null)
                status.text = msg;
        }
    }
}
