using HHG.Common.Runtime;
using UnityEngine;

namespace HHG.SkillCheckSystem.Runtime
{
    [System.Serializable]
    public class SkillChoice
    {
        public string Name;
        [TextArea] public string Description;
        public string AttributeName;
        public int DifficultyClass;
        [SerializeReference, ReferencePicker] public IRequirement Requirement;
    }
}