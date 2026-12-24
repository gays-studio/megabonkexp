using System;
using Rewired.Data.Mapping;
using UnityEngine;

namespace Rewired.Data
{
    public sealed class ControllerDataFiles : ScriptableObject
    {
        [SerializeField] private HardwareJoystickMap defaultHardwareJoystickMap;
        [SerializeField] private HardwareJoystickMap[] hardwareJoystickMaps;
        [SerializeField] private HardwareJoystickTemplateMap[] joystickTemplates;

        public Guid defaultHardwareJoystickMapGuid =>
            defaultHardwareJoystickMap != null ? defaultHardwareJoystickMap.Guid : Guid.Empty;

        public HardwareJoystickTemplateMap[] JoystickTemplates
        {
            get => joystickTemplates;
            set => joystickTemplates = value;
        }

        public HardwareJoystickMap[] HardwareJoystickMaps
        {
            get => hardwareJoystickMaps;
            set => hardwareJoystickMaps = value;
        }

        public HardwareJoystickMap DefaultHardwareJoystickMap
        {
            get => defaultHardwareJoystickMap;
            set => defaultHardwareJoystickMap = value;
        }

        public HardwareJoystickMap GetHardwareJoystickMap(Guid guid)
        {
            if (defaultHardwareJoystickMap != null && defaultHardwareJoystickMap.Guid == guid)
                return defaultHardwareJoystickMap;
            if (hardwareJoystickMaps != null)
            {
                for (int i = 0; i < hardwareJoystickMaps.Length; i++)
                {
                    if (hardwareJoystickMaps[i] != null && hardwareJoystickMaps[i].Guid == guid)
                        return hardwareJoystickMaps[i];
                }
            }
            return null;
        }

        public HardwareJoystickTemplateMap GetJoystickTemplate(Guid guid)
        {
            if (joystickTemplates != null)
            {
                for (int i = 0; i < joystickTemplates.Length; i++)
                {
                    if (joystickTemplates[i] != null && joystickTemplates[i].Guid == guid)
                        return joystickTemplates[i];
                }
            }
            return null;
        }
    }
}
