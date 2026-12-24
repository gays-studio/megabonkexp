using System;
using System.ComponentModel;

namespace Rewired
{
    public enum AxisRange
    {
        Full = 0,
        Positive = 1,
        Negative = 2
    }

    public enum AxisType
    {
        None = 0,
        Normal = 1,
        Split = 2
    }

    public enum Pole
    {
        Positive = 0,
        Negative = 1
    }

    public enum AxisCoordinateMode
    {
        Absolute = 0,
        Relative = 1
    }

    public enum ControllerType
    {
        Keyboard = 0,
        Mouse = 1,
        Joystick = 2,
        Custom = 20
    }

    public enum ControllerElementType
    {
        Axis = 0,
        Button = 1,
        CompoundElement = 100
    }

    public enum CompoundControllerElementType
    {
        Axis2D = 0,
        DPad = 10,
        Hat = 11
    }

    public enum ControllerTemplateElementType
    {
        Axis = 0,
        Button = 1,
        ThumbStick = 2,
        DPad = 4,
        Stick = 5,
        Throttle = 6,
        Hat = 7,
        Yoke = 8,
        Stick6D = 9
    }

    public enum ControllerTemplateElementSourceType
    {
        Axis = 0,
        Button = 1
    }

    public enum InputActionType
    {
        Axis = 0,
        Button = 1
    }

    public enum ElementAssignmentType
    {
        FullAxis = 0,
        SplitAxis = 1,
        Button = 2,
        KeyboardKey = 3
    }

    public enum ModifierKey
    {
        None = 0,
        Control = 1,
        Alt = 2,
        Shift = 3,
        Command = 4
    }

    [Flags]
    public enum ModifierKeyFlags
    {
        None = 0,
        LeftControl = 1,
        RightControl = 2,
        LeftAlt = 4,
        RightAlt = 8,
        LeftShift = 16,
        RightShift = 32,
        LeftCommand = 64,
        RightCommand = 128
    }

    public enum MouseInputElement
    {
        AxisX = 0,
        AxisY = 1,
        Axis3 = 2,
        Button0 = 3,
        Button1 = 4,
        Button2 = 5,
        Button3 = 6,
        Button4 = 7,
        Button5 = 8,
        Button6 = 9,
        Axis4 = 10
    }

    public enum MouseXYAxisMode
    {
        MouseAxis = 0,
        DigitalAxis = 1,
        ScreenPositionDelta = 3,
        Speed = 4
    }

    public enum MouseXYAxisDeltaCalc
    {
        Normal = 0,
        ScreenWidth = 1,
        ScreenHeight = 2
    }

    public enum MouseOtherAxisMode
    {
        MouseAxis = 0,
        DigitalAxis = 1
    }

    public enum DeadZone2DType
    {
        Radial = 1,
        Axial = 2
    }

    public enum AxisSensitivity2DType
    {
        Radial = 0,
        Axial = 1
    }

    public enum AxisSensitivityType
    {
        Multiplier = 0,
        Power = 1,
        Curve = 2
    }

    public enum UpdateLoopType
    {
        Update = 0,
        FixedUpdate = 1,
        OnGUI = 2
    }

