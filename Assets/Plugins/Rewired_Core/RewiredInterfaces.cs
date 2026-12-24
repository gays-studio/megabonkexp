using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired
{
    public interface IControllerElementTarget
    {
        int elementIdentifierId { get; }
        AxisRange axisRange { get; }
        bool hasTarget { get; }
        ControllerElementType elementType { get; }
        string descriptiveName { get; }
        Controller controller { get; }
        Controller.Element element { get; }
    }

    public struct ControllerElementTarget
    {
        private Controller.Element _element;
        private AxisRange _axisRange;

        public int elementIdentifierId => _element != null ? _element.id : -1;
        public AxisRange axisRange { get => _axisRange; set => _axisRange = value; }
        public bool hasTarget => _element != null;
        public ControllerElementType elementType => _element != null ? _element.type : ControllerElementType.Button;
        public string descriptiveName => _element != null ? _element.name : string.Empty;
        public Controller controller => _element != null ? _element.controller : null;
        public Controller.Element element { get => _element; set => _element = value; }

        public ControllerElementTarget(ActionElementMap actionElementMap)
        {
            _element = actionElementMap?.controllerMap?.controller?.GetElementById(actionElementMap.elementIdentifierId);
            _axisRange = actionElementMap != null ? actionElementMap.axisRange : AxisRange.Full;
        }

        public ControllerElementTarget(ControllerElementTarget other)
        {
            _element = other._element;
            _axisRange = other._axisRange;
        }

        public ControllerElementTarget(IControllerElementTarget target)
        {
            _element = target?.element;
            _axisRange = target != null ? target.axisRange : AxisRange.Full;
        }

        public static implicit operator ControllerElementTarget(ActionElementMap actionElementMap)
        {
            return new ControllerElementTarget(actionElementMap);
        }
    }

    public struct ControllerTemplateElementTarget
    {
        private IControllerTemplateElement _element;
        private AxisRange _axisRange;

        public AxisRange axisRange { get => _axisRange; set => _axisRange = value; }
        public ControllerTemplateElementType elementType => _element != null ? _element.type : ControllerTemplateElementType.Button;
        public string descriptiveName => _element != null ? _element.descriptiveName : string.Empty;
        public IControllerTemplateElement element { get => _element; set => _element = value; }
        public IControllerTemplate template => null;
        public bool hasTarget => _element != null;

        internal ControllerTemplateElementTarget(IControllerTemplateElement element, AxisRange axisRange)
        {
            _element = element;
            _axisRange = axisRange;
        }

        public ControllerTemplateElementTarget(ControllerTemplateElementTarget other)
        {
            _element = other._element;
            _axisRange = other._axisRange;
        }
    }

    public interface IControllerTemplateElementSource
    {
        ControllerTemplateElementSourceType type { get; }
    }

    public interface IControllerTemplateAxisSource : IControllerTemplateElementSource
    {
        bool splitAxis { get; }
        IControllerElementTarget fullTarget { get; }
        IControllerElementTarget positiveTarget { get; }
        IControllerElementTarget negativeTarget { get; }
    }

    public interface IControllerTemplateButtonSource : IControllerTemplateElementSource
    {
        IControllerElementTarget target { get; }
    }

    public interface IControllerTemplate
    {
        Controller controller { get; }
        string name { get; }
        Guid typeGuid { get; }
        IList<IControllerTemplateElement> elements { get; }
        int elementCount { get; }
        IControllerTemplateElement GetElement(int id);
        T GetElement<T>(int id);
        int GetElementTargets(ControllerElementTarget target, IList<ControllerTemplateElementTarget> results);
    }

    public interface IControllerTemplateElement
    {
        int id { get; }
        string descriptiveName { get; }
        ControllerTemplateElementType type { get; }
        bool exists { get; }
        IControllerTemplateElementSource source { get; }
    }

    public interface IControllerTemplateButton : IControllerTemplateElement
    {
        bool value { get; }
        bool valuePrev { get; }
        float pressure { get; }
        float pressurePrev { get; }
        bool justPressed { get; }
        bool justReleased { get; }
        bool justChangedState { get; }
        new IControllerTemplateButtonSource source { get; }
        IControllerTemplateAxis AsAxis { get; }
    }

    public interface IControllerTemplateAxis : IControllerTemplateElement
    {
        string positiveDescriptiveName { get; }
        string negativeDescriptiveName { get; }
        float value { get; }
        float valuePrev { get; }
        new IControllerTemplateAxisSource source { get; }
        IControllerTemplateButton AsButton { get; }
        string GetDescriptiveName(AxisRange axisRange);
    }

    public interface IControllerTemplateStick : IControllerTemplateElement
    {
        Vector3 value { get; }
        Vector3 valuePrev { get; }
        IControllerTemplateAxis horizontal { get; }
        IControllerTemplateAxis vertical { get; }
        IControllerTemplateAxis rotation { get; }
    }

    public interface IControllerTemplateThumbStick : IControllerTemplateElement
    {
        Vector2 value { get; }
        Vector2 valuePrev { get; }
        IControllerTemplateAxis horizontal { get; }
        IControllerTemplateAxis vertical { get; }
        IControllerTemplateButton press { get; }
    }

    public interface IControllerTemplateDPad : IControllerTemplateElement
    {
        Vector2 value { get; }
        Vector2 valuePrev { get; }
        IControllerTemplateButton up { get; }
        IControllerTemplateButton right { get; }
        IControllerTemplateButton down { get; }
        IControllerTemplateButton left { get; }
        IControllerTemplateButton press { get; }
    }

    public interface IControllerTemplateThrottle : IControllerTemplateElement
    {
        float value { get; }
        float valuePrev { get; }
        IControllerTemplateAxis throttle { get; }
        IControllerTemplateButton minDetent { get; }
    }

    public interface IControllerTemplateHat : IControllerTemplateElement
    {
        Vector2 value { get; }
        Vector2 valuePrev { get; }
        IControllerTemplateButton up { get; }
        IControllerTemplateButton upRight { get; }
        IControllerTemplateButton right { get; }
        IControllerTemplateButton downRight { get; }
        IControllerTemplateButton down { get; }
        IControllerTemplateButton downLeft { get; }
        IControllerTemplateButton left { get; }
        IControllerTemplateButton upLeft { get; }
    }

    public interface IControllerTemplateYoke : IControllerTemplateElement
    {
        Vector2 value { get; }
        Vector2 valuePrev { get; }
        IControllerTemplateAxis rotation { get; }
        IControllerTemplateAxis pushPull { get; }
    }

    public interface IControllerTemplateStick6D : IControllerTemplateElement
    {
        Vector3 position { get; }
        Vector3 positionPrev { get; }
        Vector3 rotation { get; }
        Vector3 rotationPrev { get; }
        IControllerTemplateAxis positionX { get; }
        IControllerTemplateAxis positionY { get; }
        IControllerTemplateAxis positionZ { get; }
        IControllerTemplateAxis rotationX { get; }
        IControllerTemplateAxis rotationY { get; }
        IControllerTemplateAxis rotationZ { get; }
    }
}

