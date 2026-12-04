using UnityEngine;

namespace CatchTheTreasure
{
    public abstract class Enemy : MonoBehaviour
    {
        public const float Radius = 0.3f;
        public Vector2 Position { get; protected set; }
        protected GridMap Map => GameManager.Instance.Map;
        public abstract void Tick(float dt, Vector2 playerPos);
    }
}
