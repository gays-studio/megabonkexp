using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Text;
using Rewired.Config;
using Rewired.Data;
using Rewired.Data.Mapping;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired
{
    public static class ReInput
    {
        public sealed class ConfigHelper
        {
            private ConfigVars Vars => _userData != null ? _userData.ConfigVars : _fallbackConfig;
            private static readonly ConfigVars _fallbackConfig = new ConfigVars();

            public bool autoAssignJoysticks { get => Vars.autoAssignJoysticks; set => Vars.autoAssignJoysticks = value; }
            public bool ignoreInputWhenAppNotInFocus
            {
                get => Vars.GetCurrentPlatformVars().ignoreInputWhenAppNotInFocus;
                set => Vars.GetCurrentPlatformVars().ignoreInputWhenAppNotInFocus = value;
            }
            public bool alwaysUseUnityInput { get => Vars.alwaysUseUnityInput; set => Vars.alwaysUseUnityInput = value; }
            public UpdateMode updateMode { get => Vars.updateMode; set => Vars.updateMode = value; }
            public UpdateLoopSetting updateLoop { get => Vars.updateLoop; set => Vars.updateLoop = value; }
            public int maxJoysticksPerPlayer { get => Vars.maxJoysticksPerPlayer; set => Vars.maxJoysticksPerPlayer = value; }
            public bool assignJoysticksToPlayingPlayersOnly { get => Vars.assignJoysticksToPlayingPlayersOnly; set => Vars.assignJoysticksToPlayingPlayersOnly = value; }
            public bool distributeJoysticksEvenly { get => Vars.distributeJoysticksEvenly; set => Vars.distributeJoysticksEvenly = value; }
            public bool reassignJoystickToPreviousOwnerOnReconnect { get => Vars.reassignJoystickToPreviousOwnerOnReconnect; set => Vars.reassignJoystickToPreviousOwnerOnReconnect = value; }
            public bool useXInput { get => Vars.useXInput; set => Vars.useXInput = value; }
            public bool nativeMouseSupport { get => Vars.useNativeMouse; set => Vars.useNativeMouse = value; }
            public bool enhancedDeviceSupport { get => Vars.useEnhancedDeviceSupport; set => Vars.useEnhancedDeviceSupport = value; }
            public DeadZone2DType defaultJoystickAxis2DDeadZoneType { get => Vars.defaultJoystickAxis2DDeadZoneType; set => Vars.defaultJoystickAxis2DDeadZoneType = value; }
            public AxisSensitivity2DType defaultJoystickAxis2DSensitivityType { get => Vars.defaultJoystickAxis2DSensitivityType; set => Vars.defaultJoystickAxis2DSensitivityType = value; }
            public AxisSensitivityType defaultAxisSensitivityType { get => Vars.defaultAxisSensitivityType; set => Vars.defaultAxisSensitivityType = value; }
            public bool force4WayHats { get => Vars.force4WayHats; set => Vars.force4WayHats = value; }
            public ThrottleCalibrationMode throttleCalibrationMode { get => Vars.throttleCalibrationMode; set => Vars.throttleCalibrationMode = value; }
            public bool activateActionButtonsOnNegativeValue { get => Vars.activateActionButtonsOnNegativeValue; set => Vars.activateActionButtonsOnNegativeValue = value; }
            public LogLevelFlags logLevel { get => Vars.logLevel; set => Vars.logLevel = value; }
        }

        public sealed class TimeHelper
        {
            public float unscaledDeltaTime => Time.unscaledDeltaTime;
            public double unscaledTime => _unscaledTime;
            public uint currentFrame => _currentFrame;
        }

        public sealed class GlyphHelper
        {
            public IGlyphProvider glyphProvider { get; set; }
            public bool prefetch { get; set; }
            public void Reload() { }
        }

        public sealed class LocalizationHelper
        {
            public ILocalizedStringProvider localizedStringProvider { get; set; }
            public bool prefetch { get; set; }
            public void Reload() { }
        }

        public sealed class UnityTouch
        {
            public bool touchSupported => Input.touchSupported;
            public int touchCount => Input.touchCount;
            public Touch GetTouch(int index) => Input.GetTouch(index);
        }

        public sealed class PlayerHelper
        {
            public int playerCount => _gamePlayers.Count;
            public int allPlayerCount => _allPlayers.Count;
            public IList<Player> Players => _gamePlayersReadOnly;
            public IList<Player> AllPlayers => _allPlayersReadOnly;
            public Player SystemPlayer => _systemPlayer;

            public IList<Player> GetPlayers(bool includeSystemPlayer = false)
                => includeSystemPlayer ? _allPlayersReadOnly : _gamePlayersReadOnly;

            public Player GetPlayer(int playerId)
            {
                if (_systemPlayer != null && _systemPlayer.id == playerId) return _systemPlayer;
                for (int i = 0; i < _gamePlayers.Count; i++)
                    if (_gamePlayers[i].id == playerId) return _gamePlayers[i];
                return null;
            }

            public Player GetPlayer(string name)
            {
                if (string.IsNullOrEmpty(name)) return null;
                for (int i = 0; i < _allPlayers.Count; i++)
                    if (_allPlayers[i].name == name) return _allPlayers[i];
                return null;
            }

            public Player GetSystemPlayer() => _systemPlayer;

            public int GetPlayerId(string playerName)
            {
                var p = GetPlayer(playerName);
                return p != null ? p.id : -1;
            }

            public string[] GetPlayerNames(bool includeSystemPlayer = false)
            {
                var src = GetPlayers(includeSystemPlayer);
                var arr = new string[src.Count];
                for (int i = 0; i < src.Count; i++) arr[i] = src[i].name;
                return arr;
            }

            public string[] GetPlayerDescriptiveNames(bool includeSystemPlayer = false)
            {
                var src = GetPlayers(includeSystemPlayer);
                var arr = new string[src.Count];
                for (int i = 0; i < src.Count; i++) arr[i] = src[i].descriptiveName;
                return arr;
            }

            public int[] GetPlayerIds(bool includeSystemPlayer = false)
            {
                var src = GetPlayers(includeSystemPlayer);
                var arr = new int[src.Count];
                for (int i = 0; i < src.Count; i++) arr[i] = src[i].id;
                return arr;
            }
        }

        public sealed class ControllerHelper
        {
            public sealed class PollingHelper { }
            public sealed class ConflictCheckingHelper { }

            public readonly PollingHelper polling = new PollingHelper();
            public readonly ConflictCheckingHelper conflictChecking = new ConflictCheckingHelper();

            public Keyboard Keyboard => _keyboard;
            public Mouse Mouse => _mouse;
            public int joystickCount => _joysticks.Count;
            public IList<Joystick> Joysticks => _joysticksReadOnly;
            public int customControllerCount => _customControllers.Count;
            public IList<CustomController> CustomControllers => _customControllersReadOnly;

            public int controllerCount => (_keyboard != null ? 1 : 0) + (_mouse != null ? 1 : 0) + _joysticks.Count + _customControllers.Count;

            public IList<Controller> Controllers
            {
                get
                {
                    var list = new List<Controller>(controllerCount);
                    if (_keyboard != null) list.Add(_keyboard);
                    if (_mouse != null) list.Add(_mouse);
                    for (int i = 0; i < _joysticks.Count; i++) list.Add(_joysticks[i]);
                    for (int i = 0; i < _customControllers.Count; i++) list.Add(_customControllers[i]);
                    return list;
                }
            }

            public int GetControllerCount(ControllerType controllerType)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return _keyboard != null ? 1 : 0;
                    case ControllerType.Mouse: return _mouse != null ? 1 : 0;
                    case ControllerType.Joystick: return _joysticks.Count;
                    case ControllerType.Custom: return _customControllers.Count;
                    default: return 0;
                }
            }

            public Controller GetController(ControllerType controllerType, int controllerId)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return _keyboard;
                    case ControllerType.Mouse: return _mouse;
                    case ControllerType.Joystick: return GetJoystick(controllerId);
                    case ControllerType.Custom: return GetCustomController(controllerId);
                    default: return null;
                }
            }

            public Controller GetController(ControllerIdentifier identifier)
                => GetController(identifier.controllerType, identifier.controllerId);

            public T GetController<T>(int controllerId) where T : Controller
            {
                if (typeof(T) == typeof(Keyboard)) return _keyboard as T;
                if (typeof(T) == typeof(Mouse)) return _mouse as T;
                if (typeof(T) == typeof(Joystick)) return GetJoystick(controllerId) as T;
                if (typeof(T) == typeof(CustomController)) return GetCustomController(controllerId) as T;
                return null;
            }

            public Controller[] GetControllers(ControllerType controllerType)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return _keyboard != null ? new Controller[] { _keyboard } : Array.Empty<Controller>();
                    case ControllerType.Mouse: return _mouse != null ? new Controller[] { _mouse } : Array.Empty<Controller>();
                    case ControllerType.Joystick:
                        var ja = new Controller[_joysticks.Count];
                        for (int i = 0; i < _joysticks.Count; i++) ja[i] = _joysticks[i];
                        return ja;
                    case ControllerType.Custom:
                        var ca = new Controller[_customControllers.Count];
                        for (int i = 0; i < _customControllers.Count; i++) ca[i] = _customControllers[i];
                        return ca;
                    default: return Array.Empty<Controller>();
                }
            }

            public Joystick GetJoystick(int joystickId)
            {
                for (int i = 0; i < _joysticks.Count; i++)
                    if (_joysticks[i].id == joystickId) return _joysticks[i];
                return null;
            }

            public Joystick[] GetJoysticks() => _joysticks.ToArray();

            public CustomController GetCustomController(int customControllerId)
            {
                for (int i = 0; i < _customControllers.Count; i++)
                    if (_customControllers[i].id == customControllerId) return _customControllers[i];
                return null;
            }

            public bool IsJoystickAssigned(Joystick joystick) => joystick != null && IsJoystickAssigned(joystick.id);

            public bool IsJoystickAssigned(int joystickId)
            {
                for (int i = 0; i < _allPlayers.Count; i++)
                    if (_allPlayers[i].controllers.ContainsController(ControllerType.Joystick, joystickId)) return true;
                return false;
            }

            public bool IsControllerAssigned(ControllerType controllerType, int controllerId)
            {
                for (int i = 0; i < _allPlayers.Count; i++)
                    if (_allPlayers[i].controllers.ContainsController(controllerType, controllerId)) return true;
                return false;
            }

            public void RemoveControllerFromAllPlayers(Controller controller, bool includeSystemPlayer = true)
            {
                if (controller == null) return;
                RemoveControllerFromAllPlayers(controller.type, controller.id, includeSystemPlayer);
            }

            public void RemoveControllerFromAllPlayers(ControllerType controllerType, int controllerId, bool includeSystemPlayer = true)
            {
                var list = includeSystemPlayer ? _allPlayers : _gamePlayers;
                for (int i = 0; i < list.Count; i++)
                    list[i].controllers.RemoveController(controllerType, controllerId);
            }

            public void AutoAssignJoysticks()
            {
                for (int i = 0; i < _joysticks.Count; i++)
                {
                    var joy = _joysticks[i];
                    if (IsJoystickAssigned(joy)) continue;
                    AutoAssignSingleJoystick(joy);
                }
            }
        }

        public sealed class MappingHelper
        {
            public IList<InputAction> Actions => _actionsReadOnly;
            public IList<InputMapCategory> MapCategories => _mapCategoriesReadOnly;
            public IList<InputCategory> ActionCategories => _actionCategoriesReadOnly;
            public IList<InputLayout> JoystickLayouts => _joystickLayoutsReadOnly;
            public IList<InputLayout> KeyboardLayouts => _keyboardLayoutsReadOnly;
            public IList<InputLayout> MouseLayouts => _mouseLayoutsReadOnly;
            public IList<InputLayout> CustomControllerLayouts => _customControllerLayoutsReadOnly;

            public IEnumerable<InputAction> UserAssignableActions
            {
                get
                {
                    for (int i = 0; i < _actions.Count; i++)
                        if (_actions[i].userAssignable) yield return _actions[i];
                }
            }

            public IEnumerable<InputMapCategory> UserAssignableMapCategories
            {
                get
                {
                    for (int i = 0; i < _mapCategories.Count; i++)
                        if (_mapCategories[i].userAssignable) yield return _mapCategories[i];
                }
            }

            public IEnumerable<InputCategory> UserAssignableActionCategories
            {
                get
                {
                    for (int i = 0; i < _actionCategories.Count; i++)
                        if (_actionCategories[i].userAssignable) yield return _actionCategories[i];
                }
            }

            public InputAction GetAction(int actionId)
                => _actionsById.TryGetValue(actionId, out var a) ? a : null;

            public InputAction GetAction(string name)
                => !string.IsNullOrEmpty(name) && _actionsByName.TryGetValue(name, out var a) ? a : null;

            public int GetActionId(string name)
            {
                var a = GetAction(name);
                return a != null ? a.id : -1;
            }

            public InputMapCategory GetMapCategory(int mapCategoryId)
            {
                for (int i = 0; i < _mapCategories.Count; i++)
                    if (_mapCategories[i].id == mapCategoryId) return _mapCategories[i];
                return null;
            }

            public InputMapCategory GetMapCategory(string name)
            {
                for (int i = 0; i < _mapCategories.Count; i++)
                    if (_mapCategories[i].name == name) return _mapCategories[i];
                return null;
            }

            public int GetMapCategoryId(string name)
            {
                var c = GetMapCategory(name);
                return c != null ? c.id : -1;
            }

            public bool IsMapCategoryUserAssignable(int mapCategoryId)
            {
                var c = GetMapCategory(mapCategoryId);
                return c == null || c.userAssignable;
            }

            public InputCategory GetActionCategory(int categoryId)
            {
                for (int i = 0; i < _actionCategories.Count; i++)
                    if (_actionCategories[i].id == categoryId) return _actionCategories[i];
                return null;
            }

            public InputCategory GetActionCategory(string name)
            {
                for (int i = 0; i < _actionCategories.Count; i++)
                    if (_actionCategories[i].name == name) return _actionCategories[i];
                return null;
            }

            public int GetActionCategoryId(string name)
            {
                var c = GetActionCategory(name);
                return c != null ? c.id : -1;
            }

            public IList<InputLayout> MapLayouts(ControllerType controllerType)
            {
                switch (controllerType)
                {
                    case ControllerType.Keyboard: return _keyboardLayoutsReadOnly;
                    case ControllerType.Mouse: return _mouseLayoutsReadOnly;
                    case ControllerType.Joystick: return _joystickLayoutsReadOnly;
                    case ControllerType.Custom: return _customControllerLayoutsReadOnly;
                    default: return Array.Empty<InputLayout>();
                }
            }

            public InputLayout GetLayout(ControllerType controllerType, int layoutId)
            {
                var list = MapLayouts(controllerType);
                for (int i = 0; i < list.Count; i++)
                    if (list[i].id == layoutId) return list[i];
                return null;
            }

            public InputLayout GetLayout(ControllerType controllerType, string name)
            {
                var list = MapLayouts(controllerType);
                for (int i = 0; i < list.Count; i++)
                    if (list[i].name == name) return list[i];
                return null;
            }

            public int GetLayoutId(ControllerType controllerType, string name)
            {
                var l = GetLayout(controllerType, name);
                return l != null ? l.id : -1;
            }

            public IList<InputBehavior> GetInputBehaviors(int playerId)
            {
                var p = players.GetPlayer(playerId);
                return p != null ? p.controllers.maps.InputBehaviors : Array.Empty<InputBehavior>();
            }

            public InputBehavior GetInputBehavior(int playerId, int behaviorId)
            {
                var p = players.GetPlayer(playerId);
                return p?.controllers.maps.GetInputBehavior(behaviorId);
            }

            public InputBehavior GetInputBehavior(int playerId, string behaviorName)
            {
                var p = players.GetPlayer(playerId);
                return p?.controllers.maps.GetInputBehavior(behaviorName);
            }

            public ControllerMap GetControllerMapInstance(Controller controller, int mapCategoryId, int layoutId)
            {
                if (controller == null) return null;
                return BuildControllerMapInstance(controller.type, controller.id, controller.hardwareTypeGuid, mapCategoryId, layoutId);
            }

            public ControllerMap GetControllerMapInstance(Controller controller, string mapCategoryName, string layoutName)
            {
                if (controller == null) return null;
                int catId = GetMapCategoryId(mapCategoryName);
                int layId = GetLayoutId(controller.type, layoutName);
                if (catId < 0 || layId < 0) return null;
                return GetControllerMapInstance(controller, catId, layId);
            }

            public ControllerMap GetControllerMapInstance(ControllerIdentifier controllerIdentifier, int mapCategoryId, int layoutId)
            {
                return BuildControllerMapInstance(controllerIdentifier.controllerType, controllerIdentifier.controllerId, controllerIdentifier.hardwareTypeGuid, mapCategoryId, layoutId);
            }

            public ControllerMap GetControllerMapInstance(ControllerIdentifier controllerIdentifier, string mapCategoryName, string layoutName)
            {
                int catId = GetMapCategoryId(mapCategoryName);
                int layId = GetLayoutId(controllerIdentifier.controllerType, layoutName);
                if (catId < 0 || layId < 0) return null;
                return GetControllerMapInstance(controllerIdentifier, catId, layId);
            }

            public KeyboardMap GetKeyboardMapInstance(int mapCategoryId, int layoutId)
                => BuildControllerMapInstance(ControllerType.Keyboard, 0, Guid.Empty, mapCategoryId, layoutId) as KeyboardMap;

            public MouseMap GetMouseMapInstance(int mapCategoryId, int layoutId)
                => BuildControllerMapInstance(ControllerType.Mouse, 0, Guid.Empty, mapCategoryId, layoutId) as MouseMap;

            public JoystickMap GetJoystickMapInstance(Joystick joystick, int mapCategoryId, int layoutId)
                => joystick != null ? BuildControllerMapInstance(ControllerType.Joystick, joystick.id, joystick.hardwareTypeGuid, mapCategoryId, layoutId) as JoystickMap : null;

            public ControllerMap GetControllerMap(int id)
            {
                for (int i = 0; i < _allPlayers.Count; i++)
                {
                    var m = _allPlayers[i].controllers.maps.GetMap(id);
                    if (m != null) return m;
                }
                return null;
            }

            public ActionElementMap GetActionElementMap(int id)
            {
                for (int i = 0; i < _allPlayers.Count; i++)
                {
                    foreach (var m in _allPlayers[i].controllers.maps.GetAllMaps())
                    {
                        var aem = m.GetElementMap(id);
                        if (aem != null) return aem;
                    }
                }
                return null;
            }
        }

        private static bool _isReady;
        private static UserData _userData;
        private static ControllerDataFiles _controllerDataFiles;
        private static IUserDataStore _userDataStore;

        private static double _unscaledTime;
        private static uint _currentFrame;
        private static bool _appHasFocus = true;
        private static double _lastJoystickScanTime = -10.0;
        private static int _nextJoystickId;

        private static Keyboard _keyboard;
        private static Mouse _mouse;
        private static readonly List<Joystick> _joysticks = new List<Joystick>();
        private static readonly ReadOnlyCollection<Joystick> _joysticksReadOnly = new ReadOnlyCollection<Joystick>(_joysticks);
        private static readonly Dictionary<int, Joystick> _joysticksByUnitySlot = new Dictionary<int, Joystick>();
        private static readonly List<CustomController> _customControllers = new List<CustomController>();
        private static readonly ReadOnlyCollection<CustomController> _customControllersReadOnly = new ReadOnlyCollection<CustomController>(_customControllers);

        private static Player _systemPlayer;
        private static readonly List<Player> _gamePlayers = new List<Player>();
        private static readonly ReadOnlyCollection<Player> _gamePlayersReadOnly = new ReadOnlyCollection<Player>(_gamePlayers);
        private static readonly List<Player> _allPlayers = new List<Player>();
        private static readonly ReadOnlyCollection<Player> _allPlayersReadOnly = new ReadOnlyCollection<Player>(_allPlayers);

        private static readonly List<InputAction> _actions = new List<InputAction>();
        private static readonly ReadOnlyCollection<InputAction> _actionsReadOnly = new ReadOnlyCollection<InputAction>(_actions);
        private static readonly Dictionary<int, InputAction> _actionsById = new Dictionary<int, InputAction>();
        private static readonly Dictionary<string, InputAction> _actionsByName = new Dictionary<string, InputAction>();

        private static readonly List<InputMapCategory> _mapCategories = new List<InputMapCategory>();
        private static readonly ReadOnlyCollection<InputMapCategory> _mapCategoriesReadOnly = new ReadOnlyCollection<InputMapCategory>(_mapCategories);
        private static readonly List<InputCategory> _actionCategories = new List<InputCategory>();
        private static readonly ReadOnlyCollection<InputCategory> _actionCategoriesReadOnly = new ReadOnlyCollection<InputCategory>(_actionCategories);
        private static readonly List<InputLayout> _joystickLayouts = new List<InputLayout>();
        private static readonly ReadOnlyCollection<InputLayout> _joystickLayoutsReadOnly = new ReadOnlyCollection<InputLayout>(_joystickLayouts);
        private static readonly List<InputLayout> _keyboardLayouts = new List<InputLayout>();
        private static readonly ReadOnlyCollection<InputLayout> _keyboardLayoutsReadOnly = new ReadOnlyCollection<InputLayout>(_keyboardLayouts);
        private static readonly List<InputLayout> _mouseLayouts = new List<InputLayout>();
        private static readonly ReadOnlyCollection<InputLayout> _mouseLayoutsReadOnly = new ReadOnlyCollection<InputLayout>(_mouseLayouts);
        private static readonly List<InputLayout> _customControllerLayouts = new List<InputLayout>();
        private static readonly ReadOnlyCollection<InputLayout> _customControllerLayoutsReadOnly = new ReadOnlyCollection<InputLayout>(_customControllerLayouts);

        private static readonly List<InputMapper> _activeInputMappers = new List<InputMapper>();

        public static readonly PlayerHelper players = new PlayerHelper();
        public static readonly ControllerHelper controllers = new ControllerHelper();
        public static readonly MappingHelper mapping = new MappingHelper();
        public static readonly UnityTouch touch = new UnityTouch();
        public static readonly TimeHelper time = new TimeHelper();
        public static readonly ConfigHelper configuration = new ConfigHelper();
        public static readonly LocalizationHelper localization = new LocalizationHelper();
        public static readonly GlyphHelper glyphs = new GlyphHelper();

        public static IUserDataStore userDataStore => _userDataStore;
        public static string programVersion => "1.1.50.0";
        public static bool usingUnityInput => true;
        public static bool unityJoystickIdentificationRequired => false;
        public static bool isReady => _isReady;

        internal static double CurrentTime => _unscaledTime;

        public static event Action<ControllerStatusChangedEventArgs> ControllerConnectedEvent;
        public static event Action<ControllerStatusChangedEventArgs> ControllerPreDisconnectEvent;
        public static event Action<ControllerStatusChangedEventArgs> ControllerDisconnectedEvent;
        public static event Action InputSourceUpdateEvent;
