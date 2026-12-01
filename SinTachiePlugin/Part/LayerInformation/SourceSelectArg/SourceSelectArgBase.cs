using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.LayerInformation.SourceSelectArg
{
    public abstract class SourceSelectArgBase : SharedParameterBase, IFileItem
    {
        public SourceSelectArgBase()
        {
        }

        public SourceSelectArgBase(SharedDataStore? store = null) : base(store)
        {
        }

        public abstract SourceSelectArgBase GetClone();

        public abstract void CopyFrom(SourceSelectArgBase? origin);

        public abstract IEnumerable<string> GetFiles();

        public abstract void ReplaceFile(string from, string to);

        public abstract IEnumerable<TimelineResource> GetResources();
    }
}
