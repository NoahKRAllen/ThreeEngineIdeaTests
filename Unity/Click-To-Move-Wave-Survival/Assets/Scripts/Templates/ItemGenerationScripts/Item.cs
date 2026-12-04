using System;

namespace Templates.ItemGenerationScripts
{
    [Serializable]
    public class Item
    {
        public Affix prefix;
        public BaseModule module;
        public Affix suffix;
        public string finalizedName;

        public Item(Affix _prefix, BaseModule _module, Affix _suffix)
        {
            prefix = _prefix;
            module = _module;
            suffix = _suffix;
            finalizedName = prefix.affixNames[0] + " " + module.moduleName + " " + suffix.affixNames[0];
        }        
    }
}
