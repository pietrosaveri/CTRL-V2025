using System;
using System.Collections.Generic;
using UnityEngine;

namespace UnityLevelEditor.Databases
{
    /// <summary>
    /// Database that maps string IDs to prefab references.
    /// This allows level data to reference prefabs by ID instead of direct references,
    /// making levels portable and data-driven.
    /// </summary>
    [CreateAssetMenu(fileName = "PrefabDatabase", menuName = "Level Editor/Prefab Database", order = 1)]
    public class PrefabDatabase : ScriptableObject
    {
        [Header("Prefab Entries")]
        [Tooltip("List of all prefabs available for level building")]
        [SerializeField]
        private List<PrefabEntry> entries = new List<PrefabEntry>();

        // Runtime lookup cache for faster access
        private Dictionary<string, GameObject> _lookupCache;
        private bool _cacheInitialized = false;

        /// <summary>
        /// Gets a prefab by its string ID.
        /// </summary>
        /// <param name="prefabId">The unique identifier for the prefab</param>
        /// <returns>The prefab GameObject, or null if not found</returns>
        public GameObject GetPrefab(string prefabId)
        {
            if (string.IsNullOrEmpty(prefabId))
                return null;

            EnsureCacheInitialized();

            if (_lookupCache.TryGetValue(prefabId, out GameObject prefab))
                return prefab;

            Debug.LogWarning($"[PrefabDatabase] Prefab with ID '{prefabId}' not found in database '{name}'");
            return null;
        }

        /// <summary>
        /// Checks if a prefab ID exists in the database.
        /// </summary>
        public bool HasPrefab(string prefabId)
        {
            if (string.IsNullOrEmpty(prefabId))
                return false;

            EnsureCacheInitialized();
            return _lookupCache.ContainsKey(prefabId);
        }

        /// <summary>
        /// Gets all prefab IDs in the database.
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
        public IReadOnlyList<PrefabEntry> GetAllEntries()
        {
            return entries.AsReadOnly();
        }

        /// <summary>
        /// Gets the number of prefabs in the database.
        /// </summary>
        public int Count => entries.Count;

        /// <summary>
        /// Adds a new prefab entry to the database.
        /// </summary>
        public void AddEntry(string id, GameObject prefab, string category = "")
        {
            if (string.IsNullOrEmpty(id) || prefab == null)
                return;

            // Check for duplicates
            if (entries.Exists(e => e.id == id))
            {
                Debug.LogWarning($"[PrefabDatabase] Prefab with ID '{id}' already exists. Updating reference.");
                var existing = entries.Find(e => e.id == id);
                existing.prefab = prefab;
                existing.category = category;
            }
            else
            {
                entries.Add(new PrefabEntry
                {
                    id = id,
                    prefab = prefab,
                    category = category
                });
            }

            InvalidateCache();
        }

        /// <summary>
        /// Removes a prefab entry by ID.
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
                    issues.Add($"Entry has empty ID (prefab: {entry.prefab?.name ?? "null"})");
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

                if (entry.prefab == null)
                {
                    issues.Add($"Entry '{entry.id}' has null prefab reference");
                }
            }

            return issues;
        }

        private void EnsureCacheInitialized()
        {
            if (_cacheInitialized && _lookupCache != null)
                return;

            _lookupCache = new Dictionary<string, GameObject>();
            foreach (var entry in entries)
            {
                if (!string.IsNullOrEmpty(entry.id) && entry.prefab != null)
                {
                    if (!_lookupCache.ContainsKey(entry.id))
                        _lookupCache[entry.id] = entry.prefab;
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
    /// A single entry in the prefab database.
    /// </summary>
    [Serializable]
    public class PrefabEntry
    {
        [Tooltip("Unique string identifier for this prefab")]
        public string id;

        [Tooltip("Reference to the prefab asset")]
        public GameObject prefab;

        [Tooltip("Optional category for organization (e.g., 'Enemy', 'Environment', 'Pickup')")]
        public string category;

        [Tooltip("Optional description or notes about this prefab")]
        [TextArea(1, 2)]
        public string description;
    }
}
