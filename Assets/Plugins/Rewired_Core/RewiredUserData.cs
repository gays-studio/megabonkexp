#pragma warning disable 0169, 0649
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Xml;
using Rewired.Config;
using Rewired.Data.Mapping;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired.Utils.Classes
{
    [Serializable]
    public abstract class SerializedMethod : ScriptableObject
    {
    }
}

namespace Rewired.Data.Mapping
{
    [Serializable]
    public abstract class CustomCalculation : Rewired.Utils.Classes.SerializedMethod
    {
    }

    public abstract class HardwareControllerTemplateMap : ScriptableObject
    {
        public abstract Guid Guid { get; }
        public abstract string Key { get; }
        public abstract ControllerTemplateElementIdentifier GetElementIdentifier(int id);
        public abstract bool ContainsElementIdentifier(int id);
    }

    [Serializable]
    public sealed class ControllerTemplateElementIdentifier_Editor : ControllerTemplateElementIdentifier
    {
        [SerializeField] private string _scriptingName;
        [SerializeField] private string _alternateScriptingName;
        [SerializeField] private bool _excludeFromExport;
        [SerializeField] private bool _useEditorElementTypeOverride;
        [SerializeField] private ControllerElementType _editorElementTypeOverride;

        public string scriptingName => _scriptingName;
        public string alternateScriptingName => _alternateScriptingName;
        public bool excludeFromExport => _excludeFromExport;
        internal override bool useEditorElementTypeOverride => _useEditorElementTypeOverride;
        internal override ControllerElementType editorElementTypeOverride => _editorElementTypeOverride;
    }

    [Serializable]
    public sealed class ActionCategoryMap
    {
        [Serializable]
        public class Entry
        {
            public int categoryId;
            public List<int> actionIds = new List<int>();

            public IEnumerable<int> ActionIds => actionIds;

            public Entry() { }

            public Entry(int categoryId)
            {
                this.categoryId = categoryId;
            }

            public Entry(Entry source)
            {
                if (source == null) return;
                categoryId = source.categoryId;
                if (source.actionIds != null)
                    actionIds = new List<int>(source.actionIds);
            }

            public void AddAction(int actionId)
            {
                if (actionIds == null) actionIds = new List<int>();
                if (!actionIds.Contains(actionId)) actionIds.Add(actionId);
            }

            public void RemoveAction(int actionId) => actionIds?.Remove(actionId);
            public int IndexOfAction(int id) => actionIds != null ? actionIds.IndexOf(id) : -1;
            public bool ContainsAction(int id) => actionIds != null && actionIds.Contains(id);
            public Entry Clone() => new Entry(this);
        }

        [SerializeField] private List<Entry> list = new List<Entry>();

        public ActionCategoryMap() { }

        public ActionCategoryMap(ActionCategoryMap source)
        {
            if (source?.list != null)
            {
                for (int i = 0; i < source.list.Count; i++)
                    list.Add(source.list[i]?.Clone());
            }
        }

        public IEnumerable<int> ActionIdsInCategory(int categoryId)
        {
            if (list == null) yield break;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].categoryId == categoryId && list[i].actionIds != null)
                {
                    for (int j = 0; j < list[i].actionIds.Count; j++)
                        yield return list[i].actionIds[j];
                    yield break;
                }
            }
        }

        public ActionCategoryMap Clone() => new ActionCategoryMap(this);
    }

    [Serializable]
    public sealed class ControllerMap_Editor
    {
        public int id;
        public int categoryId;
        public int layoutId;
        public string name;
        public string hardwareGuidString;
        public int customControllerUid;
        public List<ActionElementMap> actionElementMaps = new List<ActionElementMap>();

        public IEnumerable<ActionElementMap> ActionElementMaps
        {
            get
            {
                if (actionElementMaps == null) yield break;
                for (int i = 0; i < actionElementMaps.Count; i++)
                    yield return actionElementMaps[i];
            }
        }

        public Guid hardwareGuid
        {
            get
            {
                if (!string.IsNullOrEmpty(hardwareGuidString) && Guid.TryParse(hardwareGuidString, out Guid g))
                    return g;
                return Guid.Empty;
            }
        }

        public ControllerMap_Editor() { }

        public ControllerMap_Editor Clone()
        {
            var copy = new ControllerMap_Editor
            {
                id = id,
                categoryId = categoryId,
                layoutId = layoutId,
                name = name,
                hardwareGuidString = hardwareGuidString,
                customControllerUid = customControllerUid,
                actionElementMaps = new List<ActionElementMap>()
            };
            if (actionElementMaps != null)
            {
                for (int i = 0; i < actionElementMaps.Count; i++)
                {
                    if (actionElementMaps[i] != null)
                        copy.actionElementMaps.Add(new ActionElementMap(actionElementMaps[i]));
                }
            }
            return copy;
        }

        public ActionElementMap GetActionElementMap(int index)
        {
            if (actionElementMaps == null || index < 0 || index >= actionElementMaps.Count) return null;
            return actionElementMaps[index];
        }
    }

    [Serializable]
    public sealed class CustomController_Editor
    {
        public int id;
        public string name;
        public string descriptiveName;
    }

    [Serializable]
    public sealed class ControllerMapLayoutManager_RuleSet_Editor
    {
        public int id;
        public string name;
        public string tag;
    }

    [Serializable]
    public sealed class ControllerMapEnabler_RuleSet_Editor
    {
        public int id;
        public string name;
        public string tag;
    }
}

namespace Rewired
{
    [Serializable]
    public sealed class ControllerElementIdentifier
    {
        [SerializeField] private int _id;
        [SerializeField] private string _name;
        [SerializeField] private string _positiveName;
        [SerializeField] private string _negativeName;
        [SerializeField] private string _key;
        [SerializeField] private string _positiveKey;
        [SerializeField] private string _negativeKey;
        [SerializeField] private ControllerElementType _elementType;
        [SerializeField] private CompoundControllerElementType _compoundElementType;
        [SerializeField] private string _role;

        [NonSerialized] internal string _glyphBaseKey;

        public int id => _id;

        public string name
        {
            get => ResolveLocalized(_name, _key);
            internal set => _name = value;
        }

        public string positiveName
        {
            get => ResolveLocalized(string.IsNullOrEmpty(_positiveName) ? _name : _positiveName, _positiveKey);
            internal set => _positiveName = value;
        }

        public string negativeName
        {
            get => ResolveLocalized(string.IsNullOrEmpty(_negativeName) ? _name : _negativeName, _negativeKey);
            internal set => _negativeName = value;
        }

        public ControllerElementType elementType => _elementType;
        public CompoundControllerElementType compoundElementType => _compoundElementType;
        public string key => _key;
        public string positiveKey => _positiveKey;
        public string negativeKey => _negativeKey;
        public string role => _role;

        public object glyph => TryGetGlyphForKey(GetFinalGlyphKey(AxisRange.Full));
        public object positiveGlyph => TryGetGlyphForKey(GetFinalGlyphKey(AxisRange.Positive));
        public object negativeGlyph => TryGetGlyphForKey(GetFinalGlyphKey(AxisRange.Negative));

        public ControllerElementIdentifier() { }

        public ControllerElementIdentifier(ControllerElementIdentifier source)
        {
            if (source == null) return;
            _id = source._id;
            _name = source._name;
            _positiveName = source._positiveName;
            _negativeName = source._negativeName;
            _key = source._key;
            _positiveKey = source._positiveKey;
            _negativeKey = source._negativeKey;
            _elementType = source._elementType;
            _compoundElementType = source._compoundElementType;
            _role = source._role;
            _glyphBaseKey = source._glyphBaseKey;
        }

        internal ControllerElementIdentifier(
            int id,
            string name,
            string positiveName,
            string negativeName,
            ControllerElementType elementType,
            string key = null,
            string positiveKey = null,
            string negativeKey = null,
            string role = null,
            string glyphBaseKey = null,
            CompoundControllerElementType compoundElementType = CompoundControllerElementType.Axis2D)
        {
            _id = id;
            _name = name ?? string.Empty;
            _positiveName = positiveName ?? string.Empty;
            _negativeName = negativeName ?? string.Empty;
            _elementType = elementType;
            _key = key ?? string.Empty;
            _positiveKey = positiveKey ?? string.Empty;
            _negativeKey = negativeKey ?? string.Empty;
            _role = role ?? string.Empty;
            _glyphBaseKey = glyphBaseKey;
            _compoundElementType = compoundElementType;
        }

        public ControllerElementIdentifier Clone() => new ControllerElementIdentifier(this);

        public string GetDisplayName(ControllerElementType actualElementType, AxisRange axisRange)
        {
            if (actualElementType == ControllerElementType.Axis)
            {
                if (axisRange == AxisRange.Positive)
                    return !string.IsNullOrEmpty(positiveName) ? positiveName : name + " +";
                if (axisRange == AxisRange.Negative)
                    return !string.IsNullOrEmpty(negativeName) ? negativeName : name + " -";
            }
            return name;
        }

        public string GetDisplayName(AxisRange axisRange)
        {
            return GetDisplayName(_elementType, axisRange);
        }

        public object GetGlyph(ControllerElementType actualElementType, AxisRange axisRange)
        {
            string finalKey = GetFinalGlyphKey(actualElementType, axisRange);
            object g = TryGetGlyphForKey(finalKey);
            if (g != null) return g;
            if (axisRange != AxisRange.Full)
                return TryGetGlyphForKey(GetFinalGlyphKey(actualElementType, AxisRange.Full));
            return null;
        }

        public object GetGlyph(AxisRange axisRange)
        {
            return GetGlyph(_elementType, axisRange);
        }

        public string GetFinalGlyphKey(ControllerElementType actualElementType, AxisRange axisRange)
        {
            string subKey = _key;
            if (actualElementType == ControllerElementType.Axis)
            {
                if (axisRange == AxisRange.Positive && !string.IsNullOrEmpty(_positiveKey))
                    subKey = _positiveKey;
                else if (axisRange == AxisRange.Negative && !string.IsNullOrEmpty(_negativeKey))
                    subKey = _negativeKey;
            }
            if (string.IsNullOrEmpty(subKey)) return string.Empty;
            if (string.IsNullOrEmpty(_glyphBaseKey)) return subKey;
            return _glyphBaseKey + "/" + subKey;
        }

        public string GetFinalGlyphKey(AxisRange axisRange)
        {
            return GetFinalGlyphKey(_elementType, axisRange);
        }

