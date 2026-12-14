using UnityEngine;

namespace RGame.RoguelikeKit
{
    public static class RecommendedSettings
    {
        public static int SelectResolution(Resolution[] modes,int width,int height,double refresh,int gpuMemory,int systemMemory)
        {
            if(modes==null||modes.Length==0)return 0;
            long budget=systemMemory>0&&systemMemory<4096?1280L*720:
                gpuMemory>=4096&&systemMemory>=8192?2560L*1440:1920L*1080;
            width=Mathf.Max(1,width);height=Mathf.Max(1,height);
            float scale=Mathf.Min(1f,Mathf.Sqrt((float)(budget/(width*(double)height))));
            double targetWidth=width*scale,targetHeight=height*scale,aspect=width/(double)height;
            int best=0;double bestScore=double.MaxValue;
            for(int i=0;i<modes.Length;i++)
            {
                var mode=modes[i];if(mode.width<=0||mode.height<=0)continue;
                double score=System.Math.Abs(mode.width/(double)mode.height-aspect)*10000+
                    System.Math.Abs(mode.width-targetWidth)+System.Math.Abs(mode.height-targetHeight)+
                    System.Math.Abs(mode.refreshRateRatio.value-refresh)*.1;
                if(mode.width>width||mode.height>height||(long)mode.width*mode.height>budget)score+=100000;
                if(score<bestScore){bestScore=score;best=i;}
            }
            return best;
        }
        public static int ResolutionIndex()
        {
            var display=Screen.mainWindowDisplayInfo;
            var desktop=Screen.currentResolution;
            return SelectResolution(DisplayModes(),display.width>0?display.width:desktop.width,
                display.height>0?display.height:desktop.height,display.refreshRate.value>0?display.refreshRate.value:desktop.refreshRateRatio.value,
                SystemInfo.graphicsMemorySize,SystemInfo.systemMemorySize);
        }
        public static Resolution[] DisplayModes()
        {
            var display=Screen.mainWindowDisplayInfo;
            Resolution[] modes;
            // Unity 6000.3 exposes this property but Windows Player does not implement it.
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            modes=Screen.resolutions;
#else
            try{modes=display.resolutions;}
            catch(System.NotSupportedException){modes=Screen.resolutions;}
#endif
            if(modes==null)modes=System.Array.Empty<Resolution>();
            // Borderless rendering can always use the current monitor's desktop mode.
            if(display.width>0&&display.height>0)
            {
                bool present=false;foreach(var mode in modes)
                    if(mode.width==display.width&&mode.height==display.height&&System.Math.Abs(mode.refreshRateRatio.value-display.refreshRate.value)<.1){present=true;break;}
                if(!present)
                {
                    var list=new System.Collections.Generic.List<Resolution>(modes);
                    list.Add(new Resolution{width=display.width,height=display.height,refreshRateRatio=display.refreshRate});return list.ToArray();
                }
            }
            return modes;
        }
        public static void ApplyFramePacing()
        {
            QualitySettings.vSyncCount=1;
            QualitySettings.antiAliasing=0; // Preserve crisp point-filtered pixel art.
            Application.targetFrameRate=-1;
        }
    }
}