#pragma warning disable 0067
        public static event Action EditorRecompileEvent;
#pragma warning restore 0067
        public static event Action PreShutDownEvent;
        public static event Action ShutDownEvent;
        public static event Action InitializedEvent;

        internal static void SetUserDataStore(IUserDataStore store) => _userDataStore = store;
        internal static void SetAppFocus(bool focused) => _appHasFocus = focused;

        internal static void RegisterActiveInputMapper(InputMapper mapper)
        {
            if (mapper != null && !_activeInputMappers.Contains(mapper))
                _activeInputMappers.Add(mapper);
        }

        internal static void UnregisterActiveInputMapper(InputMapper mapper)
        {
            _activeInputMappers.Remove(mapper);
        }

        internal static void Initialize(UserData userData, ControllerDataFiles dataFiles, UserDataStore dataStore)
        {
            ShutDownInternal();

            _userData = userData ?? new UserData();
            _controllerDataFiles = dataFiles;
            _unscaledTime = Time.unscaledTimeAsDouble;
            if (_unscaledTime <= 0.0) _unscaledTime = 0.001;
            _currentFrame = (uint)Time.frameCount;
            _appHasFocus = true;
            _nextJoystickId = 0;

            LoadMetadataFromUserData();

            _keyboard = new Keyboard();
            _mouse = new Mouse();

            BuildPlayers();

            ScanUnityJoysticks(fireEvents: false);

            for (int i = 0; i < _allPlayers.Count; i++)
            {
                var p = _allPlayers[i];
                if (p._editorData != null)
                {
                    if (p._editorData.assignKeyboardOnStart)
                    {
                        p.controllers.hasKeyboard = true;
                        LoadDefaultMapsForPlayer(p, ControllerType.Keyboard);
                    }
                    if (p._editorData.assignMouseOnStart)
                    {
                        p.controllers.hasMouse = true;
                        LoadDefaultMapsForPlayer(p, ControllerType.Mouse);
                    }
                }
            }

            if (configuration.autoAssignJoysticks)
                controllers.AutoAssignJoysticks();

            _isReady = true;

            _userDataStore = dataStore;
            if (dataStore != null)
            {
                try { dataStore.Initialize(); }
                catch (Exception ex) { Debug.LogError("Rewired: UserDataStore.Initialize failed: " + ex); }
            }
        }

        internal static void InvokeInitializedEvent()
        {
            try { InitializedEvent?.Invoke(); }
            catch (Exception ex) { Debug.LogError("Rewired: Exception in InitializedEvent: " + ex); }
        }

        internal static void ShutDownInternal()
        {
            if (!_isReady) return;
            try { PreShutDownEvent?.Invoke(); } catch { }
            _isReady = false;
            _activeInputMappers.Clear();
            _joysticks.Clear();
            _joysticksByUnitySlot.Clear();
            _customControllers.Clear();
            _gamePlayers.Clear();
            _allPlayers.Clear();
            _systemPlayer = null;
            _actions.Clear();
            _actionsById.Clear();
            _actionsByName.Clear();
            _mapCategories.Clear();
            _actionCategories.Clear();
            _joystickLayouts.Clear();
            _keyboardLayouts.Clear();
            _mouseLayouts.Clear();
            _customControllerLayouts.Clear();
            _userDataStore = null;
            try { ShutDownEvent?.Invoke(); } catch { }
        }

        public static void Update()
        {
            if (!_isReady) return;
            _unscaledTime = Time.unscaledTimeAsDouble;
            if (_unscaledTime <= 0.0) _unscaledTime = Time.realtimeSinceStartupAsDouble;
            _currentFrame = (uint)Time.frameCount;

            if (_unscaledTime - _lastJoystickScanTime >= 0.5)
            {
                _lastJoystickScanTime = _unscaledTime;
                ScanUnityJoysticks(fireEvents: true);
            }

            _keyboard?.UpdateInput(_unscaledTime);
            _mouse?.UpdateInput(_unscaledTime);
            for (int i = 0; i < _joysticks.Count; i++)
                _joysticks[i].UpdateInput(_unscaledTime);

            try { InputSourceUpdateEvent?.Invoke(); } catch { }

            bool ignoreUnfocused = configuration.ignoreInputWhenAppNotInFocus;
            for (int i = 0; i < _allPlayers.Count; i++)
                _allPlayers[i].UpdateActions(_actions, _unscaledTime, _appHasFocus, ignoreUnfocused);

            if (_activeInputMappers.Count > 0)
            {
                var snapshot = _activeInputMappers.ToArray();
                for (int i = 0; i < snapshot.Length; i++)
                    snapshot[i].UpdatePolling(_unscaledTime);
            }
        }

        public static void Reset()
        {
            if (!_isReady) return;
            for (int i = 0; i < _allPlayers.Count; i++)
            {
                var p = _allPlayers[i];
                LoadDefaultMapsForPlayer(p, ControllerType.Keyboard);
                LoadDefaultMapsForPlayer(p, ControllerType.Mouse);
                LoadDefaultMapsForPlayer(p, ControllerType.Joystick);
            }
        }

        private static void LoadMetadataFromUserData()
        {
            _actions.Clear();
            _actionsById.Clear();
            _actionsByName.Clear();
            foreach (var a in _userData.ActionsList)
            {
                if (a == null) continue;
                var clone = a.Clone();
                _actions.Add(clone);
                _actionsById[clone.id] = clone;
                if (!string.IsNullOrEmpty(clone.name))
                    _actionsByName[clone.name] = clone;
            }

            _mapCategories.Clear();
            foreach (var mc in _userData.MapCategoriesList)
                if (mc != null) _mapCategories.Add(new InputMapCategory(mc));
            if (_mapCategories.Count == 0)
                _mapCategories.Add(new InputMapCategory { id = 0, name = "Default", descriptiveName = "Default", userAssignable = true });

            _actionCategories.Clear();
            foreach (var ac in _userData.ActionCategoriesList)
                if (ac != null) _actionCategories.Add(new InputActionCategory(ac));

            _joystickLayouts.Clear();
            foreach (var l in _userData.JoystickLayoutsList) if (l != null) _joystickLayouts.Add(l.Clone());
            if (_joystickLayouts.Count == 0) _joystickLayouts.Add(new InputLayout { id = 0, name = "Default", descriptiveName = "Default" });

            _keyboardLayouts.Clear();
            foreach (var l in _userData.KeyboardLayoutsList) if (l != null) _keyboardLayouts.Add(l.Clone());
            if (_keyboardLayouts.Count == 0) _keyboardLayouts.Add(new InputLayout { id = 0, name = "Default", descriptiveName = "Default" });

            _mouseLayouts.Clear();
            foreach (var l in _userData.MouseLayoutsList) if (l != null) _mouseLayouts.Add(l.Clone());
            if (_mouseLayouts.Count == 0) _mouseLayouts.Add(new InputLayout { id = 0, name = "Default", descriptiveName = "Default" });

            _customControllerLayouts.Clear();
            foreach (var l in _userData.CustomControllerLayoutsList) if (l != null) _customControllerLayouts.Add(l.Clone());
            if (_customControllerLayouts.Count == 0) _customControllerLayouts.Add(new InputLayout { id = 0, name = "Default", descriptiveName = "Default" });
        }

        private static void BuildPlayers()
        {
            _gamePlayers.Clear();
            _allPlayers.Clear();
            _systemPlayer = null;

            int nextRuntimeId = 0;
            var behaviors = _userData.InputBehaviorsList;
            if (behaviors.Count == 0)
                behaviors = new List<InputBehavior> { new InputBehavior { id = 0, name = "Default" } };

            foreach (var pe in _userData.PlayersList)
            {
                if (pe == null) continue;
                bool isSystem = pe.id == 9999999 || string.Equals(pe.name, "System", StringComparison.OrdinalIgnoreCase);
                int runtimeId = isSystem ? 9999999 : nextRuntimeId++;
                var player = new Player(runtimeId, pe);
                player.controllers.maps.SetInputBehaviors(behaviors);
                if (isSystem)
                {
                    _systemPlayer = player;
                }
                else
                {
                    _gamePlayers.Add(player);
                }
            }

            if (_systemPlayer == null)
            {
                _systemPlayer = new Player(9999999, new Player_Editor { id = 9999999, name = "System", descriptiveName = "System", assignKeyboardOnStart = true, assignMouseOnStart = true, excludeFromControllerAutoAssignment = true });
                _systemPlayer.controllers.maps.SetInputBehaviors(behaviors);
            }

            if (_gamePlayers.Count == 0)
            {
                var p0 = new Player(0, new Player_Editor { id = 0, name = "Player0", descriptiveName = "Player0", assignKeyboardOnStart = true, assignMouseOnStart = true });
                p0.controllers.maps.SetInputBehaviors(behaviors);
                _gamePlayers.Add(p0);
            }

            _allPlayers.AddRange(_gamePlayers);
            _allPlayers.Add(_systemPlayer);
        }

        private static void ScanUnityJoysticks(bool fireEvents)
        {
            string[] names;
            try { names = Input.GetJoystickNames(); }
            catch { return; }
            if (names == null) names = Array.Empty<string>();

            var seenSlots = new HashSet<int>();
            for (int slot = 0; slot < names.Length; slot++)
            {
                string jName = names[slot];
                if (string.IsNullOrEmpty(jName)) continue;
                seenSlots.Add(slot);

                if (!_joysticksByUnitySlot.ContainsKey(slot))
                {
                    var joy = new Joystick(_nextJoystickId++, slot, jName);
                    _joysticksByUnitySlot[slot] = joy;
                    _joysticks.Add(joy);

                    if (configuration.autoAssignJoysticks)
                        AutoAssignSingleJoystick(joy);

                    if (fireEvents)
                    {
                        try { ControllerConnectedEvent?.Invoke(new ControllerStatusChangedEventArgs(joy.name, joy.id, ControllerType.Joystick)); }
                        catch { }
                    }
                }
            }

            var disconnectedSlots = new List<int>();
            foreach (var kv in _joysticksByUnitySlot)
            {
                if (!seenSlots.Contains(kv.Key))
                    disconnectedSlots.Add(kv.Key);
            }

            for (int i = 0; i < disconnectedSlots.Count; i++)
            {
                int slot = disconnectedSlots[i];
                var joy = _joysticksByUnitySlot[slot];
                var args = new ControllerStatusChangedEventArgs(joy.name, joy.id, ControllerType.Joystick);
                if (fireEvents)
                {
                    try { ControllerPreDisconnectEvent?.Invoke(args); } catch { }
                }
                joy.isConnected = false;
                _joysticksByUnitySlot.Remove(slot);
                _joysticks.Remove(joy);
                controllers.RemoveControllerFromAllPlayers(joy, true);
                if (fireEvents)
                {
                    try { ControllerDisconnectedEvent?.Invoke(args); } catch { }
                }
            }
        }

        private static void AutoAssignSingleJoystick(Joystick joy)
        {
            if (joy == null) return;
            Player target = null;
            int minJoys = int.MaxValue;
            int maxPerPlayer = Mathf.Max(1, configuration.maxJoysticksPerPlayer);

            for (int i = 0; i < _gamePlayers.Count; i++)
            {
                var p = _gamePlayers[i];
                if (p.controllers.excludeFromControllerAutoAssignment) continue;
                if (configuration.assignJoysticksToPlayingPlayersOnly && !p.isPlaying) continue;
                if (p.controllers.joystickCount >= maxPerPlayer) continue;
                if (p.controllers.joystickCount < minJoys)
                {
                    minJoys = p.controllers.joystickCount;
                    target = p;
                }
            }

            target?.controllers.AddController(joy, false);
        }

        internal static void EnsureDefaultMapsLoaded(Player player, ControllerType controllerType, int controllerId)
        {
            if (player == null) return;
            var existing = player.controllers.maps.GetMaps(controllerType, controllerId);
            if (existing.Count > 0) return;
            LoadDefaultMapsForController(player, controllerType, controllerId);
        }

        internal static void LoadDefaultMapsForPlayer(Player player, ControllerType controllerType)
        {
            if (player == null) return;
            player.controllers.maps.ClearMaps(controllerType, false);
            if (controllerType == ControllerType.Keyboard)
            {
                if (player.controllers.hasKeyboard)
                    LoadDefaultMapsForController(player, ControllerType.Keyboard, 0);
            }
            else if (controllerType == ControllerType.Mouse)
            {
                if (player.controllers.hasMouse)
                    LoadDefaultMapsForController(player, ControllerType.Mouse, 0);
            }
            else if (controllerType == ControllerType.Joystick)
            {
                for (int i = 0; i < player.controllers.joystickCount; i++)
                    LoadDefaultMapsForController(player, ControllerType.Joystick, player.controllers.Joysticks[i].id);
            }
        }

        private static void LoadDefaultMapsForController(Player player, ControllerType controllerType, int controllerId)
        {
            if (player == null || player._editorData == null) return;
            List<Player_Editor.Mapping> defaults;
            Guid hwGuid = Guid.Empty;
            switch (controllerType)
            {
                case ControllerType.Keyboard:
                    defaults = player._editorData.defaultKeyboardMaps;
                    break;
                case ControllerType.Mouse:
                    defaults = player._editorData.defaultMouseMaps;
                    break;
                case ControllerType.Joystick:
                    defaults = player._editorData.defaultJoystickMaps;
                    hwGuid = controllers.GetJoystick(controllerId)?.hardwareTypeGuid ?? Joystick.GamepadTemplateGuid;
                    break;
                case ControllerType.Custom:
                    defaults = player._editorData.defaultCustomControllerMaps;
                    break;
                default:
                    return;
            }
            if (defaults == null) return;
            for (int i = 0; i < defaults.Count; i++)
            {
                var dm = defaults[i];
                if (dm == null) continue;
                var map = BuildControllerMapInstance(controllerType, controllerId, hwGuid, dm.categoryId, dm.layoutId);
                if (map != null)
                    player.controllers.maps.AddMap(controllerType, controllerId, map, dm.enabled);
            }
        }

        internal static ControllerMap BuildControllerMapInstance(ControllerType controllerType, int controllerId, Guid hardwareGuid, int categoryId, int layoutId)
        {
            if (_userData == null) return null;
            List<ControllerMap_Editor> sourceList;
            switch (controllerType)
            {
                case ControllerType.Keyboard: sourceList = _userData.KeyboardMapsList; break;
                case ControllerType.Mouse: sourceList = _userData.MouseMapsList; break;
                case ControllerType.Joystick: sourceList = _userData.JoystickMapsList; break;
                case ControllerType.Custom: sourceList = _userData.CustomControllerMapsList; break;
                default: return null;
            }

            ControllerMap_Editor best = null;
            ControllerMap_Editor fallback = null;
            for (int i = 0; i < sourceList.Count; i++)
            {
                var ed = sourceList[i];
                if (ed == null || ed.categoryId != categoryId || ed.layoutId != layoutId) continue;
                if (controllerType == ControllerType.Joystick)
                {
                    Guid edGuid = ed.hardwareGuid;
                    if (hardwareGuid != Guid.Empty && edGuid == hardwareGuid)
                    {
                        best = ed;
                        break;
                    }
                    if (edGuid == Joystick.GamepadTemplateGuid && best == null)
                        best = ed;
                    else if (edGuid == Guid.Empty && fallback == null)
                        fallback = ed;
                }
                else
                {
                    best = ed;
                    break;
                }
            }

            var chosen = best ?? fallback;
            var map = ControllerMap.CreateByType(controllerType);
            if (map == null) return null;
            map.categoryId = categoryId;
            map.layoutId = layoutId;
            map.controllerId = controllerId;
            map.hardwareGuid = hardwareGuid;

            if (chosen != null)
            {
                map.sourceMapId = chosen.id;
                map.name = chosen.name;
                if (chosen.hardwareGuid != Guid.Empty)
                    map.hardwareGuid = chosen.hardwareGuid;

                if (chosen.actionElementMaps != null)
                {
                    for (int i = 0; i < chosen.actionElementMaps.Count; i++)
                    {
                        var srcAem = chosen.actionElementMaps[i];
                        if (srcAem == null) continue;
                        if (srcAem.actionId < 0 || !_actionsById.ContainsKey(srcAem.actionId)) continue;
                        if (controllerType == ControllerType.Keyboard)
                        {
                            if (srcAem.keyboardKeyCode == KeyboardKeyCode.None) continue;
                        }
                        else
                        {
                            if (srcAem.elementIdentifierId < 0) continue;
                        }
                        map.AddElementMapInternal(new ActionElementMap(srcAem));
                    }
                }
            }

            return map;
        }
    }

    public abstract class InputManager_Base : MonoBehaviour
    {
        private static InputManager_Base s_instance;

        [SerializeField] private bool _dontDestroyOnLoad = true;
        [SerializeField] private UserData _userData = new UserData();
        [SerializeField] private ControllerDataFiles _controllerDataFiles;

        protected bool isCompiling;
        protected EditorPlatform editorPlatform;
        protected Platform platform;
        protected WebplayerPlatform webplayerPlatform;
        protected bool isEditor;
        protected bool _detectedPlatformInEditor;
        protected ScriptingBackend scriptingBackend;
        protected ScriptingAPILevel scriptingAPILevel;

        private bool _initialized;

        public UserData userData { get => _userData; internal set => _userData = value; }
        public ControllerDataFiles dataFiles { get => _controllerDataFiles; set => _controllerDataFiles = value; }
        public new bool runInEditMode { get; set; }

        private void Awake()
        {
            if (!Application.isPlaying) return;

            if (s_instance != null && s_instance != this)
            {
                Destroy(gameObject);
                return;
            }
            s_instance = this;

            if (_dontDestroyOnLoad && transform.parent == null)
                DontDestroyOnLoad(gameObject);

            InitializeInternal();
        }

        private void InitializeInternal()
        {
            if (_initialized) return;
            _initialized = true;

            DetectPlatform();
            UnityTools.SetPlatformInfo(platform, editorPlatform, webplayerPlatform, isEditor, scriptingBackend, scriptingAPILevel);
            var ext = GetExternalTools();
            UnityTools.SetExternalTools(ext);

            var store = GetComponent<UserDataStore>();
            ReInput.Initialize(_userData, _controllerDataFiles, store);
            OnInitialized();
            ReInput.InvokeInitializedEvent();
        }

        private void Update()
        {
            if (!Application.isPlaying || s_instance != this) return;
            CheckRecompile();
            if (ReInput.isReady && ReInput.configuration.updateMode == UpdateMode.Automatic)
                ReInput.Update();
        }

        private void FixedUpdate() { }
        private void LateUpdate() { }

        private void OnApplicationFocus(bool isFocused)
        {
            if (s_instance == this)
                ReInput.SetAppFocus(isFocused);
        }

        private void OnApplicationPause(bool isPaused)
        {
            if (s_instance == this)
                ReInput.SetAppFocus(!isPaused);
        }

        private void OnDestroy()
        {
            if (s_instance == this)
            {
                OnDeinitialized();
                ReInput.ShutDownInternal();
                s_instance = null;
                _initialized = false;
            }
        }

        protected void OnSceneLoaded() { }
        protected void RecompileStart() { }
        protected void RecompileEnd() { }

        protected abstract void OnInitialized();
        protected abstract void OnDeinitialized();
        protected abstract void DetectPlatform();
        protected abstract void CheckRecompile();
        protected abstract IExternalTools GetExternalTools();
    }
}

