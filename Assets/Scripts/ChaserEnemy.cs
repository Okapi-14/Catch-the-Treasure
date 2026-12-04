using UnityEngine;

namespace CatchTheTreasure
{
    /// <summary>
    /// Garde qui dort tant qu'il ne te voit pas, puis te poursuit en contournant les murs
    /// (champ de distance BFS calculé par GridMap).
    /// </summary>
    public class ChaserEnemy : Enemy
    {
        const float Speed = 2.7f;
        const float DetectRange = 4.5f;
        const float BodySize = 0.66f;

        bool alerted;
        float alertPulse;
        Transform body;
        SpriteRenderer bodyRenderer;

        public static ChaserEnemy Spawn(Vector2 pos, Transform parent)
        {
            var go = new GameObject("ChaserGuard");
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var e = go.AddComponent<ChaserEnemy>();
            e.Position = pos;
            e.bodyRenderer = SpriteFactory.Create("Body", SpriteFactory.Circle, Palette.ChaserIdle, Vector2.zero, BodySize, 8, go.transform);
            e.body = e.bodyRenderer.transform;
            return e;
        }

        public override void Tick(float dt, Vector2 playerPos)
        {
            if (!alerted)
            {
                body.localScale = Vector3.one * BodySize * (1f + Mathf.Sin(Time.time * 3f) * 0.04f);
                if (Vector2.Distance(Position, playerPos) < DetectRange && Map.LineOfSight(Position, playerPos))
                {
                    alerted = true;
                    alertPulse = 1f;
                }
                return;
            }

            Vector2Int tile = Map.WorldToTile(Position);
            Vector2Int playerTile = Map.WorldToTile(playerPos);
            Vector2 target = tile == playerTile ? playerPos : Map.TileToWorld(Map.NextStep(tile));
            Vector2 d = target - Position;
            if (d.sqrMagnitude > 0.0001f)
                Position = Map.Move(Position, d.normalized * Speed * dt, Radius, true);
            transform.localPosition = Position;

            alertPulse = Mathf.MoveTowards(alertPulse, 0f, dt * 3f);
            body.localScale = Vector3.one * BodySize * (1f + alertPulse * 0.5f);
            bodyRenderer.color = Color.Lerp(Palette.ChaserAlert, Color.white, alertPulse * 0.6f);
        }
    }
}
