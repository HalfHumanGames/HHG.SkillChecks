using HHG.Common.Runtime;
using System.Collections.Generic;
using UnityEngine;

namespace HHG.SkillCheckSystem.Runtime
{
    [CreateAssetMenu(fileName = "Style Name", menuName = "HHG/Skill Check System/Skill Check")]
    public class SkillCheckAsset : ScriptableObject
    {
        public string Header => header;
        public string Description => description;
        public Dice Dice => dice;

        [SerializeField] private string header;
        [SerializeField, TextArea] private string description;
        [SerializeField] private Dice dice;
        [SerializeField] private List<SkillChoice> choices = new List<SkillChoice>();
        [SerializeReference, ReferencePicker] public IRequirement requirement;

        public bool PerformSkillCheck(int skillBonus, out int roll, out int final)
        {
            //roll = dice.Roll();
            //final = roll + skillBonus;
            //return final >= difficultyClass;
            roll = final = 0;
            return true;
        }
    }
}