namespace Rewired.Utils
{
    public static class UnityTools
    {
        public static Platform platform { get; private set; } = Platform.Linux;
        public static EditorPlatform editorPlatform { get; private set; } = EditorPlatform.None;
        public static WebplayerPlatform webplayerPlatform { get; private set; } = WebplayerPlatform.None;
        public static bool isEditor { get; private set; }
        public static bool isPlaying => Application.isPlaying;
        public static bool isDebugBuild => Debug.isDebugBuild;
        public static IExternalTools externalTools { get; private set; }
        internal static ScriptingBackend scriptingBackend { get; private set; }
        internal static ScriptingAPILevel scriptingAPILevel { get; private set; }

        internal static void SetPlatformInfo(Platform p, EditorPlatform ep, WebplayerPlatform wp, bool ed, ScriptingBackend sb, ScriptingAPILevel api)
        {
            platform = p;
            editorPlatform = ep;
            webplayerPlatform = wp;
            isEditor = ed;
            scriptingBackend = sb;
            scriptingAPILevel = api;
        }

        internal static void SetExternalTools(IExternalTools tools) => externalTools = tools;

        public static bool IsNullOrDestroyed(object obj)
        {
            if (obj == null) return true;
            if (obj is UnityEngine.Object uo) return uo == null;
            return false;
        }

