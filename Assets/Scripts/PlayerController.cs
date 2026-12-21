using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movement & Aiming Speeds")]
    public float moveSpeed = 5f;
    public float aimSpeed = 8f;
    public float maxAimDistance = 4f;

    [Header("Aiming Reticle")]
    public Transform aimReticle; 

    [Header("Head Sprite Swapping")]
    public SpriteRenderer headRenderer; 
    public Sprite headCenter;          
    public Sprite headLeft;             
    public Sprite headRight;            
    public float turnThreshold = 1.2f;  

    [Header("Body Parts (For Walking & Idle)")]
    public Transform headTransform;
    public Transform torsoTransform;
    public Transform leftHandTransform;
    public Transform rightHandTransform;
    public Transform leftFootTransform;
    public Transform rightFootTransform;

    [Header("Classic Rayman D-Cycle Walk")]
    public float walkAnimSpeed = 10f;
    public float stepDiameter = 0.16f;   
    public float stepArchHeight = 0.08f; 
    public float headBobAmount = 0.025f; 
    public float idleBobSpeed = 3f;

    private Vector2 moveInput;
    private Vector2 aimInput;

    
    private Vector3 headStartPos;
    private Vector3 torsoStartPos;
    private Vector3 leftHandStartPos;
    private Vector3 rightHandStartPos;
    private Vector3 leftFootStartPos;
    private Vector3 rightFootStartPos;
    private float animTimer;

    void Start()
    {
        if (headTransform != null) headStartPos = headTransform.localPosition;
        if (torsoTransform != null) torsoStartPos = torsoTransform.localPosition;
        if (leftHandTransform != null) leftHandStartPos = leftHandTransform.localPosition;
        if (rightHandTransform != null) rightHandStartPos = rightHandTransform.localPosition;
        if (leftFootTransform != null) leftFootStartPos = leftFootTransform.localPosition;
        if (rightFootTransform != null) rightFootStartPos = rightFootTransform.localPosition;
    }

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnLook(InputValue value)
    {
        aimInput = value.Get<Vector2>();
    }

    void Update()
    {
       // Left Stick (or WASD)
        transform.Translate(moveInput * moveSpeed * Time.deltaTime);

        // Right Stick
        if (aimReticle != null)
        {
            Vector3 offset = aimReticle.localPosition + (Vector3)(aimInput * aimSpeed * Time.deltaTime);
            offset = Vector3.ClampMagnitude(offset, maxAimDistance);
            aimReticle.localPosition = offset;

            // head sprites 
            UpdateHeadDirection(offset.x);
        }

        // limbs
        AnimateLimbs();
    }

    void UpdateHeadDirection(float aimX)
    {
        if (headRenderer == null) return;

        if (aimX < -turnThreshold && headLeft != null)
        {
            headRenderer.sprite = headLeft;
        }
        else if (aimX > turnThreshold && headRight != null)
        {
            headRenderer.sprite = headRight;
        }
        else if (headCenter != null)
        {
            headRenderer.sprite = headCenter;
        }
    }

    void AnimateLimbs()
    {
        bool isMoving = moveInput.sqrMagnitude > 0.01f;

        if (isMoving)
        {
            //  direction 
            float dir = moveInput.x < -0.01f ? -1f : 1f;
            animTimer += Time.deltaTime * walkAnimSpeed;

            // D-shape step 
            Vector3 leftOffset = GetRaymanStepOffset(animTimer, dir);
            Vector3 rightOffset = GetRaymanStepOffset(animTimer + Mathf.PI, dir);

            if (leftFootTransform != null)
                leftFootTransform.localPosition = leftFootStartPos + leftOffset;

            if (rightFootTransform != null)
                rightFootTransform.localPosition = rightFootStartPos + rightOffset;

            
            if (torsoTransform != null)
            {
                torsoTransform.localPosition = torsoStartPos;
                torsoTransform.localRotation = Quaternion.identity;
            }

            
            float retroBounce = Mathf.Abs(Mathf.Sin(animTimer)) * headBobAmount;
            if (headTransform != null)
                headTransform.localPosition = headStartPos + new Vector3(0f, retroBounce, 0f);

            if (leftHandTransform != null)
                leftHandTransform.localPosition = leftHandStartPos + new Vector3(-leftOffset.x * 0.6f, retroBounce, 0f);

            if (rightHandTransform != null)
                rightHandTransform.localPosition = rightHandStartPos + new Vector3(-rightOffset.x * 0.6f, retroBounce, 0f);
        }
        else
        {
            
            animTimer += Time.deltaTime * idleBobSpeed;
            float idleBob = Mathf.Sin(animTimer) * (headBobAmount * 0.5f);

            if (torsoTransform != null) torsoTransform.localPosition = torsoStartPos;
            if (headTransform != null) headTransform.localPosition = headStartPos + new Vector3(0f, idleBob, 0f);
            if (leftHandTransform != null) leftHandTransform.localPosition = leftHandStartPos + new Vector3(0f, idleBob, 0f);
            if (rightHandTransform != null) rightHandTransform.localPosition = rightHandStartPos + new Vector3(0f, idleBob, 0f);

            if (leftFootTransform != null)
                leftFootTransform.localPosition = Vector3.Lerp(leftFootTransform.localPosition, leftFootStartPos, Time.deltaTime * 12f);

            if (rightFootTransform != null)
                rightFootTransform.localPosition = Vector3.Lerp(rightFootTransform.localPosition, rightFootStartPos, Time.deltaTime * 12f);
        }
    }

   
    Vector3 GetRaymanStepOffset(float timer, float dir)
    {
        float cycle = Mathf.Repeat(timer / (Mathf.PI * 2f), 1f);
        float halfSpan = stepDiameter * 0.5f;

        if (cycle < 0.5f)
        {
            // Straight line 
            float t = cycle / 0.5f;
            float x = Mathf.Lerp(halfSpan, -halfSpan, t) * dir;
            return new Vector3(x, 0f, 0f);
        }
        else
        {
            // Curved arch 
            float t = (cycle - 0.5f) / 0.5f;
            float x = Mathf.Lerp(-halfSpan, halfSpan, t) * dir;
            float y = Mathf.Sin(t * Mathf.PI) * stepArchHeight;
            return new Vector3(x, y, 0f);
        }
    }
}

