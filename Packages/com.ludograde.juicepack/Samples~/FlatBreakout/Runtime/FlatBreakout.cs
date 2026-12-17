using System;
using System.Collections.Generic;
using UnityEngine;

namespace LudoGrade.JuicePack.Lab
{
    /// <summary>
    /// Breakout with no game feel at all: no hitstop, no shake, no easing, no particles, no sound, no squash, nothing that
    /// stays behind. It is the "before" for a JuicePack audit. Everything is built from code at Start, so the scene only
    /// needs an orthographic main camera and this component.
    ///
    /// The events are the hooks a JuicePack fix attaches to; the game itself never listens to them.
    /// </summary>
    public sealed class FlatBreakout : MonoBehaviour
    {
        private const float BallRadius = 0.15f;
        private const float PaddleHeight = 0.3f;
        private const float BrickHeight = 0.4f;
        private const float BrickGap = 0.08f;
        private const float MaxBounceAngle = 60f;

        [SerializeField] private int _rows = 5;
        [SerializeField] private int _columns = 10;
        [SerializeField] private float _ballSpeed = 7f;
        [SerializeField] private float _paddleWidth = 1.8f;
        [SerializeField] private float _paddleKeySpeed = 12f;
        [SerializeField] private int _lives = 3;

        private readonly List<Transform> _bricks = new();
        private readonly Dictionary<Transform, int> _brickRows = new();
        private Camera _camera;
        private Sprite _square;
        private Transform _paddle;
        private Transform _ball;
        private Transform _brickRoot;
        private TextMesh _hud;
        private Vector2 _velocity;
        private Vector2 _lastPointer;
        private bool _launched;
        private float _halfWidth;
        private float _halfHeight;
        private int _score;
        private int _livesLeft;

        public event Action Launched;
        public event Action<Vector2> PaddleHit;
        public event Action<Vector2> WallHit;
        public event Action<Vector2, int> BrickBroken;
        public event Action BallLost;
        public event Action Cleared;
        public event Action GameOver;

        public Transform Paddle => _paddle;
        public Transform Ball => _ball;
        public IReadOnlyList<Transform> Bricks => _bricks;
        public int Score => _score;
        public int LivesLeft => _livesLeft;

        private void Start()
        {
            _camera = Camera.main;
            if (_camera == null || !_camera.orthographic)
            {
                Debug.LogWarning("[JuicePack Lab] FlatBreakout needs an orthographic camera tagged MainCamera.");
                enabled = false;
                return;
            }

            _halfHeight = _camera.orthographicSize;
            _halfWidth = _halfHeight * _camera.aspect;
            _square = MakeSquareSprite();

            _paddle = MakeBlock("Paddle", new Vector2(0f, -_halfHeight + 0.8f), new Vector2(_paddleWidth, PaddleHeight), Color.white, transform);
            _ball = MakeBlock("Ball", Vector2.zero, Vector2.one * (BallRadius * 2f), Color.white, transform);
            _brickRoot = new GameObject("Bricks").transform;
            _brickRoot.SetParent(transform, false);
            _hud = MakeHud();

            NewGame();
        }

        private void Update()
        {
            if (LabInput.RestartPressed())
                NewGame();

            MovePaddle(Time.deltaTime);

            if (!_launched)
            {
                _ball.position = _paddle.position + new Vector3(0f, PaddleHeight * 0.5f + BallRadius + 0.02f, 0f);
                if (LabInput.PrimaryPressed())
                    Launch();
                return;
            }

            float distance = _ballSpeed * Time.deltaTime;
            int steps = Mathf.Max(1, Mathf.CeilToInt(distance / (BallRadius * 0.5f)));
            float stepTime = Time.deltaTime / steps;
            for (int i = 0; i < steps && _launched; i++)
                Step(stepTime);
        }

        private void NewGame()
        {
            _score = 0;
            _livesLeft = _lives;
            BuildBricks();
            ResetBall();
            UpdateHud();
        }

        private void Launch()
        {
            BreakoutRules.PaddleBounce(0.3f, MaxBounceAngle, out float dx, out float dy);
            _velocity = new Vector2(dx, dy) * _ballSpeed;
            _launched = true;
            Launched?.Invoke();
        }

        private void ResetBall()
        {
            _launched = false;
            _velocity = Vector2.zero;
        }

        private void MovePaddle(float deltaTime)
        {
            Vector3 position = _paddle.position;
            float keys = LabInput.Horizontal();
            if (keys != 0f)
                position.x += keys * _paddleKeySpeed * deltaTime;
            else if (LabInput.TryPointer(out Vector2 pointer) && pointer != _lastPointer)
            {
                _lastPointer = pointer;
                position.x = _camera.ScreenToWorldPoint(new Vector3(pointer.x, pointer.y, -_camera.transform.position.z)).x;
            }

            float limit = _halfWidth - _paddleWidth * 0.5f;
            position.x = Mathf.Clamp(position.x, -limit, limit);
            _paddle.position = position;
        }