        public static bool IsNullOrDestroyed<T>(T obj)
        {
            if (obj == null) return true;
            if (obj is UnityEngine.Object uo) return uo == null;
            return false;
        }
    }
}

namespace Rewired.Utils.Platforms.Linux
{
    public static class Main
    {
        private sealed class LinuxPlatformInitializer { }

        public static object GetPlatformInitializer() => new LinuxPlatformInitializer();
    }
}

namespace Rewired.Utils.Libraries.TinyJson
{
    public static class JsonWriter
    {
        public static string ToJson(object item)
        {
            var sb = new StringBuilder();
            AppendValue(sb, item);
            return sb.ToString();
        }

        private static void AppendValue(StringBuilder sb, object item)
        {
            if (item == null)
            {
                sb.Append("null");
                return;
            }

            if (item is string s)
            {
                AppendString(sb, s);
                return;
            }
            if (item is bool b)
            {
                sb.Append(b ? "true" : "false");
                return;
            }
            if (item is char c)
            {
                AppendString(sb, c.ToString());
                return;
            }
            if (item is Guid g)
            {
                AppendString(sb, g.ToString());
                return;
            }

            Type type = item.GetType();
            if (type.IsEnum)
            {
                sb.Append(Convert.ToInt64(item, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture));
                return;
            }
            if (item is int || item is uint || item is long || item is ulong || item is short || item is ushort || item is byte || item is sbyte)
            {
                sb.Append(Convert.ToString(item, CultureInfo.InvariantCulture));
                return;
            }
            if (item is float f)
            {
                sb.Append(float.IsNaN(f) || float.IsInfinity(f) ? "0" : f.ToString("R", CultureInfo.InvariantCulture));
                return;
            }
            if (item is double d)
            {
                sb.Append(double.IsNaN(d) || double.IsInfinity(d) ? "0" : d.ToString("R", CultureInfo.InvariantCulture));
                return;
            }
            if (item is decimal dec)
            {
                sb.Append(dec.ToString(CultureInfo.InvariantCulture));
                return;
            }

            if (item is IDictionary dict)
            {
                sb.Append('{');
                bool first = true;
                foreach (DictionaryEntry entry in dict)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    AppendString(sb, entry.Key != null ? entry.Key.ToString() : string.Empty);
                    sb.Append(':');
                    AppendValue(sb, entry.Value);
                }
                sb.Append('}');
                return;
            }

