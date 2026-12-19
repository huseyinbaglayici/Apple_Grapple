using System.Collections.Generic;
using Project.Game.Controllers.Unit;
using Project.Game.Controllers.Weapon;
using ScratchCardAsset;
using UnityEngine;

namespace Project.Game.Controllers.Map
{
    public sealed class MapSandController : MonoBehaviour
    {
        [SerializeField] private ScratchCardManager _scratchCard;
        [SerializeField] private SpriteRenderer _surfaceRenderer;
        [SerializeField] private SpriteRenderer _rimRenderer;
        [SerializeField] private SpriteRenderer _outsideRenderer;

        [Header("Look")]
        [Tooltip("Must tile seamlessly.")]
        [SerializeField] private Sprite _sandTile;
        [SerializeField] private Sprite _starfish;
        [SerializeField, Min(0f)] private float _starfishPerSquareUnit = 0.01f;
        [Tooltip("Sand texture resolution relative to the art; 0.5 uses a quarter of the memory.")]
        [SerializeField, Range(0.25f, 1f)] private float _resolution = 0.5f;
        [SerializeField] private Vector2 _rimOffset = new(0f, -0.16f);
        [Tooltip("Plain sand around the scratch area; must fill the camera view.")]
        [SerializeField] private Vector2Int _outsidePaddingInCells = new(46, 20);

        private readonly Dictionary<Component, (Vector2 Point, SwordGroupController Owner, int Frame)>
            _lastScratchPoints = new();

        private readonly List<Component> _inactiveSources = new();
        private Rect _scratchArea;
        private float _pixelsPerUnit;
        private Sprite _surfaceSprite;
        private Sprite _rimSprite;

        public void Build(Rect bounds, Rect scratchArea)
        {
            _scratchArea = scratchArea;
            _pixelsPerUnit = _sandTile.pixelsPerUnit * _resolution;
            _scratchCard.BrushSize *= _resolution;
            transform.position = scratchArea.center;
            _surfaceSprite = CreateSurfaceSprite(scratchArea, bounds.min);
            _scratchCard.ScratchSurfaceSprite = _surfaceSprite;
            _scratchCard.Card.OnInitialized += OnCardInitialized;
            BuildOutsideSand(bounds);
        }

        private void OnDestroy()
        {
            if (_scratchCard != null) _scratchCard.Card.OnInitialized -= OnCardInitialized;
            if (_rimSprite != null) Destroy(_rimSprite);
            if (_surfaceSprite != null)
            {
                Destroy(_surfaceSprite.texture);
                Destroy(_surfaceSprite);
            }
        }

        private void OnCardInitialized(ScratchCard card)
        {
            var picture = _surfaceRenderer.sprite;
            var cut = Mathf.Clamp(Mathf.CeilToInt(-_rimOffset.y * _pixelsPerUnit), 0, (int)picture.rect.height - 1);
            var rect = new Rect(0f, cut, picture.rect.width, picture.rect.height - cut);
            var pivot = new Vector2(0.5f, (picture.rect.height * 0.5f - cut) / rect.height);
            _rimSprite = CreateRectSprite(picture.texture, rect, pivot);
            _rimRenderer.sprite = _rimSprite;
            _rimRenderer.sharedMaterial = _surfaceRenderer.sharedMaterial;
            _rimRenderer.transform.localPosition = _rimOffset;
        }

        private void LateUpdate()
        {
            var card = _scratchCard.Card;
            var frame = Time.frameCount;
            foreach (var unit in UnitController.Active)
            {
                if (unit.Health.IsDead) continue;
                Scratch(unit, unit.transform.position, radiusScale: unit.Stats.ScratchRadiusScale);
            }

            foreach (var sword in RotatingSwordController.Active)
            {
                if (sword.IsBroken) continue;
                Scratch(sword, sword.ScratchPoint, sword.Owner);
            }

            foreach (var entry in _lastScratchPoints)
                if (entry.Value.Frame != frame)
                    _inactiveSources.Add(entry.Key);
            foreach (var source in _inactiveSources) _lastScratchPoints.Remove(source);
            _inactiveSources.Clear();

            void Scratch(Component source, Vector2 worldPoint, SwordGroupController owner = null,
                float radiusScale = 1f)
            {
                var point = ToTexturePoint(worldPoint);
                if (_lastScratchPoints.TryGetValue(source, out var last) && last.Owner == owner)
                {
                    if (last.Point != point) card.ScratchLine(last.Point, point, radiusScale, radiusScale);
                }
                else card.ScratchHole(point, radiusScale);

                _lastScratchPoints[source] = (point, owner, frame);
            }
        }

        private Vector2 ToTexturePoint(Vector2 world) => (world - _scratchArea.min) * _pixelsPerUnit;

        private Sprite CreateSurfaceSprite(Rect area, Vector2 patternOrigin)
        {
            var texture = SandTexture.Build(_sandTile.texture, _starfish.texture, _sandTile.pixelsPerUnit,
                _starfishPerSquareUnit, area, patternOrigin, _pixelsPerUnit);
            return CreateRectSprite(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        private Sprite CreateRectSprite(Texture2D texture, Rect rect, Vector2 pivot) =>
            Sprite.Create(texture, rect, pivot, _pixelsPerUnit, 0, SpriteMeshType.FullRect);

        private void BuildOutsideSand(Rect bounds)
        {
            var tileSize = _sandTile.rect.size / _sandTile.pixelsPerUnit;
            var padding = (Vector2)_outsidePaddingInCells * MapController.CellSize;
            var tilesBefore = new Vector2(Mathf.Ceil(padding.x / tileSize.x), Mathf.Ceil(padding.y / tileSize.y));
            var origin = bounds.min - Vector2.Scale(tilesBefore, tileSize);
            _outsideRenderer.transform.position = origin;
            _outsideRenderer.size = bounds.size + Vector2.Scale(tilesBefore, tileSize) * 2f;
        }
    }
}
