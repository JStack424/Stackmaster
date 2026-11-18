#nullable disable
using Stackmaster.Core;
using UnityEngine;

namespace Stackmaster
{
    /// <summary>
    /// Decides whether a live container is a player gravestone. A gravestone is
    /// identified by Valheim's TombStone prefab name, or by the TombStone component
    /// on its GameObject when the prefab name is unavailable, so a renamed tombstone
    /// is still never sorted.
    /// </summary>
    internal static class GravestoneGuard
    {
        internal static bool IsGravestone(Container container)
        {
            if (container == null) return false;
            var gameObject = container.gameObject;
            if (gameObject == null) return false;
            var prefabName = Utils.GetPrefabName(gameObject);
            var hasTombstoneComponent = gameObject.GetComponent("TombStone") != null;
            return !GravestoneSortPolicy.MaySortContainer(prefabName, hasTombstoneComponent);
        }
    }
}
