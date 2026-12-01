using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.LayerInformation.PartAnimationValueArg
{
    internal abstract class PartAnimationValueArgBase : SharedParameterBase, IFileItem
    {
        public PartAnimationValueArgBase()
        {
        }

        public PartAnimationValueArgBase(SharedDataStore? store = null) : base(store)
        {
        }

        public abstract PartAnimationValueArgBase GetClone();

        public abstract void CopyFrom(PartAnimationValueArgBase? origin);

        public abstract IEnumerable<string> GetFiles();

        public abstract void ReplaceFile(string from, string to);

        public abstract IEnumerable<TimelineResource> GetResources();
    }
}
