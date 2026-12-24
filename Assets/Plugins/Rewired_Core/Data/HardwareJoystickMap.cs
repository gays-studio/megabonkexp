#pragma warning disable 0169, 0649
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rewired.Data.Mapping
{
    public sealed class HardwareJoystickMap : ScriptableObject
    {
        [SerializeField] private string controllerName;
        [SerializeField] private string editorControllerName;
        [SerializeField] private string description;
        [SerializeField] private string controllerGuid;
        [SerializeField] private string controllerKey;
        [SerializeField] private string[] templateGuids;
        [SerializeField] private bool hideInLists;
        [SerializeField] private int[] joystickTypes;
        [SerializeField] private ControllerElementIdentifier[] elementIdentifiers;
        [SerializeField] private int elementIdentifierIdCounter;

        public string ControllerName => controllerName;
        public string EditorControllerName => editorControllerName;
        public string Key => controllerKey;
        public bool HideInLists => hideInLists;
        public int elementIdentifierCount => elementIdentifiers != null ? elementIdentifiers.Length : 0;

        public Guid Guid
        {
            get
            {
                if (!string.IsNullOrEmpty(controllerGuid) && Guid.TryParse(controllerGuid, out Guid g))
                    return g;
                return Guid.Empty;
            }
        }

        public IEnumerable<Guid> TemplateGuids
        {
            get
            {
                if (templateGuids == null) yield break;
                for (int i = 0; i < templateGuids.Length; i++)
                {
                    if (!string.IsNullOrEmpty(templateGuids[i]) && Guid.TryParse(templateGuids[i], out Guid g))
                        yield return g;
                }
            }
        }

        public IEnumerable<ControllerElementIdentifier> ElementIdentifiers
        {
            get
            {
                if (elementIdentifiers == null) yield break;
                for (int i = 0; i < elementIdentifiers.Length; i++)
                    yield return elementIdentifiers[i];
            }
        }

        public ControllerElementIdentifier GetElementIdentifier(int id)
        {
            if (elementIdentifiers == null) return null;
            for (int i = 0; i < elementIdentifiers.Length; i++)
            {
                if (elementIdentifiers[i] != null && elementIdentifiers[i].id == id)
                    return elementIdentifiers[i];
            }
            return null;
        }
    }
}
