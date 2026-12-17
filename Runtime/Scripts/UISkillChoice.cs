using HHG.Common.Runtime;
using TMPro;
using UnityEngine;

namespace HHG.SkillCheckSystem.Runtime
{
    [RequireComponent(typeof(Prototype))]
    public class UISkillChoice : MonoBehaviour
    {
        [SerializeField] private TMP_Text buttonlabel;
    }
}