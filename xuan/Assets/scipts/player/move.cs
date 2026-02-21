using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class move : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Animator animator; // 需要在Inspector中赋值动画器
    public Camera mainCamera; // 引用主摄像头，可在Inspector中指定
    private Rigidbody rb; // 用于处理物理碰撞（补全初始化和使用）
    public bool isAttacking = false;
    public bool isAttackingrun = false;// 攻击状态标记
    public int count = 0;          // 要累加的值
    private float lastClickTime;   // 上次点击的时间
    private const float interval = 0.5f;  // 时间间隔（1秒）
    bool asw1 = false;
    bool asw2 = false;
    int now;
    public MeshCollider MeshCollider;
    private Animator anim;
    public float cooldownTime = 2f;
    private float nextFireTime = 0f;
    public int noOfClicks = 0;
    float lastClickedTime = 0;
    float maxComboDelay = 1;
    private float lastYRot;
    public bool suo;
    public Transform enemy;
    public GameObject ParticleSystem;
    public TrailRenderer trailRenderer;
    public GameObject tx1;
    public Rig rig;
    float targetValue = 0f;

    // 新增：锁定旋转相关参数
    public float lockRotateSmooth = 5f; // 锁定时的旋转平滑速度
    private Vector3 currentMoveDir;

    void Start()
    {
        lastYRot = transform.eulerAngles.y;

        // 自动获取动画器组件（如果未手动赋值）
        anim = GetComponent<Animator>();

        // 自动获取主摄像头（如果未手动赋值）
        if (mainCamera == null)
            mainCamera = Camera.main;

        // 补全：获取刚体组件并初始化关键设置
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.freezeRotation = true; // 锁定旋转，防止物理导致倾斜/抖动
            rb.interpolation = RigidbodyInterpolation.Interpolate; // 开启插值，平滑物理帧
            rb.drag = 0.5f; // 增加少量阻力，减少刚体"飘"的感觉
            rb.angularDrag = 5f; // 增加角阻力，防止旋转抖动
        }
    }

    void Update()
    {
        // 格挡逻辑（原有功能，保留）
       

        // 碰撞体开关逻辑（原有功能，保留）
        if (isAttacking == true)
        {
            MeshCollider.enabled = true;
        }
        if (isAttacking == false)
        {
            MeshCollider.enabled = false;
        }

        // 攻击动画衔接逻辑（原有功能，保留）
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.3f && anim.GetCurrentAnimatorStateInfo(0).IsName("A6 1"))
        {
            if (asw1 == true)
            {
                noOfClicks++;
                anim.SetBool("hit1", false);
                anim.SetBool("hit2", true);
                asw1 = false;
            }
        }
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f && anim.GetCurrentAnimatorStateInfo(0).IsName("2"))
        {
            if (asw2 == true)
            {
                noOfClicks++;
                anim.SetBool("hit2", false);
                anim.SetBool("hit3", true);
                asw2 = false;
            }
        }
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.9f && anim.GetCurrentAnimatorStateInfo(0).IsName("A6 1"))
        {
            anim.SetBool("hit1", false);
        }
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.7f && anim.GetCurrentAnimatorStateInfo(0).IsName("2"))
        {
            anim.SetBool("hit2", false);
        }
        if (anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.7f && anim.GetCurrentAnimatorStateInfo(0).IsName("A6 3"))
        {
            anim.SetBool("hit3", false);
            noOfClicks = 0;
        }

        if (anim.GetCurrentAnimatorStateInfo(0).IsName("idle"))
        {
            noOfClicks = 0;
        }

        // 攻击点击逻辑（原有功能，保留）
        if (Time.time > nextFireTime)
        {
            if (Input.GetMouseButtonDown(0))
            {
                OnClick();
                GameObject.Find("TPOSE").GetComponent<SwordAttack>().attackDamage = 20;
            }
        }

        // 移动输入处理：只在Update中获取输入，计算移动方向，不直接移动
        if (mainCamera != null && !isAttackingrun && !isAttacking)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            Vector3 inputDir = new Vector3(horizontal, 0, vertical).normalized;

            if (inputDir.magnitude > 0)
            {
                // 计算摄像头参考的移动方向（原有逻辑，保留）
                Vector3 cameraForward = mainCamera.transform.forward;
                Vector3 cameraRight = mainCamera.transform.right;
                cameraForward.y = 0;
                cameraRight.y = 0;
                cameraForward.Normalize();
                cameraRight.Normalize();
                currentMoveDir = (cameraForward * vertical + cameraRight * horizontal).normalized;

                // 角色朝向逻辑：区分锁定/非锁定状态
                if (suo == true && enemy != null)
                {
                    // 锁定状态：不直接改朝向，交给FixedUpdate平滑旋转
                }
                else
                {
                    Quaternion targetRotation = Quaternion.LookRotation(currentMoveDir);
                    float angleBetween = Quaternion.Angle(transform.rotation, targetRotation);

                    if (angleBetween < 160f)
                    {
                        transform.rotation = targetRotation;
                    }
                    else
                    {
                        isAttackingrun = true;
                        animator.SetTrigger("runstop");
                    }
                }
            }
            else
            {
                // 无输入时重置移动方向
                currentMoveDir = Vector3.zero;
            }

            // 跑步动画控制（原有功能，保留）
            bool isRunning = inputDir.magnitude > 0;
            animator.SetBool("run", isRunning);
        }
        else
        {
            // 攻击状态时停止移动
            currentMoveDir = Vector3.zero;
        }
    }

    // 物理相关的移动逻辑移到FixedUpdate
    private void FixedUpdate()
    {
        if (rb == null) return;

        // 锁定状态的平滑旋转处理（核心修改：移到FixedUpdate，避免和物理冲突）
        if (suo == true && enemy != null)
        {
            // 计算朝向敌人的目标方向（只保留水平方向，避免抬头/低头）
            Vector3 targetDir = enemy.position - transform.position;
            targetDir.y = 0; // 忽略Y轴，只绕Y轴旋转
            targetDir.Normalize();

            if (targetDir.magnitude > 0.1f)
            {
                // 平滑计算目标旋转
                Quaternion targetRot = Quaternion.LookRotation(targetDir);
                // 用Lerp平滑旋转，避免瞬间跳转导致的抖动
                transform.rotation = Quaternion.Lerp(transform.rotation, targetRot, lockRotateSmooth * Time.fixedDeltaTime);
            }
        }

        // 只有非攻击状态才处理刚体移动
        if (!isAttackingrun && !isAttacking)
        {
            // 核心：用刚体速度代替Translate，消除抖动
            Vector3 targetVelocity = currentMoveDir * moveSpeed;
            targetVelocity.y = rb.velocity.y; // 保留Y轴速度（重力）
            rb.velocity = targetVelocity;
        }
        else
        {
            // 攻击状态时停止刚体移动（保留Y轴速度）
            rb.velocity = new Vector3(0, rb.velocity.y, 0);
        }
    }

    void OnClick()
    {
        lastClickedTime = Time.time;
        if (noOfClicks == 0)
        { noOfClicks++; }
        if (noOfClicks == 1)
        {
            anim.SetBool("hit1", true);
            anim.SetBool("hit2", false);
            noOfClicks++;
        }
        noOfClicks = Mathf.Clamp(noOfClicks, 0, 3);
        if (noOfClicks >= 2 && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2f && anim.GetCurrentAnimatorStateInfo(0).IsName("A6 1"))
        {
            asw1 = true;
        }
        if (noOfClicks >= 3 && anim.GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2f && anim.GetCurrentAnimatorStateInfo(0).IsName("2"))
        {
            asw2 = true;
        }
    }

    public void meshcs()
    {
        MeshCollider.enabled = false;
    }

    public void OnAttackstart()
    {
        isAttacking = true;
        trailRenderer.enabled = true;
        ParticleSystem.SetActive(true);
        tx1 = Instantiate(trailRenderer.gameObject, trailRenderer.transform.position, trailRenderer.transform.rotation);
        tx1.transform.SetParent(GameObject.Find("jian").transform, true);
        Destroy(tx1, 8f);
    }

    public void OnAttackEnd()
    {
        isAttacking = false;
        trailRenderer.enabled = false;
        ParticleSystem.SetActive(false);
        tx1.transform.SetParent(null, true);
    }

    public void OnAttackEnd1()
    {
        isAttackingrun = false;
    }
}