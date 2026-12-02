using System.Collections.Generic;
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
        [SerializeField] private Vector2Int _outsidePaddingInCells = new(12, 20);

        private readonly Dictionary<RotatingSwordController, (Vector2 Point, SwordGroupController Owner, int Frame)> _lastScratchPoints = new();
        private readonly List<RotatingSwordController> _goneSwords = new();
        private Rect _scratchArea;
        private float _pixelsPerUnit;
        // Runtime-created; scenes load additively, so Unity never unloads these.
        private Sprite _surfaceSprite;
        private Sprite _rimSprite;

        public void Build(Rect bounds, Rect scratchArea)
        {
            _scratchArea = scratchArea;
            _pixelsPerUnit = _sandTile.pixelsPerUnit * _resolution;
            // Brush size is in texture pixels.
            _scratchCard.BrushSize *= _resolution;
            transform.position = scratchArea.center;
            // Must be set before the plugin initializes in Start.
            _surfaceSprite = CreateSurfaceSprite(scratchArea, bounds.min);
            _scratchCard.ScratchSurfaceSprite = _surfaceSprite;
            _scratchCard.Card.OnInitialized += OnCardInitialized;
            BuildOutsideSand(bounds);
        }

        private void OnDestroy()
        {
            if (_scratchCard != null) _scratchCard.Card.OnInitialized -= OnCardInitialized;
            // The rim shares the surface texture (or the plugin's copy), so only its sprite is ours.
            if (_rimSprite != null) Destroy(_rimSprite);
            if (_surfaceSprite != null)
            {
                Destroy(_surfaceSprite.texture);
                Destroy(_surfaceSprite);
            }
        }

        private void OnCardInitialized(ScratchCard card)
        {
            // Rim is the masked card drawn lower; cut rows that would hang below it.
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
            foreach (var sword in RotatingSwordController.Active)
            {
                if (sword.IsBroken) continue;
                var point = ToTexturePoint(sword.ScratchPoint);
                // A pooled sword can move to another unit within a frame; no line from its previous owner.
                if (_lastScratchPoints.TryGetValue(sword, out var last) && last.Owner == sword.Owner)
                    card.ScratchLine(last.Point, point);
                else card.ScratchHole(point);
                _lastScratchPoints[sword] = (point, sword.Owner, frame);
            }

            foreach (var entry in _lastScratchPoints)
                if (entry.Value.Frame != frame) _goneSwords.Add(entry.Key);
            foreach (var sword in _goneSwords) _lastScratchPoints.Remove(sword);
            _goneSwords.Clear();
        }

        private Vector2 ToTexturePoint(Vector2 world) => (world - _scratchArea.min) * _pixelsPerUnit;

        private Sprite CreateSurfaceSprite(Rect area, Vector2 patternOrigin)
        {
            var texture = SandTexture.Build(_sandTile.texture, _starfish.texture, _sandTile.pixelsPerUnit,
                _starfishPerSquareUnit, area, patternOrigin, _pixelsPerUnit);
            return CreateRectSprite(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(0.5f, 0.5f));
        }

        // FullRect: a tight mesh on this huge texture takes ~0.1 s to generate.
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
