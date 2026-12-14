using SinTachiePlugin.Enums;
using SinTachiePlugin.Part.LayerInformation.ClippingArg;
using SinTachiePlugin.Part.LayerInformation.ClippingArg.Parameter;
using SinTachiePlugin.Part.LayerInformation.InsertArg;
using SinTachiePlugin.Part.LayerInformation.InsertArg.Parameter;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.Clip;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.Insert;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.LoopPlayback;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.Parent;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.PlaybackSpeed;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.StartFrameNumber;
using SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Argument.VideoFilePath;
using SinTachiePlugin.Properties;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using YukkuriMovieMaker.Commons;
using YukkuriMovieMaker.Controls;
using YukkuriMovieMaker.Project;

namespace SinTachiePlugin.Part.LayerInformation.SourceSelectArg.Parameter
{
    internal class VideoFileParameter : SourceSelectArgBase, IParentParameter, IVideoFilePathParameter, IClipParameter, IInsertParameter, IPlaybackSpeedParameter, IStartFrameNumberParameter, ILoopPlaybackParameter
    {
        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_Parent), ResourceType = typeof(TextResource))]
        [TextEditor]
        public string Parent { get => _parent; set => Set(ref _parent, value); }
        private string _parent = string.Empty;

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_VideoFile), ResourceType = typeof(TextResource))]
        [FileSelector(YukkuriMovieMaker.Settings.FileGroupType.VideoItem, ShowThumbnail = true)]
        public string VideoFilePath
        {
            get => _videoFilePath;
            set => Set(ref _videoFilePath, value);
        }
        private string _videoFilePath = string.Empty;

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_ClippingMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public ClippingMode ClippingMode { get => _clippingMode; set => Set(ref _clippingMode, value); }
        private ClippingMode _clippingMode = ClippingMode.DontClip;

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_InsertMode), ResourceType = typeof(TextResource))]
        [EnumComboBox]
        public PartInsertDefineMode InsertDefineMode { get => _insertDefineMode; set => Set(ref _insertDefineMode, value); }
        private PartInsertDefineMode _insertDefineMode = PartInsertDefineMode.DontInsert;

        [Display(AutoGenerateField = true)]
        public InsertArgBase InsertArg { get => _insertArg; set => Set(ref _insertArg, value); }
        private InsertArgBase _insertArg = new DontInsertParameter();

        [Display(AutoGenerateField = true)]
        public ClippingArgBase ClippingArg { get => _clippingArg; set => Set(ref _clippingArg, value); }
        private ClippingArgBase _clippingArg = new DontClipParameter();

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_PlaybackSpeed), ResourceType = typeof(TextResource))]
        [TextBoxSlider("F2", "%", 0, 200)]
        [DefaultValue(100)]
        [Range(0, 99999)]
        public double PlaybackSpeed { get => _playbackSpeed; set => Set(ref _playbackSpeed, value); }
        private double _playbackSpeed = 100.0;

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_StartFrameNumber), ResourceType = typeof(TextResource))]
        [FrameNumberEditor]
        [DefaultValue(0)]
        [Range(0, 99999)]
        public int StartFrameNumber { get => _startFrameNumber; set => Set(ref _startFrameNumber, value); }
        private int _startFrameNumber = 0;

        [Display(Name = nameof(TextResource.PartParam_LayerInfo_SourceSelectArg_LoopPlayback), ResourceType = typeof(TextResource))]
        [ToggleSlider]
        public bool LoopPlayback { get => _loopPlayback; set => Set(ref _loopPlayback, value); }
        private bool _loopPlayback = false;

        public VideoFileParameter()
        {
        }

        public VideoFileParameter(SharedDataStore? store) : base(store)
        {
        }

        public override ValueTask EndEditAsync()
        {
            ClippingArg = ClippingMode.Convert(ClippingArg);
            InsertArg = InsertDefineMode.Convert(InsertArg);
            return base.EndEditAsync();
        }

        public override void CopyFrom(SourceSelectArgBase? origin)
        {
            if (origin is IParentParameter parentParameter)
                Parent = parentParameter.Parent;
            if (origin is IVideoFilePathParameter videoFilePathParameter)
                VideoFilePath = videoFilePathParameter.VideoFilePath;
            if (origin is IClipParameter clippingParameter)
            {
                ClippingMode = clippingParameter.ClippingMode;
                ClippingArg = clippingParameter.ClippingArg.GetClone();
            }
            if (origin is IInsertParameter insertParameter)
            {
                InsertDefineMode = insertParameter.InsertDefineMode;
                InsertArg = insertParameter.InsertArg.GetClone();
            }
            if (origin is IPlaybackSpeedParameter playbackSpeedParameter)
                PlaybackSpeed = playbackSpeedParameter.PlaybackSpeed;
            if (origin is IStartFrameNumberParameter startFrameNumberParameter)
                StartFrameNumber = startFrameNumberParameter.StartFrameNumber;
            if (origin is ILoopPlaybackParameter loopPlaybackParameter)
                LoopPlayback = loopPlaybackParameter.LoopPlayback;
        }

        public override SourceSelectArgBase GetClone()
        {
            VideoFileParameter clone = new();
            clone.CopyFrom(this);
            return clone;
        }

        protected override IEnumerable<IAnimatable> GetAnimatables() => [ClippingArg, InsertArg];

        public override IEnumerable<string> GetFiles()
        {
            if (!string.IsNullOrWhiteSpace(VideoFilePath))
                yield return VideoFilePath;
        }

        public override void ReplaceFile(string from, string to)
        {
            if (VideoFilePath == from)
                VideoFilePath = to;
        }

        public override IEnumerable<TimelineResource> GetResources()
        {
            if (!string.IsNullOrWhiteSpace(VideoFilePath))
                if (TimelineResource.TryParseFromPath(VideoFilePath, TimelineResourceType.Video, out TimelineResource? tr))
                    yield return tr;
        }

        protected override void SaveSharedData(SharedDataStore store)
        {
            store.Save(new ParentSharedData(this));
            store.Save(new VideoFilePathSharedData(this));
            store.Save(new ClipSharedData(this));
            store.Save(new InsertSharedData(this));
            store.Save(new PlaybackSpeedSharedData(this));
            store.Save(new StartFrameNumberSharedData(this));
            store.Save(new LoopPlaybackSharedData(this));
        }

        protected override void LoadSharedData(SharedDataStore store)
        {
            if (store.Load<ParentSharedData>() is ParentSharedData parentSharedData)
                parentSharedData.CopyTo(this);
            if (store.Load<VideoFilePathSharedData>() is VideoFilePathSharedData videoFilePathSharedData)
                videoFilePathSharedData.CopyTo(this);
            if (store.Load<ClipSharedData>() is ClipSharedData clipSharedData)
                clipSharedData.CopyTo(this);
            if (store.Load<InsertSharedData>() is InsertSharedData insertSharedData)
                insertSharedData.CopyTo(this);
            if (store.Load<PlaybackSpeedSharedData>() is PlaybackSpeedSharedData playbackSpeedSharedData)
                playbackSpeedSharedData.CopyTo(this);
            if (store.Load<StartFrameNumberSharedData>() is StartFrameNumberSharedData startFrameNumberSharedData)
                startFrameNumberSharedData.CopyTo(this);
            if (store.Load<LoopPlaybackSharedData>() is  LoopPlaybackSharedData loopPlaybackSharedData)
                loopPlaybackSharedData.CopyTo(this);
        }
    }
}
