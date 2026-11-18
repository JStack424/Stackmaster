#nullable enable
using System;

namespace Stackmaster.Core
{
    /// <summary>
    /// Player gravestones (Valheim's TombStone prefab) are recovery containers, not
    /// storage. Stackmaster must never reorder one: the player died with those items
    /// in that arrangement, and sorting would silently rewrite what they get back.
    /// The same rule applies to storage: a gravestone must never receive deposits,
    /// count as build/craft resources, or be withdrawn from. Chest auto-sort defaults
    /// to enabled, so the exclusion has to be explicit at every container-sort and
    /// storage site, not a preference the player must remember to set.
    /// </summary>
    public static class GravestoneSortPolicy
    {
        public const string TombstonePrefabName = "TombStone";

        public static bool IsGravestonePrefabName(string? prefabName)
        {
            return string.Equals(prefabName, TombstonePrefabName, StringComparison.Ordinal);
        }

        public static bool MaySortContainer(string? prefabName, bool hasTombstoneComponent)
        {
            return !IsGravestonePrefabName(prefabName) && !hasTombstoneComponent;
        }

        public static bool MayUseAsStorage(string? prefabName, bool hasTombstoneComponent)
        {
            return MaySortContainer(prefabName, hasTombstoneComponent);
        }
    }
}
