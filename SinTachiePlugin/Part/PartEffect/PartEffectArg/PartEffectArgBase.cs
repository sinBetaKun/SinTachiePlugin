using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.PartEffect.PartEffectArg
{
    public abstract class PartEffectArgBase : SharedParameterBase, IFileItem
    {
        public PartEffectArgBase()
        {
        }

        public PartEffectArgBase(SharedDataStore? store = null) : base(store)
        {
        }

        public abstract PartEffectArgBase GetClone();

        public abstract void CopyFrom(PartEffectArgBase? origin);

        public abstract IEnumerable<string> GetFiles();

        public abstract void ReplaceFile(string from, string to);

        public abstract IEnumerable<TimelineResource> GetResources();
    }
}