            if (item is IList list)
            {
                sb.Append('[');
                for (int i = 0; i < list.Count; i++)
                {
                    if (i > 0) sb.Append(',');
                    AppendValue(sb, list[i]);
                }
                sb.Append(']');
                return;
            }

            if (item is IEnumerable enumerable)
            {
                sb.Append('[');
                bool first = true;
                foreach (var elem in enumerable)
                {
                    if (!first) sb.Append(',');
                    first = false;
                    AppendValue(sb, elem);
                }
                sb.Append(']');
                return;
            }

            sb.Append('{');
            bool firstField = true;
            var fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            for (int i = 0; i < fields.Length; i++)
            {
                var fi = fields[i];
                if (fi.IsNotSerialized || fi.IsDefined(typeof(DoNotSerializeAttribute), true)) continue;
                bool isPub = fi.IsPublic;
                var serAttr = fi.GetCustomAttribute<SerializeAttribute>(true);
                if (!isPub && serAttr == null && !fi.IsDefined(typeof(SerializeField), true)) continue;
                if (fi.Name.StartsWith("<", StringComparison.Ordinal)) continue;

                if (!firstField) sb.Append(',');
                firstField = false;
                string fieldName = serAttr != null && !string.IsNullOrEmpty(serAttr.Name) ? serAttr.Name : fi.Name;
                AppendString(sb, fieldName);
                sb.Append(':');
                AppendValue(sb, fi.GetValue(item));
            }

