#pragma warning disable 0169, 0649
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Data.Mapping
{
    public sealed class HardwareJoystickTemplateMap : HardwareControllerTemplateMap
    {
        [Serializable]
        public sealed class Entry
        {
            public int id;
            public string name;
            public string joystickGuid;
            public string fileGuid;
            public List<ElementIdentifierMap> elementIdentifierMappings;

            public Guid JoystickGuid =>
                !string.IsNullOrEmpty(joystickGuid) && Guid.TryParse(joystickGuid, out Guid g) ? g : Guid.Empty;
        }

        [Serializable]
        public sealed class ElementIdentifierMap
        {
            public int templateId;
            public int joystickId;
            public int joystickId2;
            public bool splitAxis;
        }

        [Serializable]
        public sealed class SpecialElementEntry
        {
            public int elementIdentifierId;
            public string data;
        }

        [SerializeField] private string controllerName;
        [SerializeField] private string description;
        [SerializeField] private string templateGuid;
        [SerializeField] private string templateKey;
        [SerializeField] private string className;
        [SerializeField] private ControllerTemplateElementIdentifier_Editor[] elementIdentifiers;
        [SerializeField] private List<Entry> joysticks;
        [SerializeField] private SpecialElementEntry[] specialElements;
        [SerializeField] private int elementIdentifierIdCounter;
        [SerializeField] private int joystickIdCounter;

        public override Guid Guid =>
            !string.IsNullOrEmpty(templateGuid) && Guid.TryParse(templateGuid, out Guid g) ? g : Guid.Empty;

        public override string Key => templateKey;
        public string ControllerName => controllerName;
        public string ClassName => className;
        public int elementIdentifierCount => elementIdentifiers != null ? elementIdentifiers.Length : 0;

        public IEnumerable<ControllerTemplateElementIdentifier> ElementIdentifiers
        {
            get
            {
                if (elementIdentifiers == null) yield break;
                for (int i = 0; i < elementIdentifiers.Length; i++)
                    yield return elementIdentifiers[i];
            }
        }

        public override ControllerTemplateElementIdentifier GetElementIdentifier(int id)
        {
            if (elementIdentifiers == null) return null;
            for (int i = 0; i < elementIdentifiers.Length; i++)
            {
                if (elementIdentifiers[i] != null && elementIdentifiers[i].id == id)
                    return elementIdentifiers[i];
            }
            return null;
        }

        public override bool ContainsElementIdentifier(int id) => GetElementIdentifier(id) != null;
    }
}
