using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace UnityLevelEditor.Databases
{
    /// <summary>
    /// Database that maps string IDs to TileBase references.
    /// This allows level data to reference tiles by ID instead of direct references,
    /// enabling data-driven tilemap construction.
    /// </summary>
    [CreateAssetMenu(fileName = "TileDatabase", menuName = "Level Editor/Tile Database", order = 2)]
    public class TileDatabase : ScriptableObject
    {
        [Header("Tile Entries")]
        [Tooltip("List of all tiles available for level building")]
        [SerializeField]
        private List<TileEntry> entries = new List<TileEntry>();

        // Runtime lookup cache for faster access
        private Dictionary<string, TileBase> _lookupCache;
        private bool _cacheInitialized = false;

        /// <summary>
        /// Gets a tile by its string ID.
        /// </summary>
        /// <param name="tileId">The unique identifier for the tile</param>
        /// <returns>The TileBase, or null if not found</returns>
        public TileBase GetTile(string tileId)
        {
            if (string.IsNullOrEmpty(tileId))
                return null;

            EnsureCacheInitialized();

            if (_lookupCache.TryGetValue(tileId, out TileBase tile))
                return tile;

            Debug.LogWarning($"[TileDatabase] Tile with ID '{tileId}' not found in database '{name}'");
            return null;
        }

        /// <summary>
        /// Checks if a tile ID exists in the database.
        /// </summary>
        public bool HasTile(string tileId)
        {
            if (string.IsNullOrEmpty(tileId))
                return false;

            EnsureCacheInitialized();
            return _lookupCache.ContainsKey(tileId);
        }

        /// <summary>
        /// Gets all tile IDs in the database.
        /// </summary>
        public IEnumerable<string> GetAllIds()
        {
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.id))
                    yield return entry.id;
            }
        }

        /// <summary>
        /// Gets all entries in the database.
        /// </summary>
        public IReadOnlyList<TileEntry> GetAllEntries()
        {
            return entries.AsReadOnly();
        }

        /// <summary>
        /// Gets the number of tiles in the database.
        /// </summary>
        public int Count => entries.Count;

        /// <summary>
        /// Adds a new tile entry to the database.
        /// </summary>
        public void AddEntry(string id, TileBase tile, string category = "")
        {
            if (string.IsNullOrEmpty(id) || tile == null)
                return;

            // Check for duplicates
            if (entries.Exists(e => e.id == id))
            {
                Debug.LogWarning($"[TileDatabase] Tile with ID '{id}' already exists. Updating reference.");
                var existing = entries.Find(e => e.id == id);
                existing.tile = tile;
                existing.category = category;
            }
            else
            {
                entries.Add(new TileEntry
                {
                    id = id,
                    tile = tile,
                    category = category
                });
            }

            InvalidateCache();
        }

        /// <summary>
        /// Removes a tile entry by ID.
        /// </summary>
        public bool RemoveEntry(string id)
        {
            var removed = entries.RemoveAll(e => e.id == id) > 0;
            if (removed)
                InvalidateCache();
            return removed;
        }

        /// <summary>
        /// Clears and rebuilds the lookup cache.
        /// </summary>
        public void InvalidateCache()
        {
            _cacheInitialized = false;
            _lookupCache = null;
        }

        /// <summary>
        /// Validates the database and returns issues found.
        /// </summary>
        public List<string> Validate()
        {
            var issues = new List<string>();
            var seenIds = new HashSet<string>();

            foreach (var entry in entries)
            {
                if (string.IsNullOrEmpty(entry.id))
                {
                    issues.Add($"Entry has empty ID (tile: {entry.tile?.name ?? "null"})");
                    continue;
                }

                if (seenIds.Contains(entry.id))
                {
                    issues.Add($"Duplicate ID: '{entry.id}'");
                }
                else
                {
                    seenIds.Add(entry.id);
                }

                if (entry.tile == null)
                {
                    issues.Add($"Entry '{entry.id}' has null tile reference");
                }
            }

            return issues;
        }

        private void EnsureCacheInitialized()
        {
            if (_cacheInitialized && _lookupCache != null)
                return;

            _lookupCache = new Dictionary<string, TileBase>();
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.id) && entry.tile != null)
                {
                    if (!_lookupCache.ContainsKey(entry.id))
                        _lookupCache[entry.id] = entry.tile;
                }
            }
            _cacheInitialized = true;
        }

        private void OnEnable()
        {
            InvalidateCache();
        }

        private void OnValidate()
        {
            InvalidateCache();
        }
    }

    /// <summary>
    /// A single entry in the tile database.
    /// </summary>
    [Serializable]
    public class TileEntry
    {
        [Tooltip("Unique string identifier for this tile")]
        public string id;

        [Tooltip("Reference to the TileBase asset")]
        public TileBase tile;

        [Tooltip("Optional category for organization (e.g., 'Ground', 'Hazard', 'Decoration')")]
        public string category;

        [Tooltip("Optional description or notes about this tile")]
        [TextArea(1, 2)]
        public string description;
    }
}
