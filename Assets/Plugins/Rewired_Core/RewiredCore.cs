using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Xml;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.UI;
using Rewired.Utils.Libraries.TinyJson;
using UnityEngine;

namespace Rewired
{
    public struct ControllerIdentifier
    {
        private int _controllerId;
        private ControllerType _controllerType;
        private Guid _hardwareTypeGuid;
        private string _hardwareIdentifier;
        private Guid _deviceInstanceGuid;

        public int controllerId { get => _controllerId; set => _controllerId = value; }
        public ControllerType controllerType { get => _controllerType; set => _controllerType = value; }
        public Guid hardwareTypeGuid { get => _hardwareTypeGuid; set => _hardwareTypeGuid = value; }
        public string hardwareIdentifier { get => _hardwareIdentifier; set => _hardwareIdentifier = value; }
        public Guid deviceInstanceGuid { get => _deviceInstanceGuid; set => _deviceInstanceGuid = value; }
        public static ControllerIdentifier Blank => default;

        internal ControllerIdentifier(Controller controller)
        {
            if (controller != null)
            {
                _controllerId = controller.id;
                _controllerType = controller.type;
                _hardwareTypeGuid = controller.hardwareTypeGuid;
                _hardwareIdentifier = controller.hardwareIdentifier;
                _deviceInstanceGuid = controller.deviceInstanceGuid;
            }
            else
            {
                _controllerId = -1;
                _controllerType = ControllerType.Joystick;
                _hardwareTypeGuid = Guid.Empty;
                _hardwareIdentifier = string.Empty;
                _deviceInstanceGuid = Guid.Empty;
            }
        }
    }

    public struct ControllerPollingInfo
    {
        public bool success { get; internal set; }
        public int playerId { get; internal set; }
        public int controllerId { get; internal set; }
        public string controllerName { get; internal set; }
        public ControllerType controllerType { get; internal set; }
        public ControllerElementType elementType { get; internal set; }
        public int elementIndex { get; internal set; }
        public Pole axisPole { get; internal set; }
        public string elementIdentifierName { get; internal set; }
        public int elementIdentifierId { get; internal set; }
        public KeyCode keyboardKey { get; internal set; }

        public Player player => ReInput.players?.GetPlayer(playerId);
        public Controller controller => ReInput.controllers?.GetController(controllerType, controllerId);
        public ControllerElementIdentifier elementIdentifier => controller?.GetElementIdentifierById(elementIdentifierId);
    }

    public sealed class ControllerStatusChangedEventArgs : EventArgs
    {
        public string name { get; }
        public int controllerId { get; }
        public ControllerType controllerType { get; }
        public Controller controller => ReInput.controllers?.GetController(controllerType, controllerId);

        public ControllerStatusChangedEventArgs(string name, int controllerId, ControllerType controllerType)
        {
            this.name = name ?? string.Empty;
            this.controllerId = controllerId;
            this.controllerType = controllerType;
        }
    }

    public sealed class ControllerAssignmentChangedEventArgs : EventArgs
    {
        public int playerId { get; }
        public int controllerId { get; }
        public ControllerType controllerType { get; }
        public Controller controller => ReInput.controllers?.GetController(controllerType, controllerId);
        public Player player => ReInput.players?.GetPlayer(playerId);

        public ControllerAssignmentChangedEventArgs(int playerId, int controllerId, ControllerType controllerType)
        {
            this.playerId = playerId;
            this.controllerId = controllerId;
            this.controllerType = controllerType;
        }
    }

    public struct AxisCalibrationData
    {
        public bool enabled;
        public float deadZone;
        public float calibratedZero;
        public float calibratedMin;
        public float calibratedMax;
        public bool invert;
        public float sensitivity;
        public AxisSensitivityType sensitivityType;
        public AnimationCurve sensitivityCurve;
        public bool applyRangeCalibration;
        public float hardwareDeadZone;
        public float hardwareMin;
        public float hardwareMax;

        public static AxisCalibrationData Default => new AxisCalibrationData
        {
            enabled = true,
            deadZone = 0.1f,
            calibratedZero = 0f,
            calibratedMin = -1f,
            calibratedMax = 1f,
            invert = false,
            sensitivity = 1f,
            sensitivityType = AxisSensitivityType.Multiplier,
            applyRangeCalibration = true,
            hardwareDeadZone = 0f,
            hardwareMin = -1f,
            hardwareMax = 1f
        };
    }

    public sealed class AxisCalibration
    {
        private AxisCalibrationData _data;
        private readonly AxisCalibrationData _defaultData;

        public bool enabled { get => _data.enabled; set => _data.enabled = value; }
        public float deadZone { get => _data.deadZone; set => _data.deadZone = Mathf.Clamp01(value); }
        public float calibratedZero { get => _data.calibratedZero; set => _data.calibratedZero = value; }
        public float calibratedMin { get => _data.calibratedMin; set => _data.calibratedMin = value; }
        public float calibratedMax { get => _data.calibratedMax; set => _data.calibratedMax = value; }
        public bool invert { get => _data.invert; set => _data.invert = value; }
        public float sensitivity { get => _data.sensitivity; set => _data.sensitivity = value; }
        public AxisSensitivityType sensitivityType { get => _data.sensitivityType; set => _data.sensitivityType = value; }
        public AnimationCurve sensitivityCurve { get => _data.sensitivityCurve; set => _data.sensitivityCurve = value; }
        public bool applyRangeCalibration { get => _data.applyRangeCalibration; set => _data.applyRangeCalibration = value; }

        public AxisCalibration() : this(AxisCalibrationData.Default) { }

        public AxisCalibration(AxisCalibrationData data)
        {
            _data = data;
            _defaultData = data;
        }

        public void Reset() => _data = _defaultData;
        public AxisCalibrationData GetData() => _data;
        public void SetData(AxisCalibrationData data) => _data = data;

        public float GetCalibratedValue(float rawValue)
        {
            if (!_data.enabled) return 0f;
            float v = rawValue - _data.calibratedZero;
            if (Mathf.Abs(v) < _data.deadZone) return 0f;
            float sign = Mathf.Sign(v);
            float mag = (Mathf.Abs(v) - _data.deadZone) / Mathf.Max(0.0001f, 1f - _data.deadZone);
            v = sign * Mathf.Clamp01(mag);
            if (_data.invert) v = -v;
            if (_data.sensitivityType == AxisSensitivityType.Multiplier)
                v *= _data.sensitivity;
            else if (_data.sensitivityType == AxisSensitivityType.Power)
                v = Mathf.Sign(v) * Mathf.Pow(Mathf.Abs(v), Mathf.Max(0.01f, _data.sensitivity));
            return Mathf.Clamp(v, -1f, 1f);
        }
    }

    public sealed class CalibrationMap
    {
        private readonly AxisCalibration[] _axes;
        private readonly ReadOnlyCollection<AxisCalibration> _axesReadOnly;

        public IList<AxisCalibration> Axes => _axesReadOnly;
        public int axisCount => _axes.Length;

        public CalibrationMap(int axisCount)
        {
            _axes = new AxisCalibration[Mathf.Max(0, axisCount)];
            for (int i = 0; i < _axes.Length; i++)
                _axes[i] = new AxisCalibration();
            _axesReadOnly = new ReadOnlyCollection<AxisCalibration>(_axes);
        }

        public CalibrationMap(AxisCalibration[] axes)
        {
            _axes = axes ?? Array.Empty<AxisCalibration>();
            _axesReadOnly = new ReadOnlyCollection<AxisCalibration>(_axes);
        }

        public void Reset()
        {
            for (int i = 0; i < _axes.Length; i++) _axes[i].Reset();
        }

        public AxisCalibration GetAxis(int index)
        {
            if (index < 0 || index >= _axes.Length) return null;
            return _axes[index];
        }

        public float GetCalibratedValue(int axisIndex, float value)
        {
            var a = GetAxis(axisIndex);
            return a != null ? a.GetCalibratedValue(value) : value;
        }

        public bool SetAxisData(int index, AxisCalibrationData data)
        {
            var a = GetAxis(index);
            if (a == null) return false;
            a.SetData(data);
            return true;
        }

        public AxisCalibrationData GetAxisData(int index)
        {
            var a = GetAxis(index);
            return a != null ? a.GetData() : AxisCalibrationData.Default;
        }

        public string ToJsonString()
        {
            var list = new List<Dictionary<string, object>>(_axes.Length);
            for (int i = 0; i < _axes.Length; i++)
            {
                var a = _axes[i];
                list.Add(new Dictionary<string, object>
                {
                    ["enabled"] = a.enabled,
                    ["deadZone"] = a.deadZone,
                    ["calibratedZero"] = a.calibratedZero,
                    ["calibratedMin"] = a.calibratedMin,
                    ["calibratedMax"] = a.calibratedMax,
                    ["invert"] = a.invert,
                    ["sensitivity"] = a.sensitivity,
                    ["sensitivityType"] = (int)a.sensitivityType
                });
            }
            return JsonWriter.ToJson(new Dictionary<string, object> { ["axes"] = list });
        }

        public bool ImportJsonString(string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString)) return false;
            try
            {
                var root = JsonParser.FromJson<Dictionary<string, object>>(jsonString);
                if (root == null || !root.TryGetValue("axes", out var axesObj) || !(axesObj is IList<object> list))
                    return false;
                int count = Mathf.Min(list.Count, _axes.Length);
                var inv = CultureInfo.InvariantCulture;
                for (int i = 0; i < count; i++)
                {
                    if (!(list[i] is Dictionary<string, object> d)) continue;
                    var a = _axes[i];
                    if (d.TryGetValue("enabled", out var v)) a.enabled = Convert.ToBoolean(v, inv);
                    if (d.TryGetValue("deadZone", out v)) a.deadZone = Convert.ToSingle(v, inv);
                    if (d.TryGetValue("calibratedZero", out v)) a.calibratedZero = Convert.ToSingle(v, inv);
                    if (d.TryGetValue("calibratedMin", out v)) a.calibratedMin = Convert.ToSingle(v, inv);
                    if (d.TryGetValue("calibratedMax", out v)) a.calibratedMax = Convert.ToSingle(v, inv);
                    if (d.TryGetValue("invert", out v)) a.invert = Convert.ToBoolean(v, inv);
                    if (d.TryGetValue("sensitivity", out v)) a.sensitivity = Convert.ToSingle(v, inv);
                    if (d.TryGetValue("sensitivityType", out v)) a.sensitivityType = (AxisSensitivityType)Convert.ToInt32(v, inv);
                }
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
            sb.Append("<CalibrationMap><axes>");
            for (int i = 0; i < _axes.Length; i++)
            {
                var a = _axes[i];
                sb.Append("<AxisCalibration>");
                sb.Append("<enabled>").Append(a.enabled ? "true" : "false").Append("</enabled>");
                sb.Append("<deadZone>").Append(a.deadZone.ToString(inv)).Append("</deadZone>");
                sb.Append("<calibratedZero>").Append(a.calibratedZero.ToString(inv)).Append("</calibratedZero>");
                sb.Append("<calibratedMin>").Append(a.calibratedMin.ToString(inv)).Append("</calibratedMin>");
                sb.Append("<calibratedMax>").Append(a.calibratedMax.ToString(inv)).Append("</calibratedMax>");
                sb.Append("<invert>").Append(a.invert ? "true" : "false").Append("</invert>");
                sb.Append("<sensitivity>").Append(a.sensitivity.ToString(inv)).Append("</sensitivity>");
                sb.Append("<sensitivityType>").Append(((int)a.sensitivityType).ToString(inv)).Append("</sensitivityType>");
                sb.Append("</AxisCalibration>");
            }
            sb.Append("</axes></CalibrationMap>");
            return sb.ToString();
        }

