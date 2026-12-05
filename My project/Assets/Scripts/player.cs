using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.InputSystem;

public class player : MonoBehaviour
{
    [Header("移動ー歩く速さ")]
    [SerializeField] float moveSpeed = 5f;
    [Header("移動ー体の向きを変える速さ")]
    [SerializeField] float turnSpeed = 12f;
    [Header("重力ー落下するときの強さ")]
    [SerializeField] float gravity = -20f;
    [Header("カメラ（前方方向の基準。未設定なら　Main　Camera）")]
    [SerializeField] Transform cameraTransform;
    [Header("アニメーター（子オブジェクトモデルから自動取得も可）")]
    [SerializeField] Animator animator;

    CharacterController controller; //キャラの当たり判定と移動を扱う変数
    InputAction moveAction;//移動入力
    Vector2 moveInput; //今の移動入力値
    float verticalVelocity;//上下方向の速度（重力用）

    void Awake()
    {
       controller = GetComponent<CharacterController>();
        moveAction = InputSystem.actions.FindAction("Playe/Move");
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        if(animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

    }

    void OnEnable()
    {
        if (moveAction != null)//スクリプトやオブジェクトが有効のときに呼ばれる
        {
            moveAction.Enable();
        }
    }

    void OnDisable()
    {
        if (moveAction != null)//スクリプトやオブジェクトが消えるもしくは無効のときに呼ばれる
        {
            moveAction.Disable();
        }

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //移動入力を取得
        moveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : 
            Vector2.zero;
        //カメラの水平方向を基準に移動方向を作る
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();
        Vector3 moveDir = forward * moveInput.y + right * moveInput.x;
        if(moveDir.sqrMagnitude > 1f)
        {
            moveDir.Normalize();
        }

        //地面にいるときは下向き速度をリセットし、空中では重力を掛ける
        if(controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        //水平移動と重力をまとめて動かす
        Vector3 velocity = moveDir * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);

        //進んでる方向へ体を滑らかに向ける
        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRtot = Quaternion.LookRotation(moveDir,Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRtot, turnSpeed * Time.deltaTime);
        }

        //移動の大きさ（０～１）をanimatorに渡してブレンドする
        if (animator != null)
        {
            animator.SetFloat("Speed", moveDir.magnitude, 0.1f, Time.deltaTime);
        }
    }
}
