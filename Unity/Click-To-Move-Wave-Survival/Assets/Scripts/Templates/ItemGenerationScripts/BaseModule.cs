using UnityEngine;

namespace Templates.ItemGenerationScripts
{
    [CreateAssetMenu(fileName = "Module", menuName = "ScriptableObjects/Module", order = 2)]
    public class BaseModule : ScriptableObject
    {
        public string moduleName;
        public ModuleType type;
        public int minRollableRange;
        public int maxRollableRange;
        public int chosenValue;
        public int rarityTier;
    }
}
