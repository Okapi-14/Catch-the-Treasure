using UnityEngine;

namespace CatchTheTreasure
{
    public class PlayerController : MonoBehaviour
    {
        public const float Radius = 0.3f;
        const float BaseSpeed = 4.2f;
        const float BodySize = 0.72f;

        public Vector2 Position { get; private set; }

        Transform body, eye;
        SpriteRenderer bodyRenderer;
        GameObject treasureIcon;
        float boostTimer, wobble;
        Vector2 facing = Vector2.down;

        public static PlayerController Spawn(Vector2 pos, Transform parent)
        {
            var go = new GameObject("Player");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var pc = go.AddComponent<PlayerController>();
            pc.Position = pos;
            pc.bodyRenderer = SpriteFactory.Create("Body", SpriteFactory.Circle, Palette.Player, Vector2.zero, BodySize, 10, go.transform);
            pc.body = pc.bodyRenderer.transform;
            pc.eye = SpriteFactory.Create("Eye", SpriteFactory.Circle, Palette.Eye, Vector2.zero, 0.2f, 11, go.transform).transform;
            var icon = SpriteFactory.Create("CarriedTreasure", SpriteFactory.Circle, Palette.Treasure, new Vector2(0f, 0.5f), 0.38f, 12, go.transform);
            pc.treasureIcon = icon.gameObject;
            pc.treasureIcon.SetActive(false);
            return pc;
        }

        public void Tick(Vector2 input, float dt)
        {
            float speed = BaseSpeed * (boostTimer > 0f ? 1.6f : 1f);
            if (boostTimer > 0f) boostTimer -= dt;

            Position = GameManager.Instance.Map.Move(Position, input * speed * dt, Radius, true);
            transform.localPosition = Position;

            // Petit rebond quand il marche + œil qui regarde dans la direction du mouvement.
            float m = input.magnitude;
            if (m > 0.1f)
            {
                Vector2 f = Vector2.Lerp(facing, input / m, dt * 12f);
                if (f.sqrMagnitude > 0.001f) facing = f.normalized;
            }
            eye.localPosition = facing * 0.17f;

            wobble += dt * 16f * m;
            float s = Mathf.Sin(wobble) * 0.1f * m;
            body.localScale = new Vector3(BodySize * (1f + s), BodySize * (1f - s), 1f);

            bodyRenderer.color = boostTimer > 0f
                ? Color.Lerp(Palette.Player, Palette.PlayerBoost, 0.5f + 0.5f * Mathf.Sin(Time.time * 20f))
                : Palette.Player;

            if (treasureIcon.activeSelf)
                treasureIcon.transform.localPosition = new Vector3(0f, 0.5f + Mathf.Abs(Mathf.Sin(wobble)) * 0.06f, 0f);
        }

        public void SetCarrying(bool carrying) => treasureIcon.SetActive(carrying);
        public void Boost(float duration) => boostTimer = duration;
    }
}
