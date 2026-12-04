using UnityEngine;

namespace Templates.ItemGenerationScripts
{
    [CreateAssetMenu(fileName = "Affix", menuName = "ScriptableObjects/Affix", order = 1)]
    public class Affix : ScriptableObject
    {
        public string[] affixNames;
        public ModuleType[] avaliableTypes;
        public int minRollableRange;
        public int maxRollableRange;
        public int chosenValue;
        public int rarityTier;
    }
}
