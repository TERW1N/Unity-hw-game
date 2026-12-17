using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class PlayerMovement : MonoBehaviour
{
    public Transform model;
    public Transform auraOrbit;
    [SerializeField, Min(0f)] private float turnSpeed = 14f;
    private GameSession session;
    private Rigidbody body;
    private Vector3 direction;

    public void Initialize(GameSession owner)
    {
        session = owner;
        body = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!session || !session.IsPlaying)
        {
            direction = Vector3.zero;
            return;
        }

        if (auraOrbit)
        {
            float speed = session.rules.baseAuraSpinSpeed + session.inventory.AuraSpinBonus;
            auraOrbit.Rotate(Vector3.up, speed * Time.deltaTime);
        }

        var dir = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        direction = Vector3.ClampMagnitude(dir, 1f);
        if (model && direction.sqrMagnitude > 0.001f)
            model.rotation = Quaternion.Slerp(model.rotation, Quaternion.LookRotation(direction),
                1f - Mathf.Exp(-turnSpeed * Time.deltaTime));
    }

    private void FixedUpdate()
    {
        if (!session || !session.IsPlaying || direction == Vector3.zero) return;
        float speed = session.rules.baseMoveSpeed + session.inventory.MoveSpeedBonusTotal;
        Vector3 step = direction * (speed * Time.fixedDeltaTime);

        // Проверяем столкновения вручную через SweepTest, чтобы кинематический игрок скользил вдоль препятствий
        if (body.SweepTest(step.normalized, out RaycastHit hit, step.magnitude + 0.02f,
            QueryTriggerInteraction.Ignore))
        {
            var approach = step.normalized * Mathf.Max(0f, hit.distance - 0.02f);
            var slide = Vector3.ProjectOnPlane(step - approach, hit.normal);
            slide.y = 0f;
            if (slide.sqrMagnitude > 0.000001f && body.SweepTest(slide.normalized, out _,
                slide.magnitude + 0.02f, QueryTriggerInteraction.Ignore)) slide = Vector3.zero;
            step = approach + slide;
        }

        var next = body.position + step;
        const float bound = GameRules.ArenaHalfSize - 0.6f;
        next.x = Mathf.Clamp(next.x, -bound, bound);
        next.z = Mathf.Clamp(next.z, -bound, bound);
        body.MovePosition(next);
    }
}