        private void Step(float deltaTime)
        {
            Vector2 position = (Vector2)_ball.position + _velocity * deltaTime;

            if (position.x - BallRadius < -_halfWidth && _velocity.x < 0f)
            {
                position.x = -_halfWidth + BallRadius;
                _velocity.x = -_velocity.x;
                WallHit?.Invoke(position);
            }
            else if (position.x + BallRadius > _halfWidth && _velocity.x > 0f)
            {
                position.x = _halfWidth - BallRadius;
                _velocity.x = -_velocity.x;
                WallHit?.Invoke(position);
            }

            if (position.y + BallRadius > _halfHeight && _velocity.y > 0f)
            {
                position.y = _halfHeight - BallRadius;
                _velocity.y = -_velocity.y;
                WallHit?.Invoke(position);
            }

            if (position.y < -_halfHeight - BallRadius)
            {
                LoseBall();
                return;
            }

            Vector2 paddle = _paddle.position;
            if (_velocity.y < 0f && BreakoutRules.CircleVsBox(position.x, position.y, BallRadius, paddle.x, paddle.y,
                    _paddleWidth * 0.5f, PaddleHeight * 0.5f, out _, out float paddleNormalY, out _) && paddleNormalY > 0.1f)
            {
                BreakoutRules.PaddleBounce((position.x - paddle.x) / (_paddleWidth * 0.5f), MaxBounceAngle, out float dx, out float dy);
                _velocity = new Vector2(dx, dy) * _ballSpeed;
                position.y = paddle.y + PaddleHeight * 0.5f + BallRadius;
                PaddleHit?.Invoke(position);
            }

            for (int i = 0; i < _bricks.Count; i++)
            {
                Transform brick = _bricks[i];
                Vector2 centre = brick.position;
                Vector2 half = brick.localScale * 0.5f;
                if (!BreakoutRules.CircleVsBox(position.x, position.y, BallRadius, centre.x, centre.y, half.x, half.y,
                        out float nx, out float ny, out float push))
                    continue;

                position += new Vector2(nx, ny) * push;
                float vx = _velocity.x;
                float vy = _velocity.y;
                BreakoutRules.Reflect(ref vx, ref vy, nx, ny);
                _velocity = new Vector2(vx, vy);
                BreakBrick(i);
                break;
            }

            _ball.position = position;

            if (_bricks.Count == 0)
            {
                Cleared?.Invoke();
                BuildBricks();
                ResetBall();
            }
        }

        private void BreakBrick(int index)
        {
            Transform brick = _bricks[index];
            int row = _brickRows[brick];
            _bricks.RemoveAt(index);
            _brickRows.Remove(brick);
            Vector2 position = brick.position;
            Destroy(brick.gameObject);

            _score += 10 * (row + 1);
            UpdateHud();
            BrickBroken?.Invoke(position, row);
        }

        private void LoseBall()
        {
            _livesLeft--;
            BallLost?.Invoke();
            ResetBall();

            if (_livesLeft <= 0)
            {
                GameOver?.Invoke();
                NewGame();
                return;
            }

            UpdateHud();
        }

        private void BuildBricks()
        {
            foreach (Transform brick in _bricks)
                if (brick != null)
                    Destroy(brick.gameObject);
            _bricks.Clear();
            _brickRows.Clear();

            float usableWidth = _halfWidth * 2f - 0.6f;
            float brickWidth = usableWidth / _columns - BrickGap;
            float top = _halfHeight - 1.2f;

            for (int row = 0; row < _rows; row++)
            {
                Color color = Color.HSVToRGB(row / (float)_rows * 0.8f, 0.45f, 0.9f);
                for (int column = 0; column < _columns; column++)
                {
                    float x = -_halfWidth + 0.3f + (brickWidth + BrickGap) * (column + 0.5f);
                    float y = top - row * (BrickHeight + BrickGap);
                    Transform brick = MakeBlock($"Brick {row},{column}", new Vector2(x, y), new Vector2(brickWidth, BrickHeight), color, _brickRoot);

                    // Row 0 is the bottom row; higher rows are worth more.
                    _brickRows[brick] = _rows - 1 - row;
                    _bricks.Add(brick);
                }
            }
        }

        private Transform MakeBlock(string blockName, Vector2 position, Vector2 size, Color color, Transform parent)
        {
            GameObject block = new(blockName);
            block.transform.SetParent(parent, false);
            block.transform.localPosition = position;
            block.transform.localScale = new Vector3(size.x, size.y, 1f);
            SpriteRenderer spriteRenderer = block.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = _square;
            spriteRenderer.color = color;
            return block.transform;
        }

        private TextMesh MakeHud()
        {
            GameObject hud = new("Hud");
            hud.transform.SetParent(transform, false);
            hud.transform.localPosition = new Vector3(-_halfWidth + 0.3f, _halfHeight - 0.2f, 0f);

            TextMesh text = hud.AddComponent<TextMesh>();
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.font = font;
            text.fontSize = 48;
            text.characterSize = 0.08f;
            text.anchor = TextAnchor.UpperLeft;
            text.color = Color.white;
            hud.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            return text;
        }

        private void UpdateHud()
        {
            if (_hud != null)
                _hud.text = $"Score {_score}    Lives {_livesLeft}";
        }

        private static Sprite MakeSquareSprite()
        {
            Texture2D texture = new(4, 4) { filterMode = FilterMode.Point, name = "FlatBreakoutSquare" };
            Color[] pixels = new Color[16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.white;

            texture.SetPixels(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
        }
    }
}
