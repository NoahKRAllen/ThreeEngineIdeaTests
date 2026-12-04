using System;
using System.Linq;
using UnityEngine;

namespace Templates.ItemGenerationScripts
{
    public class ItemGeneration : MonoBehaviour
    {
        [SerializeField]Affix[] Prefixes;
        [SerializeField]BaseModule[] BaseModules;
        [SerializeField]Affix[] Suffixes;

        [SerializeField]Item[] items;
        private int _currentItemIndex = 0;

        private void Start()
        {
            items = new Item[18];
        }

        public Item GenerateRarityTieredItem(GameObject requester, int rarityScalar)
        {
            return null;
        }

        public void GenerateNonRarityTieredItem(GameObject requester)
        {
            BaseModule module = BaseModules[UnityEngine.Random.Range(0, BaseModules.Length)];
            Affix[] rollablePrefixes = Array.FindAll(Prefixes, prefix => prefix != null && prefix.avaliableTypes.Contains(module.type));
            Affix chosenPrefix = rollablePrefixes[UnityEngine.Random.Range(0, rollablePrefixes.Length)];
            Affix[] rollableSuffixes = Array.FindAll(Suffixes, suffix => suffix != null && suffix.avaliableTypes.Contains(module.type));
            Affix chosenSuffix = rollableSuffixes[UnityEngine.Random.Range(0, rollableSuffixes.Length)];
            
            Item newItem = CreateItem(chosenPrefix, module, chosenSuffix);
            items[_currentItemIndex] = newItem;
            _currentItemIndex++;
            print(newItem.finalizedName);
        }

        private Item CreateItem(Affix prefix, BaseModule module, Affix suffix)
        {
            prefix.chosenValue = UnityEngine.Random.Range(prefix.minRollableRange, prefix.maxRollableRange);
            module.chosenValue = UnityEngine.Random.Range(module.minRollableRange, module.maxRollableRange);
            suffix.chosenValue = UnityEngine.Random.Range(suffix.minRollableRange, suffix.maxRollableRange);
            
            Item newItem = new Item(prefix, module, suffix);
            return newItem;
        }
    }
}