        internal static object TryGetGlyphForKey(string finalKey)
        {
            if (string.IsNullOrEmpty(finalKey)) return null;
            var provider = ReInput.glyphs?.glyphProvider;
            if (provider != null && provider.TryGetGlyph(finalKey, out object result))
                return result;
            return null;
        }

        private string ResolveLocalized(string fallback, string subKey)
        {
            var loc = ReInput.localization?.localizedStringProvider;
            if (loc != null && !string.IsNullOrEmpty(_glyphBaseKey) && !string.IsNullOrEmpty(subKey))
            {
                if (loc.TryGetLocalizedString(_glyphBaseKey + "/" + subKey, out string localized) && !string.IsNullOrEmpty(localized))
                    return localized;
            }
            return fallback ?? string.Empty;
        }
    }

    [Serializable]
    public class ControllerTemplateElementIdentifier
    {
        [SerializeField] private int _id;
        [SerializeField] private string _name;
        [SerializeField] private string _positiveName;
        [SerializeField] private string _negativeName;
        public string _key;
        public string _positiveKey;
        public string _negativeKey;
        [SerializeField] private ControllerTemplateElementType _elementType;

        public int id => _id;
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public string positiveName { get => string.IsNullOrEmpty(_positiveName) ? name : _positiveName; internal set => _positiveName = value; }
        public string negativeName { get => string.IsNullOrEmpty(_negativeName) ? name : _negativeName; internal set => _negativeName = value; }
        public ControllerTemplateElementType elementType => _elementType;
        internal virtual bool useEditorElementTypeOverride => false;
        internal virtual ControllerElementType editorElementTypeOverride => ControllerElementType.Axis;
        public string key => _key;
        public string positiveKey => _positiveKey;
        public string negativeKey => _negativeKey;
    }

    [Serializable]
    public sealed class InputAction
    {
        [SerializeField] private int _id;
        [SerializeField] private string _name;
        [SerializeField] private InputActionType _type;
        [SerializeField] private string _descriptiveName;
        [SerializeField] private string _positiveDescriptiveName;
        [SerializeField] private string _negativeDescriptiveName;
        [SerializeField] private string _key;
        [SerializeField] private string _positiveKey;
        [SerializeField] private string _negativeKey;
        [SerializeField] private int _behaviorId;
        [SerializeField] private bool _userAssignable = true;
        [SerializeField] private int _categoryId;

        public int id { get => _id; internal set => _id = value; }
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public InputActionType type { get => _type; internal set => _type = value; }
        public string descriptiveName { get => !string.IsNullOrEmpty(_descriptiveName) ? _descriptiveName : name; internal set => _descriptiveName = value; }
        public string positiveDescriptiveName { get => !string.IsNullOrEmpty(_positiveDescriptiveName) ? _positiveDescriptiveName : descriptiveName + " +"; internal set => _positiveDescriptiveName = value; }
        public string negativeDescriptiveName { get => !string.IsNullOrEmpty(_negativeDescriptiveName) ? _negativeDescriptiveName : descriptiveName + " -"; internal set => _negativeDescriptiveName = value; }
        public int behaviorId { get => _behaviorId; internal set => _behaviorId = value; }
        public int categoryId { get => _categoryId; internal set => _categoryId = value; }
        public bool userAssignable { get => _userAssignable; internal set => _userAssignable = value; }
        internal string key { get => _key; set => _key = value; }
        internal string positiveKey { get => _positiveKey; set => _positiveKey = value; }
        internal string negativeKey { get => _negativeKey; set => _negativeKey = value; }

        public InputAction() { }

        public InputAction(InputAction source)
        {
            if (source == null) return;
            _id = source._id;
            _name = source._name;
            _type = source._type;
            _descriptiveName = source._descriptiveName;
            _positiveDescriptiveName = source._positiveDescriptiveName;
            _negativeDescriptiveName = source._negativeDescriptiveName;
            _key = source._key;
            _positiveKey = source._positiveKey;
            _negativeKey = source._negativeKey;
            _behaviorId = source._behaviorId;
            _userAssignable = source._userAssignable;
            _categoryId = source._categoryId;
        }

        public InputAction Clone() => new InputAction(this);

        public string GetDisplayName(AxisRange axisRange)
        {
            if (_type == InputActionType.Axis)
            {
                if (axisRange == AxisRange.Positive) return positiveDescriptiveName;
                if (axisRange == AxisRange.Negative) return negativeDescriptiveName;
            }
            return descriptiveName;
        }
    }

    [Serializable]
    public abstract class InputCategory
    {
        [SerializeField] protected string _name;
        [SerializeField] protected string _descriptiveName;
        [SerializeField] protected string _key;
        [SerializeField] protected string _tag;
        [SerializeField] protected int _id;
        [SerializeField] protected bool _userAssignable = true;

        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public string descriptiveName { get => !string.IsNullOrEmpty(_descriptiveName) ? _descriptiveName : name; internal set => _descriptiveName = value; }
        public string tag { get => _tag ?? string.Empty; internal set => _tag = value; }
        public int id { get => _id; internal set => _id = value; }
        public bool userAssignable { get => _userAssignable; internal set => _userAssignable = value; }

        protected InputCategory() { }

        protected InputCategory(InputCategory source)
        {
            if (source == null) return;
            _name = source._name;
            _descriptiveName = source._descriptiveName;
            _key = source._key;
            _tag = source._tag;
            _id = source._id;
            _userAssignable = source._userAssignable;
        }
    }

    [Serializable]
    public sealed class InputActionCategory : InputCategory
    {
        public InputActionCategory() { }
        public InputActionCategory(InputActionCategory source) : base(source) { }
    }

    [Serializable]
    public sealed class InputMapCategory : InputCategory
    {
        [SerializeField] private bool _checkConflictsWithAllCategories;
        [SerializeField] private List<int> _checkConflictsCategoryIds = new List<int>();
        [NonSerialized] private ReadOnlyCollection<int> _checkConflictsCategoryIds_readOnly;

        public bool checkConflictsWithAllCategories
        {
            get => _checkConflictsWithAllCategories;
            internal set => _checkConflictsWithAllCategories = value;
        }

        public IList<int> checkConflictsCategoryIds
        {
            get
            {
                if (_checkConflictsCategoryIds == null) _checkConflictsCategoryIds = new List<int>();
                if (_checkConflictsCategoryIds_readOnly == null)
                    _checkConflictsCategoryIds_readOnly = new ReadOnlyCollection<int>(_checkConflictsCategoryIds);
                return _checkConflictsCategoryIds_readOnly;
            }
        }

        public InputMapCategory() { }

        public InputMapCategory(InputMapCategory source) : base(source)
        {
            if (source == null) return;
            _checkConflictsWithAllCategories = source._checkConflictsWithAllCategories;
            _checkConflictsCategoryIds = source._checkConflictsCategoryIds != null
                ? new List<int>(source._checkConflictsCategoryIds)
                : new List<int>();
        }
    }

    [Serializable]
    public sealed class InputLayout
    {
        [SerializeField] private string _name;
        [SerializeField] private string _descriptiveName;
        [SerializeField] private string _key;
        [SerializeField] private int _id;

        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public string descriptiveName { get => !string.IsNullOrEmpty(_descriptiveName) ? _descriptiveName : name; internal set => _descriptiveName = value; }
        public int id { get => _id; internal set => _id = value; }

        public InputLayout() { }

        public InputLayout(InputLayout source)
        {
            if (source == null) return;
            _name = source._name;
            _descriptiveName = source._descriptiveName;
            _key = source._key;
            _id = source._id;
        }

        public InputLayout Clone() => new InputLayout(this);
    }

    [Serializable]
    public sealed class InputBehavior
    {
        [SerializeField] private int _id;
        [SerializeField] private string _name = "Default";
        [SerializeField] private float _joystickAxisSensitivity = 1f;
        [SerializeField] private bool _digitalAxisSimulation;
        [SerializeField] private bool _digitalAxisSnap = true;
        [SerializeField] private bool _digitalAxisInstantReverse;
        [SerializeField] private float _digitalAxisGravity = 3f;
        [SerializeField] private float _digitalAxisSensitivity = 3f;
        [SerializeField] private MouseXYAxisMode _mouseXYAxisMode = MouseXYAxisMode.MouseAxis;
        [SerializeField] private MouseOtherAxisMode _mouseOtherAxisMode = MouseOtherAxisMode.MouseAxis;
        [SerializeField] private float _mouseXYAxisSensitivity = 1f;
        [SerializeField] private MouseXYAxisDeltaCalc _mouseXYAxisDeltaCalc = MouseXYAxisDeltaCalc.Normal;
        [SerializeField] private float _mouseOtherAxisSensitivity = 1f;
        [SerializeField] private float _customControllerAxisSensitivity = 1f;
        [SerializeField] private float _buttonDoublePressSpeed = 0.3f;
        [SerializeField] private float _buttonShortPressTime = 0.25f;
        [SerializeField] private float _buttonShortPressExpiresIn = 0f;
        [SerializeField] private float _buttonLongPressTime = 1f;
        [SerializeField] private float _buttonLongPressExpiresIn = 0f;
        [SerializeField] private float _buttonDeadZone = 0.5f;
        [SerializeField] private float _buttonDownBuffer = 0f;
        [SerializeField] private float _buttonRepeatRate = 30f;
        [SerializeField] private float _buttonRepeatDelay = 0f;

