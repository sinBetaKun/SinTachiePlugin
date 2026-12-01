using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.PartEffect.PartEffectArg.Parameter
{
    internal class WithoutSourcePartEffectParameter : PartEffectArgBase
    {
        public WithoutSourcePartEffectParameter()
        {
        }

        public WithoutSourcePartEffectParameter(SharedDataStore? store = null) : base(store)
        {
        }

        public override void CopyFrom(PartEffectArgBase? origin)
        {
        }

        public override PartEffectArgBase GetClone()
        {
            WithoutSourcePartEffectParameter clone = new();
            clone.CopyFrom(this);
            return clone;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [];

        protected override void SaveSharedData(SharedDataStore store)
        {
        }

        protected override void LoadSharedData(SharedDataStore store)
        {
        }

        public override IEnumerable<string> GetFiles() => [];

        public override void ReplaceFile(string from, string to)
        {
        }

        public override IEnumerable<TimelineResource> GetResources() => [];
    }
}
