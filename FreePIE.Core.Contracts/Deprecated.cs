using System;

namespace FreePIE.Core.Contracts
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)]
    public class Deprecated : Attribute
    {
        public string ReplacedWith { get; private set; }

        public Deprecated()
        {
        }

        public Deprecated(string replacedWith)
        {
            ReplacedWith = replacedWith;
        }
    }
}