        public int id { get => _id; internal set => _id = value; }
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public float joystickAxisSensitivity { get => _joystickAxisSensitivity; set => _joystickAxisSensitivity = value; }
        public bool digitalAxisSimulation { get => _digitalAxisSimulation; set => _digitalAxisSimulation = value; }
        public bool digitalAxisSnap { get => _digitalAxisSnap; set => _digitalAxisSnap = value; }
        public bool digitalAxisInstantReverse { get => _digitalAxisInstantReverse; set => _digitalAxisInstantReverse = value; }
        public float digitalAxisGravity { get => _digitalAxisGravity; set => _digitalAxisGravity = value; }
        public float digitalAxisSensitivity { get => _digitalAxisSensitivity; set => _digitalAxisSensitivity = value; }
        public MouseXYAxisMode mouseXYAxisMode { get => _mouseXYAxisMode; set => _mouseXYAxisMode = value; }
        public MouseOtherAxisMode mouseOtherAxisMode { get => _mouseOtherAxisMode; set => _mouseOtherAxisMode = value; }
        public float mouseXYAxisSensitivity { get => _mouseXYAxisSensitivity; set => _mouseXYAxisSensitivity = value; }
        public MouseXYAxisDeltaCalc mouseXYAxisDeltaCalc { get => _mouseXYAxisDeltaCalc; set => _mouseXYAxisDeltaCalc = value; }
        public float mouseOtherAxisSensitivity { get => _mouseOtherAxisSensitivity; set => _mouseOtherAxisSensitivity = value; }
        public float customControllerAxisSensitivity { get => _customControllerAxisSensitivity; set => _customControllerAxisSensitivity = value; }
        public float buttonDoublePressSpeed { get => _buttonDoublePressSpeed; set => _buttonDoublePressSpeed = value; }
        public float buttonShortPressTime { get => _buttonShortPressTime; set => _buttonShortPressTime = value; }
        public float buttonShortPressExpiresIn { get => _buttonShortPressExpiresIn; set => _buttonShortPressExpiresIn = value; }
        public float buttonLongPressTime { get => _buttonLongPressTime; set => _buttonLongPressTime = value; }
        public float buttonLongPressExpiresIn { get => _buttonLongPressExpiresIn; set => _buttonLongPressExpiresIn = value; }
        public float buttonDeadZone { get => _buttonDeadZone; set => _buttonDeadZone = Mathf.Clamp01(value); }
        public float buttonDownBuffer { get => _buttonDownBuffer; set => _buttonDownBuffer = value; }
        public float buttonRepeatRate { get => _buttonRepeatRate; set => _buttonRepeatRate = value; }
        public float buttonRepeatDelay { get => _buttonRepeatDelay; set => _buttonRepeatDelay = value; }

        public InputBehavior() { }

        public InputBehavior(InputBehavior source)
        {
            if (source == null) return;
            _id = source._id;
            _name = source._name;
            _joystickAxisSensitivity = source._joystickAxisSensitivity;
            _digitalAxisSimulation = source._digitalAxisSimulation;
            _digitalAxisSnap = source._digitalAxisSnap;
            _digitalAxisInstantReverse = source._digitalAxisInstantReverse;
            _digitalAxisGravity = source._digitalAxisGravity;
            _digitalAxisSensitivity = source._digitalAxisSensitivity;
            _mouseXYAxisMode = source._mouseXYAxisMode;
            _mouseOtherAxisMode = source._mouseOtherAxisMode;
            _mouseXYAxisSensitivity = source._mouseXYAxisSensitivity;
            _mouseXYAxisDeltaCalc = source._mouseXYAxisDeltaCalc;
            _mouseOtherAxisSensitivity = source._mouseOtherAxisSensitivity;
            _customControllerAxisSensitivity = source._customControllerAxisSensitivity;
            _buttonDoublePressSpeed = source._buttonDoublePressSpeed;
            _buttonShortPressTime = source._buttonShortPressTime;
            _buttonShortPressExpiresIn = source._buttonShortPressExpiresIn;
            _buttonLongPressTime = source._buttonLongPressTime;
            _buttonLongPressExpiresIn = source._buttonLongPressExpiresIn;
            _buttonDeadZone = source._buttonDeadZone;
            _buttonDownBuffer = source._buttonDownBuffer;
            _buttonRepeatRate = source._buttonRepeatRate;
            _buttonRepeatDelay = source._buttonRepeatDelay;
        }

        public InputBehavior Clone() => new InputBehavior(this);

        public string ToJsonString()
        {
            var dict = new Dictionary<string, object>
            {
                ["id"] = _id,
                ["name"] = _name ?? string.Empty,
                ["joystickAxisSensitivity"] = _joystickAxisSensitivity,
                ["digitalAxisSimulation"] = _digitalAxisSimulation,
                ["digitalAxisSnap"] = _digitalAxisSnap,
                ["digitalAxisInstantReverse"] = _digitalAxisInstantReverse,
                ["digitalAxisGravity"] = _digitalAxisGravity,
                ["digitalAxisSensitivity"] = _digitalAxisSensitivity,
                ["mouseXYAxisMode"] = (int)_mouseXYAxisMode,
                ["mouseOtherAxisMode"] = (int)_mouseOtherAxisMode,
                ["mouseXYAxisSensitivity"] = _mouseXYAxisSensitivity,
                ["mouseXYAxisDeltaCalc"] = (int)_mouseXYAxisDeltaCalc,
                ["mouseOtherAxisSensitivity"] = _mouseOtherAxisSensitivity,
                ["customControllerAxisSensitivity"] = _customControllerAxisSensitivity,
                ["buttonDoublePressSpeed"] = _buttonDoublePressSpeed,
                ["buttonShortPressTime"] = _buttonShortPressTime,
                ["buttonShortPressExpiresIn"] = _buttonShortPressExpiresIn,
                ["buttonLongPressTime"] = _buttonLongPressTime,
                ["buttonLongPressExpiresIn"] = _buttonLongPressExpiresIn,
                ["buttonDeadZone"] = _buttonDeadZone,
                ["buttonDownBuffer"] = _buttonDownBuffer,
                ["buttonRepeatRate"] = _buttonRepeatRate,
                ["buttonRepeatDelay"] = _buttonRepeatDelay
            };
            return JsonWriter.ToJson(dict);
        }

