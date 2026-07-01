using UnityEngine;

public class RotateAndColor : MonoBehaviour
{
    [Header("旋转速度")]
    public float rotateSpeed = 90f;

    [Header("可切换颜色列表")]
    public Color[] colorList;

    private Renderer objRenderer;
    private int currentColorIndex = 0;
    private bool isCameraNear = false;

    void Start()
    {
        // 获取物体渲染组件
        objRenderer = GetComponent<Renderer>();
        // 初始化物体颜色
        if (colorList.Length > 0)
        {
            objRenderer.material.color = colorList[0];
        }
    }

    void Update()
    {
        // 相机靠近时持续旋转
        if (isCameraNear)
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }

        // 按下空格键切换颜色
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentColorIndex = (currentColorIndex + 1) % colorList.Length;
            objRenderer.material.color = colorList[currentColorIndex];
        }
    }

    // 相机进入触发区域
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            isCameraNear = true;
        }
    }

    // 相机离开触发区域
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("MainCamera"))
        {
            isCameraNear = false;
        }
    }
}