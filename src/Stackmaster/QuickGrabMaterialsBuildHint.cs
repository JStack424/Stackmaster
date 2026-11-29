#nullable disable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using HarmonyLib;
using TMPro;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Stackmaster
{
    internal static class QuickGrabMaterialsBuildHintPatch
    {
        internal static void Postfix(KeyHints __instance)
        {
            try
            {
                QuickGrabMaterialsBuildHint.Update(__instance);
            }
            catch (Exception exception)
            {
                QuickGrabMaterialsBuildHint.FailForOwner(__instance);
                NearbyHudFailOpen.ReportOnce("quick-grab build-menu hint", exception);
            }
        }
    }

    internal static class QuickGrabMaterialsBuildHint
    {
        internal const string ObjectName = "StackmasterQuickGrabMaterialsHint";
        internal const string ActionText = "Quick Grab Materials";

        private static KeyHints _owner;
        private static KeyHints _failedOwner;
        private static GameObject _hint;
        private static string _lastShortcutText;

        // Valheim 1.0.21 exposes the build-menu hints as per-device GameObject arrays;
        // 1.0.31 replaced them with a single hint group GameObject. The fields are
        // resolved through reflection so the same build runs on both shapes.
        private enum BuildHintShape
        {
            None,
            KeyboardArray,
            UiGroup
        }

        private static readonly FieldInfo BuildMenuHintsKBField = AccessTools.Field(typeof(KeyHints), "m_buildMenuHintsKB");
        private static readonly FieldInfo BuildUIHintsField = AccessTools.Field(typeof(KeyHints), "m_buildUIHints");
        private static BuildHintShape? _resolvedShape;

        private static BuildHintShape ResolveShape()
        {
            if (_resolvedShape.HasValue) return _resolvedShape.Value;

            BuildHintShape shape;
            if (BuildMenuHintsKBField != null && BuildMenuHintsKBField.FieldType == typeof(GameObject[]))
            {
                shape = BuildHintShape.KeyboardArray;
            }
            else if (BuildUIHintsField != null && BuildUIHintsField.FieldType == typeof(GameObject))
            {
                shape = BuildHintShape.UiGroup;
            }
            else
            {
                shape = BuildHintShape.None;
            }

            _resolvedShape = shape;
            return shape;
        }

        internal static void Update(KeyHints owner)
        {
            if (!RuntimeContext.Compatibility.IsCompatible || RuntimeContext.Plugin == null || owner == null)
            {
                Detach();
                return;
            }
            if (ReferenceEquals(_failedOwner, owner)) return;
            if (_failedOwner != null) _failedOwner = null;

            if (_hint != null && !ReferenceEquals(_owner, owner)) Detach();

            if (ZInput.IsGamepadActive())
            {
                if (_hint != null) _hint.SetActive(false);
                return;
            }

            if (_hint == null) Attach(owner);
            if (_hint == null) return;

            var shortcutText = FormatShortcut(RuntimeContext.Plugin.StorageActionShortcut.Value.Modifiers);
            if (!string.Equals(_lastShortcutText, shortcutText, StringComparison.Ordinal))
            {
                ApplyText(_hint, shortcutText);
                _lastShortcutText = shortcutText;
            }
        }

        internal static void FailForOwner(KeyHints owner)
        {
            Detach();
            _failedOwner = owner;
        }

        internal static void Detach()
        {
            try
            {
                if (_owner != null)
                {
                    if (ResolveShape() == BuildHintShape.KeyboardArray && BuildMenuHintsKBField != null)
                    {
                        var current = (GameObject[])BuildMenuHintsKBField.GetValue(_owner) ?? Array.Empty<GameObject>();
                        BuildMenuHintsKBField.SetValue(_owner, current
                            .Where(item => item == null ||
                                           (!ReferenceEquals(item, _hint) &&
                                            !string.Equals(item.name, ObjectName, StringComparison.Ordinal)))
                            .ToArray());
                    }
                    else if (ResolveShape() == BuildHintShape.UiGroup && BuildUIHintsField != null)
                    {
                        // The hint is a child of the group, so destroying it removes it;
                        // only stale same-named siblings need destroying here.
                        var group = (GameObject)BuildUIHintsField.GetValue(_owner);
                        if (group != null)
                        {
                            for (var index = group.transform.childCount - 1; index >= 0; index--)
                            {
                                var child = group.transform.GetChild(index).gameObject;
                                if (child != null && !ReferenceEquals(child, _hint) &&
                                    string.Equals(child.name, ObjectName, StringComparison.Ordinal))
                                {
                                    Object.Destroy(child);
                                }
                            }
                        }
                    }
                }
                if (_hint != null)
                {
                    Object.Destroy(_hint);
                }
            }
            finally
            {
                _owner = null;
                _failedOwner = null;
                _hint = null;
                _lastShortcutText = null;
            }
        }

        private static void Attach(KeyHints owner)
        {
            Detach();
            var shape = ResolveShape();
            if (shape == BuildHintShape.None)
            {
                RuntimeContext.Plugin?.Log.LogWarning(
                    "Quick Grab Materials hint was skipped because Valheim exposed no build-menu hint template.");
                _failedOwner = owner;
                return;
            }

            GameObject[] vanillaAndThirdPartyHints;
            GameObject[] staleHints;
            GameObject template;
            if (shape == BuildHintShape.KeyboardArray)
            {
                var current = BuildMenuHintsKBField == null
                    ? Array.Empty<GameObject>()
                    : (GameObject[])BuildMenuHintsKBField.GetValue(owner) ?? Array.Empty<GameObject>();
                staleHints = current
                    .Where(item => item != null && string.Equals(item.name, ObjectName, StringComparison.Ordinal))
                    .ToArray();
                vanillaAndThirdPartyHints = current
                    .Where(item => item == null || !string.Equals(item.name, ObjectName, StringComparison.Ordinal))
                    .ToArray();
                template = vanillaAndThirdPartyHints.FirstOrDefault(item => item != null);
            }
            else
            {
                var group = BuildUIHintsField == null ? null : (GameObject)BuildUIHintsField.GetValue(owner);
                if (group == null)
                {
                    RuntimeContext.Plugin?.Log.LogWarning(
                        "Quick Grab Materials hint was skipped because Valheim exposed no build-menu hint group.");
                    _failedOwner = owner;
                    return;
                }

                var children = new List<GameObject>();
                for (var index = 0; index < group.transform.childCount; index++)
                {
                    var child = group.transform.GetChild(index).gameObject;
                    if (child != null) children.Add(child);
                }
                staleHints = children
                    .Where(item => string.Equals(item.name, ObjectName, StringComparison.Ordinal))
                    .ToArray();
                vanillaAndThirdPartyHints = children
                    .Where(item => !string.Equals(item.name, ObjectName, StringComparison.Ordinal))
                    .ToArray();
                template = vanillaAndThirdPartyHints.FirstOrDefault(item => item != null);
            }

            if (template == null)
            {
                if (shape == BuildHintShape.KeyboardArray && BuildMenuHintsKBField != null)
                {
                    BuildMenuHintsKBField.SetValue(owner, vanillaAndThirdPartyHints);
                }
                foreach (var staleHint in staleHints)
                {
                    Object.Destroy(staleHint);
                }
                RuntimeContext.Plugin?.Log.LogWarning(
                    "Quick Grab Materials hint was skipped because Valheim exposed no keyboard build-menu hint template.");
                _failedOwner = owner;
                return;
            }

            var hint = Object.Instantiate(template, template.transform.parent, false);
            _owner = owner;
            _hint = hint;
            hint.name = ObjectName;
            hint.transform.SetAsLastSibling();
            hint.SetActive(false);

            if (shape == BuildHintShape.KeyboardArray && BuildMenuHintsKBField != null)
            {
                BuildMenuHintsKBField.SetValue(owner, vanillaAndThirdPartyHints.Concat(new[] { hint }).ToArray());
            }
            foreach (var staleHint in staleHints)
            {
                Object.Destroy(staleHint);
            }
        }

        private static void ApplyText(GameObject hint, string shortcutText)
        {
            var labels = hint.GetComponentsInChildren<TMP_Text>(true);
            if (labels.Length == 0)
            {
                throw new InvalidOperationException("the cloned vanilla hint contains no TMP text");
            }

            foreach (var label in labels)
            {
                Localization.instance?.RemoveTextFromCache(label);
            }

            if (labels.Length == 1)
            {
                labels[0].text = ActionText + " <mspace=0.6em>" + shortcutText + "</mspace>";
                return;
            }

            var keyLabel = labels.FirstOrDefault(IsKeyLabel) ?? labels[labels.Length - 1];
            var actionLabel = labels.FirstOrDefault(label => !ReferenceEquals(label, keyLabel)) ?? labels[0];
            actionLabel.text = ActionText;
            keyLabel.text = shortcutText;
            foreach (var label in labels)
            {
                if (!ReferenceEquals(label, actionLabel) && !ReferenceEquals(label, keyLabel))
                {
                    label.text = string.Empty;
                }
            }
        }

        private static bool IsKeyLabel(TMP_Text label)
        {
            var objectName = label == null || label.gameObject == null ? string.Empty : label.gameObject.name;
            var parentName = label == null || label.transform.parent == null
                ? string.Empty
                : label.transform.parent.gameObject.name;
            var text = label == null ? string.Empty : label.text ?? string.Empty;
            return objectName.IndexOf("key", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   parentName.IndexOf("key", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   text.IndexOf("$KEY_", StringComparison.OrdinalIgnoreCase) >= 0 ||
                   text.IndexOf("<sprite", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FormatShortcut(IEnumerable<KeyCode> modifiers)
        {
            var keys = (modifiers ?? Array.Empty<KeyCode>())
                .Select(FormatKey)
                .Where(text => !string.IsNullOrEmpty(text))
                .ToList();
            keys.Add("Click");
            return string.Join(" + ", keys);
        }

        private static string FormatKey(KeyCode key)
        {
            switch (key)
            {
                case KeyCode.LeftAlt: return "Left Alt";
                case KeyCode.RightAlt: return "Right Alt";
                case KeyCode.LeftControl: return "Left Ctrl";
                case KeyCode.RightControl: return "Right Ctrl";
                case KeyCode.LeftShift: return "Left Shift";
                case KeyCode.RightShift: return "Right Shift";
                case KeyCode.LeftCommand: return "Left Command";
                case KeyCode.RightCommand: return "Right Command";
                case KeyCode.LeftWindows: return "Left Windows";
                case KeyCode.RightWindows: return "Right Windows";
            }

            var raw = key.ToString();
            if (raw.StartsWith("Alpha", StringComparison.Ordinal) && raw.Length == 6)
            {
                return raw.Substring(5);
            }

            var formatted = new StringBuilder(raw.Length + 4);
            for (var index = 0; index < raw.Length; index++)
            {
                var character = raw[index];
                if (index > 0 && char.IsUpper(character) && !char.IsUpper(raw[index - 1]))
                {
                    formatted.Append(' ');
                }
                formatted.Append(character);
            }
            return formatted.ToString();
        }
    }
}
