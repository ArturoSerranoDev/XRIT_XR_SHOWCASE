using UnityEngine;

namespace XRShowcase
{
    /// <summary>A small cart driven by a joystick value (x = steer, y = throttle), kept inside an area.</summary>
    public class ToyCart : MonoBehaviour
    {
        public float speed = 0.6f;
        public float turnSpeed = 120f;
        public Vector2 areaHalfSize = new(1f, 1f);

        Vector2 m_Input;
        Vector3 m_Center;

        void Start() => m_Center = transform.position;

        public void SetInput(Vector2 input) => m_Input = input;

        void Update()
        {
            transform.Rotate(Vector3.up, m_Input.x * turnSpeed * Time.deltaTime, Space.World);
            var p = transform.position + transform.forward * (m_Input.y * speed * Time.deltaTime);
            p.x = Mathf.Clamp(p.x, m_Center.x - areaHalfSize.x, m_Center.x + areaHalfSize.x);
            p.z = Mathf.Clamp(p.z, m_Center.z - areaHalfSize.y, m_Center.z + areaHalfSize.y);
            transform.position = p;
        }
    }
}
