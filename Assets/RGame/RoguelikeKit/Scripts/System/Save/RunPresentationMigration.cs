using System;
using System.Globalization;
using UnityEngine;

namespace RGame.RoguelikeKit
{
    // The readable camera changes projection only. Legacy checkpoints retain
    // their logical lens, world positions, timers and combat state after upgrade.
    public static class RunPresentationMigration
    {
        public const int CurrentRevision = CameraFollow.PresentationRevision;
        public const float ReadabilityScale = CameraFollow.ReadabilityScale;

        public static RunCheckpoint Upgrade(RunCheckpoint source)
        {
            if(source.presentationRevision>=CurrentRevision)return source;
            var state=JsonUtility.FromJson<RunCheckpoint>(JsonUtility.ToJson(source));
            state.logicalCameraSize=state.cameraSize;
            state.cameraSize/=ReadabilityScale;
            if(state.systems!=null)
                foreach(var system in state.systems)
                    if(system.type==typeof(EndlessBossDirector).FullName&&system.fields!=null)
                        foreach(var field in system.fields)
                            if(field.name=="baseCameraSize"&&float.TryParse(field.value,NumberStyles.Float,CultureInfo.InvariantCulture,out float value))
                                field.value=(value/ReadabilityScale).ToString("R",CultureInfo.InvariantCulture);
            state.presentationRevision=CurrentRevision;
            return state;
        }
    }
}