        public bool ImportJsonString(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString)) return false;
            try
            {
                var dict = JsonParser.FromJson<Dictionary<string, object>>(jsonString);
                if (dict == null) return false;
                if (dict.TryGetValue("joystickAxisSensitivity", out var v)) _joystickAxisSensitivity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("digitalAxisSimulation", out v)) _digitalAxisSimulation = Convert.ToBoolean(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("digitalAxisSnap", out v)) _digitalAxisSnap = Convert.ToBoolean(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("digitalAxisInstantReverse", out v)) _digitalAxisInstantReverse = Convert.ToBoolean(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("digitalAxisGravity", out v)) _digitalAxisGravity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("digitalAxisSensitivity", out v)) _digitalAxisSensitivity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("mouseXYAxisMode", out v)) _mouseXYAxisMode = (MouseXYAxisMode)Convert.ToInt32(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("mouseOtherAxisMode", out v)) _mouseOtherAxisMode = (MouseOtherAxisMode)Convert.ToInt32(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("mouseXYAxisSensitivity", out v)) _mouseXYAxisSensitivity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("mouseXYAxisDeltaCalc", out v)) _mouseXYAxisDeltaCalc = (MouseXYAxisDeltaCalc)Convert.ToInt32(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("mouseOtherAxisSensitivity", out v)) _mouseOtherAxisSensitivity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("customControllerAxisSensitivity", out v)) _customControllerAxisSensitivity = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonDoublePressSpeed", out v)) _buttonDoublePressSpeed = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonShortPressTime", out v)) _buttonShortPressTime = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonShortPressExpiresIn", out v)) _buttonShortPressExpiresIn = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonLongPressTime", out v)) _buttonLongPressTime = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonLongPressExpiresIn", out v)) _buttonLongPressExpiresIn = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonDeadZone", out v)) _buttonDeadZone = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonDownBuffer", out v)) _buttonDownBuffer = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonRepeatRate", out v)) _buttonRepeatRate = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                if (dict.TryGetValue("buttonRepeatDelay", out v)) _buttonRepeatDelay = Convert.ToSingle(v, CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public string ToXmlString()
        {
            var sb = new StringBuilder();
            var inv = CultureInfo.InvariantCulture;
            sb.Append("<InputBehavior>");
            sb.Append("<id>").Append(_id.ToString(inv)).Append("</id>");
            sb.Append("<name>").Append(XmlEscape(_name)).Append("</name>");
            sb.Append("<joystickAxisSensitivity>").Append(_joystickAxisSensitivity.ToString(inv)).Append("</joystickAxisSensitivity>");
            sb.Append("<digitalAxisSimulation>").Append(_digitalAxisSimulation ? "true" : "false").Append("</digitalAxisSimulation>");
            sb.Append("<digitalAxisSnap>").Append(_digitalAxisSnap ? "true" : "false").Append("</digitalAxisSnap>");
            sb.Append("<digitalAxisInstantReverse>").Append(_digitalAxisInstantReverse ? "true" : "false").Append("</digitalAxisInstantReverse>");
            sb.Append("<digitalAxisGravity>").Append(_digitalAxisGravity.ToString(inv)).Append("</digitalAxisGravity>");
            sb.Append("<digitalAxisSensitivity>").Append(_digitalAxisSensitivity.ToString(inv)).Append("</digitalAxisSensitivity>");
            sb.Append("<mouseXYAxisMode>").Append(((int)_mouseXYAxisMode).ToString(inv)).Append("</mouseXYAxisMode>");
            sb.Append("<mouseOtherAxisMode>").Append(((int)_mouseOtherAxisMode).ToString(inv)).Append("</mouseOtherAxisMode>");
            sb.Append("<mouseXYAxisSensitivity>").Append(_mouseXYAxisSensitivity.ToString(inv)).Append("</mouseXYAxisSensitivity>");
            sb.Append("<mouseXYAxisDeltaCalc>").Append(((int)_mouseXYAxisDeltaCalc).ToString(inv)).Append("</mouseXYAxisDeltaCalc>");
            sb.Append("<mouseOtherAxisSensitivity>").Append(_mouseOtherAxisSensitivity.ToString(inv)).Append("</mouseOtherAxisSensitivity>");
            sb.Append("<customControllerAxisSensitivity>").Append(_customControllerAxisSensitivity.ToString(inv)).Append("</customControllerAxisSensitivity>");
            sb.Append("<buttonDoublePressSpeed>").Append(_buttonDoublePressSpeed.ToString(inv)).Append("</buttonDoublePressSpeed>");
            sb.Append("<buttonShortPressTime>").Append(_buttonShortPressTime.ToString(inv)).Append("</buttonShortPressTime>");
            sb.Append("<buttonShortPressExpiresIn>").Append(_buttonShortPressExpiresIn.ToString(inv)).Append("</buttonShortPressExpiresIn>");
            sb.Append("<buttonLongPressTime>").Append(_buttonLongPressTime.ToString(inv)).Append("</buttonLongPressTime>");
            sb.Append("<buttonLongPressExpiresIn>").Append(_buttonLongPressExpiresIn.ToString(inv)).Append("</buttonLongPressExpiresIn>");
            sb.Append("<buttonDeadZone>").Append(_buttonDeadZone.ToString(inv)).Append("</buttonDeadZone>");
            sb.Append("<buttonDownBuffer>").Append(_buttonDownBuffer.ToString(inv)).Append("</buttonDownBuffer>");
            sb.Append("<buttonRepeatRate>").Append(_buttonRepeatRate.ToString(inv)).Append("</buttonRepeatRate>");
            sb.Append("<buttonRepeatDelay>").Append(_buttonRepeatDelay.ToString(inv)).Append("</buttonRepeatDelay>");
            sb.Append("</InputBehavior>");
            return sb.ToString();
        }

        public bool ImportXmlString(string xmlString)
        {
            if (string.IsNullOrEmpty(xmlString)) return false;
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xmlString);
                var root = doc.DocumentElement;
                if (root == null) return false;
                var inv = CultureInfo.InvariantCulture;
                foreach (XmlNode node in root.ChildNodes)
                {
                    if (node.NodeType != XmlNodeType.Element) continue;
                    string txt = node.InnerText;
                    switch (node.Name)
                    {
                        case "joystickAxisSensitivity": float.TryParse(txt, NumberStyles.Float, inv, out _joystickAxisSensitivity); break;
                        case "digitalAxisSimulation": bool.TryParse(txt, out _digitalAxisSimulation); break;
                        case "digitalAxisSnap": bool.TryParse(txt, out _digitalAxisSnap); break;
                        case "digitalAxisInstantReverse": bool.TryParse(txt, out _digitalAxisInstantReverse); break;
                        case "digitalAxisGravity": float.TryParse(txt, NumberStyles.Float, inv, out _digitalAxisGravity); break;
                        case "digitalAxisSensitivity": float.TryParse(txt, NumberStyles.Float, inv, out _digitalAxisSensitivity); break;
                        case "mouseXYAxisMode": if (int.TryParse(txt, NumberStyles.Integer, inv, out int mxm)) _mouseXYAxisMode = (MouseXYAxisMode)mxm; break;
                        case "mouseOtherAxisMode": if (int.TryParse(txt, NumberStyles.Integer, inv, out int mom)) _mouseOtherAxisMode = (MouseOtherAxisMode)mom; break;
                        case "mouseXYAxisSensitivity": float.TryParse(txt, NumberStyles.Float, inv, out _mouseXYAxisSensitivity); break;
                        case "mouseXYAxisDeltaCalc": if (int.TryParse(txt, NumberStyles.Integer, inv, out int mdc)) _mouseXYAxisDeltaCalc = (MouseXYAxisDeltaCalc)mdc; break;
                        case "mouseOtherAxisSensitivity": float.TryParse(txt, NumberStyles.Float, inv, out _mouseOtherAxisSensitivity); break;
                        case "customControllerAxisSensitivity": float.TryParse(txt, NumberStyles.Float, inv, out _customControllerAxisSensitivity); break;
                        case "buttonDoublePressSpeed": float.TryParse(txt, NumberStyles.Float, inv, out _buttonDoublePressSpeed); break;
                        case "buttonShortPressTime": float.TryParse(txt, NumberStyles.Float, inv, out _buttonShortPressTime); break;
                        case "buttonShortPressExpiresIn": float.TryParse(txt, NumberStyles.Float, inv, out _buttonShortPressExpiresIn); break;
                        case "buttonLongPressTime": float.TryParse(txt, NumberStyles.Float, inv, out _buttonLongPressTime); break;
                        case "buttonLongPressExpiresIn": float.TryParse(txt, NumberStyles.Float, inv, out _buttonLongPressExpiresIn); break;
                        case "buttonDeadZone": float.TryParse(txt, NumberStyles.Float, inv, out _buttonDeadZone); break;
                        case "buttonDownBuffer": float.TryParse(txt, NumberStyles.Float, inv, out _buttonDownBuffer); break;
                        case "buttonRepeatRate": float.TryParse(txt, NumberStyles.Float, inv, out _buttonRepeatRate); break;
                        case "buttonRepeatDelay": float.TryParse(txt, NumberStyles.Float, inv, out _buttonRepeatDelay); break;
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        internal static string XmlEscape(string s)
        {
            if (string.IsNullOrEmpty(s)) return string.Empty;
            return s.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;").Replace("'", "&apos;");
        }
    }

    public struct ElementAssignment
    {
        public ElementAssignmentType type;
        public int elementMapId;
        public int elementIdentifierId;
        public AxisRange axisRange;
        public KeyCode keyboardKey;
        public ModifierKeyFlags modifierKeyFlags;
        public int actionId;
        public Pole axisContribution;
        public bool invert;

        public ElementAssignment(
            ElementAssignmentType type,
            int elementIdentifierId,
            AxisRange axisRange,
            KeyCode keyboardKey,
            ModifierKeyFlags modifierKeyFlags,
            int actionId,
            Pole axisContribution,
            bool invert,
            int elementMapId)
        {
            this.type = type;
            this.elementIdentifierId = elementIdentifierId;
            this.axisRange = axisRange;
            this.keyboardKey = keyboardKey;
            this.modifierKeyFlags = modifierKeyFlags;
            this.actionId = actionId;
            this.axisContribution = axisContribution;
            this.invert = invert;
            this.elementMapId = elementMapId;
        }

        public ElementAssignment(
            ControllerType controllerType,
            ControllerElementType elementType,
            int elementIdentifierId,
            AxisRange axisRange,
            KeyCode keyboardKey,
            ModifierKeyFlags modifierKeyFlags,
            int actionId,
            Pole axisContribution,
            bool invert,
            int elementMapId)
        {
            if (controllerType == ControllerType.Keyboard)
                type = ElementAssignmentType.KeyboardKey;
            else if (elementType == ControllerElementType.Axis)
                type = axisRange == AxisRange.Full ? ElementAssignmentType.FullAxis : ElementAssignmentType.SplitAxis;
            else
                type = ElementAssignmentType.Button;

            this.elementIdentifierId = elementIdentifierId;
            this.axisRange = axisRange;
            this.keyboardKey = keyboardKey;
            this.modifierKeyFlags = modifierKeyFlags;
            this.actionId = actionId;
            this.axisContribution = axisContribution;
            this.invert = invert;
            this.elementMapId = elementMapId;
        }

        public ElementAssignment(
            ElementAssignmentType type,
            int elementIdentifierId,
            AxisRange axisRange,
            KeyCode keyboardKey,
            ModifierKeyFlags modifierKeyFlags,
            int actionId,
            Pole axisContribution,
            bool invert)
            : this(type, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, -1)
        {
        }

        public ElementAssignment(
            ControllerType controllerType,
            ControllerElementType elementType,
            int elementIdentifierId,
            AxisRange axisRange,
            KeyCode keyboardKey,
            ModifierKeyFlags modifierKeyFlags,
            int actionId,
            Pole axisContribution,
            bool invert)
            : this(controllerType, elementType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, -1)
        {
        }

        public ElementAssignment(int elementIdentifierId, int actionId, bool invert)
            : this(ElementAssignmentType.FullAxis, elementIdentifierId, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, actionId, Pole.Positive, invert, -1)
        {
        }

        public ElementAssignment(int elementIdentifierId, int actionId, bool invert, int elementMapId)
            : this(ElementAssignmentType.FullAxis, elementIdentifierId, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, actionId, Pole.Positive, invert, elementMapId)
        {
        }

        public ElementAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution)
            : this(ElementAssignmentType.SplitAxis, elementIdentifierId, axisRange, KeyCode.None, ModifierKeyFlags.None, actionId, axisContribution, false, -1)
        {
        }

        public ElementAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution, int elementMapId)
            : this(ElementAssignmentType.SplitAxis, elementIdentifierId, axisRange, KeyCode.None, ModifierKeyFlags.None, actionId, axisContribution, false, elementMapId)
        {
        }

        public ElementAssignment(int elementIdentifierId, int actionId, Pole axisContribution)
            : this(ElementAssignmentType.Button, elementIdentifierId, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, actionId, axisContribution, false, -1)
        {
        }

        public ElementAssignment(int elementIdentifierId, int actionId, Pole axisContribution, int elementMapId)
            : this(ElementAssignmentType.Button, elementIdentifierId, AxisRange.Full, KeyCode.None, ModifierKeyFlags.None, actionId, axisContribution, false, elementMapId)
        {
        }

        public ElementAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution)
            : this(ElementAssignmentType.KeyboardKey, (int)keyboardKey, AxisRange.Full, keyboardKey, modifierKeyFlags, actionId, axisContribution, false, -1)
        {
        }

        public ElementAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, int elementMapId)
            : this(ElementAssignmentType.KeyboardKey, (int)keyboardKey, AxisRange.Full, keyboardKey, modifierKeyFlags, actionId, axisContribution, false, elementMapId)
        {
        }

        public static ElementAssignment CompleteAssignment(ElementAssignmentType elementAssignmentType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert, int elementMapId)
            => new ElementAssignment(elementAssignmentType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, elementMapId);

        public static ElementAssignment CompleteAssignment(ControllerType controllerType, ControllerElementType elementType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert, int elementMapId)
            => new ElementAssignment(controllerType, elementType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, elementMapId);

        public static ElementAssignment CompleteAssignment(ElementAssignmentType elementAssignmentType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert)
            => new ElementAssignment(elementAssignmentType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, -1);

        public static ElementAssignment CompleteAssignment(ControllerType controllerType, ControllerElementType elementType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert)
            => new ElementAssignment(controllerType, elementType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, -1);

        public static ElementAssignment FullAxisAssignment(int elementIdentifierId, int actionId, bool invert)
            => new ElementAssignment(elementIdentifierId, actionId, invert);

        public static ElementAssignment FullAxisAssignment(int elementIdentifierId, int actionId, bool invert, int elementMapId)
            => new ElementAssignment(elementIdentifierId, actionId, invert, elementMapId);

        public static ElementAssignment SplitAxisAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution)
            => new ElementAssignment(elementIdentifierId, axisRange, actionId, axisContribution);

        public static ElementAssignment SplitAxisAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution, int elementMapId)
            => new ElementAssignment(elementIdentifierId, axisRange, actionId, axisContribution, elementMapId);

        public static ElementAssignment ButtonAssignment(int elementIdentifierId, int actionId, Pole axisContribution)
            => new ElementAssignment(elementIdentifierId, actionId, axisContribution);

        public static ElementAssignment ButtonAssignment(int elementIdentifierId, int actionId, Pole axisContribution, int elementMapId)
            => new ElementAssignment(elementIdentifierId, actionId, axisContribution, elementMapId);

        public static ElementAssignment KeyboardKeyAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution)
            => new ElementAssignment(keyboardKey, modifierKeyFlags, actionId, axisContribution);

        public static ElementAssignment KeyboardKeyAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, int elementMapId)
            => new ElementAssignment(keyboardKey, modifierKeyFlags, actionId, axisContribution, elementMapId);

        public ElementAssignmentConflictCheck ToElementAssignmentConflictCheck()
        {
            return new ElementAssignmentConflictCheck
            {
                elementType = type == ElementAssignmentType.FullAxis || type == ElementAssignmentType.SplitAxis
                    ? ControllerElementType.Axis
                    : ControllerElementType.Button,
                elementIdentifierId = elementIdentifierId,
                axisRange = axisRange,
                keyCode = keyboardKey,
                modifierKeyFlags = modifierKeyFlags,
                elementMapId = elementMapId
            };
        }
    }

    public struct ElementAssignmentConflictCheck
    {
        public int playerId;
        public ControllerType controllerType;
        public int controllerId;
        public int controllerMapId;
        public int controllerMapCategoryId;
        public int elementMapId;
        public ControllerElementType elementType;
        public int elementIdentifierId;
        public AxisRange axisRange;
        public KeyCode keyCode;
        public ModifierKeyFlags modifierKeyFlags;
        public bool includeKeyboardModifierKeys;
    }

    public struct ElementAssignmentConflictInfo
    {
        public int playerId;
        public ControllerType controllerType;
        public int controllerId;
        public ControllerMap controllerMap;
        public ActionElementMap elementMap;
        public int elementMapId;
        public int actionId;
        public bool isProtected;

        public Player player => ReInput.players?.GetPlayer(playerId);
        public Controller controller => ReInput.controllers?.GetController(controllerType, controllerId);
    }

    public struct ElementAssignmentInfo
    {
        public int playerId;
        public ControllerType controllerType;
        public int controllerId;
        public ControllerMap controllerMap;
        public ElementAssignment elementAssignment;
        public int actionId;
    }

    [Serializable]
    public sealed class ActionElementMap
    {
        private static int s_uidCounter;

        [SerializeField] internal int _actionCategoryId;
        [SerializeField] internal int _actionId = -1;
        [SerializeField] internal ControllerElementType _elementType = ControllerElementType.Button;
        [SerializeField] internal int _elementIdentifierId = -1;
        [SerializeField] internal AxisRange _axisRange = AxisRange.Full;
        [SerializeField] internal bool _invert;
        [SerializeField] internal Pole _axisContribution = Pole.Positive;
        [SerializeField] internal KeyboardKeyCode _keyboardKeyCode;
        [SerializeField] internal ModifierKey _modifierKey1;
        [SerializeField] internal ModifierKey _modifierKey2;
        [SerializeField] internal ModifierKey _modifierKey3;

        [NonSerialized] internal ControllerMap _controllerMap;
        [NonSerialized] internal bool _enabled = true;
        [NonSerialized] internal int _id;
        [NonSerialized] internal bool _isModified;
        [NonSerialized] internal double _modifiedTime;

        public int actionId
        {
            get => _actionId;
            set { _actionId = value; MarkModified(); }
        }

        public ControllerElementType elementType
        {
            get => _elementType;
            internal set { _elementType = value; MarkModified(); }
        }

        public int elementIdentifierId
        {
            get => _elementIdentifierId;
            set { _elementIdentifierId = value; MarkModified(); }
        }

        public AxisRange axisRange
        {
            get => _axisRange;
            set { _axisRange = value; MarkModified(); }
        }

        public bool invert
        {
            get => _invert;
            set { _invert = value; MarkModified(); }
        }

        public Pole axisContribution
        {
            get => _axisContribution;
            set { _axisContribution = value; MarkModified(); }
        }

        public KeyboardKeyCode keyboardKeyCode
        {
            get => _keyboardKeyCode;
            set
            {
                _keyboardKeyCode = value;
                if (_controllerMap != null && _controllerMap.controllerType == ControllerType.Keyboard && value != KeyboardKeyCode.None)
                    _elementIdentifierId = (int)value;
                MarkModified();
            }
        }

        public ModifierKey modifierKey1
        {
            get => _modifierKey1;
            set { _modifierKey1 = value; MarkModified(); }
        }

        public ModifierKey modifierKey2
        {
            get => _modifierKey2;
            set { _modifierKey2 = value; MarkModified(); }
        }

        public ModifierKey modifierKey3
        {
            get => _modifierKey3;
            set { _modifierKey3 = value; MarkModified(); }
        }

        public AxisType axisType
        {
            get
            {
                if (_elementType != ControllerElementType.Axis) return AxisType.None;
                return _axisRange == AxisRange.Full ? AxisType.Normal : AxisType.Split;
            }
        }

        public ModifierKeyFlags modifierKeyFlags
        {
            get
            {
                ModifierKeyFlags flags = ModifierKeyFlags.None;
                flags |= ModifierKeyToFlags(_modifierKey1);
                flags |= ModifierKeyToFlags(_modifierKey2);
                flags |= ModifierKeyToFlags(_modifierKey3);
                return flags;
            }
        }

        public KeyCode keyCode
        {
            get => (KeyCode)(int)_keyboardKeyCode;
            set => keyboardKeyCode = (KeyboardKeyCode)(int)value;
        }

        public bool hasModifiers => _modifierKey1 != ModifierKey.None || _modifierKey2 != ModifierKey.None || _modifierKey3 != ModifierKey.None;

        internal double modifiedTime => _modifiedTime;
        internal bool isModified
        {
            get => _isModified;
            set
            {
                _isModified = value;
                if (value) _modifiedTime = ReInput.time != null ? ReInput.time.unscaledTime : Time.unscaledTimeAsDouble;
            }
        }

        public ControllerMap controllerMap => _controllerMap;
        public bool enabled { get => _enabled; set => _enabled = value; }
        public int id => _id;
        public int elementIndex => _controllerMap?.controller?.GetElementIndexById(_elementIdentifierId) ?? -1;

        public string actionDescriptiveName
        {
            get
            {
                var action = ReInput.mapping?.GetAction(_actionId);
                if (action == null) return string.Empty;
                if (action.type == InputActionType.Axis)
                {
                    if (_elementType == ControllerElementType.Axis && _axisRange == AxisRange.Full)
                        return action.descriptiveName;
                    return _axisContribution == Pole.Positive ? action.positiveDescriptiveName : action.negativeDescriptiveName;
                }
                return action.descriptiveName;
            }
        }

        public string elementIdentifierName
        {
            get
            {
                string baseName = GetBaseElementIdentifierName();
                if (!hasModifiers) return baseName;
                var sb = new StringBuilder();
                AppendModifierName(sb, _modifierKey1);
                AppendModifierName(sb, _modifierKey2);
                AppendModifierName(sb, _modifierKey3);
                sb.Append(baseName);
                return sb.ToString();
            }
        }

        public object elementIdentifierGlyph
        {
            get
            {
                var ctrl = _controllerMap?.controller;
                if (ctrl == null)
                {
                    if (_keyboardKeyCode != KeyboardKeyCode.None)
                        return ReInput.controllers?.Keyboard?.GetElementIdentifierById((int)_keyboardKeyCode)?.GetGlyph(ControllerElementType.Button, AxisRange.Full);
                    return null;
                }
                var ident = ctrl.GetElementIdentifierById(_elementIdentifierId);
                if (ident == null && ctrl.type == ControllerType.Keyboard && _keyboardKeyCode != KeyboardKeyCode.None)
                    ident = ctrl.GetElementIdentifierById((int)_keyboardKeyCode);
                return ident?.GetGlyph(_elementType, _axisRange);
            }
        }

        public int elementIdentifierGlyphCount
        {
            get
            {
                int count = 0;
                if (_modifierKey1 != ModifierKey.None) count++;
                if (_modifierKey2 != ModifierKey.None) count++;
                if (_modifierKey3 != ModifierKey.None) count++;
                if (elementIdentifierGlyph != null) count++;
                return count;
            }
        }

        public ActionElementMap()
        {
            _id = ++s_uidCounter;
            _enabled = true;
        }

        public ActionElementMap(ActionElementMap source)
        {
            _id = ++s_uidCounter;
            _enabled = true;
            if (source == null) return;
            _actionCategoryId = source._actionCategoryId;
            _actionId = source._actionId;
            _elementType = source._elementType;
            _elementIdentifierId = source._elementIdentifierId;
            _axisRange = source._axisRange;
            _invert = source._invert;
            _axisContribution = source._axisContribution;
            _keyboardKeyCode = source._keyboardKeyCode;
            _modifierKey1 = source._modifierKey1;
            _modifierKey2 = source._modifierKey2;
            _modifierKey3 = source._modifierKey3;
            _enabled = source._enabled;
        }

        public ActionElementMap(int actionId, ControllerElementType elementType, int elementIdentifierId)
            : this()
        {
            _actionId = actionId;
            _elementType = elementType;
            _elementIdentifierId = elementIdentifierId;
        }

        public ActionElementMap(int actionId, ControllerElementType elementType, int elementIdentifierId, Pole axisContribution, AxisRange axisRange)
            : this(actionId, elementType, elementIdentifierId)
        {
            _axisContribution = axisContribution;
            _axisRange = axisRange;
        }

        public ActionElementMap(int actionId, ControllerElementType elementType, int elementIdentifierId, Pole axisContribution, AxisRange axisRange, bool invert)
            : this(actionId, elementType, elementIdentifierId, axisContribution, axisRange)
        {
            _invert = invert;
        }

        public ActionElementMap(int actionId, ControllerElementType elementType, Pole axisContribution, KeyboardKeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3)
            : this()
        {
            _actionId = actionId;
            _elementType = elementType;
            _axisContribution = axisContribution;
            _keyboardKeyCode = keyCode;
            _elementIdentifierId = keyCode != KeyboardKeyCode.None ? (int)keyCode : -1;
            _modifierKey1 = modifierKey1;
            _modifierKey2 = modifierKey2;
            _modifierKey3 = modifierKey3;
        }

        internal void SetControllerMap(ControllerMap map)
        {
            _controllerMap = map;
            if (map != null && map.controllerType == ControllerType.Keyboard && _keyboardKeyCode != KeyboardKeyCode.None)
            {
                _elementIdentifierId = (int)_keyboardKeyCode;
            }
        }

        internal void MarkModified()
        {
            _isModified = true;
            _modifiedTime = ReInput.time != null ? ReInput.time.unscaledTime : Time.unscaledTimeAsDouble;
            if (_controllerMap != null)
                _controllerMap.isModified = true;
        }

        public int GetElementIdentifierGlyphs(ICollection<object> results)
        {
            return GetElementIdentifierGlyphs<object>(results);
        }

        public int GetElementIdentifierGlyphs<T>(ICollection<T> results)
        {
            if (results == null) return 0;
            int count = 0;
            count += AddModifierGlyph(_modifierKey1, results);
            count += AddModifierGlyph(_modifierKey2, results);
            count += AddModifierGlyph(_modifierKey3, results);
            object g = elementIdentifierGlyph;
            if (g is T typed)
            {
                results.Add(typed);
                count++;
            }
            return count;
        }

        public int GetElementIdentifierFinalGlyphKeys(ICollection<string> results)
        {
            if (results == null) return 0;
            int count = 0;
            count += AddModifierGlyphKey(_modifierKey1, results);
            count += AddModifierGlyphKey(_modifierKey2, results);
            count += AddModifierGlyphKey(_modifierKey3, results);
            string mainKey = GetMainFinalGlyphKey();
            if (!string.IsNullOrEmpty(mainKey))
            {
                results.Add(mainKey);
                count++;
            }
            return count;
        }

        public static bool TryGetCombinedElementIdentifierName(IList<ActionElementMap> actionElementMaps, out string result)
        {
            result = null;
            if (actionElementMaps == null || actionElementMaps.Count < 2) return false;
            var a0 = actionElementMaps[0];
            var a1 = actionElementMaps[1];
            if (a0 == null || a1 == null) return false;
            var c0 = a0.controllerMap?.controller;
            var c1 = a1.controllerMap?.controller;
            if (c0 == null || c0 != c1) return false;
            if (c0.type == ControllerType.Joystick && TryGetCombinedGamepadInfo(actionElementMaps, out string name, out _))
            {
                result = name;
                return true;
            }
            if (c0.type == ControllerType.Mouse && TryGetCombinedMouseInfo(actionElementMaps, out string mName, out _))
            {
                result = mName;
                return true;
            }
            return false;
        }

        public static bool TryGetCombinedElementIdentifierGlyph(IList<ActionElementMap> actionElementMaps, out object result)
        {
            result = null;
            if (!TryGetCombinedElementIdentifierFinalGlyphKey(actionElementMaps, out string key)) return false;
            result = ControllerElementIdentifier.TryGetGlyphForKey(key);
            return result != null;
        }

        public static bool TryGetCombinedElementIdentifierFinalGlyphKey(IList<ActionElementMap> actionElementMaps, out string result)
        {
            result = null;
            if (actionElementMaps == null || actionElementMaps.Count < 2) return false;
            var a0 = actionElementMaps[0];
            var a1 = actionElementMaps[1];
            if (a0 == null || a1 == null) return false;
            var c0 = a0.controllerMap?.controller;
            var c1 = a1.controllerMap?.controller;
            if (c0 == null || c0 != c1) return false;
            if (c0.type == ControllerType.Joystick && TryGetCombinedGamepadInfo(actionElementMaps, out _, out string key))
            {
                result = key;
                return !string.IsNullOrEmpty(result);
            }
            if (c0.type == ControllerType.Mouse && TryGetCombinedMouseInfo(actionElementMaps, out _, out string mKey))
            {
                result = mKey;
                return !string.IsNullOrEmpty(result);
            }
            return false;
        }

        private static bool TryGetCombinedGamepadInfo(IList<ActionElementMap> maps, out string name, out string glyphKey)
        {
            name = null;
            glyphKey = null;
            bool has0 = false, has1 = false, has2 = false, has3 = false;
            bool has19 = false, has20 = false, has21 = false, has22 = false;
            for (int i = 0; i < maps.Count; i++)
            {
                if (maps[i] == null) continue;
                switch (maps[i].elementIdentifierId)
                {
                    case 0: has0 = true; break;
                    case 1: has1 = true; break;
                    case 2: has2 = true; break;
                    case 3: has3 = true; break;
                    case 19: has19 = true; break;
                    case 20: has20 = true; break;
                    case 21: has21 = true; break;
                    case 22: has22 = true; break;
                }
            }
            if (maps.Count == 2)
            {
                if (has0 && has1) { name = "Left Stick"; glyphKey = "controller/template/gamepad/left_stick"; return true; }
                if (has2 && has3) { name = "Right Stick"; glyphKey = "controller/template/gamepad/right_stick"; return true; }
                if (has19 && has21) { name = "D-Pad Vertical"; glyphKey = "controller/template/gamepad/dpad/vertical"; return true; }
                if (has20 && has22) { name = "D-Pad Horizontal"; glyphKey = "controller/template/gamepad/dpad/horizontal"; return true; }
            }
            if (has19 && has20 && has21 && has22)
            {
                name = "D-Pad";
                glyphKey = "controller/template/gamepad/dpad";
                return true;
            }
            return false;
        }

        private static bool TryGetCombinedMouseInfo(IList<ActionElementMap> maps, out string name, out string glyphKey)
        {
            name = null;
            glyphKey = null;
            if (maps.Count == 2)
            {
                int id0 = maps[0].elementIdentifierId;
                int id1 = maps[1].elementIdentifierId;
                if ((id0 == 0 && id1 == 1) || (id0 == 1 && id1 == 0))
                {
                    name = "Mouse";
                    glyphKey = "controller/mouse/move";
                    return true;
                }
            }
            return false;
        }

        public bool CheckForAssignmentConflict(ElementAssignment elementAssignment)
        {
            if (elementAssignment.elementMapId >= 0 && elementAssignment.elementMapId == _id)
                return false;
            if (elementAssignment.type == ElementAssignmentType.KeyboardKey)
            {
                return _keyboardKeyCode == (KeyboardKeyCode)(int)elementAssignment.keyboardKey &&
                       modifierKeyFlags == elementAssignment.modifierKeyFlags;
            }
            if (_elementIdentifierId != elementAssignment.elementIdentifierId) return false;
            if (_elementType == ControllerElementType.Axis &&
                (elementAssignment.type == ElementAssignmentType.FullAxis || elementAssignment.type == ElementAssignmentType.SplitAxis))
            {
                if (_axisRange == AxisRange.Full || elementAssignment.axisRange == AxisRange.Full)
                    return true;
                return _axisRange == elementAssignment.axisRange;
            }
            return true;
        }

        public bool CheckForAssignmentConflict(ActionElementMap other)
        {
            if (other == null || other == this) return false;
            if (_controllerMap != null && other._controllerMap != null && _controllerMap.controllerType != other._controllerMap.controllerType)
                return false;
            if (_controllerMap != null && _controllerMap.controllerType == ControllerType.Keyboard)
            {
                return _keyboardKeyCode == other._keyboardKeyCode && modifierKeyFlags == other.modifierKeyFlags;
            }
            if (_elementIdentifierId != other._elementIdentifierId) return false;
            if (_elementType == ControllerElementType.Axis && other._elementType == ControllerElementType.Axis)
            {
                if (_axisRange == AxisRange.Full || other._axisRange == AxisRange.Full)
                    return true;
                return _axisRange == other._axisRange;
            }
            return true;
        }

        public bool ShowInField(AxisRange fieldActionRange)
        {
            if (fieldActionRange == AxisRange.Full)
                return _elementType == ControllerElementType.Axis && _axisRange == AxisRange.Full;
            if (fieldActionRange == AxisRange.Positive)
                return _axisContribution == Pole.Positive && (_elementType != ControllerElementType.Axis || _axisRange != AxisRange.Full);
            return _axisContribution == Pole.Negative && (_elementType != ControllerElementType.Axis || _axisRange != AxisRange.Full);
        }

        public bool IsTarget(ControllerElementTarget elementTarget)
        {
            if (!elementTarget.hasTarget) return false;
            if (_elementIdentifierId != elementTarget.elementIdentifierId) return false;
            if (_elementType == ControllerElementType.Axis && elementTarget.axisRange != AxisRange.Full && _axisRange != AxisRange.Full)
                return _axisRange == elementTarget.axisRange;
            return true;
        }

        public bool IsTarget(IControllerElementTarget elementTarget)
        {
            if (elementTarget == null || !elementTarget.hasTarget) return false;
            if (_elementIdentifierId != elementTarget.elementIdentifierId) return false;
            if (_elementType == ControllerElementType.Axis && elementTarget.axisRange != AxisRange.Full && _axisRange != AxisRange.Full)
                return _axisRange == elementTarget.axisRange;
            return true;
        }

        internal static ModifierKeyFlags ModifierKeyToFlags(ModifierKey key)
        {
            switch (key)
            {
                case ModifierKey.Control: return ModifierKeyFlags.LeftControl | ModifierKeyFlags.RightControl;
                case ModifierKey.Alt: return ModifierKeyFlags.LeftAlt | ModifierKeyFlags.RightAlt;
                case ModifierKey.Shift: return ModifierKeyFlags.LeftShift | ModifierKeyFlags.RightShift;
                case ModifierKey.Command: return ModifierKeyFlags.LeftCommand | ModifierKeyFlags.RightCommand;
                default: return ModifierKeyFlags.None;
            }
        }

        internal static void FlagsToModifierKeys(ModifierKeyFlags flags, out ModifierKey m1, out ModifierKey m2, out ModifierKey m3)
        {
            m1 = ModifierKey.None;
            m2 = ModifierKey.None;
            m3 = ModifierKey.None;
            int idx = 0;
            if ((flags & (ModifierKeyFlags.LeftControl | ModifierKeyFlags.RightControl)) != 0)
                AssignMod(ref m1, ref m2, ref m3, ref idx, ModifierKey.Control);
            if ((flags & (ModifierKeyFlags.LeftAlt | ModifierKeyFlags.RightAlt)) != 0)
                AssignMod(ref m1, ref m2, ref m3, ref idx, ModifierKey.Alt);
            if ((flags & (ModifierKeyFlags.LeftShift | ModifierKeyFlags.RightShift)) != 0)
                AssignMod(ref m1, ref m2, ref m3, ref idx, ModifierKey.Shift);
            if ((flags & (ModifierKeyFlags.LeftCommand | ModifierKeyFlags.RightCommand)) != 0)
                AssignMod(ref m1, ref m2, ref m3, ref idx, ModifierKey.Command);
        }

        private static void AssignMod(ref ModifierKey m1, ref ModifierKey m2, ref ModifierKey m3, ref int idx, ModifierKey key)
        {
            if (idx == 0) m1 = key;
            else if (idx == 1) m2 = key;
            else if (idx == 2) m3 = key;
            idx++;
        }

        private string GetBaseElementIdentifierName()
        {
            var ctrl = _controllerMap?.controller;
            if (ctrl != null)
            {
                var ident = ctrl.GetElementIdentifierById(_elementIdentifierId);
                if (ident == null && ctrl.type == ControllerType.Keyboard && _keyboardKeyCode != KeyboardKeyCode.None)
                    ident = ctrl.GetElementIdentifierById((int)_keyboardKeyCode);
                if (ident != null)
                    return ident.GetDisplayName(_elementType, _axisRange);
            }
            if (_keyboardKeyCode != KeyboardKeyCode.None)
            {
                var kbIdent = ReInput.controllers?.Keyboard?.GetElementIdentifierById((int)_keyboardKeyCode);
                if (kbIdent != null) return kbIdent.name;
                return _keyboardKeyCode.ToString();
            }
            return _elementIdentifierId >= 0 ? "Element " + _elementIdentifierId : string.Empty;
        }

        private string GetMainFinalGlyphKey()
        {
            var ctrl = _controllerMap?.controller;
            if (ctrl != null)
            {
                var ident = ctrl.GetElementIdentifierById(_elementIdentifierId);
                if (ident == null && ctrl.type == ControllerType.Keyboard && _keyboardKeyCode != KeyboardKeyCode.None)
                    ident = ctrl.GetElementIdentifierById((int)_keyboardKeyCode);
                if (ident != null)
                    return ident.GetFinalGlyphKey(_elementType, _axisRange);
            }
            if (_keyboardKeyCode != KeyboardKeyCode.None)
            {
                var kbIdent = ReInput.controllers?.Keyboard?.GetElementIdentifierById((int)_keyboardKeyCode);
                if (kbIdent != null) return kbIdent.GetFinalGlyphKey(ControllerElementType.Button, AxisRange.Full);
            }
            return string.Empty;
        }

        private static void AppendModifierName(StringBuilder sb, ModifierKey key)
        {
            switch (key)
            {
                case ModifierKey.Control: sb.Append("Control + "); break;
                case ModifierKey.Alt: sb.Append("Alt + "); break;
                case ModifierKey.Shift: sb.Append("Shift + "); break;
                case ModifierKey.Command: sb.Append("Command + "); break;
            }
        }

        private static string GetModifierGlyphKey(ModifierKey key)
        {
            switch (key)
            {
                case ModifierKey.Control: return "controller/keyboard/control";
                case ModifierKey.Alt: return "controller/keyboard/alt";
                case ModifierKey.Shift: return "controller/keyboard/shift";
                case ModifierKey.Command: return "controller/keyboard/command";
                default: return null;
            }
        }

        private static int AddModifierGlyph<T>(ModifierKey key, ICollection<T> results)
        {
            string gk = GetModifierGlyphKey(key);
            if (string.IsNullOrEmpty(gk)) return 0;
            object g = ControllerElementIdentifier.TryGetGlyphForKey(gk);
            if (g is T typed)
            {
                results.Add(typed);
                return 1;
            }
            return 0;
        }

        private static int AddModifierGlyphKey(ModifierKey key, ICollection<string> results)
        {
            string gk = GetModifierGlyphKey(key);
            if (string.IsNullOrEmpty(gk)) return 0;
            results.Add(gk);
            return 1;
        }

        public override string ToString()
        {
            return $"ActionElementMap[id={_id}, actionId={_actionId}, elementType={_elementType}, elementId={_elementIdentifierId}, key={_keyboardKeyCode}]";
        }
    }
}

