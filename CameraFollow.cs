using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    // 1. 定义一个公开变量，用来存放我们要跟随的主角
    // Public变量会显示在Unity的Inspector面板里，方便拖拽赋值
    public GameObject player;

    // 2. 定义一个私有变量，用来存储相机和主角之间的“相对偏移量”（也就是那个“自拍杆”的长度和角度）
    private Vector3 offset;

    void Start()
    {
        // 游戏开始的一瞬间，计算相机当前位置和主角当前位置的差值
        // transform.position 指的是挂载这个脚本物体（相机）的位置
        offset = transform.position - player.transform.position;
    }

    // 这里使用 LateUpdate 而不是 Update
    // Update 是每帧都在运行，主要用于处理输入和游戏逻辑
    // LateUpdate 是在所有 Update 执行完之后才运行
    // 这样能保证：主角先动完了，相机再跟过去，防止画面抖动
    void LateUpdate()
    {
        // 每一帧，把相机的位置设置为：主角现在的实时位置 + 刚才算好的固定偏移量
        transform.position = player.transform.position + offset;
    }
}