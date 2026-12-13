using Newtonsoft.Json;
using SinTachiePlugin.Enums;
using SinTachiePlugin.Informations;
using SinTachiePlugin.Part.PartEffect.PartEffectArg.Argument.Effects;
using SinTachiePlugin.Part.PartEffect.PartEffectArg.Argument.OverrideMode;
using SinTachiePlugin.Properties;
using System.Collections.Immutable;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Plugin.Effects;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.PartEffect.PartEffectArg.Parameter
{
    internal class HavingSourcePartEffectParameter : PartEffectArgBase, IEffectsParameter, IPEOverrideModeParameter
    {
        [Display(Name = nameof(TextResource.PartParam_PartEffect_OverrideMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartEffectOverrideMode PEOverrideMode { get => _peOverrideMode; set => Set(ref _peOverrideMode, value); }
        private PartEffectOverrideMode _peOverrideMode;

        [Display]
        [VideoEffectSelector(PropertyEditorSize = PropertyEditorSize.FullWidth)]
        public ImmutableList<IVideoEffect> Effects { get => _effects; set => Set(ref _effects, value); }
        private ImmutableList<IVideoEffect> _effects = [];

        public HavingSourcePartEffectParameter()
        {
        }

        public HavingSourcePartEffectParameter(SharedDataStore? store = null) : base(store)
        {
        }

        public override void CopyFrom(PartEffectArgBase? origin)
        {
            if (origin is IPEOverrideModeParameter peOverrideModeParameter)
                PEOverrideMode = peOverrideModeParameter.PEOverrideMode;

            if (origin is IEffectsParameter effectsParameter)
            {
                try
                {
                    string effectsStr = JsonConvert.SerializeObject(effectsParameter.Effects, Formatting.Indented, GetJsonSetting);
                    if (JsonConvert.DeserializeObject<IVideoEffect[]>(effectsStr, GetJsonSetting) is IVideoEffect[] effects)
                    {
                        Effects = [.. effects];
                    }
                    else
                    {
                        throw new Exception(TextResource.PartEffectArg_Error_DeserializeVideoEffects);
                    }
                }
                catch (Exception ex)
                {
                    Effects = [];
                    SinTachieDialog.ShowWarning(ex.Message);
                }
            }
        }

        public override PartEffectArgBase GetClone()
        {
            HavingSourcePartEffectParameter clone = new();
            clone.CopyFrom(this);
            return clone;
        }

        public static JsonSerializerSettings GetJsonSetting =>
            new()
            {
                TypeNameHandling = TypeNameHandling.Auto
            };

        protected override IEnumerable<IAnimatable> GetAnimatables() => [.. Effects];

        protected override void SaveSharedData(SharedDataStore store)
        {
            store.Save(new PEOverrideModeSharedData(this));
            store.Save(new EffectsSharedData(this));
        }

        protected override void LoadSharedData(SharedDataStore store)
        {
            if (store.Load<PEOverrideModeSharedData>() is  PEOverrideModeSharedData peOverrideModeSharedData)
                PEOverrideMode = peOverrideModeSharedData.PEOverrideMode;
            if (store.Load<EffectsSharedData>() is EffectsSharedData effectsSharedData)
                Effects = [.. effectsSharedData.Effects];
        }

        public override IEnumerable<string> GetFiles() => [.. Effects.Select(x => x.GetFiles()).SelectMany(x => x)];

        public override void ReplaceFile(string from, string to)
        {
            foreach (IVideoEffect effect in Effects)
                effect.ReplaceFile(from, to);
        }

        public override IEnumerable<TimelineResource> GetResources()
        {
            foreach (IVideoEffect effect in Effects)
            {
                foreach (TimelineResource tr_1 in effect.GetResources())
                    yield return tr_1;

                if (ContentId.TryParses(effect.Remark, out ContentId[]? contentIds))
                    foreach (ContentId contentId in contentIds)
                        yield return TimelineResource.CreateFromContentId(contentId);

                if (TimelineResource.TryCreateFromVideoEffect(effect, out TimelineResource? resource))
                    yield return resource;
            }
        }
    }
}