namespace Rewired.Interfaces
{
    public interface IGlyphProvider
    {
        bool TryGetGlyph(string key, out object result);
    }

    public interface ILocalizedStringProvider
    {
        bool TryGetLocalizedString(string key, out string result);
    }

    public interface IUserDataStore
    {
        void Save();
        void SaveControllerData(int playerId, ControllerType controllerType, int controllerId);
        void SaveControllerData(ControllerType controllerType, int controllerId);
        void SavePlayerData(int playerId);
        void SaveInputBehavior(int playerId, int behaviorId);
        void Load();
        void LoadControllerData(int playerId, ControllerType controllerType, int controllerId);
        void LoadControllerData(ControllerType controllerType, int controllerId);
        void LoadPlayerData(int playerId);
        void LoadInputBehavior(int playerId, int behaviorId);
    }
}

namespace Rewired.UI
{
    public interface IMouseInputSource
    {
        int playerId { get; }
        bool enabled { get; }
        bool locked { get; }
        int buttonCount { get; }
        Vector2 screenPosition { get; }
        Vector2 screenPositionDelta { get; }
        Vector2 wheelDelta { get; }
        bool GetButtonDown(int button);
        bool GetButtonUp(int button);
        bool GetButton(int button);
    }

    public interface ITouchInputSource
    {
        int playerId { get; }
        bool touchSupported { get; }
        int touchCount { get; }
        Touch GetTouch(int index);
    }
}

namespace Rewired.Utils.Interfaces
{
    public interface IExternalTools
    {
        bool isEditorPaused { get; }
        bool UnityInput_IsTouchPressureSupported { get; }

        event Action<bool> EditorPausedStateChangedEvent;
        event Action<uint, bool> XboxOneInput_OnGamepadStateChange;

        void Destroy();
        object GetPlatformInitializer();
        string GetFocusedEditorWindowTitle();
        bool IsEditorSceneViewFocused();
        bool LinuxInput_IsJoystickPreconfigured(string name);
        int XboxOneInput_GetUserIdForGamepad(uint id);
        ulong XboxOneInput_GetControllerId(uint unityJoystickId);
        bool XboxOneInput_IsGamepadActive(uint unityJoystickId);
        string XboxOneInput_GetControllerType(ulong xboxControllerId);
        uint XboxOneInput_GetJoystickId(ulong xboxControllerId);
        void XboxOne_Gamepad_UpdatePlugin();
        bool XboxOne_Gamepad_SetGamepadVibration(ulong xboxOneJoystickId, float leftMotor, float rightMotor, float leftTriggerLevel, float rightTriggerLevel);
        void XboxOne_Gamepad_PulseVibrateMotor(ulong xboxOneJoystickId, int motor, float startLevel, float endLevel, ulong durationMS);
        void GetDeviceVIDPIDs(out List<int> vids, out List<int> pids);
        int GetAndroidAPILevel();
        void WindowsStandalone_ForwardRawInput(IntPtr rawInputHeaderIndices, IntPtr rawInputDataIndices, uint indicesCount, IntPtr rawInputData, uint rawInputDataSize);
        bool UnityUI_Graphic_GetRaycastTarget(object graphic);
        void UnityUI_Graphic_SetRaycastTarget(object graphic, bool value);
        float UnityInput_GetTouchPressure(ref Touch touch);
        float UnityInput_GetTouchMaximumPossiblePressure(ref Touch touch);
        IControllerTemplate CreateControllerTemplate(Guid typeGuid, object payload);
        Type[] GetControllerTemplateTypes();
        Type[] GetControllerTemplateInterfaceTypes();
    }
}

namespace Rewired.Utils.Attributes
{
    [AttributeUsage(AttributeTargets.All, Inherited = false)]
    public class PreserveAttribute : Attribute
    {
        public PreserveAttribute() { }
    }
}

namespace Rewired.Utils.Libraries.TinyJson
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = true)]
    public class DoNotSerializeAttribute : Attribute
    {
        public DoNotSerializeAttribute() { }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = true)]
    public class SerializeAttribute : Attribute
    {
        public string Name;
        public SerializeAttribute() { }
    }
}
