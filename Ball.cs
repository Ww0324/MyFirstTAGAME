using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // 必须加这一行，否则无法重置场景

public class BallController : MonoBehaviour
{
    // ---变量定义区---

    // 控制滚动的速度
    public float speed = 10f;
    // 这里定义一个变量，用来控制跳跃的力度
    // public的意思是：你可以在Unity界面里直接调节这个数字！
    public float jumpForce = 5000f;

    // 用来控制屏幕上的文字
    public TextMeshProUGUI scoreText; 


    // 这是一个变量，用来存我们球体身上的“刚体”组件
    private Rigidbody rb;

    // 我们要找一个“管渲染”的组件
    private MeshRenderer meshRenderer;

    // 记录分数的整数
    private int score = 0;

    [Header("游戏逻辑")]
    public GameObject winTextUI; // 用来把刚才那个 UI 拖进来
    public int totalCoins = 9;   // 设置一个目标金币数

    [Header("音效设置")]
    public AudioSource myAudio; // 音频播放器
    public AudioClip coinSound; // 金币音效
    public AudioClip jumpSound; // 跳跃/撞击音效

    // Start在游戏开始时运行一次
    void Start()
    {
        // 游戏一开始，我们就找到球身上的刚体组件，抓住它
        rb = GetComponent<Rigidbody>();

        meshRenderer = GetComponent<MeshRenderer>();

        // 游戏开始时，先把分数显示设为0
        UpdateScoreText();

        // 防止一开始 WinText 挡住屏幕，可以在这里确保它是隐藏的
        if(winTextUI != null) winTextUI.SetActive(false);
    }

    // ---物理计算区---
    // FixedUpdate 是固定时间执行的（比如每0.02秒一次） ， 专门用来写涉及“物理力”的代码
    // 这样能保证不管电脑卡不卡，小球滚动的速度都是均匀的
    void FixedUpdate()
    {
        // 1.获取玩家输入
        // "Horizontal"对应键盘的 A/D
        // "Vertical"对应键盘的W/S
        // 没按键时是0，按左是-1，按右是1
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");

        // 2.组装成一个方向向量
        // x轴左右动，y轴不动（0），z轴前后动
        Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);

        // 3. 施加力让球滚动
        // movement * speed 就是给力的大小和方向
        rb.AddForce(movement * speed);
    }

    // Update每一帧都会运行（一秒钟运行60次左右）
    void Update()
    {
        // 如果玩家按下了“空格键”
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 给刚体在这个方向（Vector3.up = 向上）施加一个力
            rb.AddForce(Vector3.up * jumpForce);

            // 随机生成一个颜色
            // Random.ColorHSV() 是Unity自带的一个生成随机颜色的命令
            Color randomColor = Random.ColorHSV();

            // 把这个颜色赋值给材质
            meshRenderer.material.color = randomColor;

            // 只有按下空格的那一瞬间，才播放一次
            if (myAudio != null && jumpSound != null)
            {
                myAudio.PlayOneShot(jumpSound);
            }
        }

        // ---死亡判定---
        // 如果玩家的Y坐标小于-10（根据地图高度调整）
        if (transform.position.y < -10f)
        {
            // 重新加载当前场景
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); //SceneManager 是Unity里的“场务”，负责切换舞台
        }

    }

    // --- 触发器检测 ---
    // 这个函数是 Unity 自带的，当小球穿过勾选了 Is Trigger 的物体时会自动运行
    void OnTriggerEnter(Collider other)
    {
        // 如果我们撞到的东西，标签是 "Coin"
        if (other.gameObject.CompareTag("Coin"))
        {
            // 1. 销毁那个金币 (让它消失)
            Destroy(other.gameObject);

            // 2. 分数加 1
            score = score + 1;

            // 3. 刷新屏幕上的文字
            UpdateScoreText();

            // 播放金币音效前最好检查一下有没有赋值，防止报错 (PlayOneShot 适合短音效，不会打断其他声音)
            if (myAudio != null && coinSound != null)
            {
                myAudio.PlayOneShot(coinSound);
            }
            if (score >= totalCoins)
            {
                WinGame();
            }
        }
    }

        // 检测撞墙/落地 (假设是用 OnCollisionEnter)
    private void OnCollisionEnter(Collision collision)
    {
        // 简单的撞击声逻辑
        // 如果撞到的东西不是地面(Ground)，就播放撞击声
        if (!collision.gameObject.CompareTag("Ground")) 
        {
            if (myAudio != null && jumpSound != null)
            {
                 myAudio.PlayOneShot(jumpSound);
            }
        }
    }

    void WinGame()
    {
        //显示胜利UI
        if(winTextUI != null) winTextUI.SetActive(true);
        print("游戏胜利！");
    }

    // 自己写的一个小工具函数，用来刷新文字
    void UpdateScoreText()
    {
        // 只有当 scoreText 变量被赋值了才执行，防止报错
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
}
