using UnityEngine;
using UnityEngine.InputSystem;

// 把这个脚本挂到 Main Camera 上。
// 运行后：
// 1. 按住鼠标右键并拖动，可以旋转摄像机视角
// 2. 按 W/A/S/D，可以按当前视角方向移动摄像机
public class SimpleCameraController : MonoBehaviour
{
    // 摄像机移动速度
    public float moveSpeed = 5f;

    // 鼠标旋转灵敏度
    public float lookSensitivity = 0.15f;

    // 用于记录当前上下视角角度，避免摄像机翻转
    private float pitch = 0f;

    void Start()
    {
        // 读取当前摄像机初始旋转角度
        Vector3 startEulerAngles = transform.eulerAngles;
        pitch = startEulerAngles.x;
    }

    void Update()
    {
        HandleLook();
        HandleMovement();
    }

    private void HandleLook()
    {
        // 只有按住鼠标右键时，才旋转视角
        if (Mouse.current != null && Mouse.current.rightButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            // 左右看：绕 Y 轴旋转
            float yawDelta = mouseDelta.x * lookSensitivity;

            // 上下看：绕 X 轴旋转
            pitch -= mouseDelta.y * lookSensitivity;

            // 限制上下视角，避免摄像机翻转
            pitch = Mathf.Clamp(pitch, -80f, 80f);

            transform.rotation = Quaternion.Euler(pitch, transform.eulerAngles.y + yawDelta, 0f);
        }
    }

    private void HandleMovement()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
        {
            horizontal = -1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            horizontal = 1f;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            vertical = 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            vertical = -1f;
        }

        // 使用摄像机当前朝向作为前后左右移动方向。
        // 为了避免抬头低头时摄像机往天上或地下飞，
        // 这里把前方向压到水平面上。
        Vector3 forward = transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = transform.right;
        right.y = 0f;
        right.Normalize();

        Vector3 moveDirection = forward * vertical + right * horizontal;
        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }
}
