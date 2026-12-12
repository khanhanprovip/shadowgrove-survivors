using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
namespace RGame.RoguelikeKit
{
    // Progress is independent of purchased ranks/currency and uses the same atomic profile-aware storage.
    public static class CampaignProgress
    {
        public const string Filename="Shadowgrove.progress.json", Backup="Shadowgrove.progress.bak";
        [Serializable] sealed class Data { public int version=1,highest; }
        [Serializable] sealed class Envelope { public string payload,sha256; }
        static int pending=-1,highest;
        static string profile;
        static bool loaded;
        public static void Reload(){loaded=false;}
        static string Hash(string text){using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(text))).Replace("-","");}
        public static int HighestUnlocked
        {
            get
            {
                string current=Environment.GetEnvironmentVariable("DATN_TEST_PROFILE_DIR")??Application.persistentDataPath;
                if(profile!=current){profile=current;loaded=false;pending=-1;}
                if(loaded)return highest;loaded=true;highest=0;
                foreach(string path in new[]{Filename,Backup})
                {
                    if(!FileManager.LoadFromFile(path,out var json)||string.IsNullOrWhiteSpace(json))continue;
                    try{var envelope=JsonUtility.FromJson<Envelope>(json);if(envelope==null||string.IsNullOrEmpty(envelope.payload)||Hash(envelope.payload)!=envelope.sha256)continue;
                        var data=JsonUtility.FromJson<Data>(envelope.payload);if(data!=null&&data.version==1&&data.highest>=0&&data.highest<=9)return highest=data.highest;}
                    catch(ArgumentException){}
                }
                return 0;
            }
        }
        public static bool IsUnlocked(string key){int i=Array.IndexOf(DATN.UI.ForestUI.LevelKeys,key);return i>=0&&i<=HighestUnlocked;}
        public static bool UnlockThrough(int stage)
        {
            stage=Mathf.Clamp(stage,0,9);int old=HighestUnlocked;if(stage<=old){pending=-1;return true;}
            var payload=JsonUtility.ToJson(new Data{highest=stage});
            if(!FileManager.WriteToFile(Filename,JsonUtility.ToJson(new Envelope{payload=payload,sha256=Hash(payload)}),Backup)){pending=Mathf.Max(pending,stage);return false;}
            highest=stage;loaded=true;pending=-1;return true;
        }
        public static bool Complete(string key){int i=Array.IndexOf(DATN.UI.ForestUI.LevelKeys,key);return i>=0&&i<8&&IsUnlocked(key)&&UnlockThrough(i+1);}
        public static bool RetryPending()=>pending<0||UnlockThrough(pending);
        public static string LockReason(string key)
        {
            int i=Array.IndexOf(DATN.UI.ForestUI.LevelKeys,key);
            return i==9?DATN.UI.ForestUI.Tr("Sống đủ 20 phút trong Vực Sao Tắt (không tính pha boss).","Survive 20 minutes in Endless, excluding boss encounters."):
                DATN.UI.ForestUI.Tr("Hoàn thành màn trước để mở khóa.","Complete the preceding stage to unlock.");
        }
    }
}
