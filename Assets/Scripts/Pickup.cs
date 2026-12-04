using UnityEngine;

namespace CatchTheTreasure
{
    public enum PickupType { Key, Treasure, Potion }

    public class Pickup : MonoBehaviour
    {
        public PickupType Type { get; private set; }
        public bool Collected { get; private set; }
        public Vector2 Position { get; private set; }
        float phase;

        public static Pickup Spawn(PickupType type, Vector2 pos, Transform parent)
        {
            var go = new GameObject(type.ToString());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var p = go.AddComponent<Pickup>();
            p.Type = type;
            p.Position = pos;
            p.phase = Random.value * 6f;

            switch (type)
            {
                case PickupType.Key:
                    var k = SpriteFactory.Create("Key", SpriteFactory.Square, Palette.Key, Vector2.zero, 0.36f, 5, go.transform);
                    k.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
                    SpriteFactory.Create("Hole", SpriteFactory.Circle, Palette.KeyDark, Vector2.zero, 0.13f, 6, go.transform);
                    break;
                case PickupType.Treasure:
                    SpriteFactory.Create("Chest", SpriteFactory.Circle, Palette.Treasure, Vector2.zero, 0.62f, 5, go.transform);
                    SpriteFactory.Create("Inner", SpriteFactory.Circle, Palette.TreasureDark, Vector2.zero, 0.34f, 6, go.transform);
                    SpriteFactory.Create("Glint", SpriteFactory.Circle, Color.white, new Vector2(0.12f, 0.12f), 0.12f, 7, go.transform);
                    break;
                case PickupType.Potion:
                    SpriteFactory.Create("Flask", SpriteFactory.Circle, Palette.Potion, Vector2.zero, 0.42f, 5, go.transform);
                    SpriteFactory.Create("Glint", SpriteFactory.Circle, new Color(1f, 1f, 1f, 0.85f), new Vector2(0.08f, 0.08f), 0.12f, 6, go.transform);
                    break;
            }
            return p;
        }

        void Update()
        {
            if (Collected) return;
            phase += Time.deltaTime;
            transform.localPosition = Position + Vector2.up * Mathf.Sin(phase * 3f) * 0.07f;
            if (Type == PickupType.Treasure)
                transform.localScale = Vector3.one * (1f + Mathf.Sin(phase * 5f) * 0.05f);
        }

        public void Collect()
        {
            if (Collected) return;
            Collected = true;
            StartCoroutine(Effects.PopAndDestroy(transform, 0.25f));
        }
    }
}
