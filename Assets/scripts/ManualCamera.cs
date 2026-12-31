using UnityEngine;
using UnityEngine.InputSystem;

public class ManualCamera : MonoBehaviour
{
    [SerializeField] Transform Limit;
    private float LimitMinDistance, Speed, StartingPoint, ResetTimer, Target, CurrentLimit;
    [SerializeField] float MaxSpeed, AccelerationPerSecond, TimeToReset, Sensitivity, DecelerationDistanceFactor = 0.5f;
    bool FreeMode = false;
    InputAction ScrollUp, ScrollDown;

    private void Start()
    {
        StartingPoint = transform.position.y;
        LimitMinDistance = Limit.transform.position.y - StartingPoint;
        ScrollDown = InputSystem.actions.FindAction("ScrollDown");
        ScrollUp = InputSystem.actions.FindAction("ScrollUp");
        ScrollUp.performed += RaiseCameraTarget;
        ScrollDown.performed += LowerCameraTarget;
        Target = StartingPoint;
    }

    private void Update()
    {
        CurrentLimit = Limit.transform.position.y - LimitMinDistance;
        if (ResetTimer + TimeToReset < Time.time && FreeMode)
        {
            DisableFreeMode();
        }
        CameraMove();
    }
    public void RaiseCameraTarget(InputAction.CallbackContext context)
    {
        EnableFreeMode();
        if (Target < transform.position.y)
        {
            Target = transform.position.y;
        }
        Target = Mathf.Min( Target + Sensitivity,CurrentLimit);
    }
    public void LowerCameraTarget(InputAction.CallbackContext context)
    {
        EnableFreeMode();
        if (Target > transform.position.y)
        {
            Target = transform.position.y;
        }
        Target = Mathf.Max( Target - Sensitivity, StartingPoint);
    }

    private void EnableFreeMode()
    {
        ResetTimer = Time.time;
        FreeMode = true;
    }
    private void DisableFreeMode()
    {
        FreeMode = false;
        Target = CurrentLimit;
    }
    private void CameraMove()
    {
        float distance = Target - transform.position.y, distanceSign = Mathf.Sign(distance);
        float TargetAccelleration = Mathf.Min(MaxSpeed,Mathf.Abs(distance)*DecelerationDistanceFactor);
        Speed = Mathf.Clamp(Speed+AccelerationPerSecond*Time.deltaTime*distanceSign, -TargetAccelleration, TargetAccelleration);
        transform.position += Speed * Time.deltaTime * Vector3.up;

    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(
            new Vector3(transform.position.x, Target, transform.position.z),
            0.2f
        );
    }
}
