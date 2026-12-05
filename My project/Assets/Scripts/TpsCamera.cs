using UnityEngine;
using UnityEngine.InputSystem;

public class TpsCamera : MonoBehaviour
{
    [Header("追う対象（player）")]
    [SerializeField] Transform target;
    [Header("カメラー肩越しオフセット（X：右寄り、Y高さ）")]
    [SerializeField] Vector2 shoulderOffset = new Vector2(0.6f, 1.6f);
    [Header("カメラー後ろへの距離")]
    [SerializeField] float distance = 3.5f;
    [Header("感度ーマウス用")]
    [SerializeField] float mouseSensitivity = 0.15f;
    [Header("感度ーコントローラー右スティック用")]
    [SerializeField]float padSensitivity = 120f;
    [Header("上下回転の制限")]
    [SerializeField] float pitchMin = -30f;
    [Header("上下回転の制限")]
    [SerializeField] float pitchMax = 60f;

    InputAction lookAction;//視点回転入力
    float yaw;//左右の角度
    float pitch;//上下の角度

    void Awake()
    {
        lookAction = InputSystem.actions.FindAction("Player/Look");
    }

    void OnEnable()
    {
        if (lookAction != null)
        {
            lookAction.Enable();
        }
        //ゲーム中はマウスカーソルを中央に固定して隠す
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnDisable()
    {
        if (lookAction != null)
        {
            lookAction.Disable();
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void LateUpdate()
    {
        //エスケイプキーでカーソル固定を解除（デバッグ用）
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (target == null)
        {
            return;
        }

        //マウス・右スティックで角度を更新
        UpdateLookAngles();

        //肩の位置を基準に、回転させた後ろ側へカメラを置く
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivot = target.position + Vector3.up * shoulderOffset.y + rotation * (Vector3.right * shoulderOffset);
        transform.position = pivot + rotation * (Vector3.back * distance);
        transform.rotation = rotation;
    }

    void UpdateLookAngles()
    {
        if (lookAction == null)
        {
            return;
        }
        Vector2 look = lookAction.ReadValue<Vector2>();
        //マウスかコントローラーかで掛ける係数を切り換える
        bool isMouse = lookAction.activeControl != null && 
            lookAction.activeControl.device is Mouse;
        float scale = isMouse ? mouseSensitivity : padSensitivity * Time.deltaTime;
        yaw += look.x * scale;
        pitch -= look.y * scale;
        //真上・真下まで回りすぎないように制限する
        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
