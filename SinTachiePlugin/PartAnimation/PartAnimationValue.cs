using SinTachiePlugin.Enums;
using SinTachiePlugin.LayerValueListController;
using SinTachiePlugin.PartAnimation.PartAnimarionLinkArgment;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg;
using SinTachiePlugin.PartAnimation.PartAnimationOpeArg.Parameter;
using SinTachiePlugin.Properties;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.PartAnimation
{
    internal class PartAnimationValue : Animatable, IFileItem
    {
        [Display(Name = nameof(TextResource.PartAnimationOpeMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartAnimationOpeMode AnmOpeMode { get; set => Set(ref field, value); } = PartAnimationOpeMode.Simple;

        [Display(Name = nameof(TextResource.PartAnimationNormalizationMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartAnimationNormalizationMode NormalizationMode { get; set => Set(ref field, value); } = PartAnimationNormalizationMode.Limit;

        [Display(AutoGenerateField = true, ResourceType = typeof(TextResource))]
        public PartAnimationOpeArgBase AnmOpeArgments { get; set => Set(ref field, value); } = new SimpleParameter();

        public PartAnimationValue()
        {
        }

        public PartAnimationValue(PartAnimationValue origin)
        {
            AnmOpeMode = origin.AnmOpeMode;
            NormalizationMode = origin.NormalizationMode;
            AnmOpeArgments = origin.AnmOpeArgments.GetClone();
        }

        public PartAnimationValue(PartAnimationValueExtra origin)
        {
            AnmOpeMode = origin.AnmOpeMode;
            NormalizationMode = origin.NormalizationMode;
            AnmOpeArgments = origin.AnmOpeArgments.GetClone();
        }

        [Obsolete]
        public PartAnimationValue(LayerValue layerValue)
        {
            switch (layerValue.AnimationMode)
            {
                case LayerAnimationMode.CerrarPlusAbrir:
                    AnmOpeMode = PartAnimationOpeMode.Sum;
                    SumParameter sumParam = new();
                    sumParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    sumParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = sumParam;
                    break;

                case LayerAnimationMode.CerrarTimesAbrir:
                    AnmOpeMode = PartAnimationOpeMode.Product;
                    ProductParameter productParam = new();
                    productParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    productParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = productParam;
                    break;

                case LayerAnimationMode.Sin:
                    AnmOpeMode = PartAnimationOpeMode.Sin;
                    SinParameter sinParam = new();
                    sinParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    sinParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = sinParam;
                    break;

                case LayerAnimationMode.VoiceVolume:
                    AnmOpeMode = PartAnimationOpeMode.VoiceVolumePlus;
                    VoiceVolumePlusParameter voiceParam = new();
                    voiceParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    voiceParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = voiceParam;

                    if (layerValue.Extra is LayerValueListController.Extra.Parameter.VoiceVolumeParameter extra_voice)
                        voiceParam.Initial.CopyFrom(extra_voice.NoVoiceValue);

                    break;

                case LayerAnimationMode.PeriodicShuttle:
                    AnmOpeMode = PartAnimationOpeMode.PeriodicShuttle;
                    PeriodicShuttleParameter shuttleParam = new();
                    shuttleParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    shuttleParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = shuttleParam;

                    if (layerValue.Extra is LayerValueListController.Extra.Parameter.PeriodicParameter extra_period1)
                    {
                        shuttleParam.Offset.CopyFrom(extra_period1.Start);
                        shuttleParam.Interval.CopyFrom(extra_period1.Interval);
                        shuttleParam.Transition.CopyFrom(extra_period1.Transition);
                    }

                    break;

                case LayerAnimationMode.PeriodicLoop:
                    AnmOpeMode = PartAnimationOpeMode.PeriodicLoop;
                    PeriodicLoopParameter loopParam = new();
                    loopParam.Cerrar.CopyFrom(layerValue.Cerrar);
                    loopParam.Abrir.CopyFrom(layerValue.Abrir);
                    AnmOpeArgments = loopParam;

                    if (layerValue.Extra is LayerValueListController.Extra.Parameter.PeriodicParameter extra_period2)
                    {
                        loopParam.Offset.CopyFrom(extra_period2.Start);
                        loopParam.Interval.CopyFrom(extra_period2.Interval);
                        loopParam.Transition.CopyFrom(extra_period2.Transition);
                    }

                    break;
            }

            switch (layerValue.OuterMode)
            {
                case OuterLayerValueMode.Limit:
                    NormalizationMode = PartAnimationNormalizationMode.Limit;
                    break;

                case OuterLayerValueMode.Shuttle:
                    NormalizationMode = PartAnimationNormalizationMode.Shuttle;
                    break;

                case OuterLayerValueMode.Loop:
                    NormalizationMode |= PartAnimationNormalizationMode.Loop;
                    break;
            }
        }

        public override void BeginEdit()
        {
            base.BeginEdit();
        }

        public override ValueTask EndEditAsync()
        {
            AnmOpeArgments = AnmOpeMode.Convert(AnmOpeArgments);

            return base.EndEditAsync();
        }

        public IEnumerable<string> GetFiles()
        {
            if (AnmOpeArgments is IFileItem fi)
                foreach (string st in fi.GetFiles())
                    yield return st;
        }

        public void ReplaceFile(string from, string to)
        {
            if (AnmOpeArgments is IFileItem fi)
                fi.ReplaceFile(from, to);
        }

        public IEnumerable<TimelineResource> GetResources()
        {
            if (AnmOpeArgments is IFileItem fi)
                foreach (TimelineResource tr in fi.GetResources())
                    yield return tr;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [AnmOpeArgments];
    }
}