namespace Rewired.Data
{
    [Serializable]
    public sealed class ConfigVars
    {
        [Serializable]
        public class PlatformVars
        {
            public bool disableKeyboard;
            public bool disableMouse;
            public bool ignoreInputWhenAppNotInFocus = true;
        }

        [Serializable]
        public class PlatformVars_WindowsStandalone : PlatformVars
        {
            public bool useNativeKeyboard = true;
            public int joystickRefreshRate = 240;
            public bool useWindowsGamingInput = true;
            public List<int> enhancedDeviceSupportExcludedDeviceTypes = new List<int>();
        }

        [Serializable]
        public class PlatformVars_OSXStandalone : PlatformVars
        {
            public bool useAppleGameController = true;
            public bool assignJoysticksByUserId;
            public List<int> enhancedDeviceSupportExcludedDeviceTypes = new List<int>();
        }

        [Serializable]
        public class PlatformVars_LinuxStandalone : PlatformVars
        {
            public bool useEnhancedDeviceSupport = true;
            public List<int> enhancedDeviceSupportExcludedDeviceTypes = new List<int>();
        }

        [Serializable]
        public class PlatformVars_WindowsUWP : PlatformVars
        {
            public bool useGamepadAPI = true;
            public bool useHIDAPI = true;
        }