            var props = type.GetProperties(BindingFlags.Instance | BindingFlags.Public);
            for (int i = 0; i < props.Length; i++)
            {
                var pi = props[i];
                if (!pi.CanRead || !pi.CanWrite || pi.GetIndexParameters().Length > 0) continue;
                if (pi.IsDefined(typeof(DoNotSerializeAttribute), true)) continue;
                if (!firstField) sb.Append(',');
                firstField = false;
                var serAttr = pi.GetCustomAttribute<SerializeAttribute>(true);
                string propName = serAttr != null && !string.IsNullOrEmpty(serAttr.Name) ? serAttr.Name : pi.Name;
                AppendString(sb, propName);
                sb.Append(':');
                AppendValue(sb, pi.GetValue(item, null));
            }
            sb.Append('}');
        }

        private static void AppendString(StringBuilder sb, string s)
        {
            sb.Append('"');
            for (int i = 0; i < s.Length; i++)
            {
                char ch = s[i];
                switch (ch)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (ch < 32)
                            sb.Append("\\u").Append(((int)ch).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            sb.Append(ch);
                        break;
                }
            }
            sb.Append('"');
        }
    }

    public static class JsonParser
    {
        public static bool TryFromJson<T>(string json, out T value)
        {
            try
            {
                value = FromJson<T>(json);
                return true;
            }
            catch
            {
                value = default;
                return false;
            }
        }

        public static T FromJson<T>(string json)
        {
            object obj = FromJson(typeof(T), json);
            return obj != null ? (T)obj : default;
        }

        public static object FromJson(Type type, string json)
        {
            if (string.IsNullOrEmpty(json)) return null;
            int idx = 0;
            object raw = ParseValue(json, ref idx);
            return ConvertValue(raw, type);
        }

        private static void SkipWs(string s, ref int i)
        {
            while (i < s.Length && char.IsWhiteSpace(s[i])) i++;
        }

        private static object ParseValue(string s, ref int i)
        {
            SkipWs(s, ref i);
            if (i >= s.Length) return null;
            char c = s[i];
            if (c == '{') return ParseObject(s, ref i);
            if (c == '[') return ParseArray(s, ref i);
            if (c == '"') return ParseString(s, ref i);
            if (c == 't' && i + 4 <= s.Length && s.Substring(i, 4) == "true") { i += 4; return true; }
            if (c == 'f' && i + 5 <= s.Length && s.Substring(i, 5) == "false") { i += 5; return false; }
            if (c == 'n' && i + 4 <= s.Length && s.Substring(i, 4) == "null") { i += 4; return null; }
            return ParseNumber(s, ref i);
        }

        private static Dictionary<string, object> ParseObject(string s, ref int i)
        {
            var dict = new Dictionary<string, object>();
            i++; // '{'
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == '}') { i++; return dict; }
            while (i < s.Length)
            {
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != '"') break;
                string key = ParseString(s, ref i);
                SkipWs(s, ref i);
                if (i >= s.Length || s[i] != ':') break;
                i++;
                object val = ParseValue(s, ref i);
                dict[key] = val;
                SkipWs(s, ref i);
                if (i < s.Length && s[i] == ',') { i++; continue; }
                if (i < s.Length && s[i] == '}') { i++; break; }
                break;
            }
            return dict;
        }

        private static List<object> ParseArray(string s, ref int i)
        {
            var list = new List<object>();
            i++; // '['
            SkipWs(s, ref i);
            if (i < s.Length && s[i] == ']') { i++; return list; }
            while (i < s.Length)
            {
                list.Add(ParseValue(s, ref i));
                SkipWs(s, ref i);
                if (i < s.Length && s[i] == ',') { i++; continue; }
                if (i < s.Length && s[i] == ']') { i++; break; }
                break;
            }
            return list;
        }

        private static string ParseString(string s, ref int i)
        {
            var sb = new StringBuilder();
            i++; // opening '"'
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\' && i < s.Length)
                {
                    char esc = s[i++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'b': sb.Append('\b'); break;
                        case 'f': sb.Append('\f'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        case 'u':
                            if (i + 4 <= s.Length && int.TryParse(s.Substring(i, 4), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out int code))
                            {
                                sb.Append((char)code);
                                i += 4;
                            }
                            break;
                        default: sb.Append(esc); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static object ParseNumber(string s, ref int i)
        {
            int start = i;
            bool isFloat = false;
            if (i < s.Length && (s[i] == '-' || s[i] == '+')) i++;
            while (i < s.Length)
            {
                char c = s[i];
                if (char.IsDigit(c)) { i++; continue; }
                if (c == '.' || c == 'e' || c == 'E' || c == '+' || c == '-')
                {
                    if (c == '.' || c == 'e' || c == 'E') isFloat = true;
                    i++;
                    continue;
                }
                break;
            }
            string token = s.Substring(start, i - start);
            if (!isFloat && long.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out long l))
            {
                if (l >= int.MinValue && l <= int.MaxValue) return (int)l;
                return l;
            }
            if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double d))
                return d;
            return 0;
        }

        private static object ConvertValue(object raw, Type targetType)
        {
            if (raw == null)
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

            if (targetType == typeof(object)) return raw;
            if (targetType.IsInstanceOfType(raw)) return raw;

            Type underlying = Nullable.GetUnderlyingType(targetType);
            if (underlying != null) targetType = underlying;

            var inv = CultureInfo.InvariantCulture;
            if (targetType == typeof(string)) return raw.ToString();
            if (targetType == typeof(bool)) return Convert.ToBoolean(raw, inv);
            if (targetType == typeof(int)) return Convert.ToInt32(raw, inv);
            if (targetType == typeof(uint)) return Convert.ToUInt32(raw, inv);
            if (targetType == typeof(long)) return Convert.ToInt64(raw, inv);
            if (targetType == typeof(ulong)) return Convert.ToUInt64(raw, inv);
            if (targetType == typeof(short)) return Convert.ToInt16(raw, inv);
            if (targetType == typeof(ushort)) return Convert.ToUInt16(raw, inv);
            if (targetType == typeof(byte)) return Convert.ToByte(raw, inv);
            if (targetType == typeof(sbyte)) return Convert.ToSByte(raw, inv);
            if (targetType == typeof(float)) return Convert.ToSingle(raw, inv);
            if (targetType == typeof(double)) return Convert.ToDouble(raw, inv);
            if (targetType == typeof(decimal)) return Convert.ToDecimal(raw, inv);
            if (targetType == typeof(Guid))
                return Guid.TryParse(raw.ToString(), out var g) ? g : Guid.Empty;

            if (targetType.IsEnum)
            {
                if (raw is string es)
                {
                    if (Enum.TryParse(targetType, es, true, out object parsed)) return parsed;
                }
                return Enum.ToObject(targetType, Convert.ToInt64(raw, inv));
            }

            if (raw is List<object> rawList)
            {
                if (targetType.IsArray)
                {
                    Type elemType = targetType.GetElementType();
                    Array arr = Array.CreateInstance(elemType, rawList.Count);
                    for (int k = 0; k < rawList.Count; k++)
                        arr.SetValue(ConvertValue(rawList[k], elemType), k);
                    return arr;
                }
                if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(List<>))
                {
                    Type elemType = targetType.GetGenericArguments()[0];
                    var list = (IList)Activator.CreateInstance(targetType);
                    for (int k = 0; k < rawList.Count; k++)
                        list.Add(ConvertValue(rawList[k], elemType));
                    return list;
                }
            }

            if (raw is Dictionary<string, object> rawDict)
            {
                if (targetType.IsGenericType && targetType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
                {
                    var args = targetType.GetGenericArguments();
                    var dict = (IDictionary)Activator.CreateInstance(targetType);
                    foreach (var kv in rawDict)
                        dict[ConvertValue(kv.Key, args[0])] = ConvertValue(kv.Value, args[1]);
                    return dict;
                }

                object instance = Activator.CreateInstance(targetType, true);
                var fields = targetType.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                for (int k = 0; k < fields.Length; k++)
                {
                    var fi = fields[k];
                    if (fi.IsDefined(typeof(DoNotSerializeAttribute), true)) continue;
                    var serAttr = fi.GetCustomAttribute<SerializeAttribute>(true);
                    string name = serAttr != null && !string.IsNullOrEmpty(serAttr.Name) ? serAttr.Name : fi.Name;
                    if (rawDict.TryGetValue(name, out object val))
                        fi.SetValue(instance, ConvertValue(val, fi.FieldType));
                }
                var props = targetType.GetProperties(BindingFlags.Instance | BindingFlags.Public);
                for (int k = 0; k < props.Length; k++)
                {
                    var pi = props[k];
                    if (!pi.CanWrite || pi.GetIndexParameters().Length > 0) continue;
                    if (pi.IsDefined(typeof(DoNotSerializeAttribute), true)) continue;
                    var serAttr = pi.GetCustomAttribute<SerializeAttribute>(true);
                    string name = serAttr != null && !string.IsNullOrEmpty(serAttr.Name) ? serAttr.Name : pi.Name;
                    if (rawDict.TryGetValue(name, out object val))
                        pi.SetValue(instance, ConvertValue(val, pi.PropertyType), null);
                }
                return instance;
            }

            return raw;
        }
    }
}

