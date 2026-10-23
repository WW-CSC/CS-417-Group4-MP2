using UnityEngine;

namespace Yunfan
{
    public class Shatterable : MonoBehaviour, IToolTarget
    {
        public ToolType tool = ToolType.Hammer;
        public float durability = 3f;
        public GameObject piecePrefab;
        public int pieceCount = 3;
        public bool practice;

        public void OnToolHit(Tool hitBy)
        {
            if (hitBy.type != tool)
            {
                if (tool == ToolType.Hammer) Hint.Show(transform, "Too hard to break with this tool\nUse the hammer", 0.8f);
                else Hint.Show(transform, "Too thick to cut with this tool\nUse the axe", 1.5f);
                return;
            }

            durability -= 1f;
            transform.localScale *= 0.9f;

            if (durability > 0f) return;

            for (int i = 0; i < pieceCount; i++)
            {
                Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.3f, 0.3f));
                Instantiate(piecePrefab, transform.position + offset,
                    Quaternion.Euler(0f, Random.Range(0f, 360f), 0f), transform.parent);
            }

            if (practice)
                Hint.ShowAt(transform.position + Vector3.up * 0.6f,
                    "Nice swing! The hammer breaks boulders into Stone\nGrab the stone to collect it");

            else if (tool == ToolType.Hammer && Achievements.Instance != null)
                Achievements.Instance.BoulderBroken();

            Destroy(gameObject);
        }
    }
}