        [Serializable]
        public class PlatformVars_GameCoreXboxOne : PlatformVars
        {
            public bool assignJoysticksByUserId;
        }

        [Serializable]
        public class PlatformVars_GameCoreScarlett : PlatformVars
        {
            public bool assignJoysticksByUserId;
        }

        [Serializable]
        public class PlatformVars_PS5 : PlatformVars
        {
            public bool assignJoysticksByPS5JoyId = true;
        }

        [Serializable]
        public sealed class EditorVars
        {
            public bool exportConsts_useParentClass;
            public string exportConsts_parentClassName = "RewiredConsts";
            public bool exportConsts_useNamespace = true;
            public string exportConsts_namespace = "RewiredConsts";
            public bool exportConsts_actions = true;
            public string exportConsts_actionsClassName = "Action";
            public bool exportConsts_actionsIncludeActionCategory;
            public bool exportConsts_actionsCreateClassesForActionCategories;
            public bool exportConsts_mapCategories = true;
            public string exportConsts_mapCategoriesClassName = "Category";
            public bool exportConsts_layouts = true;
            public string exportConsts_layoutsClassName = "Layout";
            public bool exportConsts_players = true;
            public string exportConsts_playersClassName = "Player";
            public bool exportConsts_inputBehaviors;
            public string exportConsts_inputBehaviorsClassName = "InputBehavior";
            public bool exportConsts_customControllers = true;
            public string exportConsts_customControllersClassName = "CustomController";
            public string exportConsts_customControllersAxesClassName = "Axis";
            public string exportConsts_customControllersButtonsClassName = "Button";
            public bool exportConsts_layoutManagerRuleSets = true;
            public string exportConsts_layoutManagerRuleSetsClassName = "LayoutManagerRuleSet";
            public bool exportConsts_mapEnablerRuleSets = true;
            public string exportConsts_mapEnablerRuleSetsClassName = "MapEnablerRuleSet";
            public bool exportConsts_allCapsConstantNames;
        }

