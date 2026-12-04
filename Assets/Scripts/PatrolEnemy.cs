using UnityEngine;

namespace CatchTheTreasure
{
    /// <summary>Garde qui fait des allers-retours et fait demi-tour contre un mur.</summary>
    public class PatrolEnemy : Enemy
    {
        const float Speed = 2.4f;
        Vector2 dir;
        Transform body, eye;

        public static PatrolEnemy Spawn(Vector2 pos, Vector2 dir, Transform parent)
        {
            var go = new GameObject("PatrolGuard");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var e = go.AddComponent<PatrolEnemy>();
            e.Position = pos;
            e.dir = dir;
            e.body = SpriteFactory.Create("Body", SpriteFactory.Square, Palette.Patrol, Vector2.zero, 0.62f, 8, go.transform).transform;
            e.eye = SpriteFactory.Create("Eye", SpriteFactory.Circle, Palette.Eye, dir * 0.16f, 0.2f, 9, go.transform).transform;
            return e;
        }

        public override void Tick(float dt, Vector2 playerPos)
        {
            Vector2 step = dir * Speed * dt;
            Vector2 next = Map.Move(Position, step, Radius, false);
            if ((next - Position).sqrMagnitude < step.sqrMagnitude * 0.25f) dir = -dir;
            Position = next;
            transform.localPosition = Position;
            body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 10f) * 8f);
            eye.localPosition = dir * 0.16f;
        }
    }
}
