using UnityEngine;

namespace Lumen
{
    public sealed class Relay : MonoBehaviour
    {
        public Camera view;
        public Renderer[] lamps;
        public Renderer[] pads;
        public Material on, off, idle, hover, clear;
        public TextMesh heading, caption;
        private readonly int[][] levels = {
            new[] { 6, 8, 17 }, new[] { 0, 9, 12, 15, 24 },
            new[] { 2, 6, 13, 16, 18, 22 }, new[] { 0, 4, 7, 10, 14, 16, 18, 22 },
            new[] { 1, 3, 5, 9, 11, 12, 13, 17, 20, 24 }
        };
        private Board board;
        private int level;
        private int selected = -1;

        public void ResetLevel()
        {
            board = new Board(levels[level]);
            Paint();
        }

        private void Start() => ResetLevel();

        private void Update()
        {
            view.orthographicSize = Mathf.Max(4.6f, 3.6f / view.aspect);
            if (Input.GetKeyDown(KeyCode.R)) ResetLevel();
            if (Input.GetKeyDown(KeyCode.Z)) { board.Undo(); Paint(); }
            if (board.Solved)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                {
                    level = (level + 1) % levels.Length;
                    ResetLevel();
                }
                return;
            }

            Vector3 point = view.ScreenToWorldPoint(Input.mousePosition);
            int x = Mathf.RoundToInt(point.x), y = Mathf.RoundToInt(point.y);
            int next = Mathf.Abs(x) <= 2 && Mathf.Abs(y) <= 2 &&
                       Mathf.Abs(point.x - x) < .45f && Mathf.Abs(point.y - y) < .45f
                ? x + 2 + (2 - y) * Board.Width : -1;
            if (next != selected)
            {
                if (selected >= 0) pads[selected].sharedMaterial = idle;
                selected = next;
                if (selected >= 0) pads[selected].sharedMaterial = hover;
            }
            if (selected >= 0 && Input.GetMouseButtonDown(0))
            {
                board.Press(selected);
                Paint();
            }
        }

        private void Paint()
        {
            heading.text = board.Solved ? "CIRCUIT CLEAR" : "LUMEN  /  RELAY";
            caption.text = board.Solved ? (level == levels.Length - 1 ? "ALL CLEAR   /   CLICK TO REPLAY" : "CLICK FOR NEXT CIRCUIT")
                : $"CIRCUIT  {level + 1:00}     /     MOVES  {board.Moves:00}";
            for (int i = 0; i < Board.Count; i++)
            {
                bool lit = board.IsOn(i);
                lamps[i].sharedMaterial = board.Solved ? clear : lit ? on : off;
                lamps[i].transform.localScale = Vector3.one * (lit || board.Solved ? .42f : .13f);
            }
        }
    }
}