namespace Rewired.Utils.Libraries.CLZF2
{
    public sealed class CLZF2
    {
        private const uint HLOG = 14;
        private const uint HSIZE = 1 << 14;
        private const uint MAX_LIT = 1 << 5;
        private const uint MAX_OFF = 1 << 13;
        private const uint MAX_REF = (1 << 8) + (1 << 3);

        private readonly long[] _hashTable = new long[HSIZE];

        public CLZF2() { }

        public byte[] Compress(byte[] inputBytes)
        {
            if (inputBytes == null || inputBytes.Length == 0) return Array.Empty<byte>();
            int outputByteCountGuess = inputBytes.Length * 2;
            byte[] tempBuffer = new byte[outputByteCountGuess];
            int byteCount = LzfCompress(inputBytes, ref tempBuffer);
            while (byteCount == 0)
            {
                outputByteCountGuess *= 2;
                tempBuffer = new byte[outputByteCountGuess];
                byteCount = LzfCompress(inputBytes, ref tempBuffer);
            }
            byte[] outputBytes = new byte[byteCount];
            Buffer.BlockCopy(tempBuffer, 0, outputBytes, 0, byteCount);
            return outputBytes;
        }

        public byte[] Decompress(byte[] inputBytes)
        {
            if (inputBytes == null || inputBytes.Length == 0) return Array.Empty<byte>();
            int outputByteCountGuess = inputBytes.Length * 2;
            byte[] tempBuffer = new byte[outputByteCountGuess];
            int byteCount = LzfDecompress(inputBytes, ref tempBuffer);
            while (byteCount == 0)
            {
                outputByteCountGuess *= 2;
                tempBuffer = new byte[outputByteCountGuess];
                byteCount = LzfDecompress(inputBytes, ref tempBuffer);
            }
            byte[] outputBytes = new byte[byteCount];
            Buffer.BlockCopy(tempBuffer, 0, outputBytes, 0, byteCount);
            return outputBytes;
        }