    public enum KeyboardKeyCode
    {
        None = 0,
        Backspace = 8,
        Tab = 9,
        Clear = 12,
        Return = 13,
        Pause = 19,
        Escape = 27,
        Space = 32,
        Exclaim = 33,
        DoubleQuote = 34,
        Hash = 35,
        Dollar = 36,
        Ampersand = 38,
        Quote = 39,
        LeftParen = 40,
        RightParen = 41,
        Asterisk = 42,
        Plus = 43,
        Comma = 44,
        Minus = 45,
        Period = 46,
        Slash = 47,
        Alpha0 = 48,
        Alpha1 = 49,
        Alpha2 = 50,
        Alpha3 = 51,
        Alpha4 = 52,
        Alpha5 = 53,
        Alpha6 = 54,
        Alpha7 = 55,
        Alpha8 = 56,
        Alpha9 = 57,
        Colon = 58,
        Semicolon = 59,
        Less = 60,
        Equals = 61,
        Greater = 62,
        Question = 63,
        At = 64,
        LeftBracket = 91,
        Backslash = 92,
        RightBracket = 93,
        Caret = 94,
        Underscore = 95,
        BackQuote = 96,
        A = 97,
        B = 98,
        C = 99,
        D = 100,
        E = 101,
        F = 102,
        G = 103,
        H = 104,
        I = 105,
        J = 106,
        K = 107,
        L = 108,
        M = 109,
        N = 110,
        O = 111,
        P = 112,
        Q = 113,
        R = 114,
        S = 115,
        T = 116,
        U = 117,
        V = 118,
        W = 119,
        X = 120,
        Y = 121,
        Z = 122,
        Delete = 127,
        Keypad0 = 256,
        Keypad1 = 257,
        Keypad2 = 258,
        Keypad3 = 259,
        Keypad4 = 260,
        Keypad5 = 261,
        Keypad6 = 262,
        Keypad7 = 263,
        Keypad8 = 264,
        Keypad9 = 265,
        KeypadPeriod = 266,
        KeypadDivide = 267,
        KeypadMultiply = 268,
        KeypadMinus = 269,
        KeypadPlus = 270,
        KeypadEnter = 271,
        KeypadEquals = 272,
        UpArrow = 273,
        DownArrow = 274,
        RightArrow = 275,
        LeftArrow = 276,
        Insert = 277,
        Home = 278,
        End = 279,
        PageUp = 280,
        PageDown = 281,
        F1 = 282,
        F2 = 283,
        F3 = 284,
        F4 = 285,
        F5 = 286,
        F6 = 287,
        F7 = 288,
        F8 = 289,
        F9 = 290,
        F10 = 291,
        F11 = 292,
        F12 = 293,
        F13 = 294,
        F14 = 295,
        F15 = 296,
        Numlock = 300,
        CapsLock = 301,
        ScrollLock = 302,
        RightShift = 303,
        LeftShift = 304,
        RightControl = 305,
        LeftControl = 306,
        RightAlt = 307,
        LeftAlt = 308,
        RightCommand = 309,
        LeftCommand = 310,
        LeftWindows = 311,
        RightWindows = 312,
        AltGr = 313,
        Help = 315,
        Print = 316,
        SysReq = 317,
        Break = 318,
        Menu = 319
    }
}

namespace Rewired.Config
{
    [Flags]
    public enum UpdateLoopSetting
    {
        None = 0,
        Update = 1,
        FixedUpdate = 2,
        OnGUI = 4
    }

    public enum UpdateMode
    {
        Automatic = 0,
        Manual = 1
    }

    public enum ThrottleCalibrationMode
    {
        ZeroToOne = 0,
        NegativeOneToOne = 1
    }

    public enum KeyCombinationOverrideMode
    {
        None = 0,
        Override = 1,
        OverrideIfSameCategory = 2
    }

    [Flags]
    public enum LogLevelFlags
    {
        Off = 0,
        Info = 1,
        Warning = 2,
        Error = 4,
        Debug = 8
    }
}

namespace Rewired.Platforms
{
    [EditorBrowsable(EditorBrowsableState.Never)]
    public enum Platform
    {
        Unknown = 0,
        Windows = 1,
        WindowsAppStore = 2,
        WindowsPhone8 = 3,
        OSX = 4,
        iOS = 5,
        Linux = 6,
        Android = 7,
        Blackberry = 8,
        Webplayer = 9,
        Xbox360 = 10,
        XboxOne = 11,
        PS3 = 12,
        PS4 = 13,
        PSVita = 14,
        PSMobile = 15,
        Wii = 16,
        Flash = 17,
        WiiU = 18,
        WebGL = 19,
        Tizen = 20,
        Xenon = 21,
        STV = 22,
        NACL = 23,
        NACL_Webplayer = 24,
        NACL_Chrome = 25,
        SamsungTV = 26,
        Pepper = 27,
        tvOS = 28,
        WindowsUWP = 29,
        Windows81Store = 30,
        N3DS = 31,
        Switch = 32,
        Switch2 = 33,
        Ouya = 100,
        AmazonFireTV = 101,
        RazerForgeTV = 102,
        GameCoreXboxOne = 104,
        GameCoreScarlett = 105,
        PS5 = 106,
        Custom = 10000
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public enum EditorPlatform
    {
        None = 0,
        OSX = 1,
        Windows = 2,
        Linux = 3,
        Unknown = 100
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public enum WebplayerPlatform
    {
        None = 0,
        Windows = 1,
        OSX = 2,
        Unknown = 100
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public enum ScriptingBackend
    {
        Mono = 0,
        DotNet = 1,
        IL2CPP = 2
    }

    [EditorBrowsable(EditorBrowsableState.Never)]
    public enum ScriptingAPILevel
    {
        Net20 = 0,
        Net20Subset = 1,
        Net46 = 2,
        NetStandard20 = 3
    }
}
