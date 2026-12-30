using System.Threading;
using Cysharp.Threading.Tasks;
using Modules.Tools.Debug;
using Modules.UI.UIViewSystem.Base;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Modules.UI.Loading.Views
{
    public sealed class ApplicationLoadingScreen : BaseUIView, IProgressView
    {
        private const float MaxProgress = 1f;

        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _percent;
        [SerializeField] private float _minSliderValue = 0.12f;

        private CancellationTokenSource _cts;
        private bool _hasSliderView;
        private bool _hasPercentView;

        public bool IsLoaded { get; private set; }

        public void StartProgress()
        {
            IsLoaded = false;
            _cts = new CancellationTokenSource();
            _hasSliderView = _slider;

            if (!_hasSliderView)
                this.Log("slider view is null");

            _hasPercentView = _percent;

            if (!_hasPercentView)
                this.Log("percent view is null");

            UpdateProgress().Forget();
        }

        public void StopProgress()
        {
            if (!IsLoaded)
                _cts.Cancel();
        }

        private async UniTask UpdateProgress()
        {
            // TODO: replace with steps from InitializationState
            SimulatedStep[] steps =
            {
                new(0.9f, 4f),
                new(MaxProgress, 2f),
            };

#if UNITY_EDITOR
            steps = new SimulatedStep[] { new(MaxProgress, 0.1f) };
#endif
            int step = 0;
            float elapsedTime = 0;
            float duration = steps[0].Duration;
            float sectionProgress = steps[0].Progress;
            float finishedProgress = 0;

            while (true)
            {
                float progress = elapsedTime / duration * sectionProgress + finishedProgress;

                if (_cts.IsCancellationRequested)
                {
                    await Finish(progress);
                    break;
                }

                if (elapsedTime >= duration)
                {
                    if (step == steps.Length - 1)
                        break;

                    step++;
                    elapsedTime -= duration;
                    duration = steps[step].Duration;
                    sectionProgress = steps[step].Progress - sectionProgress;
                    finishedProgress = progress;
                }

                SetProgress(progress);
                await UniTask.Yield();
                elapsedTime += Time.deltaTime;
            }

            SetProgress(MaxProgress);
            IsLoaded = true;
        }

        private async UniTask Finish(float finishedProgress)
        {
            const float maxFinishDuration = 2f;

            if (finishedProgress >= MaxProgress)
                return;

            float elapsedTime = 0;
            float sectionProgress = MaxProgress - finishedProgress;
            float duration = sectionProgress * maxFinishDuration;

            while (elapsedTime < duration)
            {
                float progress = elapsedTime / duration * sectionProgress + finishedProgress;
                SetProgress(progress);
                await UniTask.Yield();
                elapsedTime += Time.deltaTime;
            }
        }

        private void SetProgress(float progress)
        {
            if (_hasSliderView)
                _slider.value = Mathf.Clamp(progress, _minSliderValue, MaxProgress);

            if (_hasPercentView)
                _percent.text = $"{Mathf.Clamp((int)(progress * 100), 0, 100)}%";
        }

        private struct SimulatedStep
        {
            public readonly float Progress;
            public readonly float Duration;

            public SimulatedStep(float progress, float duration)
            {
                Progress = progress;
                Duration = duration;
            }
        }
    }
}