        public bool ImportXmlString(string xmlString)
        {
            if (string.IsNullOrEmpty(xmlString)) return false;
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xmlString);
                var nodes = doc.SelectNodes("//AxisCalibration");
                if (nodes == null) return false;
                int count = Mathf.Min(nodes.Count, _axes.Length);
                var inv = CultureInfo.InvariantCulture;
                for (int i = 0; i < count; i++)
                {
                    var a = _axes[i];
                    foreach (XmlNode child in nodes[i].ChildNodes)
                    {
                        if (child.NodeType != XmlNodeType.Element) continue;
                        string t = child.InnerText;
                        switch (child.Name)
                        {
                            case "enabled": if (bool.TryParse(t, out bool en)) a.enabled = en; break;
                            case "deadZone": if (float.TryParse(t, NumberStyles.Float, inv, out float dz)) a.deadZone = dz; break;
                            case "calibratedZero": if (float.TryParse(t, NumberStyles.Float, inv, out float cz)) a.calibratedZero = cz; break;
                            case "calibratedMin": if (float.TryParse(t, NumberStyles.Float, inv, out float cmin)) a.calibratedMin = cmin; break;
                            case "calibratedMax": if (float.TryParse(t, NumberStyles.Float, inv, out float cmax)) a.calibratedMax = cmax; break;
                            case "invert": if (bool.TryParse(t, out bool invB)) a.invert = invB; break;
                            case "sensitivity": if (float.TryParse(t, NumberStyles.Float, inv, out float sens)) a.sensitivity = sens; break;
                            case "sensitivityType": if (int.TryParse(t, NumberStyles.Integer, inv, out int st)) a.sensitivityType = (AxisSensitivityType)st; break;
                        }
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class CalibrationMapSaveData
    {
        public CalibrationMap map { get; }
        public ControllerType controllerType { get; }
        public string hardwareIdentifier { get; }

        public CalibrationMapSaveData(CalibrationMap map, ControllerType controllerType, string hardwareIdentifier)
        {
            this.map = map;
            this.controllerType = controllerType;
            this.hardwareIdentifier = hardwareIdentifier ?? string.Empty;
        }
    }

    public sealed class JoystickCalibrationMapSaveData : CalibrationMapSaveData
    {
        public JoystickCalibrationMapSaveData(CalibrationMap map, ControllerType controllerType, string hardwareIdentifier)
            : base(map, controllerType, hardwareIdentifier)
        {
        }
    }

    public abstract class Controller
    {
        public abstract class Element
        {
            public readonly ControllerElementType type;
            public int id => _elementIdentifier != null ? _elementIdentifier.id : -1;
            public string name => _elementIdentifier != null ? _elementIdentifier.name : string.Empty;
            public Controller controller { get; }
            public int index { get; }
            public ControllerElementIdentifier elementIdentifier => _elementIdentifier;
            private readonly ControllerElementIdentifier _elementIdentifier;

            protected Element(Controller controller, int index, ControllerElementType type, ControllerElementIdentifier identifier)
            {
                this.controller = controller;
                this.index = index;
                this.type = type;
                _elementIdentifier = identifier;
            }
        }

        public sealed class Button : Element
        {
            public bool value { get; internal set; }
            public bool valuePrev { get; internal set; }
            public float pressure => value ? 1f : 0f;
            public float pressurePrev => valuePrev ? 1f : 0f;
            public bool justPressed => value && !valuePrev;
            public bool justReleased => !value && valuePrev;
            public bool justChangedState => value != valuePrev;
            public double lastTimePressed { get; internal set; }
            public double lastTimeUnpressed { get; internal set; }
            public double lastTimeActive => value ? ReInput.CurrentTime : lastTimePressed;

            internal Button(Controller controller, int index, ControllerElementIdentifier identifier)
                : base(controller, index, ControllerElementType.Button, identifier)
            {
            }

            internal void UpdateState(bool pressed, double now)
            {
                valuePrev = value;
                value = pressed;
                if (pressed) lastTimePressed = now;
                else if (valuePrev) lastTimeUnpressed = now;
            }
        }

        public sealed class Axis : Element
        {
            public float value { get; internal set; }
            public float valuePrev { get; internal set; }
            public float valueRaw { get; internal set; }
            public float valueRawPrev { get; internal set; }
            public double lastTimeActive { get; internal set; }
            public double lastTimeInactive { get; internal set; }

            internal Axis(Controller controller, int index, ControllerElementIdentifier identifier)
                : base(controller, index, ControllerElementType.Axis, identifier)
            {
            }

            internal void UpdateState(float raw, float calibrated, double now)
            {
                valueRawPrev = valueRaw;
                valuePrev = value;
                valueRaw = raw;
                value = calibrated;
                if (Mathf.Abs(calibrated) > 0.01f) lastTimeActive = now;
                else lastTimeInactive = now;
            }
        }

        public abstract class CompoundElement : Element
        {
            public CompoundControllerElementType compoundElementType { get; }
            protected CompoundElement(Controller controller, int index, CompoundControllerElementType compoundType, ControllerElementIdentifier identifier)
                : base(controller, index, ControllerElementType.CompoundElement, identifier)
            {
                compoundElementType = compoundType;
            }
        }

        public sealed class Axis2D : CompoundElement
        {
            public Axis horizontal { get; }
            public Axis vertical { get; }
            public Vector2 value => new Vector2(horizontal != null ? horizontal.value : 0f, vertical != null ? vertical.value : 0f);
            public Vector2 valuePrev => new Vector2(horizontal != null ? horizontal.valuePrev : 0f, vertical != null ? vertical.valuePrev : 0f);

            internal Axis2D(Controller controller, int index, Axis horizontal, Axis vertical, ControllerElementIdentifier identifier)
                : base(controller, index, CompoundControllerElementType.Axis2D, identifier)
            {
                this.horizontal = horizontal;
                this.vertical = vertical;
            }
        }

        public sealed class Hat : CompoundElement
        {
            internal Hat(Controller controller, int index, ControllerElementIdentifier identifier)
                : base(controller, index, CompoundControllerElementType.Hat, identifier) { }
        }

        public sealed class DirectionalPad : CompoundElement
        {
            internal DirectionalPad(Controller controller, int index, ControllerElementIdentifier identifier)
                : base(controller, index, CompoundControllerElementType.DPad, identifier) { }
        }

        public class Extension { }

        public readonly int id;
        protected string _name;
        protected string _tag = string.Empty;
        protected string _hardwareName;
        protected readonly ControllerType _type;
        protected Guid _hardwareTypeGuid;
        protected string _hardwareIdentifier;
        protected bool _isConnected = true;
        protected bool _enabled = true;
        protected double _lastTimeActive;

        protected readonly List<Element> _elements = new List<Element>();
        protected readonly List<Button> _buttons = new List<Button>();
        protected readonly List<CompoundElement> _compoundElements = new List<CompoundElement>();
        protected readonly List<ControllerElementIdentifier> _elementIdentifiers = new List<ControllerElementIdentifier>();
        protected readonly List<ControllerElementIdentifier> _buttonElementIdentifiers = new List<ControllerElementIdentifier>();
        protected readonly Dictionary<int, Element> _elementsById = new Dictionary<int, Element>();
        protected readonly Dictionary<int, ControllerElementIdentifier> _identifiersById = new Dictionary<int, ControllerElementIdentifier>();
        protected readonly List<IControllerTemplate> _templates = new List<IControllerTemplate>();

        public bool enabled { get => _enabled; set => _enabled = value; }
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public string tag { get => _tag ?? string.Empty; set => _tag = value; }
        public string hardwareName => _hardwareName ?? _name ?? string.Empty;
        public ControllerType type => _type;
        public Guid hardwareTypeGuid => _hardwareTypeGuid;
        public abstract Guid deviceInstanceGuid { get; }
        public ControllerIdentifier identifier => new ControllerIdentifier(this);
        public bool isConnected { get => _isConnected; internal set => _isConnected = value; }
        public string hardwareIdentifier => _hardwareIdentifier ?? string.Empty;
        public string mapTypeString => _type.ToString();
        public int elementCount => _elements.Count;
        public int buttonCount => _buttons.Count;
        public IList<Element> Elements => _elements;
        public IList<CompoundElement> CompoundElements => _compoundElements;
        public IList<Button> Buttons => _buttons;
        public Extension extension => null;
        public IList<ControllerElementIdentifier> ElementIdentifiers => _elementIdentifiers;
        public IList<ControllerElementIdentifier> ButtonElementIdentifiers => _buttonElementIdentifiers;
        public IList<IControllerTemplate> Templates => _templates;
        public int templateCount => _templates.Count;

        protected Controller(int id, ControllerType type, string name, string hardwareName, string hardwareIdentifier, Guid hardwareTypeGuid)
        {
            this.id = id;
            _type = type;
            _name = name ?? string.Empty;
            _hardwareName = hardwareName ?? name ?? string.Empty;
            _hardwareIdentifier = hardwareIdentifier ?? name ?? string.Empty;
            _hardwareTypeGuid = hardwareTypeGuid;
        }

        protected void RegisterElement(Element element)
        {
            if (element == null) return;
            _elements.Add(element);
            if (element.elementIdentifier != null)
            {
                _elementIdentifiers.Add(element.elementIdentifier);
                _identifiersById[element.elementIdentifier.id] = element.elementIdentifier;
                _elementsById[element.elementIdentifier.id] = element;
            }
            if (element is Button btn)
            {
                _buttons.Add(btn);
                if (btn.elementIdentifier != null)
                    _buttonElementIdentifiers.Add(btn.elementIdentifier);
            }
            else if (element is CompoundElement ce)
            {
                _compoundElements.Add(ce);
            }
        }

        public virtual Element GetElementById(int elementIdentifierId)
        {
            return _elementsById.TryGetValue(elementIdentifierId, out var elem) ? elem : null;
        }

        public ControllerElementIdentifier GetElementIdentifierById(int elementIdentifierId)
        {
            return _identifiersById.TryGetValue(elementIdentifierId, out var ident) ? ident : null;
        }

        internal int GetElementIndexById(int elementIdentifierId)
        {
            var e = GetElementById(elementIdentifierId);
            return e != null ? e.index : -1;
        }

        public int GetButtonIndexById(int elementIdentifierId)
        {
            if (_elementsById.TryGetValue(elementIdentifierId, out var e) && e is Button)
                return e.index;
            return -1;
        }

        public virtual bool GetButton(int index) => index >= 0 && index < _buttons.Count && _buttons[index].value;
        public virtual bool GetButtonDown(int index) => index >= 0 && index < _buttons.Count && _buttons[index].justPressed;
        public virtual bool GetButtonUp(int index) => index >= 0 && index < _buttons.Count && _buttons[index].justReleased;
        public virtual bool GetButtonPrev(int index) => index >= 0 && index < _buttons.Count && _buttons[index].valuePrev;
        public virtual bool GetButtonChanged(int index) => index >= 0 && index < _buttons.Count && _buttons[index].justChangedState;

        public virtual bool GetButtonById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Button b && b.value;
        public virtual bool GetButtonDownById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Button b && b.justPressed;
        public virtual bool GetButtonUpById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Button b && b.justReleased;

        public virtual bool GetAnyButton()
        {
            for (int i = 0; i < _buttons.Count; i++) if (_buttons[i].value) return true;
            return false;
        }

        public virtual bool GetAnyButtonDown()
        {
            for (int i = 0; i < _buttons.Count; i++) if (_buttons[i].justPressed) return true;
            return false;
        }

        public virtual bool GetAnyButtonUp()
        {
            for (int i = 0; i < _buttons.Count; i++) if (_buttons[i].justReleased) return true;
            return false;
        }

        public virtual double GetLastTimeActive() => _lastTimeActive;
        public virtual double GetLastTimeActive(bool useRawValues) => _lastTimeActive;
        public virtual double GetLastTimeAnyElementChanged() => _lastTimeActive;
        public virtual double GetLastTimeAnyElementChanged(bool useRawValues) => _lastTimeActive;

        public virtual ControllerPollingInfo PollForFirstElement()
        {
            foreach (var info in PollForAllElements()) return info;
            return default;
        }

        public virtual ControllerPollingInfo PollForFirstElementDown()
        {
            foreach (var info in PollForAllElementsDown()) return info;
            return default;
        }

        public virtual IEnumerable<ControllerPollingInfo> PollForAllElements()
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i].value)
                    yield return CreateButtonPollingInfo(_buttons[i]);
            }
        }

        public virtual IEnumerable<ControllerPollingInfo> PollForAllElementsDown()
        {
            for (int i = 0; i < _buttons.Count; i++)
            {
                if (_buttons[i].justPressed)
                    yield return CreateButtonPollingInfo(_buttons[i]);
            }
        }

        protected ControllerPollingInfo CreateButtonPollingInfo(Button btn)
        {
            return new ControllerPollingInfo
            {
                success = true,
                playerId = -1,
                controllerId = id,
                controllerName = name,
                controllerType = type,
                elementType = ControllerElementType.Button,
                elementIndex = btn.index,
                axisPole = Pole.Positive,
                elementIdentifierName = btn.name,
                elementIdentifierId = btn.id,
                keyboardKey = type == ControllerType.Keyboard ? (KeyCode)btn.id : KeyCode.None
            };
        }

        internal abstract void UpdateInput(double now);
    }

    public abstract class ControllerWithMap : Controller
    {
        protected ControllerWithMap(int id, ControllerType type, string name, string hardwareName, string hardwareIdentifier, Guid hardwareTypeGuid)
            : base(id, type, name, hardwareName, hardwareIdentifier, hardwareTypeGuid)
        {
        }
    }

    public abstract class ControllerWithAxes : ControllerWithMap
    {
        protected readonly List<Axis> _axes = new List<Axis>();
        protected readonly List<Axis2D> _axes2D = new List<Axis2D>();
        protected readonly List<ControllerElementIdentifier> _axisElementIdentifiers = new List<ControllerElementIdentifier>();
        protected CalibrationMap _calibrationMap;

        public int axisCount => _axes.Count;
        public int axis2DCount => _axes2D.Count;
        public IList<Axis> Axes => _axes;
        public IList<Axis2D> Axes2D => _axes2D;
        public CalibrationMap calibrationMap => _calibrationMap;
        public IList<ControllerElementIdentifier> AxisElementIdentifiers => _axisElementIdentifiers;

        protected ControllerWithAxes(int id, ControllerType type, string name, string hardwareName, string hardwareIdentifier, Guid hardwareTypeGuid)
            : base(id, type, name, hardwareName, hardwareIdentifier, hardwareTypeGuid)
        {
        }

        protected void RegisterAxis(Axis axis)
        {
            _axes.Add(axis);
            if (axis.elementIdentifier != null)
                _axisElementIdentifiers.Add(axis.elementIdentifier);
            RegisterElement(axis);
        }

        protected void InitCalibrationMap()
        {
            _calibrationMap = new CalibrationMap(_axes.Count);
        }

        public int GetAxisIndexById(int elementIdentifierId)
        {
            if (_elementsById.TryGetValue(elementIdentifierId, out var e) && e is Axis)
                return e.index;
            return -1;
        }

        public float GetAxis(int index) => index >= 0 && index < _axes.Count ? _axes[index].value : 0f;
        public float GetAxisPrev(int index) => index >= 0 && index < _axes.Count ? _axes[index].valuePrev : 0f;
        public float GetAxisRaw(int index) => index >= 0 && index < _axes.Count ? _axes[index].valueRaw : 0f;
        public float GetAxisRawPrev(int index) => index >= 0 && index < _axes.Count ? _axes[index].valueRawPrev : 0f;

        public float GetAxisById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Axis a ? a.value : 0f;
        public float GetAxisPrevById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Axis a ? a.valuePrev : 0f;
        public float GetAxisRawById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Axis a ? a.valueRaw : 0f;
        public float GetAxisRawPrevById(int elementIdentifierId) => _elementsById.TryGetValue(elementIdentifierId, out var e) && e is Axis a ? a.valueRawPrev : 0f;

        public bool ImportCalibrationMapFromXmlString(string xmlString) => _calibrationMap != null && _calibrationMap.ImportXmlString(xmlString);
        public bool ImportCalibrationMapFromJsonString(string jsonString) => _calibrationMap != null && _calibrationMap.ImportJsonString(jsonString);

        protected ControllerPollingInfo CreateAxisPollingInfo(Axis axis, Pole pole)
        {
            return new ControllerPollingInfo
            {
                success = true,
                playerId = -1,
                controllerId = id,
                controllerName = name,
                controllerType = type,
                elementType = ControllerElementType.Axis,
                elementIndex = axis.index,
                axisPole = pole,
                elementIdentifierName = axis.elementIdentifier != null
                    ? axis.elementIdentifier.GetDisplayName(ControllerElementType.Axis, pole == Pole.Positive ? AxisRange.Positive : AxisRange.Negative)
                    : axis.name,
                elementIdentifierId = axis.id,
                keyboardKey = KeyCode.None
            };
        }
    }

    public sealed class Keyboard : Controller
    {
        private readonly struct KeyDef
        {
            public readonly KeyCode keyCode;
            public readonly string displayName;
            public readonly string glyphKey;
            public KeyDef(KeyCode kc, string displayName, string glyphKey)
            {
                keyCode = kc;
                this.displayName = displayName;
                this.glyphKey = glyphKey;
            }
        }

        private static readonly KeyDef[] s_keyDefs = new KeyDef[]
        {
            new KeyDef(KeyCode.A, "A", "a"),
            new KeyDef(KeyCode.B, "B", "b"),
            new KeyDef(KeyCode.C, "C", "c"),
            new KeyDef(KeyCode.D, "D", "d"),
            new KeyDef(KeyCode.E, "E", "e"),
            new KeyDef(KeyCode.F, "F", "f"),
            new KeyDef(KeyCode.G, "G", "g"),
            new KeyDef(KeyCode.H, "H", "h"),
            new KeyDef(KeyCode.I, "I", "i"),
            new KeyDef(KeyCode.J, "J", "j"),
            new KeyDef(KeyCode.K, "K", "k"),
            new KeyDef(KeyCode.L, "L", "l"),
            new KeyDef(KeyCode.M, "M", "m"),
            new KeyDef(KeyCode.N, "N", "n"),
            new KeyDef(KeyCode.O, "O", "o"),
            new KeyDef(KeyCode.P, "P", "p"),
            new KeyDef(KeyCode.Q, "Q", "q"),
            new KeyDef(KeyCode.R, "R", "r"),
            new KeyDef(KeyCode.S, "S", "s"),
            new KeyDef(KeyCode.T, "T", "t"),
            new KeyDef(KeyCode.U, "U", "u"),
            new KeyDef(KeyCode.V, "V", "v"),
            new KeyDef(KeyCode.W, "W", "w"),
            new KeyDef(KeyCode.X, "X", "x"),
            new KeyDef(KeyCode.Y, "Y", "y"),
            new KeyDef(KeyCode.Z, "Z", "z"),
            new KeyDef(KeyCode.Alpha0, "0", "alpha_0"),
            new KeyDef(KeyCode.Alpha1, "1", "alpha_1"),
            new KeyDef(KeyCode.Alpha2, "2", "alpha_2"),
            new KeyDef(KeyCode.Alpha3, "3", "alpha_3"),
            new KeyDef(KeyCode.Alpha4, "4", "alpha_4"),
            new KeyDef(KeyCode.Alpha5, "5", "alpha_5"),
            new KeyDef(KeyCode.Alpha6, "6", "alpha_6"),
            new KeyDef(KeyCode.Alpha7, "7", "alpha_7"),
            new KeyDef(KeyCode.Alpha8, "8", "alpha_8"),
            new KeyDef(KeyCode.Alpha9, "9", "alpha_9"),
            new KeyDef(KeyCode.Keypad0, "Keypad 0", "keypad_0"),
            new KeyDef(KeyCode.Keypad1, "Keypad 1", "keypad_1"),
            new KeyDef(KeyCode.Keypad2, "Keypad 2", "keypad_2"),
            new KeyDef(KeyCode.Keypad3, "Keypad 3", "keypad_3"),
            new KeyDef(KeyCode.Keypad4, "Keypad 4", "keypad_4"),
            new KeyDef(KeyCode.Keypad5, "Keypad 5", "keypad_5"),
            new KeyDef(KeyCode.Keypad6, "Keypad 6", "keypad_6"),
            new KeyDef(KeyCode.Keypad7, "Keypad 7", "keypad_7"),
            new KeyDef(KeyCode.Keypad8, "Keypad 8", "keypad_8"),
            new KeyDef(KeyCode.Keypad9, "Keypad 9", "keypad_9"),
            new KeyDef(KeyCode.KeypadPeriod, "Keypad .", "keypad_period"),
            new KeyDef(KeyCode.KeypadDivide, "Keypad /", "keypad_slash"),
            new KeyDef(KeyCode.KeypadMultiply, "Keypad *", "keypad_asterisk"),
            new KeyDef(KeyCode.KeypadMinus, "Keypad -", "keypad_minus"),
            new KeyDef(KeyCode.KeypadPlus, "Keypad +", "keypad_plus"),
            new KeyDef(KeyCode.KeypadEnter, "Keypad Enter", "keypad_enter"),
            new KeyDef(KeyCode.KeypadEquals, "Keypad =", "keypad_equals"),
            new KeyDef(KeyCode.Space, "Space", "space"),
            new KeyDef(KeyCode.Backspace, "Backspace", "backspace"),
            new KeyDef(KeyCode.Tab, "Tab", "tab"),
            new KeyDef(KeyCode.Clear, "Clear", "clear"),
            new KeyDef(KeyCode.Return, "Return", "return"),
            new KeyDef(KeyCode.Pause, "Pause", "pause"),
            new KeyDef(KeyCode.Escape, "Escape", "escape"),
            new KeyDef(KeyCode.Exclaim, "!", "exclamation_point"),
            new KeyDef(KeyCode.DoubleQuote, "\"", "double_quote"),
            new KeyDef(KeyCode.Hash, "#", "hash"),
            new KeyDef(KeyCode.Dollar, "$", "dollar_sign"),
            new KeyDef(KeyCode.Ampersand, "&", "ampersand"),
            new KeyDef(KeyCode.Quote, "'", "quote"),
            new KeyDef(KeyCode.LeftParen, "(", "left_parenthesis"),
            new KeyDef(KeyCode.RightParen, ")", "right_parenthesis"),
            new KeyDef(KeyCode.Asterisk, "*", "asterisk"),
            new KeyDef(KeyCode.Plus, "+", "plus"),
            new KeyDef(KeyCode.Comma, ",", "comma"),
            new KeyDef(KeyCode.Minus, "-", "minus"),
            new KeyDef(KeyCode.Period, ".", "period"),
            new KeyDef(KeyCode.Slash, "/", "slash"),
            new KeyDef(KeyCode.Colon, ":", "colon"),
            new KeyDef(KeyCode.Semicolon, ";", "semicolon"),
            new KeyDef(KeyCode.Less, "<", "less_than"),
            new KeyDef(KeyCode.Equals, "=", "equals"),
            new KeyDef(KeyCode.Greater, ">", "greater_than"),
            new KeyDef(KeyCode.Question, "?", "question_mark"),
            new KeyDef(KeyCode.At, "@", "at"),
            new KeyDef(KeyCode.LeftBracket, "[", "left_bracket"),
            new KeyDef(KeyCode.Backslash, "\\", "backslash"),
            new KeyDef(KeyCode.RightBracket, "]", "right_bracket"),
            new KeyDef(KeyCode.Caret, "^", "caret"),
            new KeyDef(KeyCode.Underscore, "_", "underscore"),
            new KeyDef(KeyCode.BackQuote, "`", "back_quote"),
            new KeyDef(KeyCode.Delete, "Delete", "delete"),
            new KeyDef(KeyCode.UpArrow, "Up Arrow", "up_arrow"),
            new KeyDef(KeyCode.DownArrow, "Down Arrow", "down_arrow"),
            new KeyDef(KeyCode.RightArrow, "Right Arrow", "right_arrow"),
            new KeyDef(KeyCode.LeftArrow, "Left Arrow", "left_arrow"),
            new KeyDef(KeyCode.Insert, "Insert", "insert"),
            new KeyDef(KeyCode.Home, "Home", "home"),
            new KeyDef(KeyCode.End, "End", "end"),
            new KeyDef(KeyCode.PageUp, "Page Up", "page_up"),
            new KeyDef(KeyCode.PageDown, "Page Down", "page_down"),
            new KeyDef(KeyCode.F1, "F1", "f1"),
            new KeyDef(KeyCode.F2, "F2", "f2"),
            new KeyDef(KeyCode.F3, "F3", "f3"),
            new KeyDef(KeyCode.F4, "F4", "f4"),
            new KeyDef(KeyCode.F5, "F5", "f5"),
            new KeyDef(KeyCode.F6, "F6", "f6"),
            new KeyDef(KeyCode.F7, "F7", "f7"),
            new KeyDef(KeyCode.F8, "F8", "f8"),
            new KeyDef(KeyCode.F9, "F9", "f9"),
            new KeyDef(KeyCode.F10, "F10", "f10"),
            new KeyDef(KeyCode.F11, "F11", "f11"),
            new KeyDef(KeyCode.F12, "F12", "f12"),
            new KeyDef(KeyCode.F13, "F13", "f13"),
            new KeyDef(KeyCode.F14, "F14", "f14"),
            new KeyDef(KeyCode.F15, "F15", "f15"),
            new KeyDef(KeyCode.Numlock, "Num Lock", "num_lock"),
            new KeyDef(KeyCode.CapsLock, "Caps Lock", "caps_lock"),
            new KeyDef(KeyCode.ScrollLock, "Scroll Lock", "scroll_lock"),
            new KeyDef(KeyCode.RightShift, "Right Shift", "right_shift"),
            new KeyDef(KeyCode.LeftShift, "Left Shift", "left_shift"),
            new KeyDef(KeyCode.RightControl, "Right Control", "right_control"),
            new KeyDef(KeyCode.LeftControl, "Left Control", "left_control"),
            new KeyDef(KeyCode.RightAlt, "Right Alt", "right_alt"),
            new KeyDef(KeyCode.LeftAlt, "Left Alt", "left_alt"),
            new KeyDef(KeyCode.RightCommand, "Right Command", "right_command"),
            new KeyDef(KeyCode.LeftCommand, "Left Command", "left_command"),
            new KeyDef(KeyCode.LeftWindows, "Left Windows", "left_windows"),
            new KeyDef(KeyCode.RightWindows, "Right Windows", "right_windows"),
            new KeyDef(KeyCode.AltGr, "Alt Gr", "alt_gr"),
            new KeyDef(KeyCode.Help, "Help", "help"),
            new KeyDef(KeyCode.Print, "Print Screen", "print_screen"),
            new KeyDef(KeyCode.SysReq, "Sys Req", "sys_req"),
            new KeyDef(KeyCode.Break, "Break", "break"),
            new KeyDef(KeyCode.Menu, "Menu", "menu")
        };

        private static readonly Guid s_keyboardGuid = new Guid("00000000-0000-0000-0000-000000000001");
        private readonly KeyCode[] _keyCodes;

        public override Guid deviceInstanceGuid => s_keyboardGuid;

        internal Keyboard()
            : base(0, ControllerType.Keyboard, "Keyboard", "Keyboard", "Keyboard", s_keyboardGuid)
        {
            _keyCodes = new KeyCode[s_keyDefs.Length];
            for (int i = 0; i < s_keyDefs.Length; i++)
            {
                var def = s_keyDefs[i];
                _keyCodes[i] = def.keyCode;
                var ident = new ControllerElementIdentifier(
                    (int)def.keyCode,
                    def.displayName,
                    string.Empty,
                    string.Empty,
                    ControllerElementType.Button,
                    def.glyphKey,
                    string.Empty,
                    string.Empty,
                    def.glyphKey,
                    "controller/keyboard");
                RegisterElement(new Button(this, i, ident));
            }
        }

        public bool GetKey(KeyCode keyCode) => _enabled && Input.GetKey(keyCode);
        public bool GetKeyDown(KeyCode keyCode) => _enabled && Input.GetKeyDown(keyCode);
        public bool GetKeyUp(KeyCode keyCode) => _enabled && Input.GetKeyUp(keyCode);

        public bool GetModifierKey(ModifierKey modifierKey)
        {
            switch (modifierKey)
            {
                case ModifierKey.None: return true;
                case ModifierKey.Control: return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
                case ModifierKey.Alt: return Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
                case ModifierKey.Shift: return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                case ModifierKey.Command: return Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.RightCommand) || Input.GetKey(KeyCode.LeftWindows) || Input.GetKey(KeyCode.RightWindows);
                default: return false;
            }
        }

        public ModifierKeyFlags GetCurrentModifierKeyFlags()
        {
            ModifierKeyFlags f = ModifierKeyFlags.None;
            if (Input.GetKey(KeyCode.LeftControl)) f |= ModifierKeyFlags.LeftControl;
            if (Input.GetKey(KeyCode.RightControl)) f |= ModifierKeyFlags.RightControl;
            if (Input.GetKey(KeyCode.LeftAlt)) f |= ModifierKeyFlags.LeftAlt;
            if (Input.GetKey(KeyCode.RightAlt)) f |= ModifierKeyFlags.RightAlt;
            if (Input.GetKey(KeyCode.LeftShift)) f |= ModifierKeyFlags.LeftShift;
            if (Input.GetKey(KeyCode.RightShift)) f |= ModifierKeyFlags.RightShift;
            if (Input.GetKey(KeyCode.LeftCommand) || Input.GetKey(KeyCode.LeftWindows)) f |= ModifierKeyFlags.LeftCommand;
            if (Input.GetKey(KeyCode.RightCommand) || Input.GetKey(KeyCode.RightWindows)) f |= ModifierKeyFlags.RightCommand;
            return f;
        }

        internal static bool IsModifierKeyCode(KeyCode kc)
        {
            return kc == KeyCode.LeftControl || kc == KeyCode.RightControl ||
                   kc == KeyCode.LeftAlt || kc == KeyCode.RightAlt ||
                   kc == KeyCode.LeftShift || kc == KeyCode.RightShift ||
                   kc == KeyCode.LeftCommand || kc == KeyCode.RightCommand ||
                   kc == KeyCode.LeftWindows || kc == KeyCode.RightWindows;
        }

        internal override void UpdateInput(double now)
        {
            if (!_enabled)
            {
                for (int i = 0; i < _buttons.Count; i++)
                    _buttons[i].UpdateState(false, now);
                return;
            }
            bool anyActive = false;
            for (int i = 0; i < _buttons.Count; i++)
            {
                bool pressed = Input.GetKey(_keyCodes[i]);
                _buttons[i].UpdateState(pressed, now);
                if (pressed) anyActive = true;
            }
            if (anyActive) _lastTimeActive = now;
        }
    }

    public sealed class Mouse : ControllerWithAxes
    {
        private static readonly Guid s_mouseGuid = new Guid("00000000-0000-0000-0000-000000000002");
        private Vector2 _screenPosition;
        private Vector2 _screenPositionPrev;

        public override Guid deviceInstanceGuid => s_mouseGuid;
        public Vector2 screenPosition => _screenPosition;
        public Vector2 screenPositionPrev => _screenPositionPrev;
        public Vector2 screenPositionDelta => _screenPosition - _screenPositionPrev;

        internal Mouse()
            : base(0, ControllerType.Mouse, "Mouse", "Mouse", "Mouse", s_mouseGuid)
        {
            RegisterAxis(new Axis(this, 0, new ControllerElementIdentifier(0, "Mouse Horizontal", "Mouse Right", "Mouse Left", ControllerElementType.Axis, "move/horizontal", "move/right", "move/left", "mouse/x", "controller/mouse")));
            RegisterAxis(new Axis(this, 1, new ControllerElementIdentifier(1, "Mouse Vertical", "Mouse Up", "Mouse Down", ControllerElementType.Axis, "move/vertical", "move/up", "move/down", "mouse/y", "controller/mouse")));
            RegisterAxis(new Axis(this, 2, new ControllerElementIdentifier(2, "Mouse Wheel", "Mouse Wheel Up", "Mouse Wheel Down", ControllerElementType.Axis, "wheel/vertical", "wheel/up", "wheel/down", "mouse/wheel", "controller/mouse")));
            RegisterAxis(new Axis(this, 3, new ControllerElementIdentifier(10, "Mouse Wheel Horizontal", "Mouse Wheel Right", "Mouse Wheel Left", ControllerElementType.Axis, "wheel/horizontal", "wheel/right", "wheel/left", "mouse/wheel_horizontal", "controller/mouse")));

            RegisterElement(new Button(this, 0, new ControllerElementIdentifier(3, "Left Mouse Button", string.Empty, string.Empty, ControllerElementType.Button, "left_button", string.Empty, string.Empty, "mouse/button0", "controller/mouse")));
            RegisterElement(new Button(this, 1, new ControllerElementIdentifier(4, "Right Mouse Button", string.Empty, string.Empty, ControllerElementType.Button, "right_button", string.Empty, string.Empty, "mouse/button1", "controller/mouse")));
            RegisterElement(new Button(this, 2, new ControllerElementIdentifier(5, "Mouse Button 3", string.Empty, string.Empty, ControllerElementType.Button, "middle_button", string.Empty, string.Empty, "mouse/button2", "controller/mouse")));
            RegisterElement(new Button(this, 3, new ControllerElementIdentifier(6, "Mouse Button 4", string.Empty, string.Empty, ControllerElementType.Button, "button_4", string.Empty, string.Empty, "mouse/button3", "controller/mouse")));
            RegisterElement(new Button(this, 4, new ControllerElementIdentifier(7, "Mouse Button 5", string.Empty, string.Empty, ControllerElementType.Button, "button_5", string.Empty, string.Empty, "mouse/button4", "controller/mouse")));
            RegisterElement(new Button(this, 5, new ControllerElementIdentifier(8, "Mouse Button 6", string.Empty, string.Empty, ControllerElementType.Button, "button_6", string.Empty, string.Empty, "mouse/button5", "controller/mouse")));
            RegisterElement(new Button(this, 6, new ControllerElementIdentifier(9, "Mouse Button 7", string.Empty, string.Empty, ControllerElementType.Button, "button_7", string.Empty, string.Empty, "mouse/button6", "controller/mouse")));

            InitCalibrationMap();
            for (int i = 0; i < _calibrationMap.axisCount; i++)
                _calibrationMap.GetAxis(i).deadZone = 0f;

            _screenPosition = Input.mousePosition;
            _screenPositionPrev = _screenPosition;
        }

        internal override void UpdateInput(double now)
        {
            _screenPositionPrev = _screenPosition;
            _screenPosition = Input.mousePosition;

            if (!_enabled)
            {
                for (int i = 0; i < _axes.Count; i++) _axes[i].UpdateState(0f, 0f, now);
                for (int i = 0; i < _buttons.Count; i++) _buttons[i].UpdateState(false, now);
                return;
            }

            float mx = SafeGetAxisRaw("Mouse X");
            float my = SafeGetAxisRaw("Mouse Y");
            Vector2 scroll = Input.mouseScrollDelta;
            float mw = scroll.y != 0f ? scroll.y : SafeGetAxisRaw("Mouse ScrollWheel");
            float mwh = scroll.x;

            _axes[0].UpdateState(mx, mx, now);
            _axes[1].UpdateState(my, my, now);
            _axes[2].UpdateState(mw, mw, now);
            _axes[3].UpdateState(mwh, mwh, now);

            bool anyActive = Mathf.Abs(mw) > 0.01f;
            for (int i = 0; i < _buttons.Count; i++)
            {
                bool pressed = Input.GetMouseButton(i);
                _buttons[i].UpdateState(pressed, now);
                if (pressed) anyActive = true;
            }
            if (anyActive) _lastTimeActive = now;
        }

        private static float SafeGetAxisRaw(string axisName)
        {
            try { return Input.GetAxisRaw(axisName); }
            catch { return 0f; }
        }
    }

    public class Joystick : ControllerWithAxes
    {
        public static readonly Guid GamepadTemplateGuid = new Guid("83b427e4-086f-47f3-bb06-be266abd1ca5");

        private readonly Guid _deviceInstanceGuid;
        private int _unityId;
        private bool _ltSeenNegative;
        private bool _rtSeenNegative;

        public int unityId { get => _unityId; internal set => _unityId = value; }
        public long? systemId => _unityId;
        public override Guid deviceInstanceGuid => _deviceInstanceGuid;
        public bool supportsVibration => false;
        public float vibrationLeftMotor { get; set; }
        public float vibrationRightMotor { get; set; }
        public int vibrationMotorCount => 0;
        public int hatCount => 0;
        public IList<Hat> Hats { get; } = Array.Empty<Hat>();
        public int directionalPadCount => 0;
        public IList<DirectionalPad> DirectionalPads { get; } = Array.Empty<DirectionalPad>();

        internal Joystick(int id, int unityId, string joystickName)
            : base(id, ControllerType.Joystick,
                   string.IsNullOrEmpty(joystickName) ? "Gamepad " + (id + 1) : joystickName,
                   string.IsNullOrEmpty(joystickName) ? "Gamepad" : joystickName,
                   string.IsNullOrEmpty(joystickName) ? "Gamepad_" + id : joystickName,
                   GamepadTemplateGuid)
        {
            _unityId = unityId;
            _deviceInstanceGuid = DeterministicGuid("RewiredJoystick:" + id + ":" + hardwareIdentifier);

            // Standard GamepadTemplate element layout (IDs 0..22 matching MainMenu.unity & DualAnalogGamepad.asset)
            RegisterAxis(new Axis(this, 0, new ControllerElementIdentifier(0, "Left Stick X", "Left Stick Right", "Left Stick Left", ControllerElementType.Axis, "left_stick/horizontal", "left_stick/right", "left_stick/left", "stick1/x", "controller/template/gamepad")));
            RegisterAxis(new Axis(this, 1, new ControllerElementIdentifier(1, "Left Stick Y", "Left Stick Up", "Left Stick Down", ControllerElementType.Axis, "left_stick/vertical", "left_stick/up", "left_stick/down", "stick1/y", "controller/template/gamepad")));
            RegisterAxis(new Axis(this, 2, new ControllerElementIdentifier(2, "Right Stick X", "Right Stick Right", "Right Stick Left", ControllerElementType.Axis, "right_stick/horizontal", "right_stick/right", "right_stick/left", "stick2/x", "controller/template/gamepad")));
            RegisterAxis(new Axis(this, 3, new ControllerElementIdentifier(3, "Right Stick Y", "Right Stick Up", "Right Stick Down", ControllerElementType.Axis, "right_stick/vertical", "right_stick/up", "right_stick/down", "stick2/y", "controller/template/gamepad")));
            RegisterAxis(new Axis(this, 4, new ControllerElementIdentifier(11, "Left Trigger", "Left Trigger", string.Empty, ControllerElementType.Axis, "left_trigger", "left_trigger", string.Empty, "trigger/left", "controller/template/gamepad")));
            RegisterAxis(new Axis(this, 5, new ControllerElementIdentifier(13, "Right Trigger", "Right Trigger", string.Empty, ControllerElementType.Axis, "right_trigger", "right_trigger", string.Empty, "trigger/right", "controller/template/gamepad")));

            RegisterElement(new Button(this, 0, new ControllerElementIdentifier(4, "A", string.Empty, string.Empty, ControllerElementType.Button, "action/bottom_row_1", string.Empty, string.Empty, "action/bottom_row_1", "controller/template/gamepad")));
            RegisterElement(new Button(this, 1, new ControllerElementIdentifier(5, "B", string.Empty, string.Empty, ControllerElementType.Button, "action/bottom_row_2", string.Empty, string.Empty, "action/bottom_row_2", "controller/template/gamepad")));
            RegisterElement(new Button(this, 2, new ControllerElementIdentifier(6, "C", string.Empty, string.Empty, ControllerElementType.Button, "action/bottom_row_3", string.Empty, string.Empty, "action/bottom_row_3", "controller/template/gamepad")));
            RegisterElement(new Button(this, 3, new ControllerElementIdentifier(7, "X", string.Empty, string.Empty, ControllerElementType.Button, "action/top_row_1", string.Empty, string.Empty, "action/top_row_1", "controller/template/gamepad")));
            RegisterElement(new Button(this, 4, new ControllerElementIdentifier(8, "Y", string.Empty, string.Empty, ControllerElementType.Button, "action/top_row_2", string.Empty, string.Empty, "action/top_row_2", "controller/template/gamepad")));
            RegisterElement(new Button(this, 5, new ControllerElementIdentifier(9, "Z", string.Empty, string.Empty, ControllerElementType.Button, "action/top_row_3", string.Empty, string.Empty, "action/top_row_3", "controller/template/gamepad")));
            RegisterElement(new Button(this, 6, new ControllerElementIdentifier(10, "Left Shoulder", string.Empty, string.Empty, ControllerElementType.Button, "left_shoulder", string.Empty, string.Empty, "shoulder/left", "controller/template/gamepad")));
            RegisterElement(new Button(this, 7, new ControllerElementIdentifier(12, "Right Shoulder", string.Empty, string.Empty, ControllerElementType.Button, "right_shoulder", string.Empty, string.Empty, "shoulder/right", "controller/template/gamepad")));
            RegisterElement(new Button(this, 8, new ControllerElementIdentifier(14, "Back", string.Empty, string.Empty, ControllerElementType.Button, "center_button_1", string.Empty, string.Empty, "center/1", "controller/template/gamepad")));
            RegisterElement(new Button(this, 9, new ControllerElementIdentifier(15, "Start", string.Empty, string.Empty, ControllerElementType.Button, "center_button_2", string.Empty, string.Empty, "center/2", "controller/template/gamepad")));
            RegisterElement(new Button(this, 10, new ControllerElementIdentifier(16, "Guide", string.Empty, string.Empty, ControllerElementType.Button, "center_button_3", string.Empty, string.Empty, "center/3", "controller/template/gamepad")));
            RegisterElement(new Button(this, 11, new ControllerElementIdentifier(17, "Left Stick Button", string.Empty, string.Empty, ControllerElementType.Button, "left_stick/button", string.Empty, string.Empty, "stick1/button", "controller/template/gamepad")));
            RegisterElement(new Button(this, 12, new ControllerElementIdentifier(18, "Right Stick Button", string.Empty, string.Empty, ControllerElementType.Button, "right_stick/button", string.Empty, string.Empty, "stick2/button", "controller/template/gamepad")));
            RegisterElement(new Button(this, 13, new ControllerElementIdentifier(19, "D-Pad Up", string.Empty, string.Empty, ControllerElementType.Button, "dpad/up", string.Empty, string.Empty, "dpad/up", "controller/template/gamepad")));
            RegisterElement(new Button(this, 14, new ControllerElementIdentifier(20, "D-Pad Right", string.Empty, string.Empty, ControllerElementType.Button, "dpad/right", string.Empty, string.Empty, "dpad/right", "controller/template/gamepad")));
            RegisterElement(new Button(this, 15, new ControllerElementIdentifier(21, "D-Pad Down", string.Empty, string.Empty, ControllerElementType.Button, "dpad/down", string.Empty, string.Empty, "dpad/down", "controller/template/gamepad")));
            RegisterElement(new Button(this, 16, new ControllerElementIdentifier(22, "D-Pad Left", string.Empty, string.Empty, ControllerElementType.Button, "dpad/left", string.Empty, string.Empty, "dpad/left", "controller/template/gamepad")));

            InitCalibrationMap();
            for (int i = 0; i < _calibrationMap.axisCount; i++)
                _calibrationMap.GetAxis(i).deadZone = 0.15f;
        }

        public JoystickCalibrationMapSaveData GetCalibrationMapSaveData()
        {
            return new JoystickCalibrationMapSaveData(_calibrationMap, ControllerType.Joystick, _hardwareIdentifier);
        }

        public void SetVibration(int motorIndex, float motorLevel) { }
        public void SetVibration(int motorIndex, float motorLevel, float duration) { }
        public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors) { }
        public void SetVibration(float leftMotorLevel, float rightMotorLevel) { }
        public void SetVibration(float leftMotorLevel, float rightMotorLevel, float leftMotorDuration, float rightMotorDuration) { }
        public void StopVibration() { }

        internal override void UpdateInput(double now)
        {
            if (!_enabled || !_isConnected)
            {
                for (int i = 0; i < _axes.Count; i++) _axes[i].UpdateState(0f, 0f, now);
                for (int i = 0; i < _buttons.Count; i++) _buttons[i].UpdateState(false, now);
                return;
            }

            int joyNum = Mathf.Clamp(_unityId + 1, 1, 8);
            bool isLinux = Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor;

            float lx = SafeJoyAxis(joyNum, 1);
            float ly = -SafeJoyAxis(joyNum, 2);
            float rx, ry, lt, rt, dpadX, dpadY;

            if (isLinux)
            {
                rx = SafeJoyAxis(joyNum, 4);
                ry = -SafeJoyAxis(joyNum, 5);
                float ltRaw = SafeJoyAxis(joyNum, 3);
                float rtRaw = SafeJoyAxis(joyNum, 6);
                if (ltRaw < -0.1f) _ltSeenNegative = true;
                if (rtRaw < -0.1f) _rtSeenNegative = true;
                lt = _ltSeenNegative ? Mathf.Clamp01((ltRaw + 1f) * 0.5f) : Mathf.Clamp01(ltRaw);
                rt = _rtSeenNegative ? Mathf.Clamp01((rtRaw + 1f) * 0.5f) : Mathf.Clamp01(rtRaw);
                dpadX = SafeJoyAxis(joyNum, 7);
                dpadY = -SafeJoyAxis(joyNum, 8);
            }
            else
            {
                rx = SafeJoyAxis(joyNum, 4);
                ry = -SafeJoyAxis(joyNum, 5);
                float trig9 = SafeJoyAxis(joyNum, 9);
                float trig10 = SafeJoyAxis(joyNum, 10);
                float shared = SafeJoyAxis(joyNum, 3);
                lt = Mathf.Clamp01(Mathf.Max(trig9, shared > 0f ? shared : 0f));
                rt = Mathf.Clamp01(Mathf.Max(trig10, shared < 0f ? -shared : 0f));
                dpadX = SafeJoyAxis(joyNum, 6);
                dpadY = SafeJoyAxis(joyNum, 7);
            }

            float[] rawAxes = { lx, ly, rx, ry, lt, rt };
            bool anyActive = false;
            for (int i = 0; i < _axes.Count && i < rawAxes.Length; i++)
            {
                float cal = _calibrationMap.GetCalibratedValue(i, rawAxes[i]);
                _axes[i].UpdateState(rawAxes[i], cal, now);
                if (Mathf.Abs(cal) > 0.25f) anyActive = true;
            }

            bool bA = GetJoyButton(joyNum, 0);
            bool bB = GetJoyButton(joyNum, 1);
            bool bX = GetJoyButton(joyNum, 2);
            bool bY = GetJoyButton(joyNum, 3);
            bool bLB = GetJoyButton(joyNum, 4);
            bool bRB = GetJoyButton(joyNum, 5);
            bool bBack = GetJoyButton(joyNum, 6);
            bool bStart = GetJoyButton(joyNum, 7);
            bool bGuide = isLinux && GetJoyButton(joyNum, 8);
            bool bLS = GetJoyButton(joyNum, isLinux ? 9 : 8);
            bool bRS = GetJoyButton(joyNum, isLinux ? 10 : 9);

            bool[] btnStates =
            {
                bA, bB, false, bX, bY, false,
                bLB, bRB, bBack, bStart, bGuide, bLS, bRS,
                dpadY > 0.5f, dpadX > 0.5f, dpadY < -0.5f, dpadX < -0.5f
            };

            for (int i = 0; i < _buttons.Count && i < btnStates.Length; i++)
            {
                _buttons[i].UpdateState(btnStates[i], now);
                if (btnStates[i]) anyActive = true;
            }

            if (anyActive) _lastTimeActive = now;
        }

        private static float SafeJoyAxis(int joyNum, int axisNum)
        {
            try { return Input.GetAxisRaw("Joy" + joyNum + "Axis" + axisNum); }
            catch { return 0f; }
        }

        private static bool GetJoyButton(int joyNum, int buttonIndex)
        {
            if (joyNum < 1 || joyNum > 8 || buttonIndex < 0 || buttonIndex > 19) return false;
            KeyCode baseKey = KeyCode.Joystick1Button0 + (joyNum - 1) * 20 + buttonIndex;
            return Input.GetKey(baseKey);
        }

        private static Guid DeterministicGuid(string seed)
        {
            byte[] bytes = new byte[16];
            int h1 = seed.GetHashCode();
            int h2 = (seed + "_2").GetHashCode();
            int h3 = (seed + "_3").GetHashCode();
            int h4 = (seed + "_4").GetHashCode();
            BitConverter.GetBytes(h1).CopyTo(bytes, 0);
            BitConverter.GetBytes(h2).CopyTo(bytes, 4);
            BitConverter.GetBytes(h3).CopyTo(bytes, 8);
            BitConverter.GetBytes(h4).CopyTo(bytes, 12);
            return new Guid(bytes);
        }
    }

    public sealed class CustomController : ControllerWithAxes
    {
        private readonly Guid _instanceGuid = Guid.NewGuid();
        public override Guid deviceInstanceGuid => _instanceGuid;

        internal CustomController(int id, string name)
            : base(id, ControllerType.Custom, name, name, name, Guid.Empty)
        {
            InitCalibrationMap();
        }

        internal override void UpdateInput(double now) { }
    }

    public abstract class ControllerMap
    {
        private static int s_idCounter;

        protected int _id;
        protected int _sourceMapId;
        protected int _categoryId;
        protected int _layoutId;
        protected string _name = string.Empty;
        protected Guid _hardwareGuid;
        protected bool _enabled = true;
        protected int _playerId = -1;
        protected int _controllerId;
        protected ControllerType _controllerType;
        private double _modifiedTime;
        private bool _isModified;

        protected readonly List<ActionElementMap> _allMaps = new List<ActionElementMap>();
        protected readonly ReadOnlyCollection<ActionElementMap> _allMapsReadOnly;
        protected readonly List<ActionElementMap> _buttonMaps = new List<ActionElementMap>();
        protected readonly ReadOnlyCollection<ActionElementMap> _buttonMapsReadOnly;

        public int id => _id;
        public int sourceMapId { get => _sourceMapId; internal set => _sourceMapId = value; }
        public int categoryId { get => _categoryId; internal set => _categoryId = value; }
        public int layoutId { get => _layoutId; internal set => _layoutId = value; }
        public string name { get => _name ?? string.Empty; internal set => _name = value; }
        public Guid hardwareGuid { get => _hardwareGuid; internal set => _hardwareGuid = value; }
        public bool enabled { get => _enabled; set => _enabled = value; }
        public int playerId { get => _playerId; internal set => _playerId = value; }
        public int controllerId { get => _controllerId; internal set => _controllerId = value; }
        public ControllerType controllerType => _controllerType;
        public Controller controller => ReInput.controllers?.GetController(_controllerType, _controllerId);
        public Player player => _playerId >= 0 ? ReInput.players?.GetPlayer(_playerId) : null;
        public int elementMapCount => _allMaps.Count;
        public int buttonMapCount => _buttonMaps.Count;
        public IList<ActionElementMap> AllMaps => _allMapsReadOnly;
        public IList<ActionElementMap> ElementMaps => _allMapsReadOnly;
        public IList<ActionElementMap> ButtonMaps => _buttonMapsReadOnly;
        public double modifiedTime => _modifiedTime;

        public bool isModified
        {
            get => _isModified;
            set
            {
                _isModified = value;
                if (value) _modifiedTime = ReInput.CurrentTime;
            }
        }

        protected ControllerMap()
        {
            _id = ++s_idCounter;
            _allMapsReadOnly = new ReadOnlyCollection<ActionElementMap>(_allMaps);
            _buttonMapsReadOnly = new ReadOnlyCollection<ActionElementMap>(_buttonMaps);
        }

        protected ControllerMap(ControllerMap source) : this()
        {
            if (source == null) return;
            _sourceMapId = source._sourceMapId;
            _categoryId = source._categoryId;
            _layoutId = source._layoutId;
            _name = source._name;
            _hardwareGuid = source._hardwareGuid;
            _enabled = source._enabled;
            _playerId = source._playerId;
            _controllerId = source._controllerId;
            _controllerType = source._controllerType;
            for (int i = 0; i < source._allMaps.Count; i++)
                AddElementMapInternal(new ActionElementMap(source._allMaps[i]));
        }

        internal void AddElementMapInternal(ActionElementMap aem)
        {
            if (aem == null) return;
            aem.SetControllerMap(this);
            _allMaps.Add(aem);
            if (aem.elementType == ControllerElementType.Button)
                _buttonMaps.Add(aem);
        }

        internal void RebuildButtonMaps()
        {
            _buttonMaps.Clear();
            for (int i = 0; i < _allMaps.Count; i++)
            {
                if (_allMaps[i].elementType == ControllerElementType.Button)
                    _buttonMaps.Add(_allMaps[i]);
            }
        }

        public bool ContainsAction(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && ContainsAction(aid);
        }

        public virtual bool ContainsAction(int actionId)
        {
            for (int i = 0; i < _allMaps.Count; i++)
                if (_allMaps[i].actionId == actionId) return true;
            return false;
        }

        public bool ContainsElementIdentifier(int elementIdentifierId)
        {
            for (int i = 0; i < _allMaps.Count; i++)
                if (_allMaps[i].elementIdentifierId == elementIdentifierId) return true;
            return false;
        }

        public bool ContainsElementMap(ActionElementMap elementMap) => elementMap != null && _allMaps.Contains(elementMap);
        public bool ContainsElementMap(int elementMapId) => GetElementMap(elementMapId) != null;

        public virtual ActionElementMap GetElementMap(int elementMapId)
        {
            for (int i = 0; i < _allMaps.Count; i++)
                if (_allMaps[i].id == elementMapId) return _allMaps[i];
            return null;
        }

        public ActionElementMap[] GetElementMaps() => GetElementMaps(false);

        public ActionElementMap[] GetElementMaps(bool skipDisabledMaps)
        {
            var list = new List<ActionElementMap>();
            GetElementMaps(skipDisabledMaps, list);
            return list.ToArray();
        }

        public int GetElementMaps(List<ActionElementMap> results) => GetElementMaps(false, results);

        public int GetElementMaps(bool skipDisabledMaps, List<ActionElementMap> results)
        {
            if (results == null) return 0;
            int added = 0;
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                if (skipDisabledMaps && !aem.enabled) continue;
                results.Add(aem);
                added++;
            }
            return added;
        }

        public ActionElementMap[] GetElementMapsWithAction(string actionName) => GetElementMapsWithAction(actionName, false);
        public ActionElementMap[] GetElementMapsWithAction(int actionId) => GetElementMapsWithAction(actionId, false);

        public ActionElementMap[] GetElementMapsWithAction(string actionName, bool skipDisabledMaps)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 ? GetElementMapsWithAction(aid, skipDisabledMaps) : Array.Empty<ActionElementMap>();
        }

        public ActionElementMap[] GetElementMapsWithAction(int actionId, bool skipDisabledMaps)
        {
            var list = new List<ActionElementMap>();
            GetElementMapsWithAction(actionId, skipDisabledMaps, list);
            return list.ToArray();
        }

        public int GetElementMapsWithAction(string actionName, List<ActionElementMap> results) => GetElementMapsWithAction(actionName, false, results);
        public int GetElementMapsWithAction(int actionId, List<ActionElementMap> results) => GetElementMapsWithAction(actionId, false, results);

        public int GetElementMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 ? GetElementMapsWithAction(aid, skipDisabledMaps, results) : 0;
        }

        public int GetElementMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
        {
            if (results == null) return 0;
            int added = 0;
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                if (aem.actionId != actionId) continue;
                if (skipDisabledMaps && !aem.enabled) continue;
                results.Add(aem);
                added++;
            }
            return added;
        }

        public IEnumerable<ActionElementMap> ElementMapsWithAction(string actionName) => ElementMapsWithAction(actionName, false);
        public IEnumerable<ActionElementMap> ElementMapsWithAction(int actionId) => ElementMapsWithAction(actionId, false);

        public IEnumerable<ActionElementMap> ElementMapsWithAction(string actionName, bool skipDisabledMaps)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            if (aid < 0) yield break;
            foreach (var aem in ElementMapsWithAction(aid, skipDisabledMaps))
                yield return aem;
        }

        public IEnumerable<ActionElementMap> ElementMapsWithAction(int actionId, bool skipDisabledMaps)
        {
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                if (aem.actionId != actionId) continue;
                if (skipDisabledMaps && !aem.enabled) continue;
                yield return aem;
            }
        }

        public virtual ActionElementMap GetFirstElementMapWithAction(int actionId) => GetFirstElementMapWithAction(actionId, false);
        public virtual ActionElementMap GetFirstElementMapWithAction(string actionName) => GetFirstElementMapWithAction(actionName, false);

        public ActionElementMap GetFirstElementMapWithAction(string actionName, bool skipDisabledMaps)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 ? GetFirstElementMapWithAction(aid, skipDisabledMaps) : null;
        }

        public virtual ActionElementMap GetFirstElementMapWithAction(int actionId, bool skipDisabledMaps)
        {
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                if (aem.actionId != actionId) continue;
                if (skipDisabledMaps && !aem.enabled) continue;
                return aem;
            }
            return null;
        }

        public bool ReplaceOrCreateElementMap(ElementAssignment elementAssignment) => ReplaceOrCreateElementMap(elementAssignment, out _);

        public bool ReplaceOrCreateElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
        {
            if (elementAssignment.elementMapId >= 0 && ContainsElementMap(elementAssignment.elementMapId))
                return ReplaceElementMap(elementAssignment, out result);
            return CreateElementMap(elementAssignment, out result);
        }

        public bool CreateElementMap(ElementAssignment elementAssignment) => CreateElementMap(elementAssignment, out _);

        public bool CreateElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
        {
            if (elementAssignment.type == ElementAssignmentType.KeyboardKey || _controllerType == ControllerType.Keyboard)
            {
                return CreateElementMap(elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.keyboardKey, elementAssignment.modifierKeyFlags, out result);
            }
            var elemType = elementAssignment.type == ElementAssignmentType.FullAxis || elementAssignment.type == ElementAssignmentType.SplitAxis
                ? ControllerElementType.Axis
                : ControllerElementType.Button;
            return CreateElementMap(elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.elementIdentifierId, elemType, elementAssignment.axisRange, elementAssignment.invert, out result);
        }

        public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3)
            => CreateElementMap(actionId, axisContribution, keyCode, modifierKey1, modifierKey2, modifierKey3, out _);

        public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3, out ActionElementMap result)
        {
            var aem = new ActionElementMap(actionId, ControllerElementType.Button, axisContribution, (KeyboardKeyCode)(int)keyCode, modifierKey1, modifierKey2, modifierKey3);
            AddElementMapInternal(aem);
            isModified = true;
            result = aem;
            return true;
        }

        public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags)
            => CreateElementMap(actionId, axisContribution, keyCode, modifierKeyFlags, out _);

        public bool CreateElementMap(int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags, out ActionElementMap result)
        {
            ActionElementMap.FlagsToModifierKeys(modifierKeyFlags, out var m1, out var m2, out var m3);
            return CreateElementMap(actionId, axisContribution, keyCode, m1, m2, m3, out result);
        }

        public bool CreateElementMap(int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert)
            => CreateElementMap(actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out _);

        public virtual bool CreateElementMap(int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
        {
            var aem = new ActionElementMap(actionId, elementType, elementIdentifierId, axisContribution, axisRange, invert);
            AddElementMapInternal(aem);
            isModified = true;
            result = aem;
            return true;
        }

        public bool ReplaceElementMap(ElementAssignment elementAssignment) => ReplaceElementMap(elementAssignment, out _);

        public bool ReplaceElementMap(ElementAssignment elementAssignment, out ActionElementMap result)
        {
            if (elementAssignment.type == ElementAssignmentType.KeyboardKey || _controllerType == ControllerType.Keyboard)
            {
                return ReplaceElementMap(elementAssignment.elementMapId, elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.keyboardKey, elementAssignment.modifierKeyFlags, out result);
            }
            var elemType = elementAssignment.type == ElementAssignmentType.FullAxis || elementAssignment.type == ElementAssignmentType.SplitAxis
                ? ControllerElementType.Axis
                : ControllerElementType.Button;
            return ReplaceElementMap(elementAssignment.elementMapId, elementAssignment.actionId, elementAssignment.axisContribution, elementAssignment.elementIdentifierId, elemType, elementAssignment.axisRange, elementAssignment.invert, out result);
        }

        public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3)
            => ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, modifierKey1, modifierKey2, modifierKey3, out _);

        public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKey modifierKey1, ModifierKey modifierKey2, ModifierKey modifierKey3, out ActionElementMap result)
        {
            var existing = GetElementMap(elementMapId);
            if (existing == null)
            {
                result = null;
                return false;
            }
            existing._actionId = actionId;
            existing._elementType = ControllerElementType.Button;
            existing._axisContribution = axisContribution;
            existing._axisRange = AxisRange.Full;
            existing._invert = false;
            existing._keyboardKeyCode = (KeyboardKeyCode)(int)keyCode;
            existing._elementIdentifierId = (int)keyCode;
            existing._modifierKey1 = modifierKey1;
            existing._modifierKey2 = modifierKey2;
            existing._modifierKey3 = modifierKey3;
            existing.MarkModified();
            RebuildButtonMaps();
            isModified = true;
            result = existing;
            return true;
        }

        public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags)
            => ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, modifierKeyFlags, out _);

        public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, KeyCode keyCode, ModifierKeyFlags modifierKeyFlags, out ActionElementMap result)
        {
            ActionElementMap.FlagsToModifierKeys(modifierKeyFlags, out var m1, out var m2, out var m3);
            return ReplaceElementMap(elementMapId, actionId, axisContribution, keyCode, m1, m2, m3, out result);
        }

        public bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert)
            => ReplaceElementMap(elementMapId, actionId, axisContribution, elementIdentifierId, elementType, axisRange, invert, out _);

        public virtual bool ReplaceElementMap(int elementMapId, int actionId, Pole axisContribution, int elementIdentifierId, ControllerElementType elementType, AxisRange axisRange, bool invert, out ActionElementMap result)
        {
            var existing = GetElementMap(elementMapId);
            if (existing == null)
            {
                result = null;
                return false;
            }
            existing._actionId = actionId;
            existing._elementType = elementType;
            existing._elementIdentifierId = elementIdentifierId;
            existing._axisContribution = axisContribution;
            existing._axisRange = axisRange;
            existing._invert = invert;
            existing._keyboardKeyCode = KeyboardKeyCode.None;
            existing._modifierKey1 = ModifierKey.None;
            existing._modifierKey2 = ModifierKey.None;
            existing._modifierKey3 = ModifierKey.None;
            existing.MarkModified();
            RebuildButtonMaps();
            isModified = true;
            result = existing;
            return true;
        }

        public virtual bool DeleteElementMap(int elementMapId)
        {
            for (int i = 0; i < _allMaps.Count; i++)
            {
                if (_allMaps[i].id == elementMapId)
                {
                    var removed = _allMaps[i];
                    _allMaps.RemoveAt(i);
                    _buttonMaps.Remove(removed);
                    isModified = true;
                    return true;
                }
            }
            return false;
        }

        public virtual bool DeleteElementMapsWithAction(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && DeleteElementMapsWithAction(aid);
        }

        public virtual bool DeleteElementMapsWithAction(int actionId)
        {
            int removed = _allMaps.RemoveAll(m => m.actionId == actionId);
            if (removed > 0)
            {
                RebuildButtonMaps();
                isModified = true;
                return true;
            }
            return false;
        }

        public virtual void ClearElementMaps()
        {
            _allMaps.Clear();
            _buttonMaps.Clear();
            isModified = true;
        }

        public int SetAllElementMapsEnabled(bool state)
        {
            for (int i = 0; i < _allMaps.Count; i++) _allMaps[i].enabled = state;
            return _allMaps.Count;
        }

        public bool DoesElementAssignmentConflict(ControllerMap controllerMap) => DoesElementAssignmentConflict(controllerMap, false);
        public bool DoesElementAssignmentConflict(ActionElementMap actionElementMap) => DoesElementAssignmentConflict(actionElementMap, false);
        public bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck) => DoesElementAssignmentConflict(conflictCheck, false);

        public virtual bool DoesElementAssignmentConflict(ControllerMap controllerMap, bool skipDisabledMaps)
        {
            if (controllerMap == null) return false;
            for (int i = 0; i < controllerMap._allMaps.Count; i++)
            {
                if (skipDisabledMaps && !controllerMap._allMaps[i].enabled) continue;
                if (DoesElementAssignmentConflict(controllerMap._allMaps[i], skipDisabledMaps))
                    return true;
            }
            return false;
        }

        public virtual bool DoesElementAssignmentConflict(ActionElementMap actionElementMap, bool skipDisabledMaps)
        {
            if (actionElementMap == null) return false;
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var existing = _allMaps[i];
                if (skipDisabledMaps && !existing.enabled) continue;
                if (existing.CheckForAssignmentConflict(actionElementMap)) return true;
            }
            return false;
        }

        public virtual bool DoesElementAssignmentConflict(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps)
        {
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var existing = _allMaps[i];
                if (skipDisabledMaps && !existing.enabled) continue;
                if (conflictCheck.elementMapId >= 0 && existing.id == conflictCheck.elementMapId) continue;
                if (_controllerType == ControllerType.Keyboard)
                {
                    if (existing.keyCode == conflictCheck.keyCode && existing.modifierKeyFlags == conflictCheck.modifierKeyFlags)
                        return true;
                }
                else
                {
                    if (existing.elementIdentifierId == conflictCheck.elementIdentifierId)
                    {
                        if (existing.elementType != ControllerElementType.Axis ||
                            conflictCheck.elementType != ControllerElementType.Axis ||
                            existing.axisRange == AxisRange.Full ||
                            conflictCheck.axisRange == AxisRange.Full ||
                            existing.axisRange == conflictCheck.axisRange)
                            return true;
                    }
                }
            }
            return false;
        }

        public int RemoveElementAssignmentConflicts(ElementAssignmentConflictCheck conflictCheck, bool skipDisabledMaps = false)
        {
            int count = 0;
            for (int i = _allMaps.Count - 1; i >= 0; i--)
            {
                var existing = _allMaps[i];
                if (skipDisabledMaps && !existing.enabled) continue;
                if (conflictCheck.elementMapId >= 0 && existing.id == conflictCheck.elementMapId) continue;
                bool conflict = _controllerType == ControllerType.Keyboard
                    ? (existing.keyCode == conflictCheck.keyCode && existing.modifierKeyFlags == conflictCheck.modifierKeyFlags)
                    : (existing.elementIdentifierId == conflictCheck.elementIdentifierId &&
                       (existing.elementType != ControllerElementType.Axis ||
                        conflictCheck.elementType != ControllerElementType.Axis ||
                        existing.axisRange == AxisRange.Full ||
                        conflictCheck.axisRange == AxisRange.Full ||
                        existing.axisRange == conflictCheck.axisRange));
                if (conflict)
                {
                    _allMaps.RemoveAt(i);
                    count++;
                }
            }
            if (count > 0)
            {
                RebuildButtonMaps();
                isModified = true;
            }
            return count;
        }

        public string ToJsonString()
        {
            var mapsList = new List<Dictionary<string, object>>(_allMaps.Count);
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                mapsList.Add(new Dictionary<string, object>
                {
                    ["actionCategoryId"] = aem._actionCategoryId,
                    ["actionId"] = aem._actionId,
                    ["elementType"] = (int)aem._elementType,
                    ["elementIdentifierId"] = aem._elementIdentifierId,
                    ["axisRange"] = (int)aem._axisRange,
                    ["invert"] = aem._invert,
                    ["axisContribution"] = (int)aem._axisContribution,
                    ["keyboardKeyCode"] = (int)aem._keyboardKeyCode,
                    ["modifierKey1"] = (int)aem._modifierKey1,
                    ["modifierKey2"] = (int)aem._modifierKey2,
                    ["modifierKey3"] = (int)aem._modifierKey3,
                    ["enabled"] = aem._enabled
                });
            }
            var root = new Dictionary<string, object>
            {
                ["sourceMapId"] = _sourceMapId,
                ["categoryId"] = _categoryId,
                ["layoutId"] = _layoutId,
                ["name"] = _name ?? string.Empty,
                ["hardwareGuid"] = _hardwareGuid.ToString(),
                ["enabled"] = _enabled,
                ["controllerType"] = (int)_controllerType,
                ["actionElementMaps"] = mapsList
            };
            return JsonWriter.ToJson(root);
        }

        public string ToXmlString()
        {
            var sb = new StringBuilder();
            var inv = CultureInfo.InvariantCulture;
            string rootTag = _controllerType.ToString() + "Map";
            sb.Append('<').Append(rootTag).Append('>');
            sb.Append("<sourceMapId>").Append(_sourceMapId.ToString(inv)).Append("</sourceMapId>");
            sb.Append("<categoryId>").Append(_categoryId.ToString(inv)).Append("</categoryId>");
            sb.Append("<layoutId>").Append(_layoutId.ToString(inv)).Append("</layoutId>");
            sb.Append("<name>").Append(InputBehavior.XmlEscape(_name)).Append("</name>");
            sb.Append("<hardwareGuid>").Append(_hardwareGuid.ToString()).Append("</hardwareGuid>");
            sb.Append("<enabled>").Append(_enabled ? "true" : "false").Append("</enabled>");
            sb.Append("<actionElementMaps>");
            for (int i = 0; i < _allMaps.Count; i++)
            {
                var aem = _allMaps[i];
                sb.Append("<ActionElementMap>");
                sb.Append("<actionCategoryId>").Append(aem._actionCategoryId.ToString(inv)).Append("</actionCategoryId>");
                sb.Append("<actionId>").Append(aem._actionId.ToString(inv)).Append("</actionId>");
                sb.Append("<elementType>").Append(((int)aem._elementType).ToString(inv)).Append("</elementType>");
                sb.Append("<elementIdentifierId>").Append(aem._elementIdentifierId.ToString(inv)).Append("</elementIdentifierId>");
                sb.Append("<axisRange>").Append(((int)aem._axisRange).ToString(inv)).Append("</axisRange>");
                sb.Append("<invert>").Append(aem._invert ? "true" : "false").Append("</invert>");
                sb.Append("<axisContribution>").Append(((int)aem._axisContribution).ToString(inv)).Append("</axisContribution>");
                sb.Append("<keyboardKeyCode>").Append(((int)aem._keyboardKeyCode).ToString(inv)).Append("</keyboardKeyCode>");
                sb.Append("<modifierKey1>").Append(((int)aem._modifierKey1).ToString(inv)).Append("</modifierKey1>");
                sb.Append("<modifierKey2>").Append(((int)aem._modifierKey2).ToString(inv)).Append("</modifierKey2>");
                sb.Append("<modifierKey3>").Append(((int)aem._modifierKey3).ToString(inv)).Append("</modifierKey3>");
                sb.Append("<enabled>").Append(aem._enabled ? "true" : "false").Append("</enabled>");
                sb.Append("</ActionElementMap>");
            }
            sb.Append("</actionElementMaps></").Append(rootTag).Append('>');
            return sb.ToString();
        }

        public static ControllerMap Create(Controller controller, int categoryId, int layoutId)
        {
            if (controller == null) return null;
            ControllerMap map = CreateByType(controller.type);
            if (map == null) return null;
            map._categoryId = categoryId;
            map._layoutId = layoutId;
            map._controllerId = controller.id;
            map._hardwareGuid = controller.hardwareTypeGuid;
            return map;
        }

        internal static ControllerMap CreateByType(ControllerType controllerType)
        {
            switch (controllerType)
            {
                case ControllerType.Keyboard: return new KeyboardMap();
                case ControllerType.Mouse: return new MouseMap();
                case ControllerType.Joystick: return new JoystickMap();
                case ControllerType.Custom: return new CustomControllerMap();
                default: return null;
            }
        }

        public static ControllerMap CreateFromJson(ControllerType controllerType, string jsonString)
        {
            if (string.IsNullOrEmpty(jsonString)) return null;
            try
            {
                var root = JsonParser.FromJson<Dictionary<string, object>>(jsonString);
                if (root == null) return null;
                var map = CreateByType(controllerType);
                if (map == null) return null;
                var inv = CultureInfo.InvariantCulture;
                if (root.TryGetValue("sourceMapId", out var v)) map._sourceMapId = Convert.ToInt32(v, inv);
                if (root.TryGetValue("categoryId", out v)) map._categoryId = Convert.ToInt32(v, inv);
                if (root.TryGetValue("layoutId", out v)) map._layoutId = Convert.ToInt32(v, inv);
                if (root.TryGetValue("name", out v) && v != null) map._name = v.ToString();
                if (root.TryGetValue("hardwareGuid", out v) && v != null && Guid.TryParse(v.ToString(), out var g)) map._hardwareGuid = g;
                if (root.TryGetValue("enabled", out v)) map._enabled = Convert.ToBoolean(v, inv);

                object aemsObj = null;
                if (!root.TryGetValue("actionElementMaps", out aemsObj))
                    root.TryGetValue("buttonMaps", out aemsObj);
                if (aemsObj is IList<object> list)
                {
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] is Dictionary<string, object> d)
                            map.AddElementMapInternal(ParseActionElementMapFromDict(d, controllerType));
                    }
                }
                return map;
            }
            catch
            {
                return null;
            }
        }

        public static ControllerMap CreateFromXml(ControllerType controllerType, string xmlString)
        {
            if (string.IsNullOrEmpty(xmlString)) return null;
            try
            {
                var doc = new XmlDocument();
                doc.LoadXml(xmlString);
                var root = doc.DocumentElement;
                if (root == null) return null;
                var map = CreateByType(controllerType);
                if (map == null) return null;
                var inv = CultureInfo.InvariantCulture;
                foreach (XmlNode child in root.ChildNodes)
                {
                    if (child.NodeType != XmlNodeType.Element) continue;
                    string t = child.InnerText;
                    switch (child.Name)
                    {
                        case "sourceMapId": int.TryParse(t, NumberStyles.Integer, inv, out map._sourceMapId); break;
                        case "categoryId": int.TryParse(t, NumberStyles.Integer, inv, out map._categoryId); break;
                        case "layoutId": int.TryParse(t, NumberStyles.Integer, inv, out map._layoutId); break;
                        case "name": map._name = t; break;
                        case "hardwareGuid": if (Guid.TryParse(t, out var g)) map._hardwareGuid = g; break;
                        case "enabled": bool.TryParse(t, out map._enabled); break;
                    }
                }
                var aemNodes = doc.SelectNodes("//ActionElementMap");
                if (aemNodes != null)
                {
                    for (int i = 0; i < aemNodes.Count; i++)
                        map.AddElementMapInternal(ParseActionElementMapFromXml(aemNodes[i], controllerType));
                }
                return map;
            }
            catch
            {
                return null;
            }
        }

        private static ActionElementMap ParseActionElementMapFromDict(Dictionary<string, object> d, ControllerType ct)
        {
            var inv = CultureInfo.InvariantCulture;
            var aem = new ActionElementMap();
            if (d.TryGetValue("actionCategoryId", out var v)) aem._actionCategoryId = Convert.ToInt32(v, inv);
            if (d.TryGetValue("actionId", out v)) aem._actionId = Convert.ToInt32(v, inv);
            if (d.TryGetValue("elementType", out v)) aem._elementType = (ControllerElementType)Convert.ToInt32(v, inv);
            if (d.TryGetValue("elementIdentifierId", out v)) aem._elementIdentifierId = Convert.ToInt32(v, inv);
            if (d.TryGetValue("axisRange", out v)) aem._axisRange = (AxisRange)Convert.ToInt32(v, inv);
            if (d.TryGetValue("invert", out v)) aem._invert = Convert.ToBoolean(v, inv);
            if (d.TryGetValue("axisContribution", out v)) aem._axisContribution = (Pole)Convert.ToInt32(v, inv);
            if (d.TryGetValue("keyboardKeyCode", out v)) aem._keyboardKeyCode = (KeyboardKeyCode)Convert.ToInt32(v, inv);
            else if (d.TryGetValue("keyCode", out v)) aem._keyboardKeyCode = (KeyboardKeyCode)Convert.ToInt32(v, inv);
            if (d.TryGetValue("modifierKey1", out v)) aem._modifierKey1 = (ModifierKey)Convert.ToInt32(v, inv);
            if (d.TryGetValue("modifierKey2", out v)) aem._modifierKey2 = (ModifierKey)Convert.ToInt32(v, inv);
            if (d.TryGetValue("modifierKey3", out v)) aem._modifierKey3 = (ModifierKey)Convert.ToInt32(v, inv);
            if (d.TryGetValue("enabled", out v)) aem._enabled = Convert.ToBoolean(v, inv);
            if (ct == ControllerType.Keyboard && aem._keyboardKeyCode != KeyboardKeyCode.None)
                aem._elementIdentifierId = (int)aem._keyboardKeyCode;
            return aem;
        }

        private static ActionElementMap ParseActionElementMapFromXml(XmlNode node, ControllerType ct)
        {
            var inv = CultureInfo.InvariantCulture;
            var aem = new ActionElementMap();
            foreach (XmlNode c in node.ChildNodes)
            {
                if (c.NodeType != XmlNodeType.Element) continue;
                string t = c.InnerText;
                switch (c.Name)
                {
                    case "actionCategoryId": int.TryParse(t, NumberStyles.Integer, inv, out aem._actionCategoryId); break;
                    case "actionId": int.TryParse(t, NumberStyles.Integer, inv, out aem._actionId); break;
                    case "elementType": if (int.TryParse(t, NumberStyles.Integer, inv, out int et)) aem._elementType = (ControllerElementType)et; break;
                    case "elementIdentifierId": int.TryParse(t, NumberStyles.Integer, inv, out aem._elementIdentifierId); break;
                    case "axisRange": if (int.TryParse(t, NumberStyles.Integer, inv, out int ar)) aem._axisRange = (AxisRange)ar; break;
                    case "invert": bool.TryParse(t, out aem._invert); break;
                    case "axisContribution": if (int.TryParse(t, NumberStyles.Integer, inv, out int ac)) aem._axisContribution = (Pole)ac; break;
                    case "keyboardKeyCode":
                    case "keyCode": if (int.TryParse(t, NumberStyles.Integer, inv, out int kc)) aem._keyboardKeyCode = (KeyboardKeyCode)kc; break;
                    case "modifierKey1": if (int.TryParse(t, NumberStyles.Integer, inv, out int m1)) aem._modifierKey1 = (ModifierKey)m1; break;
                    case "modifierKey2": if (int.TryParse(t, NumberStyles.Integer, inv, out int m2)) aem._modifierKey2 = (ModifierKey)m2; break;
                    case "modifierKey3": if (int.TryParse(t, NumberStyles.Integer, inv, out int m3)) aem._modifierKey3 = (ModifierKey)m3; break;
                    case "enabled": bool.TryParse(t, out aem._enabled); break;
                }
            }
            if (ct == ControllerType.Keyboard && aem._keyboardKeyCode != KeyboardKeyCode.None)
                aem._elementIdentifierId = (int)aem._keyboardKeyCode;
            return aem;
        }
    }

    public sealed class KeyboardMap : ControllerMap
    {
        public KeyboardMap() { _controllerType = ControllerType.Keyboard; }
        public KeyboardMap(KeyboardMap source) : base(source) { _controllerType = ControllerType.Keyboard; }
    }

    public sealed class MouseMap : ControllerMap
    {
        public MouseMap() { _controllerType = ControllerType.Mouse; }
        public MouseMap(MouseMap source) : base(source) { _controllerType = ControllerType.Mouse; }
    }

    public sealed class JoystickMap : ControllerMap
    {
        public JoystickMap() { _controllerType = ControllerType.Joystick; }
        public JoystickMap(JoystickMap source) : base(source) { _controllerType = ControllerType.Joystick; }
    }

    public sealed class CustomControllerMap : ControllerMap
    {
        public CustomControllerMap() { _controllerType = ControllerType.Custom; }
        public CustomControllerMap(CustomControllerMap source) : base(source) { _controllerType = ControllerType.Custom; }
    }

    public sealed class ControllerTemplateMap
    {
        public int categoryId { get; internal set; }
        public int layoutId { get; internal set; }
        public Guid templateTypeGuid { get; internal set; }
    }

    public abstract class ControllerMapSaveData
    {
        protected Controller _controller;
        protected ControllerMap _map;

        public ControllerMap map => _map;
        public int categoryId => _map != null ? _map.categoryId : -1;
        public int layoutId => _map != null ? _map.layoutId : -1;
        public Type mapType => _map?.GetType();
        public string mapTypeString => _map != null ? _map.GetType().Name : string.Empty;
        public Controller controller => _controller;
        public ControllerType controllerType => _controller != null ? _controller.type : (_map != null ? _map.controllerType : ControllerType.Joystick);
        public string controllerHardwareIdentifier => _controller != null ? _controller.hardwareIdentifier : string.Empty;

        public T GetMap<T>() where T : ControllerMap => _map as T;

        protected ControllerMapSaveData() { }

        internal ControllerMapSaveData(Controller controller, ControllerMap map)
        {
            _controller = controller;
            _map = map;
        }
    }

    public sealed class KeyboardMapSaveData : ControllerMapSaveData
    {
        public KeyboardMap keyboardMap => _map as KeyboardMap;

        public KeyboardMapSaveData() { }
        internal KeyboardMapSaveData(Keyboard controller, KeyboardMap map) : base(controller, map) { }
    }

    public sealed class MouseMapSaveData : ControllerMapSaveData
    {
        public MouseMap mouseMap => _map as MouseMap;

        public MouseMapSaveData() { }
        internal MouseMapSaveData(Mouse controller, MouseMap map) : base(controller, map) { }
    }

    public sealed class JoystickMapSaveData : ControllerMapSaveData
    {
        public JoystickMap joystickMap => _map as JoystickMap;

        public JoystickMapSaveData() { }
        internal JoystickMapSaveData(Joystick controller, JoystickMap map) : base(controller, map) { }
    }

    public sealed class CustomControllerMapSaveData : ControllerMapSaveData
    {
        public CustomControllerMap customControllerMap => _map as CustomControllerMap;

        public CustomControllerMapSaveData() { }
        internal CustomControllerMapSaveData(CustomController controller, CustomControllerMap map) : base(controller, map) { }
    }

    public struct PlayerSaveData
    {
        public JoystickMapSaveData[] joystickMapSaveData { get; internal set; }
        public KeyboardMapSaveData[] keyboardMapSaveData { get; internal set; }
        public MouseMapSaveData[] mouseMapSaveData { get; internal set; }
        public CustomControllerMapSaveData[] customControllerMapSaveData { get; internal set; }
        public InputBehavior[] inputBehaviors { get; internal set; }

        public int joystickMapCount => joystickMapSaveData != null ? joystickMapSaveData.Length : 0;
        public int keyboardMapCount => keyboardMapSaveData != null ? keyboardMapSaveData.Length : 0;
        public int mouseMapCount => mouseMapSaveData != null ? mouseMapSaveData.Length : 0;
        public int customControllerMapCount => customControllerMapSaveData != null ? customControllerMapSaveData.Length : 0;
        public int inputBehaviorCount => inputBehaviors != null ? inputBehaviors.Length : 0;

        public IEnumerable<ControllerMapSaveData> AllControllerMapSaveData
        {
            get
            {
                if (joystickMapSaveData != null)
                    for (int i = 0; i < joystickMapSaveData.Length; i++) yield return joystickMapSaveData[i];
                if (keyboardMapSaveData != null)
                    for (int i = 0; i < keyboardMapSaveData.Length; i++) yield return keyboardMapSaveData[i];
                if (mouseMapSaveData != null)
                    for (int i = 0; i < mouseMapSaveData.Length; i++) yield return mouseMapSaveData[i];
                if (customControllerMapSaveData != null)
                    for (int i = 0; i < customControllerMapSaveData.Length; i++) yield return customControllerMapSaveData[i];
            }
        }
    }

    public sealed class ControllerMapLayoutManager
    {
        public sealed class RuleSet
        {
            public bool enabled { get; set; } = true;
            public string tag { get; set; } = string.Empty;
        }

        public bool enabled { get; set; } = true;
        public bool loadFromUserDataStore { get; set; } = true;
        public List<RuleSet> ruleSets { get; set; } = new List<RuleSet>();

        public void Apply() { }
        public void LoadDefaults() { }
        public string ToXmlString() => "<ControllerMapLayoutManager />";
        public string ToJsonString() => "{}";
        public bool ImportXml(string xmlString) => true;
        public bool ImportJson(string jsonString) => true;
    }

    public sealed class ControllerMapEnabler
    {
        public sealed class RuleSet
        {
            public bool enabled { get; set; } = true;
            public string tag { get; set; } = string.Empty;
        }

        public bool enabled { get; set; } = true;
        public List<RuleSet> ruleSets { get; set; } = new List<RuleSet>();

        public void Apply() { }
        public void LoadDefaults() { }
    }

    public abstract class ControllerTemplate : IControllerTemplate
    {
        private readonly Controller _controller;
        private readonly string _name = string.Empty;
        private readonly Guid _typeGuid = Guid.Empty;
        private readonly List<IControllerTemplateElement> _elements = new List<IControllerTemplateElement>();

        protected ControllerTemplate(object payload)
        {
            if (payload is Controller c)
                _controller = c;
        }

        protected IControllerTemplateElement GetElement(int id)
        {
            for (int i = 0; i < _elements.Count; i++)
                if (_elements[i].id == id) return _elements[i];
            return null;
        }

        protected T GetElement<T>(int id)
        {
            var e = GetElement(id);
            return e is T t ? t : default;
        }

        Controller IControllerTemplate.controller => _controller;
        string IControllerTemplate.name => _name;
        Guid IControllerTemplate.typeGuid => _typeGuid;
        IList<IControllerTemplateElement> IControllerTemplate.elements => _elements;
        int IControllerTemplate.elementCount => _elements.Count;
        IControllerTemplateElement IControllerTemplate.GetElement(int id) => GetElement(id);
        T IControllerTemplate.GetElement<T>(int id) => GetElement<T>(id);
        int IControllerTemplate.GetElementTargets(ControllerElementTarget target, IList<ControllerTemplateElementTarget> results) => 0;
    }

    public sealed class Player
    {
        private struct ActionState
        {
            public float value;
            public float valuePrev;
            public bool button;
            public bool buttonPrev;
            public bool negButton;
            public bool negButtonPrev;
            public double timePressed;
            public double timeUnpressed;
        }

        public sealed class ControllerHelper
        {
            public sealed class ConflictCheckingHelper { }
            public sealed class PollingHelper { }

            public sealed class MapHelper
            {
                private readonly Player _player;
                private readonly ControllerHelper _controllers;
                private readonly List<KeyboardMap> _keyboardMaps = new List<KeyboardMap>();
                private readonly List<MouseMap> _mouseMaps = new List<MouseMap>();
                private readonly Dictionary<int, List<JoystickMap>> _joystickMaps = new Dictionary<int, List<JoystickMap>>();
                private readonly Dictionary<int, List<CustomControllerMap>> _customMaps = new Dictionary<int, List<CustomControllerMap>>();
                private readonly List<InputBehavior> _inputBehaviors = new List<InputBehavior>();

                public ControllerMapLayoutManager layoutManager { get; } = new ControllerMapLayoutManager();
                public ControllerMapEnabler mapEnabler { get; } = new ControllerMapEnabler();
                public IList<InputBehavior> InputBehaviors => _inputBehaviors;

                internal MapHelper(Player player, ControllerHelper controllers)
                {
                    _player = player;
                    _controllers = controllers;
                }

                internal void SetInputBehaviors(IList<InputBehavior> source)
                {
                    _inputBehaviors.Clear();
                    if (source == null) return;
                    for (int i = 0; i < source.Count; i++)
                    {
                        if (source[i] != null)
                            _inputBehaviors.Add(source[i].Clone());
                    }
                }

                public InputBehavior GetInputBehavior(int behaviorId)
                {
                    for (int i = 0; i < _inputBehaviors.Count; i++)
                        if (_inputBehaviors[i].id == behaviorId) return _inputBehaviors[i];
                    return _inputBehaviors.Count > 0 ? _inputBehaviors[0] : null;
                }

                public InputBehavior GetInputBehavior(string behaviorName)
                {
                    for (int i = 0; i < _inputBehaviors.Count; i++)
                        if (_inputBehaviors[i].name == behaviorName) return _inputBehaviors[i];
                    return null;
                }

                public void AddMap<T>(int controllerId, ControllerMap map) where T : Controller
                    => AddMap(GetControllerTypeFromGeneric<T>(), controllerId, map);

                public void AddMap<T>(int controllerId, ControllerMap map, bool startEnabled) where T : Controller
                    => AddMap(GetControllerTypeFromGeneric<T>(), controllerId, map, startEnabled);

                public void AddMap(Controller controller, ControllerMap map)
                {
                    if (controller == null || map == null) return;
                    AddMap(controller.type, controller.id, map);
                }

                public void AddMap(Controller controller, ControllerMap map, bool startEnabled)
                {
                    if (controller == null || map == null) return;
                    AddMap(controller.type, controller.id, map, startEnabled);
                }

                public void AddMap(ControllerType controllerType, int controllerId, ControllerMap map)
                {
                    if (map == null) return;
                    AddMapInternal(controllerType, controllerId, map, map.enabled);
                }

                public void AddMap(ControllerType controllerType, int controllerId, ControllerMap map, bool startEnabled)
                {
                    if (map == null) return;
                    AddMapInternal(controllerType, controllerId, map, startEnabled);
                }

                private void AddMapInternal(ControllerType controllerType, int controllerId, ControllerMap map, bool startEnabled)
                {
                    map.playerId = _player.id;
                    map.controllerId = controllerId;
                    map.enabled = startEnabled;
                    switch (controllerType)
                    {
                        case ControllerType.Keyboard:
                            if (map is KeyboardMap km)
                            {
                                _keyboardMaps.RemoveAll(m => m.categoryId == km.categoryId && m.layoutId == km.layoutId);
                                _keyboardMaps.Add(km);
                            }
                            break;
                        case ControllerType.Mouse:
                            if (map is MouseMap mm)
                            {
                                _mouseMaps.RemoveAll(m => m.categoryId == mm.categoryId && m.layoutId == mm.layoutId);
                                _mouseMaps.Add(mm);
                            }
                            break;
                        case ControllerType.Joystick:
                            if (map is JoystickMap jm)
                            {
                                if (!_joystickMaps.TryGetValue(controllerId, out var jlist))
                                    _joystickMaps[controllerId] = jlist = new List<JoystickMap>();
                                jlist.RemoveAll(m => m.categoryId == jm.categoryId && m.layoutId == jm.layoutId);
                                jlist.Add(jm);
                            }
                            break;
                        case ControllerType.Custom:
                            if (map is CustomControllerMap cm)
                            {
                                if (!_customMaps.TryGetValue(controllerId, out var clist))
                                    _customMaps[controllerId] = clist = new List<CustomControllerMap>();
                                clist.RemoveAll(m => m.categoryId == cm.categoryId && m.layoutId == cm.layoutId);
                                clist.Add(cm);
                            }
                            break;
                    }
                }

                public bool AddMapFromJson(ControllerType controllerType, int controllerId, string jsonString)
                {
                    var map = ControllerMap.CreateFromJson(controllerType, jsonString);
                    if (map == null) return false;
                    AddMap(controllerType, controllerId, map);
                    return true;
                }

                public bool AddMapFromXml(ControllerType controllerType, int controllerId, string xmlString)
                {
                    var map = ControllerMap.CreateFromXml(controllerType, xmlString);
                    if (map == null) return false;
                    AddMap(controllerType, controllerId, map);
                    return true;
                }

                public void LoadDefaultMaps(ControllerType controllerType)
                {
                    ReInput.LoadDefaultMapsForPlayer(_player, controllerType);
                }

                public IList<ControllerMap> GetMaps(Controller controller)
                {
                    if (controller == null) return Array.Empty<ControllerMap>();
                    return GetMaps(controller.type, controller.id);
                }

                public IList<ControllerMap> GetMaps(ControllerType controllerType, int controllerId)
                {
                    var res = new List<ControllerMap>();
                    switch (controllerType)
                    {
                        case ControllerType.Keyboard:
                            for (int i = 0; i < _keyboardMaps.Count; i++) res.Add(_keyboardMaps[i]);
                            break;
                        case ControllerType.Mouse:
                            for (int i = 0; i < _mouseMaps.Count; i++) res.Add(_mouseMaps[i]);
                            break;
                        case ControllerType.Joystick:
                            if (_joystickMaps.TryGetValue(controllerId, out var jl))
                                for (int i = 0; i < jl.Count; i++) res.Add(jl[i]);
                            break;
                        case ControllerType.Custom:
                            if (_customMaps.TryGetValue(controllerId, out var cl))
                                for (int i = 0; i < cl.Count; i++) res.Add(cl[i]);
                            break;
                    }
                    return res;
                }

                public IList<T> GetMaps<T>(int controllerId) where T : ControllerMap
                {
                    var res = new List<T>();
                    var ct = GetControllerTypeFromMapGeneric<T>();
                    var all = GetMaps(ct, controllerId);
                    for (int i = 0; i < all.Count; i++)
                        if (all[i] is T t) res.Add(t);
                    return res;
                }

                public IEnumerable<ControllerMap> GetAllMaps()
                {
                    if (_controllers.hasKeyboard)
                        for (int i = 0; i < _keyboardMaps.Count; i++) yield return _keyboardMaps[i];
                    if (_controllers.hasMouse)
                        for (int i = 0; i < _mouseMaps.Count; i++) yield return _mouseMaps[i];
                    for (int j = 0; j < _controllers._joysticks.Count; j++)
                    {
                        if (_joystickMaps.TryGetValue(_controllers._joysticks[j].id, out var jl))
                            for (int i = 0; i < jl.Count; i++) yield return jl[i];
                    }
                    for (int c = 0; c < _controllers._customControllers.Count; c++)
                    {
                        if (_customMaps.TryGetValue(_controllers._customControllers[c].id, out var cl))
                            for (int i = 0; i < cl.Count; i++) yield return cl[i];
                    }
                }

                public IEnumerable<ControllerMap> GetAllMaps(ControllerType controllerType)
                {
                    switch (controllerType)
                    {
                        case ControllerType.Keyboard:
                            if (_controllers.hasKeyboard)
                                for (int i = 0; i < _keyboardMaps.Count; i++) yield return _keyboardMaps[i];
                            break;
                        case ControllerType.Mouse:
                            if (_controllers.hasMouse)
                                for (int i = 0; i < _mouseMaps.Count; i++) yield return _mouseMaps[i];
                            break;
                        case ControllerType.Joystick:
                            for (int j = 0; j < _controllers._joysticks.Count; j++)
                            {
                                if (_joystickMaps.TryGetValue(_controllers._joysticks[j].id, out var jl))
                                    for (int i = 0; i < jl.Count; i++) yield return jl[i];
                            }
                            break;
                        case ControllerType.Custom:
                            for (int c = 0; c < _controllers._customControllers.Count; c++)
                            {
                                if (_customMaps.TryGetValue(_controllers._customControllers[c].id, out var cl))
                                    for (int i = 0; i < cl.Count; i++) yield return cl[i];
                            }
                            break;
                    }
                }

                public ControllerMap GetMap(int mapId)
                {
                    foreach (var m in GetAllMaps())
                        if (m.id == mapId) return m;
                    return null;
                }

                public ControllerMap GetMap(Controller controller, int mapId)
                {
                    if (controller == null) return null;
                    return GetMap(controller.type, controller.id, mapId);
                }

                public ControllerMap GetMap(ControllerType controllerType, int controllerId, int mapId)
                {
                    var list = GetMaps(controllerType, controllerId);
                    for (int i = 0; i < list.Count; i++)
                        if (list[i].id == mapId) return list[i];
                    return null;
                }

                public ControllerMap GetMap(Controller controller, int categoryId, int layoutId)
                {
                    if (controller == null) return null;
                    return GetMap(controller.type, controller.id, categoryId, layoutId);
                }

                public ControllerMap GetMap(Controller controller, string categoryName, string layoutName)
                {
                    if (controller == null) return null;
                    return GetMap(controller.type, controller.id, categoryName, layoutName);
                }

                public ControllerMap GetMap(ControllerType controllerType, int controllerId, string categoryName, string layoutName)
                {
                    int catId = ReInput.mapping != null ? ReInput.mapping.GetMapCategoryId(categoryName) : -1;
                    int layId = ReInput.mapping != null ? ReInput.mapping.GetLayoutId(controllerType, layoutName) : -1;
                    if (catId < 0 || layId < 0) return null;
                    return GetMap(controllerType, controllerId, catId, layId);
                }

                public ControllerMap GetMap(ControllerType controllerType, int controllerId, int categoryId, int layoutId)
                {
                    var list = GetMaps(controllerType, controllerId);
                    for (int i = 0; i < list.Count; i++)
                        if (list[i].categoryId == categoryId && list[i].layoutId == layoutId) return list[i];
                    return null;
                }

                public T GetMap<T>(int controllerId, int categoryId, int layoutId) where T : ControllerMap
                    => GetMap(GetControllerTypeFromMapGeneric<T>(), controllerId, categoryId, layoutId) as T;

                public T GetMap<T>(int controllerId, string categoryName, string layoutName) where T : ControllerMap
                    => GetMap(GetControllerTypeFromMapGeneric<T>(), controllerId, categoryName, layoutName) as T;

                public int GetElementMapsWithAction(ControllerType controllerType, int controllerId, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    if (results == null) return 0;
                    int added = 0;
                    var maps = GetMaps(controllerType, controllerId);
                    for (int i = 0; i < maps.Count; i++)
                    {
                        if (skipDisabledMaps && !maps[i].enabled) continue;
                        added += maps[i].GetElementMapsWithAction(actionId, skipDisabledMaps, results);
                    }
                    return added;
                }

                public int GetElementMapsWithAction(ControllerType controllerType, int controllerId, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
                    return aid >= 0 ? GetElementMapsWithAction(controllerType, controllerId, aid, skipDisabledMaps, results) : 0;
                }

                public int GetElementMapsWithAction(Controller controller, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    if (controller == null) return 0;
                    return GetElementMapsWithAction(controller.type, controller.id, actionId, skipDisabledMaps, results);
                }

                public int GetElementMapsWithAction(Controller controller, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    if (controller == null) return 0;
                    return GetElementMapsWithAction(controller.type, controller.id, actionName, skipDisabledMaps, results);
                }

                public int GetElementMapsWithAction(ControllerType controllerType, int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    if (results == null) return 0;
                    int added = 0;
                    foreach (var m in GetAllMaps(controllerType))
                    {
                        if (skipDisabledMaps && !m.enabled) continue;
                        added += m.GetElementMapsWithAction(actionId, skipDisabledMaps, results);
                    }
                    return added;
                }

                public int GetElementMapsWithAction(ControllerType controllerType, string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
                    return aid >= 0 ? GetElementMapsWithAction(controllerType, aid, skipDisabledMaps, results) : 0;
                }

                public int GetElementMapsWithAction(int actionId, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    if (results == null) return 0;
                    int added = 0;
                    foreach (var m in GetAllMaps())
                    {
                        if (skipDisabledMaps && !m.enabled) continue;
                        added += m.GetElementMapsWithAction(actionId, skipDisabledMaps, results);
                    }
                    return added;
                }

                public int GetElementMapsWithAction(string actionName, bool skipDisabledMaps, List<ActionElementMap> results)
                {
                    int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
                    return aid >= 0 ? GetElementMapsWithAction(aid, skipDisabledMaps, results) : 0;
                }

                public ControllerMapSaveData[] GetMapSaveData(ControllerType controllerType, int controllerId, bool userAssignableMapsOnly)
                {
                    var ctrl = ReInput.controllers?.GetController(controllerType, controllerId);
                    var maps = GetMaps(controllerType, controllerId);
                    var res = new List<ControllerMapSaveData>();
                    for (int i = 0; i < maps.Count; i++)
                    {
                        var m = maps[i];
                        if (userAssignableMapsOnly && ReInput.mapping != null && !ReInput.mapping.IsMapCategoryUserAssignable(m.categoryId))
                            continue;
                        res.Add(CreateSaveData(ctrl, m));
                    }
                    return res.ToArray();
                }

                public T[] GetMapSaveData<T>(int controllerId, bool userAssignableMapsOnly) where T : ControllerMapSaveData
                {
                    var ct = GetControllerTypeFromSaveDataGeneric<T>();
                    var arr = GetMapSaveData(ct, controllerId, userAssignableMapsOnly);
                    var list = new List<T>();
                    for (int i = 0; i < arr.Length; i++)
                        if (arr[i] is T t) list.Add(t);
                    return list.ToArray();
                }

                public void ClearMaps(ControllerType controllerType, bool userAssignableOnly)
                {
                    switch (controllerType)
                    {
                        case ControllerType.Keyboard:
                            _keyboardMaps.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                            break;
                        case ControllerType.Mouse:
                            _mouseMaps.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                            break;
                        case ControllerType.Joystick:
                            foreach (var kv in _joystickMaps)
                                kv.Value.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                            break;
                        case ControllerType.Custom:
                            foreach (var kv in _customMaps)
                                kv.Value.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                            break;
                    }
                }

                public void ClearMapsForController(ControllerType controllerType, int controllerId, bool userAssignableOnly)
                {
                    if (controllerType == ControllerType.Keyboard) ClearMaps(ControllerType.Keyboard, userAssignableOnly);
                    else if (controllerType == ControllerType.Mouse) ClearMaps(ControllerType.Mouse, userAssignableOnly);
                    else if (controllerType == ControllerType.Joystick && _joystickMaps.TryGetValue(controllerId, out var jl))
                        jl.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                    else if (controllerType == ControllerType.Custom && _customMaps.TryGetValue(controllerId, out var cl))
                        cl.RemoveAll(m => !userAssignableOnly || IsUserAssignable(m.categoryId));
                }

                public int SetMapsEnabled(bool state, int categoryId)
                {
                    int count = 0;
                    foreach (var m in GetAllMaps())
                    {
                        if (m.categoryId == categoryId) { m.enabled = state; count++; }
                    }
                    return count;
                }

                public int SetMapsEnabled(bool state, string categoryName)
                {
                    int catId = ReInput.mapping != null ? ReInput.mapping.GetMapCategoryId(categoryName) : -1;
                    return catId >= 0 ? SetMapsEnabled(state, catId) : 0;
                }

                public int SetAllMapsEnabled(bool state)
                {
                    int count = 0;
                    foreach (var m in GetAllMaps()) { m.enabled = state; count++; }
                    return count;
                }

                internal PlayerSaveData BuildPlayerSaveData(bool userAssignableMapsOnly)
                {
                    var kbList = new List<KeyboardMapSaveData>();
                    if (_controllers.hasKeyboard)
                    {
                        for (int i = 0; i < _keyboardMaps.Count; i++)
                        {
                            if (userAssignableMapsOnly && !IsUserAssignable(_keyboardMaps[i].categoryId)) continue;
                            kbList.Add(new KeyboardMapSaveData(ReInput.controllers.Keyboard, _keyboardMaps[i]));
                        }
                    }

                    var mList = new List<MouseMapSaveData>();
                    if (_controllers.hasMouse)
                    {
                        for (int i = 0; i < _mouseMaps.Count; i++)
                        {
                            if (userAssignableMapsOnly && !IsUserAssignable(_mouseMaps[i].categoryId)) continue;
                            mList.Add(new MouseMapSaveData(ReInput.controllers.Mouse, _mouseMaps[i]));
                        }
                    }

                    var jList = new List<JoystickMapSaveData>();
                    for (int j = 0; j < _controllers._joysticks.Count; j++)
                    {
                        var joy = _controllers._joysticks[j];
                        if (_joystickMaps.TryGetValue(joy.id, out var maps))
                        {
                            for (int i = 0; i < maps.Count; i++)
                            {
                                if (userAssignableMapsOnly && !IsUserAssignable(maps[i].categoryId)) continue;
                                jList.Add(new JoystickMapSaveData(joy, maps[i]));
                            }
                        }
                    }

                    var cList = new List<CustomControllerMapSaveData>();
                    for (int c = 0; c < _controllers._customControllers.Count; c++)
                    {
                        var cc = _controllers._customControllers[c];
                        if (_customMaps.TryGetValue(cc.id, out var maps))
                        {
                            for (int i = 0; i < maps.Count; i++)
                            {
                                if (userAssignableMapsOnly && !IsUserAssignable(maps[i].categoryId)) continue;
                                cList.Add(new CustomControllerMapSaveData(cc, maps[i]));
                            }
                        }
                    }

                    return new PlayerSaveData
                    {
                        keyboardMapSaveData = kbList.ToArray(),
                        mouseMapSaveData = mList.ToArray(),
                        joystickMapSaveData = jList.ToArray(),
                        customControllerMapSaveData = cList.ToArray(),
                        inputBehaviors = _inputBehaviors.ToArray()
                    };
                }

                private static bool IsUserAssignable(int categoryId)
                    => ReInput.mapping == null || ReInput.mapping.IsMapCategoryUserAssignable(categoryId);

                private static ControllerMapSaveData CreateSaveData(Controller ctrl, ControllerMap map)
                {
                    if (map is KeyboardMap km) return new KeyboardMapSaveData(ctrl as Keyboard, km);
                    if (map is MouseMap mm) return new MouseMapSaveData(ctrl as Mouse, mm);
                    if (map is JoystickMap jm) return new JoystickMapSaveData(ctrl as Joystick, jm);
                    if (map is CustomControllerMap cm) return new CustomControllerMapSaveData(ctrl as CustomController, cm);
                    return null;
                }

                private static ControllerType GetControllerTypeFromGeneric<T>()
                {
                    if (typeof(T) == typeof(Keyboard)) return ControllerType.Keyboard;
                    if (typeof(T) == typeof(Mouse)) return ControllerType.Mouse;
                    if (typeof(T) == typeof(CustomController)) return ControllerType.Custom;
                    return ControllerType.Joystick;
                }

                private static ControllerType GetControllerTypeFromMapGeneric<T>()
                {
                    if (typeof(T) == typeof(KeyboardMap)) return ControllerType.Keyboard;
                    if (typeof(T) == typeof(MouseMap)) return ControllerType.Mouse;
                    if (typeof(T) == typeof(CustomControllerMap)) return ControllerType.Custom;
                    return ControllerType.Joystick;
                }

                private static ControllerType GetControllerTypeFromSaveDataGeneric<T>()
                {
                    if (typeof(T) == typeof(KeyboardMapSaveData)) return ControllerType.Keyboard;
                    if (typeof(T) == typeof(MouseMapSaveData)) return ControllerType.Mouse;
                    if (typeof(T) == typeof(CustomControllerMapSaveData)) return ControllerType.Custom;
                    return ControllerType.Joystick;
                }
            }

            private readonly Player _player;
            internal readonly List<Joystick> _joysticks = new List<Joystick>();
            internal readonly List<CustomController> _customControllers = new List<CustomController>();
            private readonly ReadOnlyCollection<Joystick> _joysticksReadOnly;
            private readonly ReadOnlyCollection<CustomController> _customControllersReadOnly;

            public readonly MapHelper maps;
            public readonly ConflictCheckingHelper conflictChecking = new ConflictCheckingHelper();
            public readonly PollingHelper polling = new PollingHelper();

            public bool hasKeyboard { get; set; }
            public bool hasMouse { get; set; }
            public bool excludeFromControllerAutoAssignment { get; set; }

            public Keyboard Keyboard => hasKeyboard ? ReInput.controllers?.Keyboard : null;
            public Mouse Mouse => hasMouse ? ReInput.controllers?.Mouse : null;
            public int joystickCount => _joysticks.Count;
            public IList<Joystick> Joysticks => _joysticksReadOnly;
            public int customControllerCount => _customControllers.Count;
            public IList<CustomController> CustomControllers => _customControllersReadOnly;

            public IEnumerable<Controller> Controllers
            {
                get
                {
                    if (hasKeyboard && ReInput.controllers?.Keyboard != null) yield return ReInput.controllers.Keyboard;
                    if (hasMouse && ReInput.controllers?.Mouse != null) yield return ReInput.controllers.Mouse;
                    for (int i = 0; i < _joysticks.Count; i++) yield return _joysticks[i];
                    for (int i = 0; i < _customControllers.Count; i++) yield return _customControllers[i];
                }
            }

            public event Action<ControllerAssignmentChangedEventArgs> ControllerAddedEvent;
            public event Action<ControllerAssignmentChangedEventArgs> ControllerRemovedEvent;

            internal ControllerHelper(Player player)
            {
                _player = player;
                _joysticksReadOnly = new ReadOnlyCollection<Joystick>(_joysticks);
                _customControllersReadOnly = new ReadOnlyCollection<CustomController>(_customControllers);
                maps = new MapHelper(player, this);
            }

            public Controller GetController(ControllerType controllerType, int controllerId)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return hasKeyboard ? ReInput.controllers?.Keyboard : null;
                    case ControllerType.Mouse: return hasMouse ? ReInput.controllers?.Mouse : null;
                    case ControllerType.Joystick:
                        for (int i = 0; i < _joysticks.Count; i++) if (_joysticks[i].id == controllerId) return _joysticks[i];
                        return null;
                    case ControllerType.Custom:
                        for (int i = 0; i < _customControllers.Count; i++) if (_customControllers[i].id == controllerId) return _customControllers[i];
                        return null;
                    default: return null;
                }
            }

            public T GetController<T>(int controllerId) where T : Controller
            {
                if (typeof(T) == typeof(Keyboard)) return Keyboard as T;
                if (typeof(T) == typeof(Mouse)) return Mouse as T;
                if (typeof(T) == typeof(Joystick)) return GetController(ControllerType.Joystick, controllerId) as T;
                if (typeof(T) == typeof(CustomController)) return GetController(ControllerType.Custom, controllerId) as T;
                return null;
            }

            public void AddController(Controller controller, bool removeFromOtherPlayers)
            {
                if (controller == null) return;
                AddController(controller.type, controller.id, removeFromOtherPlayers);
            }

            public void AddController<T>(int controllerId, bool removeFromOtherPlayers) where T : Controller
            {
                ControllerType ct = typeof(T) == typeof(Keyboard) ? ControllerType.Keyboard :
                                    typeof(T) == typeof(Mouse) ? ControllerType.Mouse :
                                    typeof(T) == typeof(CustomController) ? ControllerType.Custom :
                                    ControllerType.Joystick;
                AddController(ct, controllerId, removeFromOtherPlayers);
            }

            public void AddController(ControllerType controllerType, int controllerId, bool removeFromOtherPlayers)
            {
                if (removeFromOtherPlayers && ReInput.players != null)
                {
                    var all = ReInput.players.AllPlayers;
                    for (int i = 0; i < all.Count; i++)
                    {
                        if (all[i] != _player && all[i].controllers.ContainsController(controllerType, controllerId))
                            all[i].controllers.RemoveController(controllerType, controllerId);
                    }
                }

                switch (controllerType)
                {
                    case ControllerType.Keyboard:
                        if (!hasKeyboard)
                        {
                            hasKeyboard = true;
                            ReInput.EnsureDefaultMapsLoaded(_player, ControllerType.Keyboard, 0);
                            ControllerAddedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, 0, ControllerType.Keyboard));
                        }
                        break;
                    case ControllerType.Mouse:
                        if (!hasMouse)
                        {
                            hasMouse = true;
                            ReInput.EnsureDefaultMapsLoaded(_player, ControllerType.Mouse, 0);
                            ControllerAddedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, 0, ControllerType.Mouse));
                        }
                        break;
                    case ControllerType.Joystick:
                        var joy = ReInput.controllers?.GetJoystick(controllerId);
                        if (joy != null && !_joysticks.Contains(joy))
                        {
                            _joysticks.Add(joy);
                            ReInput.EnsureDefaultMapsLoaded(_player, ControllerType.Joystick, joy.id);
                            ControllerAddedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, joy.id, ControllerType.Joystick));
                        }
                        break;
                    case ControllerType.Custom:
                        var cc = ReInput.controllers?.GetCustomController(controllerId);
                        if (cc != null && !_customControllers.Contains(cc))
                        {
                            _customControllers.Add(cc);
                            ControllerAddedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, cc.id, ControllerType.Custom));
                        }
                        break;
                }
            }

            public void RemoveController(Controller controller)
            {
                if (controller != null) RemoveController(controller.type, controller.id);
            }

            public void RemoveController(ControllerType controllerType, int controllerId)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard:
                        if (hasKeyboard)
                        {
                            hasKeyboard = false;
                            ControllerRemovedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, 0, ControllerType.Keyboard));
                        }
                        break;
                    case ControllerType.Mouse:
                        if (hasMouse)
                        {
                            hasMouse = false;
                            ControllerRemovedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, 0, ControllerType.Mouse));
                        }
                        break;
                    case ControllerType.Joystick:
                        for (int i = _joysticks.Count - 1; i >= 0; i--)
                        {
                            if (_joysticks[i].id == controllerId)
                            {
                                _joysticks.RemoveAt(i);
                                ControllerRemovedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, controllerId, ControllerType.Joystick));
                            }
                        }
                        break;
                    case ControllerType.Custom:
                        for (int i = _customControllers.Count - 1; i >= 0; i--)
                        {
                            if (_customControllers[i].id == controllerId)
                            {
                                _customControllers.RemoveAt(i);
                                ControllerRemovedEvent?.Invoke(new ControllerAssignmentChangedEventArgs(_player.id, controllerId, ControllerType.Custom));
                            }
                        }
                        break;
                }
            }

            public bool ContainsController(Controller controller) => controller != null && ContainsController(controller.type, controller.id);

            public bool ContainsController(ControllerType controllerType, int controllerId)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return hasKeyboard;
                    case ControllerType.Mouse: return hasMouse;
                    case ControllerType.Joystick:
                        for (int i = 0; i < _joysticks.Count; i++) if (_joysticks[i].id == controllerId) return true;
                        return false;
                    case ControllerType.Custom:
                        for (int i = 0; i < _customControllers.Count; i++) if (_customControllers[i].id == controllerId) return true;
                        return false;
                    default: return false;
                }
            }

            public void ClearControllersOfType(ControllerType controllerType)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: hasKeyboard = false; break;
                    case ControllerType.Mouse: hasMouse = false; break;
                    case ControllerType.Joystick: _joysticks.Clear(); break;
                    case ControllerType.Custom: _customControllers.Clear(); break;
                }
            }

            public void ClearAllControllers()
            {
                hasKeyboard = false;
                hasMouse = false;
                _joysticks.Clear();
                _customControllers.Clear();
            }

            public Controller GetLastActiveController()
            {
                Controller best = null;
                double bestTime = 0.0;
                foreach (var c in Controllers)
                {
                    if (c == null || !c.enabled) continue;
                    double t = c.GetLastTimeActive();
                    if (t > bestTime)
                    {
                        bestTime = t;
                        best = c;
                    }
                }
                if (best == null && hasKeyboard)
                    return ReInput.controllers?.Keyboard;
                return best;
            }

            public Controller GetLastActiveController(ControllerType controllerType)
            {
                Controller best = null;
                double bestTime = 0.0;
                foreach (var c in Controllers)
                {
                    if (c == null || !c.enabled || c.type != controllerType) continue;
                    double t = c.GetLastTimeActive();
                    if (t > bestTime)
                    {
                        bestTime = t;
                        best = c;
                    }
                }
                return best;
            }

            public Controller GetLastActiveController<T>() where T : Controller
            {
                if (typeof(T) == typeof(Keyboard)) return GetLastActiveController(ControllerType.Keyboard);
                if (typeof(T) == typeof(Mouse)) return GetLastActiveController(ControllerType.Mouse);
                if (typeof(T) == typeof(CustomController)) return GetLastActiveController(ControllerType.Custom);
                return GetLastActiveController(ControllerType.Joystick);
            }
        }

        public readonly ControllerHelper controllers;

        private readonly Dictionary<int, ActionState> _actionStates = new Dictionary<int, ActionState>();
        internal Player_Editor _editorData;

        public int id { get; }
        public string name { get; }
        public string descriptiveName { get; }
        public bool isPlaying { get; set; }

        internal Player(int runtimeId, Player_Editor editorData)
        {
            id = runtimeId;
            _editorData = editorData;
            name = editorData != null ? editorData.name : "Player" + runtimeId;
            descriptiveName = editorData != null ? editorData.descriptiveName : name;
            isPlaying = editorData == null || editorData.startPlaying;
            controllers = new ControllerHelper(this);
            if (editorData != null)
            {
                controllers.excludeFromControllerAutoAssignment = editorData.excludeFromControllerAutoAssignment;
            }
        }

        public PlayerSaveData GetSaveData(bool userAssignableMapsOnly) => controllers.maps.BuildPlayerSaveData(userAssignableMapsOnly);

        public float GetAxis(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 ? GetAxis(aid) : 0f;
        }

        public float GetAxis(int actionId) => _actionStates.TryGetValue(actionId, out var s) ? s.value : 0f;
        public float GetAxisRaw(string actionName) => GetAxis(actionName);
        public float GetAxisRaw(int actionId) => GetAxis(actionId);
        public float GetAxisPrev(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 ? GetAxisPrev(aid) : 0f;
        }
        public float GetAxisPrev(int actionId) => _actionStates.TryGetValue(actionId, out var s) ? s.valuePrev : 0f;

        public bool GetButton(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetButton(aid);
        }

        public bool GetButton(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.button;

        public bool GetButtonDown(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetButtonDown(aid);
        }

        public bool GetButtonDown(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.button && !s.buttonPrev;

        public bool GetButtonUp(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetButtonUp(aid);
        }

        public bool GetButtonUp(int actionId) => _actionStates.TryGetValue(actionId, out var s) && !s.button && s.buttonPrev;

        public bool GetButtonPrev(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetButtonPrev(aid);
        }

        public bool GetButtonPrev(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.buttonPrev;

        public bool GetNegativeButton(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetNegativeButton(aid);
        }

        public bool GetNegativeButton(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.negButton;

        public bool GetNegativeButtonDown(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetNegativeButtonDown(aid);
        }

        public bool GetNegativeButtonDown(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.negButton && !s.negButtonPrev;

        public bool GetNegativeButtonUp(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetNegativeButtonUp(aid);
        }

        public bool GetNegativeButtonUp(int actionId) => _actionStates.TryGetValue(actionId, out var s) && !s.negButton && s.negButtonPrev;

        public bool GetNegativeButtonPrev(string actionName)
        {
            int aid = ReInput.mapping != null ? ReInput.mapping.GetActionId(actionName) : -1;
            return aid >= 0 && GetNegativeButtonPrev(aid);
        }

        public bool GetNegativeButtonPrev(int actionId) => _actionStates.TryGetValue(actionId, out var s) && s.negButtonPrev;

        public bool GetAnyButton()
        {
            foreach (var c in controllers.Controllers)
                if (c != null && c.enabled && c.GetAnyButton()) return true;
            return false;
        }

        public bool GetAnyButtonDown()
        {
            foreach (var c in controllers.Controllers)
                if (c != null && c.enabled && c.GetAnyButtonDown()) return true;
            return false;
        }

        public bool GetAnyButtonUp()
        {
            foreach (var c in controllers.Controllers)
                if (c != null && c.enabled && c.GetAnyButtonUp()) return true;
            return false;
        }

        public void SetVibration(int motorIndex, float motorLevel) { }
        public void SetVibration(int motorIndex, float motorLevel, float duration) { }
        public void SetVibration(int motorIndex, float motorLevel, float duration, bool stopOtherMotors) { }
        public void StopVibration() { }

        internal void UpdateActions(IList<InputAction> actions, double now, bool appHasFocus, bool ignoreWhenUnfocused)
        {
            if (actions == null) return;
            bool suppress = !isPlaying || (ignoreWhenUnfocused && !appHasFocus);

            for (int i = 0; i < actions.Count; i++)
            {
                var action = actions[i];
                if (action == null) continue;

                _actionStates.TryGetValue(action.id, out var prev);
                float val = 0f;
                bool posPressed = false;
                bool negPressed = false;

                if (!suppress)
                {
                    var behavior = controllers.maps.GetInputBehavior(action.behaviorId);
                    float deadZone = behavior != null ? behavior.buttonDeadZone : 0.5f;

                    float digitalPos = 0f;
                    float digitalNeg = 0f;
                    float analogVal = 0f;

                    foreach (var map in controllers.maps.GetAllMaps())
                    {
                        if (map == null || !map.enabled) continue;
                        var ctrl = map.controller;
                        if (ctrl == null || !ctrl.enabled) continue;

                        var aems = map.AllMaps;
                        for (int m = 0; m < aems.Count; m++)
                        {
                            var aem = aems[m];
                            if (aem == null || !aem.enabled || aem.actionId != action.id) continue;

                            if (map.controllerType == ControllerType.Keyboard)
                            {
                                var kb = ctrl as Keyboard;
                                if (kb == null || aem.keyboardKeyCode == KeyboardKeyCode.None) continue;
                                if (!CheckKeyboardModifiers(kb, aem)) continue;
                                bool down = kb.GetKey(aem.keyCode);
                                if (down)
                                {
                                    if (aem.axisContribution == Pole.Positive)
                                    {
                                        digitalPos = 1f;
                                        posPressed = true;
                                    }
                                    else
                                    {
                                        digitalNeg = 1f;
                                        negPressed = true;
                                    }
                                }
                            }
                            else if (aem.elementIdentifierId >= 0)
                            {
                                if (aem.elementType == ControllerElementType.Button)
                                {
                                    bool down = ctrl.GetButtonById(aem.elementIdentifierId);
                                    if (down)
                                    {
                                        if (aem.axisContribution == Pole.Positive)
                                        {
                                            digitalPos = 1f;
                                            posPressed = true;
                                        }
                                        else
                                        {
                                            digitalNeg = 1f;
                                            negPressed = true;
                                        }
                                    }
                                }
                                else if (aem.elementType == ControllerElementType.Axis && ctrl is ControllerWithAxes cwa)
                                {
                                    float av = cwa.GetAxisById(aem.elementIdentifierId);
                                    if (aem.invert) av = -av;

                                    if (aem.axisRange == AxisRange.Positive)
                                    {
                                        av = Mathf.Clamp01(av);
                                        if (aem.axisContribution == Pole.Negative) av = -av;
                                    }
                                    else if (aem.axisRange == AxisRange.Negative)
                                    {
                                        av = Mathf.Clamp01(-av);
                                        if (aem.axisContribution == Pole.Negative) av = -av;
                                    }

                                    if (Mathf.Abs(av) > Mathf.Abs(analogVal))
                                        analogVal = av;
                                }
                            }
                        }
                    }

                    float digitalCombined = digitalPos - digitalNeg;
                    val = Mathf.Clamp(analogVal + digitalCombined, -1f, 1f);

                    if (val >= deadZone) posPressed = true;
                    if (val <= -deadZone) negPressed = true;
                }

                var next = new ActionState
                {
                    valuePrev = prev.value,
                    value = val,
                    buttonPrev = prev.button,
                    button = posPressed,
                    negButtonPrev = prev.negButton,
                    negButton = negPressed,
                    timePressed = posPressed ? (prev.button ? prev.timePressed : now) : prev.timePressed,
                    timeUnpressed = !posPressed ? (!prev.button ? prev.timeUnpressed : now) : prev.timeUnpressed
                };
                _actionStates[action.id] = next;
            }
        }

        private static bool CheckKeyboardModifiers(Keyboard kb, ActionElementMap aem)
        {
            if (!aem.hasModifiers) return true;
            if (aem.modifierKey1 != ModifierKey.None && !kb.GetModifierKey(aem.modifierKey1)) return false;
            if (aem.modifierKey2 != ModifierKey.None && !kb.GetModifierKey(aem.modifierKey2)) return false;
            if (aem.modifierKey3 != ModifierKey.None && !kb.GetModifierKey(aem.modifierKey3)) return false;
            return true;
        }
    }

    public sealed class InputMapper
    {
        public enum Status
        {
            Idle = 0,
            Listening = 1,
            AwaitingResponse = 2
        }

        public enum ConflictResponse
        {
            Cancel = 0,
            Replace = 1,
            Add = 2,
            Ignore = 3,
            Swap = 4
        }

        public class Context
        {
            private int _actionId = -1;

            public int actionId
            {
                get => _actionId;
                set => _actionId = value;
            }

            public string actionName
            {
                get => ReInput.mapping?.GetAction(_actionId)?.name ?? string.Empty;
                set => _actionId = ReInput.mapping != null ? ReInput.mapping.GetActionId(value) : -1;
            }

            public ControllerMap controllerMap { get; set; }
            public ActionElementMap actionElementMapToReplace { get; set; }
            public AxisRange actionRange { get; set; } = AxisRange.Full;

            public Context Clone()
            {
                return new Context
                {
                    _actionId = _actionId,
                    controllerMap = controllerMap,
                    actionElementMapToReplace = actionElementMapToReplace,
                    actionRange = actionRange
                };
            }
        }

        public class Options
        {
            public bool allowAxes { get; set; } = true;
            public bool allowButtons { get; set; } = true;
            public bool allowButtonsOnFullAxisAssignment { get; set; } = false;
            public float timeout { get; set; } = 5f;
            public bool checkForConflicts { get; set; } = true;
            public bool checkForConflictsWithAllPlayers { get; set; } = false;
            public bool checkForConflictsWithSelf { get; set; } = true;
            public bool checkForConflictsWithSystemPlayer { get; set; } = false;
            public int[] checkForConflictsWithPlayerIds { get; set; }
            public ConflictResponse defaultActionWhenConflictFound { get; set; } = ConflictResponse.Replace;
            public bool ignoreMouseXAxis { get; set; } = true;
            public bool ignoreMouseYAxis { get; set; } = true;
            public bool allowKeyboardKeysWithModifiers { get; set; } = true;
            public bool allowKeyboardModifierKeyAsPrimary { get; set; } = false;
            public float holdDurationToMapKeyboardModifierKeyAsPrimary { get; set; } = 0f;
            public Predicate<ControllerPollingInfo> isElementAllowedCallback { get; set; }

            public Options Clone()
            {
                return (Options)MemberwiseClone();
            }
        }

        public abstract class EventData
        {
            public readonly InputMapper inputMapper;
            internal EventData(InputMapper mapper) { inputMapper = mapper; }
        }

        public class InputMappedEventData : EventData
        {
            public readonly ActionElementMap actionElementMap;
            internal InputMappedEventData(InputMapper mapper, ActionElementMap aem) : base(mapper) { actionElementMap = aem; }
        }

        public class CanceledEventData : EventData
        {
            public readonly string message;
            internal CanceledEventData(InputMapper mapper, string message) : base(mapper) { this.message = message; }
        }

        public class ErrorEventData : EventData
        {
            public readonly string message;
            internal ErrorEventData(InputMapper mapper, string message) : base(mapper) { this.message = message; }
        }

        public class TimedOutEventData : EventData
        {
            internal TimedOutEventData(InputMapper mapper) : base(mapper) { }
        }

        public class StartedEventData : EventData
        {
            internal StartedEventData(InputMapper mapper) : base(mapper) { }
        }

        public class StoppedEventData : EventData
        {
            internal StoppedEventData(InputMapper mapper) : base(mapper) { }
        }

        public class ConflictFoundEventData : EventData
        {
            public readonly Action<ConflictResponse> responseCallback;
            public readonly ElementAssignmentInfo assignment;
            public readonly IList<ElementAssignmentConflictInfo> conflicts;
            public readonly bool isProtected;

            internal ConflictFoundEventData(InputMapper mapper, Action<ConflictResponse> callback, ElementAssignmentInfo assignment, IList<ElementAssignmentConflictInfo> conflicts, bool isProtected)
                : base(mapper)
            {
                responseCallback = callback;
                this.assignment = assignment;
                this.conflicts = conflicts;
                this.isProtected = isProtected;
            }
        }

        private static InputMapper s_default;
        public static InputMapper Default => s_default ?? (s_default = new InputMapper());

        private Options _options = new Options();
        private Context _context;
        private Status _status = Status.Idle;
        private double _startTime;
        private int _startFrame;

        public Options options { get => _options; set => _options = value ?? new Options(); }
        public Context mappingContext => _context;
        public Status status => _status;
        public float timeRemaining => _status == Status.Listening && _options.timeout > 0f
            ? Mathf.Max(0f, _options.timeout - (float)(ReInput.CurrentTime - _startTime))
            : 0f;

        public event Action<InputMappedEventData> InputMappedEvent;
        public event Action<ErrorEventData> ErrorEvent;
#pragma warning disable 0067, 0414
        public event Action<CanceledEventData> CanceledEvent;
        public event Action<TimedOutEventData> TimedOutEvent;
        public event Action<StartedEventData> StartedEvent;
        public event Action<StoppedEventData> StoppedEvent;
        public event Action<ConflictFoundEventData> ConflictFoundEvent;
#pragma warning restore 0067, 0414

        public InputMapper() { }

        public bool Start(Context mappingContext)
        {
            if (mappingContext == null || mappingContext.controllerMap == null)
            {
                ErrorEvent?.Invoke(new ErrorEventData(this, "Invalid mapping context."));
                return false;
            }
            if (_status != Status.Idle)
                Stop();

            _context = mappingContext.Clone();
            _status = Status.Listening;
            _startTime = ReInput.CurrentTime;
            _startFrame = Time.frameCount;
            ReInput.RegisterActiveInputMapper(this);
            StartedEvent?.Invoke(new StartedEventData(this));
            return true;
        }

        public void Stop()
        {
            if (_status == Status.Idle) return;
            _status = Status.Idle;
            _context = null;
            ReInput.UnregisterActiveInputMapper(this);
            StoppedEvent?.Invoke(new StoppedEventData(this));
        }

        public void Clear() => Stop();

        public void RemoveAllEventListeners()
        {
            InputMappedEvent = null;
            ErrorEvent = null;
            CanceledEvent = null;
            TimedOutEvent = null;
            StartedEvent = null;
            StoppedEvent = null;
            ConflictFoundEvent = null;
        }

        internal void UpdatePolling(double now)
        {
            if (_status != Status.Listening || _context == null || _context.controllerMap == null) return;
            if (Time.frameCount <= _startFrame) return;

            if (_options.timeout > 0f && (now - _startTime) >= _options.timeout)
            {
                _status = Status.Idle;
                _context = null;
                ReInput.UnregisterActiveInputMapper(this);
                TimedOutEvent?.Invoke(new TimedOutEventData(this));
                StoppedEvent?.Invoke(new StoppedEventData(this));
                return;
            }

            var map = _context.controllerMap;
            var ctrl = map.controller;
            if (ctrl == null || !ctrl.enabled) return;

            if (!TryPollController(ctrl, out ControllerPollingInfo info))
                return;

            info.playerId = map.playerId;

            if (_options.isElementAllowedCallback != null)
            {
                foreach (Predicate<ControllerPollingInfo> pred in _options.isElementAllowedCallback.GetInvocationList())
                {
                    if (!pred(info))
                        return;
                }
            }

            // Context might have been stopped inside isElementAllowedCallback (e.g. KeyListener Escape abort)
            if (_status != Status.Listening || _context == null) return;

            Pole contribution = _context.actionRange == AxisRange.Negative ? Pole.Negative : Pole.Positive;
            AxisRange elemAxisRange = AxisRange.Full;
            if (info.elementType == ControllerElementType.Axis)
            {
                if (_context.actionRange != AxisRange.Full)
                    elemAxisRange = info.axisPole == Pole.Positive ? AxisRange.Positive : AxisRange.Negative;
            }

            ModifierKeyFlags modFlags = ModifierKeyFlags.None;
            if (ctrl.type == ControllerType.Keyboard && _options.allowKeyboardKeysWithModifiers && !Keyboard.IsModifierKeyCode(info.keyboardKey))
            {
                modFlags = (ctrl as Keyboard)?.GetCurrentModifierKeyFlags() ?? ModifierKeyFlags.None;
            }

            var assignment = ElementAssignment.CompleteAssignment(
                ctrl.type,
                info.elementType,
                info.elementIdentifierId,
                elemAxisRange,
                info.keyboardKey,
                modFlags,
                _context.actionId,
                contribution,
                false,
                _context.actionElementMapToReplace != null ? _context.actionElementMapToReplace.id : -1);

            if (_options.checkForConflicts && _options.defaultActionWhenConflictFound == ConflictResponse.Replace)
            {
                var check = assignment.ToElementAssignmentConflictCheck();
                map.RemoveElementAssignmentConflicts(check, false);
            }

            if (map.ReplaceOrCreateElementMap(assignment, out ActionElementMap resultAem))
            {
                _status = Status.Idle;
                _context = null;
                ReInput.UnregisterActiveInputMapper(this);
                InputMappedEvent?.Invoke(new InputMappedEventData(this, resultAem));
                StoppedEvent?.Invoke(new StoppedEventData(this));
            }
        }

        private bool TryPollController(Controller ctrl, out ControllerPollingInfo info)
        {
            info = default;

            if (_options.allowButtons)
            {
                for (int i = 0; i < ctrl.Buttons.Count; i++)
                {
                    var btn = ctrl.Buttons[i];
                    if (!btn.justPressed) continue;
                    if (ctrl.type == ControllerType.Keyboard && !_options.allowKeyboardModifierKeyAsPrimary && Keyboard.IsModifierKeyCode((KeyCode)btn.id))
                        continue;

                    info = new ControllerPollingInfo
                    {
                        success = true,
                        controllerId = ctrl.id,
                        controllerName = ctrl.name,
                        controllerType = ctrl.type,
                        elementType = ControllerElementType.Button,
                        elementIndex = btn.index,
                        axisPole = Pole.Positive,
                        elementIdentifierName = btn.name,
                        elementIdentifierId = btn.id,
                        keyboardKey = ctrl.type == ControllerType.Keyboard ? (KeyCode)btn.id : KeyCode.None
                    };
                    return true;
                }
            }

            if (_options.allowAxes && ctrl is ControllerWithAxes cwa)
            {
                for (int i = 0; i < cwa.Axes.Count; i++)
                {
                    var axis = cwa.Axes[i];
                    if (ctrl.type == ControllerType.Mouse)
                    {
                        if (axis.id == 0 && _options.ignoreMouseXAxis) continue;
                        if (axis.id == 1 && _options.ignoreMouseYAxis) continue;
                    }
                    float thresh = ctrl.type == ControllerType.Mouse ? 0.5f : 0.65f;
                    float prevThresh = ctrl.type == ControllerType.Mouse ? 0.2f : 0.4f;
                    if (Mathf.Abs(axis.value) >= thresh && Mathf.Abs(axis.valuePrev) < prevThresh)
                    {
                        Pole pole = axis.value >= 0f ? Pole.Positive : Pole.Negative;
                        info = new ControllerPollingInfo
                        {
                            success = true,
                            controllerId = ctrl.id,
                            controllerName = ctrl.name,
                            controllerType = ctrl.type,
                            elementType = ControllerElementType.Axis,
                            elementIndex = axis.index,
                            axisPole = pole,
                            elementIdentifierName = axis.elementIdentifier != null
                                ? axis.elementIdentifier.GetDisplayName(ControllerElementType.Axis, pole == Pole.Positive ? AxisRange.Positive : AxisRange.Negative)
                                : axis.name,
                            elementIdentifierId = axis.id,
                            keyboardKey = KeyCode.None
                        };
                        return true;
                    }
                }
            }

            return false;
        }
    }
}

namespace Rewired.Data
{
    public abstract class UserDataStore : MonoBehaviour, IUserDataStore
    {
        private void OnDestroy()
        {
            if (ReInput.userDataStore == (IUserDataStore)this)
                ReInput.SetUserDataStore(null);
            ReInput.ControllerConnectedEvent -= HandleControllerConnected;
            ReInput.ControllerDisconnectedEvent -= HandleControllerDisconnected;
            ReInput.ControllerPreDisconnectEvent -= HandleControllerPreDisconnect;
        }

        internal void Initialize()
        {
            ReInput.ControllerConnectedEvent -= HandleControllerConnected;
            ReInput.ControllerConnectedEvent += HandleControllerConnected;
            ReInput.ControllerDisconnectedEvent -= HandleControllerDisconnected;
            ReInput.ControllerDisconnectedEvent += HandleControllerDisconnected;
            ReInput.ControllerPreDisconnectEvent -= HandleControllerPreDisconnect;
            ReInput.ControllerPreDisconnectEvent += HandleControllerPreDisconnect;
            OnInitialize();
        }

        private void HandleControllerConnected(ControllerStatusChangedEventArgs args) => OnControllerConnected(args);
        private void HandleControllerDisconnected(ControllerStatusChangedEventArgs args) => OnControllerDisconnected(args);
        private void HandleControllerPreDisconnect(ControllerStatusChangedEventArgs args)
        {
            OnControllerPreDisconnect(args);
        }

        public abstract void Load();
        public abstract void LoadControllerData(int playerId, ControllerType controllerType, int controllerId);
        public abstract void LoadControllerData(ControllerType controllerType, int controllerId);
        public abstract void LoadPlayerData(int playerId);
        public abstract void LoadInputBehavior(int playerId, int behaviorId);
        public abstract void Save();
        public abstract void SaveControllerData(int playerId, ControllerType controllerType, int controllerId);
        public abstract void SaveControllerData(ControllerType controllerType, int controllerId);
        public abstract void SavePlayerData(int playerId);
        public abstract void SaveInputBehavior(int playerId, int behaviorId);

        public virtual void SaveControllerMap(int playerId, ControllerMap controllerMap) { }
        public virtual ControllerMap LoadControllerMap(int playerId, ControllerIdentifier controllerIdentifier, int categoryId, int layoutId) => null;

        protected abstract void OnInitialize();
        protected abstract void OnControllerConnected(ControllerStatusChangedEventArgs args);
        protected abstract void OnControllerDisconnected(ControllerStatusChangedEventArgs args);

        [Obsolete("This method is deprecated and will be removed in a future version. Use OnControllerPreDisconnect instead.", false)]
        protected virtual void OnControllerPreDiscconnect(ControllerStatusChangedEventArgs args) { }

        protected virtual void OnControllerPreDisconnect(ControllerStatusChangedEventArgs args)
        {
#pragma warning disable 618
            OnControllerPreDiscconnect(args);
#pragma warning restore 618
        }
    }
}

namespace Rewired.Components
{
    [Serializable]
    public class PlayerController : MonoBehaviour
    {
#pragma warning disable 0169
        [SerializeField] private InputManager_Base _rewiredInputManager;
#pragma warning restore 0169
        [SerializeField] private int _playerId;

        public int playerId { get => _playerId; set => _playerId = value; }
        public virtual int buttonCount => 3;
        public virtual bool GetButtonDown(int button) => Input.GetMouseButtonDown(button);
        public virtual bool GetButtonUp(int button) => Input.GetMouseButtonUp(button);
        public virtual bool GetButton(int button) => Input.GetMouseButton(button);
    }

    [Serializable]
    public sealed class PlayerMouse : PlayerController, IMouseInputSource
    {
        [SerializeField] private bool _defaultToCenter = true;
        [SerializeField] private float _pointerSpeed = 1f;
        [SerializeField] private bool _useHardwarePointerPosition = true;
        [SerializeField] private bool _clampToMovementArea = true;
        [SerializeField] private Rect _movementArea = new Rect(0, 0, 1, 1);

        public bool defaultToCenter { get => _defaultToCenter; set => _defaultToCenter = value; }
        public float pointerSpeed { get => _pointerSpeed; set => _pointerSpeed = value; }
        public bool useHardwarePointerPosition { get => _useHardwarePointerPosition; set => _useHardwarePointerPosition = value; }
        public bool clampToMovementArea { get => _clampToMovementArea; set => _clampToMovementArea = value; }
        public Vector2 screenPosition { get; set; }
        public Vector2 screenPositionDelta => ReInput.controllers?.Mouse?.screenPositionDelta ?? Vector2.zero;
        public Vector2 wheelDelta => Input.mouseScrollDelta;

        bool IMouseInputSource.enabled => isActiveAndEnabled;
        bool IMouseInputSource.locked => Cursor.lockState == CursorLockMode.Locked;
        Vector2 IMouseInputSource.screenPosition => _useHardwarePointerPosition ? (Vector2)Input.mousePosition : screenPosition;
        Vector2 IMouseInputSource.screenPositionDelta => screenPositionDelta;
        Vector2 IMouseInputSource.wheelDelta => wheelDelta;
    }
}