        public UpdateMode updateMode;
        public UpdateLoopSetting updateLoop = UpdateLoopSetting.Update;
        public bool alwaysUseUnityInput;
        public int windowsStandalonePrimaryInputSource;
        public int osx_primaryInputSource;
        public int linux_primaryInputSource;
        public int windowsUWP_primaryInputSource;
        public int xboxOne_primaryInputSource;
        public int gameCoreXboxOne_primaryInputSource;
        public int gameCoreScarlett_primaryInputSource;
        public int ps4_primaryInputSource;
        public int ps5_primaryInputSource;
        public int webGL_primaryInputSource;
        public bool useXInput = true;
        public bool useNativeMouse = true;
        public bool useEnhancedDeviceSupport = true;
        public bool osxStandalone_useEnhancedDeviceSupport = true;
        public bool android_supportUnknownGamepads = true;
        public bool ps4_assignJoysticksByPS4JoyId = true;
        public bool useSteamControllerSupport = true;
        public bool logToScreen;
        public bool runInEditMode;
        public bool allowInputInEditorSceneView;
        public bool unityUsePhysicalKeys;
        public KeyCombinationOverrideMode keyCombinationOverrideMode = KeyCombinationOverrideMode.OverrideIfSameCategory;
        public bool generateKeyEventsOnKeyCombinationOverride = true;

        public PlatformVars_WindowsStandalone platformVars_windowsStandalone = new PlatformVars_WindowsStandalone();
        public PlatformVars_LinuxStandalone platformVars_linuxStandalone = new PlatformVars_LinuxStandalone();
        public PlatformVars_OSXStandalone platformVars_osxStandalone = new PlatformVars_OSXStandalone();
        public PlatformVars_WindowsUWP platformVars_windowsUWP = new PlatformVars_WindowsUWP();
        public PlatformVars platformVars_iOS = new PlatformVars();
        public PlatformVars platformVars_tvOS = new PlatformVars();
        public PlatformVars platformVars_android = new PlatformVars();
        public PlatformVars platformVars_ps4 = new PlatformVars();
        public PlatformVars_PS5 platformVars_ps5 = new PlatformVars_PS5();
        public PlatformVars platformVars_psVita = new PlatformVars();
        public PlatformVars platformVars_xboxOne = new PlatformVars();
        public PlatformVars_GameCoreXboxOne platformVars_gameCoreXboxOne = new PlatformVars_GameCoreXboxOne();
        public PlatformVars_GameCoreScarlett platformVars_gameCoreScarlett = new PlatformVars_GameCoreScarlett();
        public PlatformVars platformVars_switch = new PlatformVars();
        public PlatformVars platformVars_switch2 = new PlatformVars();
        public PlatformVars platformVars_webGL = new PlatformVars();

        public int maxJoysticksPerPlayer = 100;
        public bool autoAssignJoysticks = true;
        public bool assignJoysticksToPlayingPlayersOnly;
        public bool distributeJoysticksEvenly = true;
        public bool reassignJoystickToPreviousOwnerOnReconnect = true;
        public DeadZone2DType defaultJoystickAxis2DDeadZoneType = DeadZone2DType.Radial;
        public AxisSensitivity2DType defaultJoystickAxis2DSensitivityType = AxisSensitivity2DType.Radial;
        public AxisSensitivityType defaultAxisSensitivityType = AxisSensitivityType.Multiplier;
        public bool force4WayHats;
        public ThrottleCalibrationMode throttleCalibrationMode = ThrottleCalibrationMode.ZeroToOne;
        public bool activateActionButtonsOnNegativeValue;
        public bool deferControllerConnectedEventsOnStart;
        public LogLevelFlags logLevel = LogLevelFlags.Error;
        public EditorVars editorSettings = new EditorVars();