        private int LzfCompress(byte[] input, ref byte[] output)
        {
            int inputLength = input.Length;
            int outputLength = output.Length;
            Array.Clear(_hashTable, 0, (int)HSIZE);

            uint iidx = 0;
            uint oidx = 0;
            uint hval = (uint)((input[iidx] << 8) | (inputLength > 1 ? input[iidx + 1] : 0));
            int lit = 0;

            for (; ; )
            {
                if (iidx < inputLength - 2)
                {
                    hval = (hval << 8) | input[iidx + 2];
                    long hslot = ((hval ^ (hval << 5)) >> (int)((3 * 8 - HLOG) - hval * 5)) & (HSIZE - 1);
                    long reference = _hashTable[hslot];
                    _hashTable[hslot] = iidx;

                    long off;
                    if ((off = iidx - reference - 1) < MAX_OFF &&
                        iidx + 4 < inputLength &&
                        reference > 0 &&
                        input[reference + 0] == input[iidx + 0] &&
                        input[reference + 1] == input[iidx + 1] &&
                        input[reference + 2] == input[iidx + 2])
                    {
                        uint len = 2;
                        uint maxlen = (uint)inputLength - iidx - len;
                        maxlen = maxlen > MAX_REF ? MAX_REF : maxlen;

                        if (oidx + lit + 1 + 3 >= outputLength) return 0;

                        do len++;
                        while (len < maxlen && input[reference + len] == input[iidx + len]);

                        if (lit != 0)
                        {
                            output[oidx++] = (byte)(lit - 1);
                            lit = -lit;
                            do output[oidx++] = input[iidx + lit];
                            while ((++lit) != 0);
                        }

                        len -= 2;
                        iidx++;

                        if (len < 7)
                        {
                            output[oidx++] = (byte)((off >> 8) + (len << 5));
                        }
                        else
                        {
                            output[oidx++] = (byte)((off >> 8) + (7 << 5));
                            output[oidx++] = (byte)(len - 7);
                        }

                        output[oidx++] = (byte)off;
                        iidx += len - 1;
                        hval = (uint)((input[iidx] << 8) | input[iidx + 1]);
                        hval = (hval << 8) | input[iidx + 2];
                        _hashTable[((hval ^ (hval << 5)) >> (int)((3 * 8 - HLOG) - hval * 5)) & (HSIZE - 1)] = iidx;
                        iidx++;
                        hval = (hval << 8) | input[iidx + 2];
                        _hashTable[((hval ^ (hval << 5)) >> (int)((3 * 8 - HLOG) - hval * 5)) & (HSIZE - 1)] = iidx;
                        iidx++;
                        continue;
                    }
                }
                else if (iidx == inputLength)
                {
                    break;
                }

                lit++;
                iidx++;
                if (lit == MAX_LIT)
                {
                    if (oidx + 1 + MAX_LIT >= outputLength) return 0;
                    output[oidx++] = (byte)(MAX_LIT - 1);
                    lit = -lit;
                    do output[oidx++] = input[iidx + lit];
                    while ((++lit) != 0);
                }
            }

            if (lit != 0)
            {
                if (oidx + lit + 1 >= outputLength) return 0;
                output[oidx++] = (byte)(lit - 1);
                lit = -lit;
                do output[oidx++] = input[iidx + lit];
                while ((++lit) != 0);
            }

            return (int)oidx;
        }

        private static int LzfDecompress(byte[] input, ref byte[] output)
        {
            int inputLength = input.Length;
            int outputLength = output.Length;
            uint iidx = 0;
            uint oidx = 0;

            do
            {
                uint ctrl = input[iidx++];
                if (ctrl < (1 << 5))
                {
                    ctrl++;
                    if (oidx + ctrl > outputLength) return 0;
                    do output[oidx++] = input[iidx++];
                    while ((--ctrl) != 0);
                }
                else
                {
                    uint len = ctrl >> 5;
                    int reference = (int)(oidx - ((ctrl & 0x1f) << 8) - 1);
                    if (len == 7) len += input[iidx++];
                    reference -= input[iidx++];
                    if (oidx + len + 2 > outputLength) return 0;
                    if (reference < 0) return 0;
                    output[oidx++] = output[reference++];
                    output[oidx++] = output[reference++];
                    do output[oidx++] = output[reference++];
                    while ((--len) != 0);
                }
            }
            while (iidx < inputLength);

            return (int)oidx;
        }
    }
}