        internal PlatformVars GetCurrentPlatformVars()
        {
            switch (Application.platform)
            {
                case RuntimePlatform.WindowsPlayer:
                case RuntimePlatform.WindowsEditor:
                    return platformVars_windowsStandalone ?? new PlatformVars_WindowsStandalone();
                case RuntimePlatform.OSXPlayer:
                case RuntimePlatform.OSXEditor:
                    return platformVars_osxStandalone ?? new PlatformVars_OSXStandalone();
                case RuntimePlatform.LinuxPlayer:
                case RuntimePlatform.LinuxEditor:
                case RuntimePlatform.LinuxServer:
                    return platformVars_linuxStandalone ?? new PlatformVars_LinuxStandalone();
                default:
                    return platformVars_linuxStandalone ?? new PlatformVars();
            }
        }
    }

    [Browsable(false)]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Serializable]
    public sealed class Player_Editor
    {
        [Serializable]
        public sealed class Mapping
        {
            [SerializeField] private bool _enabled = true;
            [SerializeField] private int _categoryId;
            [SerializeField] private int _layoutId;

            public bool enabled { get => _enabled; set => _enabled = value; }
            public int categoryId { get => _categoryId; set => _categoryId = value; }
            public int layoutId { get => _layoutId; set => _layoutId = value; }
        }

        [Serializable]
        public sealed class RuleSetMapping
        {
            [SerializeField] private bool _enabled = true;
            [SerializeField] private int _id;

            public bool enabled { get => _enabled; set => _enabled = value; }
            public int id { get => _id; set => _id = value; }
        }

        [Serializable]
        public sealed class ControllerMapLayoutManagerSettings
        {
            [SerializeField] private bool _enabled = true;
            [SerializeField] private bool _loadFromUserDataStore = true;
            [SerializeField] private List<RuleSetMapping> _ruleSets = new List<RuleSetMapping>();

            public bool enabled { get => _enabled; set => _enabled = value; }
            public bool loadFromUserDataStore { get => _loadFromUserDataStore; set => _loadFromUserDataStore = value; }
            public List<RuleSetMapping> ruleSets { get => _ruleSets; set => _ruleSets = value; }
        }

        [Serializable]
        public sealed class ControllerMapEnablerSettings
        {
            [SerializeField] private bool _enabled = true;
            [SerializeField] private List<RuleSetMapping> _ruleSets = new List<RuleSetMapping>();

            public bool enabled { get => _enabled; set => _enabled = value; }
            public List<RuleSetMapping> ruleSets { get => _ruleSets; set => _ruleSets = value; }
        }

        [Serializable]
        public sealed class CreateControllerInfo
        {
            [SerializeField] private int _sourceId;
            [SerializeField] private string _tag;

            public int sourceId { get => _sourceId; set => _sourceId = value; }
            public string tag { get => _tag; set => _tag = value; }
        }

        [SerializeField] private int _id;
        [SerializeField] private string _name;
        [SerializeField] private string _descriptiveName;
        [SerializeField] private string _key;
        [SerializeField] private bool _startPlaying = true;
        [SerializeField] private List<Mapping> _defaultJoystickMaps = new List<Mapping>();
        [SerializeField] private List<Mapping> _defaultMouseMaps = new List<Mapping>();
        [SerializeField] private List<Mapping> _defaultKeyboardMaps = new List<Mapping>();
        [SerializeField] private List<Mapping> _defaultCustomControllerMaps = new List<Mapping>();
        [SerializeField] private List<CreateControllerInfo> _startingCustomControllers = new List<CreateControllerInfo>();
        [SerializeField] private bool _assignMouseOnStart = true;
        [SerializeField] private bool _assignKeyboardOnStart = true;
        [SerializeField] private bool _excludeFromControllerAutoAssignment;
        [SerializeField] private ControllerMapLayoutManagerSettings _controllerMapLayoutManagerSettings = new ControllerMapLayoutManagerSettings();
        [SerializeField] private ControllerMapEnablerSettings _controllerMapEnablerSettings = new ControllerMapEnablerSettings();

        public int id { get => _id; internal set => _id = value; }
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public string descriptiveName { get => !string.IsNullOrEmpty(_descriptiveName) ? _descriptiveName : name; internal set => _descriptiveName = value; }
        public string key { get => _key ?? string.Empty; internal set => _key = value; }
        public bool startPlaying { get => _startPlaying; internal set => _startPlaying = value; }
        public List<Mapping> defaultJoystickMaps { get => _defaultJoystickMaps; internal set => _defaultJoystickMaps = value; }
        public List<Mapping> defaultMouseMaps { get => _defaultMouseMaps; internal set => _defaultMouseMaps = value; }
        public List<Mapping> defaultKeyboardMaps { get => _defaultKeyboardMaps; internal set => _defaultKeyboardMaps = value; }
        public List<Mapping> defaultCustomControllerMaps { get => _defaultCustomControllerMaps; internal set => _defaultCustomControllerMaps = value; }
        public List<CreateControllerInfo> startingCustomControllers { get => _startingCustomControllers; internal set => _startingCustomControllers = value; }
        public bool assignMouseOnStart { get => _assignMouseOnStart; internal set => _assignMouseOnStart = value; }
        public bool assignKeyboardOnStart { get => _assignKeyboardOnStart; internal set => _assignKeyboardOnStart = value; }
        public bool excludeFromControllerAutoAssignment { get => _excludeFromControllerAutoAssignment; internal set => _excludeFromControllerAutoAssignment = value; }
        public ControllerMapLayoutManagerSettings controllerMapLayoutManagerSettings { get => _controllerMapLayoutManagerSettings; internal set => _controllerMapLayoutManagerSettings = value; }
        public ControllerMapEnablerSettings controllerMapEnablerSettings { get => _controllerMapEnablerSettings; internal set => _controllerMapEnablerSettings = value; }
    }

    [Serializable]
    public sealed class UserData
    {
        [SerializeField] private ConfigVars configVars = new ConfigVars();
        [SerializeField] private List<Player_Editor> players = new List<Player_Editor>();
        [SerializeField] private List<InputAction> actions = new List<InputAction>();
        [SerializeField] private List<InputActionCategory> actionCategories = new List<InputActionCategory>();
        [SerializeField] private ActionCategoryMap actionCategoryMap = new ActionCategoryMap();
        [SerializeField] private List<InputBehavior> inputBehaviors = new List<InputBehavior>();
        [SerializeField] private List<InputMapCategory> mapCategories = new List<InputMapCategory>();
        [SerializeField] private List<InputLayout> joystickLayouts = new List<InputLayout>();
        [SerializeField] private List<InputLayout> keyboardLayouts = new List<InputLayout>();
        [SerializeField] private List<InputLayout> mouseLayouts = new List<InputLayout>();
        [SerializeField] private List<InputLayout> customControllerLayouts = new List<InputLayout>();
        [SerializeField] private List<ControllerMap_Editor> joystickMaps = new List<ControllerMap_Editor>();
        [SerializeField] private List<ControllerMap_Editor> keyboardMaps = new List<ControllerMap_Editor>();
        [SerializeField] private List<ControllerMap_Editor> mouseMaps = new List<ControllerMap_Editor>();
        [SerializeField] private List<ControllerMap_Editor> customControllerMaps = new List<ControllerMap_Editor>();
        [SerializeField] private List<CustomController_Editor> customControllers = new List<CustomController_Editor>();
        [SerializeField] private List<ControllerMapLayoutManager_RuleSet_Editor> controllerMapLayoutManagerRuleSets = new List<ControllerMapLayoutManager_RuleSet_Editor>();
        [SerializeField] private List<ControllerMapEnabler_RuleSet_Editor> controllerMapEnablerRuleSets = new List<ControllerMapEnabler_RuleSet_Editor>();

        [SerializeField] private int playerIdCounter;
        [SerializeField] private int actionIdCounter;
        [SerializeField] private int actionCategoryIdCounter;
        [SerializeField] private int inputBehaviorIdCounter;
        [SerializeField] private int mapCategoryIdCounter;
        [SerializeField] private int joystickLayoutIdCounter;
        [SerializeField] private int keyboardLayoutIdCounter;
        [SerializeField] private int mouseLayoutIdCounter;
        [SerializeField] private int customControllerLayoutIdCounter;
        [SerializeField] private int joystickMapIdCounter;
        [SerializeField] private int keyboardMapIdCounter;
        [SerializeField] private int mouseMapIdCounter;
        [SerializeField] private int customControllerMapIdCounter;
        [SerializeField] private int customControllerIdCounter;
        [SerializeField] private int controllerMapLayoutManagerSetIdCounter;
        [SerializeField] private int controllerMapEnablerSetIdCounter;

        public ConfigVars ConfigVars => configVars ?? (configVars = new ConfigVars());
        public int playerCount => players != null ? players.Count : 0;

        internal List<Player_Editor> PlayersList => players ?? (players = new List<Player_Editor>());
        internal List<InputAction> ActionsList => actions ?? (actions = new List<InputAction>());
        internal List<InputActionCategory> ActionCategoriesList => actionCategories ?? (actionCategories = new List<InputActionCategory>());
        internal ActionCategoryMap ActionCategoryMapData => actionCategoryMap ?? (actionCategoryMap = new ActionCategoryMap());
        internal List<InputBehavior> InputBehaviorsList => inputBehaviors ?? (inputBehaviors = new List<InputBehavior>());
        internal List<InputMapCategory> MapCategoriesList => mapCategories ?? (mapCategories = new List<InputMapCategory>());
        internal List<InputLayout> JoystickLayoutsList => joystickLayouts ?? (joystickLayouts = new List<InputLayout>());
        internal List<InputLayout> KeyboardLayoutsList => keyboardLayouts ?? (keyboardLayouts = new List<InputLayout>());
        internal List<InputLayout> MouseLayoutsList => mouseLayouts ?? (mouseLayouts = new List<InputLayout>());
        internal List<InputLayout> CustomControllerLayoutsList => customControllerLayouts ?? (customControllerLayouts = new List<InputLayout>());
        internal List<ControllerMap_Editor> JoystickMapsList => joystickMaps ?? (joystickMaps = new List<ControllerMap_Editor>());
        internal List<ControllerMap_Editor> KeyboardMapsList => keyboardMaps ?? (keyboardMaps = new List<ControllerMap_Editor>());
        internal List<ControllerMap_Editor> MouseMapsList => mouseMaps ?? (mouseMaps = new List<ControllerMap_Editor>());
        internal List<ControllerMap_Editor> CustomControllerMapsList => customControllerMaps ?? (customControllerMaps = new List<ControllerMap_Editor>());
    }
}
